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
        private const string Staging = ".frosty/staging";
        private const string StagingMarker = Staging + "/.owner";
        private const string StagingSignature = "Frosty folder save staging v1\n";
        internal record Change(string Key, string Token, string Before, string After);
        // Length and last write time observed before a file's SHA-256 was computed. A matching
        // fingerprint lets inventory checks skip rereading unchanged files.
        internal readonly record struct FileStamp(long Length, long WriteTicks, string Hash);
        private readonly List<Change> m_changes = new();
        private readonly ProjectPathMap m_paths;
        private readonly FileStream m_lock;
        private readonly Dictionary<string, string> m_baseline;
        private readonly Dictionary<string, FileStamp> m_stamps;
        private readonly IReadOnlyDictionary<string, string> m_baselineGraphDigests;
        private readonly HashSet<string> m_priorPaths;
        private readonly HashSet<string> m_directories = new(StringComparer.OrdinalIgnoreCase);
        private bool m_pending;
        private bool m_stagingReady;
        public readonly Dictionary<string, string> Next = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, string> NextGraphDigests = new(StringComparer.OrdinalIgnoreCase);

        public FolderSaveTransaction(ProjectPathMap paths, Dictionary<string, string> baseline,
            IReadOnlyDictionary<string, string> baselineGraphDigests = null, Dictionary<string, FileStamp> stamps = null)
        {
            m_paths = paths;
            m_baseline = baseline;
            m_stamps = stamps;
            m_baselineGraphDigests = baselineGraphDigests;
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
                ClearStaging();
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

        internal static FileStamp Stamp(FileInfo info, string hash) =>
            new(info.Length, info.LastWriteTimeUtc.Ticks, hash);

        // Hash a file unless its fingerprint matches one recorded for the same digest.
        private string Fingerprint(string key, FileInfo info)
        {
            if (m_stamps != null && m_stamps.TryGetValue(key, out FileStamp stamp) &&
                stamp.Length == info.Length && stamp.WriteTicks == info.LastWriteTimeUtc.Ticks)
                return stamp.Hash;
            string hash;
            using (var stream = new FileStream(info.FullName, FileMode.Open, FileAccess.Read, FileShare.Read))
                hash = Convert.ToHexString(SHA256.HashData(stream));
            // Record the length and time observed before reading. A later write changes them.
            if (m_stamps != null)
                m_stamps[key] = Stamp(info, hash);
            return hash;
        }

        public void CheckInventory() => CheckInventory(m_baseline);

        private void CheckInventory(Dictionary<string, string> expected)
        {
            var remaining = expected.Keys.ToHashSet(StringComparer.Ordinal);
            foreach (var (key, info) in m_paths.FileInfos())
            {
                if (!remaining.Remove(key))
                    throw new IOException($"Unexpected file '{key}'. Reopen the project before saving.");
                if (Fingerprint(key, info) != expected[key])
                    throw new IOException($"'{key}' changed outside Frosty. Reopen the project to review changes before saving.");
            }
            if (remaining.Count > 0)
                throw new IOException($"Missing project file '{remaining.First()}'. Restore or reopen the project.");
            if (m_stamps != null)
                foreach (string key in m_stamps.Keys.Where(k => !expected.ContainsKey(k)).ToArray())
                    m_stamps.Remove(key);
        }

        // Record every file on disk as the baseline without parsing it. Used to save into an
        // existing recovery snapshot whose contents are replaced rather than loaded.
        public void Scan()
        {
            m_baseline.Clear();
            foreach (var (key, info) in m_paths.FileInfos())
            {
                if (!m_baseline.TryAdd(key, Fingerprint(key, info)))
                    throw new InvalidDataException($"Duplicate file path '{key}'.");
            }
        }

        private static string Temp(string token, string suffix) => ".frosty/" + token + suffix;
        private static string Staged(string token, string suffix) => Staging + "/" + token + suffix;

        private bool OwnsStaging()
        {
            var marker = new FileInfo(m_paths.Resolve(StagingMarker));
            return marker.Exists && marker.Length == StagingSignature.Length &&
                File.ReadAllText(marker.FullName) == StagingSignature;
        }

        private void ClearStaging()
        {
            // The writer lock is held, and recovery of any published journal has succeeded.
            if (!OwnsStaging())
                return;
            foreach (string path in Directory.EnumerateFiles(m_paths.Resolve(Staging)))
            {
                string file = Path.GetFileName(path);
                if (Path.GetExtension(file) is ".new" or ".json" &&
                    Guid.TryParseExact(Path.GetFileNameWithoutExtension(file), "N", out _))
                    TryClean(Staging + "/" + file);
            }
            m_stagingReady = true;
        }

        private void Stage(string path, byte[] data)
        {
            if (!m_stagingReady)
            {
                string directory = m_paths.Resolve(Staging);
                Directory.CreateDirectory(directory);
                if (Directory.EnumerateFileSystemEntries(directory).Any())
                    throw new IOException($"Unrecognized staging directory '{directory}'. Choose a different folder or move the existing files.");
                byte[] marker = System.Text.Encoding.ASCII.GetBytes(StagingSignature);
                using var owner = new FileStream(m_paths.Resolve(StagingMarker), FileMode.CreateNew, FileAccess.Write, FileShare.None);
                owner.Write(marker);
                owner.Flush(true);
                m_stagingReady = true;
            }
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

        // Carry an unchanged file forward without serializing or hashing its content. The inventory
        // check confirms that the file on disk still matches the recorded digest. Returns null when
        // the key has no baseline entry, so the caller must Put the content instead.
        public string Keep(string key)
        {
            key = PhysicalPath(key);
            if (!m_baseline.TryGetValue(key, out string before))
                return null;
            if (!Next.TryAdd(key, before))
                throw new InvalidDataException($"Duplicate project path: {key}");
            if (m_baselineGraphDigests?.TryGetValue(key, out string canonical) == true)
                NextGraphDigests.Add(key, canonical);
            return before;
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
                    try
                    {
                        // Retain comments, custom formatting and key order for semantically unchanged files.
                        bool graph = key.StartsWith("EBX/", StringComparison.Ordinal) &&
                                     !key.EndsWith(".meta.yaml", StringComparison.Ordinal);
                        if (graph)
                        {
                            // Cache canonical digests only across verified saves. Always serialize the
                            // live graph, because a plugin can change it without setting a dirty flag.
                            if (m_baselineGraphDigests?.TryGetValue(key, out string canonical) != true)
                            {
                                byte[] old = File.ReadAllBytes(m_paths.Resolve(key));
                                canonical = ProjectPathMap.Digest(ProjectEbxYaml.Write(ProjectEbxYaml.Read(old)));
                            }
                            if (canonical == digest)
                            {
                                NextGraphDigests.Add(key, digest);
                                return Next[key] = before;
                            }
                        }
                        else if (ProjectMetadata.Parse(File.ReadAllBytes(m_paths.Resolve(key)))
                            .SameFields(ProjectMetadata.Parse(bytes)))
                            return Next[key] = before;
                    }
                    catch (InvalidDataException ex)
                    {
                        throw new InvalidDataException($"Could not validate {m_paths.Resolve(key)}. {ex.Message}", ex);
                    }
                }
            }

            var change = new Change(key, Guid.NewGuid().ToString("N"), before, digest);
            Stage(Staged(change.Token, ".new"), bytes);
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

        private bool NeedsRollback(Change c)
        {
            string aborted = Temp(c.Token, ".aborted");
            if (Hash(aborted) is string displaced && displaced != c.After)
                throw new IOException($"Concurrent edit to '{c.Key}' during recovery. Inspect '{aborted}' before proceeding.");
            string current = Hash(c.Key);
            if (current == c.Before)
                return false;
            if (current != c.After)
                throw new IOException($"Interrupted save and conflicting external changes to '{c.Key}'. Review .frosty before recovery.");
            if (c.Before != null)
                Verify(Temp(c.Token, ".old"), c.Before);
            return true;
        }

        private void Rollback(IEnumerable<Change> applied = null)
        {
            Change[] changes = (applied ?? ReadJournal(Journal)).Reverse().ToArray();
            // Check every backup and target before modifying any file during recovery.
            foreach (Change c in changes.Where(NeedsRollback).ToArray())
            {
                if (!NeedsRollback(c))
                    continue;
                string target = m_paths.Resolve(c.Key);
                string aborted = Temp(c.Token, ".aborted");
                if (c.Before == null)
                    File.Move(target, m_paths.Resolve(aborted));
                else
                {
                    string old = Temp(c.Token, ".old");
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
            m_pending = false;
            foreach (Change c in changes.Where(c => c.After != null))
            {
                TryClean(Temp(c.Token, ".new"), c.After);
                TryClean(Temp(c.Token, ".aborted"), c.After);
            }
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
            string pending = Staged(Guid.NewGuid().ToString("N"), ".json");
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(changes);
            if (data.Length > 128 * 1024 * 1024)
                throw new IOException("The transaction exceeds the 128 MiB journal limit.");
            Stage(pending, data);
            try
            {
                File.Move(m_paths.Resolve(pending), m_paths.Resolve(Journal));
                m_pending = true;
            }
            finally { TryClean(pending); }
            int applied = 0;
            try
            {
                foreach (Change c in changes)
                {
                    string path = m_paths.Resolve(c.Key);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    Verify(c.Key, c.Before);
                    string backup = m_paths.Resolve(Temp(c.Token, ".old"));
                    string staged = m_paths.Resolve(Staged(c.Token, ".new"));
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
                m_pending = false;
            }
            catch
            {
                // A failed precondition belongs to an external writer. Leave that file intact.
                Rollback(changes.Take(applied));
                throw;
            }

            foreach (Change entry in previous)
                if (entry.Before != null)
                    TryClean(Temp(entry.Token, ".old"), entry.Before);
        }

        private void TryClean(string path, string expected = null)
        {
            try
            {
                if (expected == null || Hash(path) == expected)
                    File.Delete(m_paths.Resolve(path));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public void Dispose()
        {
            try
            {
                if (!m_pending)
                    foreach (Change c in m_changes)
                        if (c.After != null)
                            TryClean(Staged(c.Token, ".new"));
            }
            finally { m_lock.Dispose(); }
        }
    }
}
