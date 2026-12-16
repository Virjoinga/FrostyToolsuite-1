using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;

namespace Frosty.Core.Projects
{
    // Only dirty files are staged. Renaming pending.json to backup.json is the commit point.
    // Replay checks the on-disk digest first, including when recovery itself was interrupted.
    internal sealed class FolderSaveTransaction : IDisposable
    {
        internal const string Journal = ".frosty/pending.json";
        private const string Backup = ".frosty/backup.json";
        internal record Change(string Key, string Token, string Before, string After);
        private readonly List<Change> m_changes = new();
        private readonly ProjectPathMap m_paths;
        private readonly FileStream m_lock;
        private readonly Dictionary<string, string> m_baseline;
        private readonly HashSet<string> m_priorPaths;
        private readonly HashSet<string> m_directories = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, string> Next = new(StringComparer.OrdinalIgnoreCase);

        public FolderSaveTransaction(ProjectPathMap paths, Dictionary<string, string> baseline)
        {
            m_paths = paths;
            m_baseline = baseline;
            m_priorPaths = baseline?.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (baseline != null)
                foreach (string key in baseline.Keys)
                    PhysicalPath(key);
            Directory.CreateDirectory(paths.Resolve(".frosty"));
            m_lock = new FileStream(paths.Resolve(".frosty/write.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            try
            {
                // A pre-existing project .gitignore must never be overwritten. Ignore our
                // private journal and backups even if that file doesn't include .frosty/.
                string ignore = paths.Resolve(".frosty/.gitignore");
                if (!File.Exists(ignore))
                {
                    using var file = new FileStream(ignore, FileMode.CreateNew, FileAccess.Write);
                    file.Write("*\n"u8);
                }
                if (File.Exists(paths.Resolve(Journal)))
                    Rollback();
            }
            catch
            {
                m_lock.Dispose();
                throw;
            }
        }

        private string Hash(string key)
        {
            string file = m_paths.Resolve(key);
            if (!File.Exists(file))
                return null;
            using var stream = File.OpenRead(file);
            return Convert.ToHexString(SHA256.HashData(stream));
        }

        private void Verify(string key, string expected)
        {
            if (Hash(key) != expected)
                throw new IOException($"'{key}' changed outside Frosty. Reopen the project to review changes before saving.");
        }

        public void CheckInventory() => CheckInventory(m_baseline);

        private void CheckInventory(Dictionary<string, string> expected)
        {
            var remaining = expected.Keys.ToHashSet(StringComparer.Ordinal);
            foreach (string key in m_paths.Files())
            {
                if (!remaining.Remove(key))
                    throw new IOException($"Unexpected file '{key}'. Reopen the project before saving.");
                Verify(key, expected[key]);
            }
            if (remaining.Count > 0)
                throw new IOException($"Missing project file '{remaining.First()}'. Restore or reopen the project.");
        }

        private static string Temp(string token, string suffix) => ".frosty/" + token + suffix;

        private void Stage(string path, byte[] data)
        {
            var stream = new FileStream(m_paths.Resolve(path), FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                using (stream)
                {
                    stream.Write(data);
                    stream.Flush(true);
                }
            }
            catch
            {
                TryClean(path);
                throw;
            }
        }

        // Reuse existing physical spelling for case-only renames and shared directories.
        // Catch file/directory aliasing before the first replacement on disk.
        private string PhysicalPath(string key)
        {
            for (int slash = key.IndexOf('/'); slash >= 0; slash = key.IndexOf('/', slash + 1))
            {
                string prefix = key[..slash];
                if (Next.ContainsKey(prefix) || m_priorPaths.Contains(prefix))
                    throw new IOException($"File '{prefix}' conflicts with directory for '{key}'.");
                if (!m_directories.Add(prefix) && m_directories.TryGetValue(prefix, out string directory) && directory != prefix)
                    key = directory + key[slash..];
            }
            if (m_directories.Contains(key))
                throw new IOException($"File '{key}' conflicts with a project directory.");
            return m_priorPaths.TryGetValue(key, out string physical) ? physical : key;
        }

        public string Put(string key, byte[] bytes)
        {
            key = PhysicalPath(key);
            string digest = ProjectPathMap.Digest(bytes);
            if (!Next.TryAdd(key, digest))
                throw new InvalidDataException($"Duplicate project path: {key}");
            if (m_baseline.TryGetValue(key, out string before))
            {
                if (before == digest)
                    return digest;

                if (key.EndsWith(".yaml", StringComparison.Ordinal))
                {
                    // Retain comments, custom formatting and key order for semantically unchanged files.
                    byte[] old = File.ReadAllBytes(m_paths.Resolve(key));
                    bool graph = key.StartsWith("EBX/", StringComparison.Ordinal) &&
                                 !key.EndsWith(".meta.yaml", StringComparison.Ordinal);
                    bool unchanged = graph
                        ? ProjectEbxYaml.Write(ProjectEbxYaml.Read(old)).AsSpan().SequenceEqual(bytes)
                        : ProjectMetadata.Parse(old).SameFields(ProjectMetadata.Parse(bytes));
                    if (unchanged)
                        return Next[key] = before;
                }
            }

            var change = new Change(key, Guid.NewGuid().ToString("N"), before, digest);
            Stage(Temp(change.Token, ".new"), bytes);
            m_changes.Add(change);
            return digest;
        }

        private Change[] ReadJournal(string name)
        {
            var info = new FileInfo(m_paths.Resolve(name));
            if (!info.Exists)
                return [];
            if (info.Length > 128 * 1024 * 1024)
                throw new InvalidDataException($"Oversize save journal '{name}'.");
            var entries = JsonSerializer.Deserialize<Change[]>(File.ReadAllBytes(info.FullName));
            static bool InvalidHash(string hash) => hash != null && (hash.Length != 64 || !hash.All(char.IsAsciiHexDigit));
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var tokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (entries == null || entries.Any(c => c == null || string.IsNullOrWhiteSpace(c.Key) ||
                    !Guid.TryParseExact(c.Token, "N", out _) || !keys.Add(c.Key) || !tokens.Add(c.Token) ||
                    InvalidHash(c.Before) || InvalidHash(c.After) || !ProjectPathMap.Managed(c.Key) || c.Before == c.After))
                throw new InvalidDataException($"Invalid save journal '{name}'. Restore a known good backup.");
            foreach (Change entry in entries)
                m_paths.Resolve(entry.Key);
            return entries;
        }

        private void Rollback(IEnumerable<Change> applied = null)
        {
            var changes = applied ?? ReadJournal(Journal);
            foreach (Change c in changes.Reverse())
            {
                string current = Hash(c.Key);
                if (current == c.Before)
                    continue;
                if (current != c.After)
                    throw new IOException($"Interrupted save and conflicting external changes to '{c.Key}'. Review .frosty before recovery.");
                string target = m_paths.Resolve(c.Key);
                string aborted = Temp(c.Token, ".aborted");
                if (c.Before == null)
                    File.Move(target, m_paths.Resolve(aborted));
                else
                {
                    string old = Temp(c.Token, ".old");
                    Verify(old, c.Before);
                    // Moving the original in place also works if a failed save exhausted free space.
                    if (c.After == null)
                        File.Move(m_paths.Resolve(old), target);
                    else
                        File.Replace(m_paths.Resolve(old), target, m_paths.Resolve(aborted));
                }
                Verify(c.Key, c.Before);
                if (c.After != null && Hash(aborted) != c.After)
                    throw new IOException($"Concurrent edit to '{c.Key}' during recovery. Inspect '{aborted}' before proceeding.");
            }
            File.Delete(m_paths.Resolve(Journal));
        }

        public void Commit()
        {
            foreach (var (key, hash) in m_baseline)
                if (!Next.ContainsKey(key))
                    m_changes.Add(new Change(key, Guid.NewGuid().ToString("N"), hash, null));
            if (m_changes.Count == 0)
            {
                CheckInventory(Next);
                return;
            }

            Change[] previous = ReadJournal(Backup);
            var changes = m_changes.OrderBy(c => c.Key == ProjectPathMap.Manifest).ToArray();
            string pending = Temp(Guid.NewGuid().ToString("N"), ".json");
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(changes);
            if (data.Length > 128 * 1024 * 1024)
                throw new IOException("The transaction exceeds the 128 MiB journal limit.");
            Stage(pending, data);
            File.Move(m_paths.Resolve(pending), m_paths.Resolve(Journal));
            int applied = 0;
            try
            {
                foreach (Change c in changes)
                {
                    string path = m_paths.Resolve(c.Key);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    Verify(c.Key, c.Before);
                    string backup = m_paths.Resolve(Temp(c.Token, ".old"));
                    string staged = m_paths.Resolve(Temp(c.Token, ".new"));
                    if (c.After == null)
                        File.Move(path, backup);
                    else if (c.Before == null)
                        File.Move(staged, path);
                    else
                        File.Replace(staged, path, backup);

                    applied++;
                    Verify(c.Key, c.After);
                    if (c.Before != null)
                        Verify(Temp(c.Token, ".old"), c.Before);
                }
                // Catch edits or additions during staging, including files that we never wrote.
                CheckInventory(Next);
                File.Move(m_paths.Resolve(Journal), m_paths.Resolve(Backup), true);
            }
            catch
            {
                // A failed precondition belongs to an external writer. Leave that file intact.
                Rollback(changes.Take(applied));
                throw;
            }

            foreach (Change entry in previous)
                if (entry.Before != null)
                    TryClean(Temp(entry.Token, ".old"));
        }

        private void TryClean(string path)
        {
            try { File.Delete(m_paths.Resolve(path)); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public void Dispose()
        {
            foreach (Change c in m_changes)
                if (c.After != null)
                    TryClean(Temp(c.Token, ".new"));
            m_lock.Dispose();
        }
    }
}
