using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Frosty.Core.Projects
{
    internal sealed class ProjectPathMap
    {
        public const string Manifest = "project.yaml";
        private static readonly string[] Roots = ["EBX", "RES", "CHUNK", "Bundles", "CustomAssets", "ModSettings"];
        private static readonly HashSet<string> ReservedRoots = new(Roots.Append(Manifest).Append(".frosty"), StringComparer.OrdinalIgnoreCase);
        private static readonly string[] Extensions = [".yaml", ".bin", ".chunk", ".res"];
        public readonly string Root;
        // Directories already confirmed to exist and not be links. One instance serves a single
        // read or save under the project lock, so each directory is checked once, not per file.
        private readonly ConcurrentDictionary<string, byte> m_checkedDirectories = new(StringComparer.OrdinalIgnoreCase);

        public ProjectPathMap(string path)
        {
            string full = Path.GetFullPath(path);
            if (!Path.GetFileName(full).Equals(Manifest, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Expected a {Manifest} path, got '{path}'.");
            Root = Path.GetDirectoryName(full);
            for (var dir = new DirectoryInfo(Root); dir != null; dir = dir.Parent)
                CheckLink(dir.FullName);
            CheckRoots();
        }

        private void CheckRoots()
        {
            if (!Directory.Exists(Root))
                return;
            foreach (string path in Directory.EnumerateFileSystemEntries(Root))
            {
                string name = Path.GetFileName(path);
                if (ReservedRoots.TryGetValue(name, out string reserved) && name != reserved)
                    throw new IOException($"Rename '{path}' to '{reserved}' to avoid a case-insensitive collision.");
            }
        }

        private static void CheckLink(string path)
        {
            try
            {
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException($"Project paths cannot contain symbolic links or junctions: {path}");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }

        public string Resolve(string relative)
        {
            string path = Root;
            CheckDirectory(path);
            string[] parts = relative.Split('/');
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i];
                if (part.Length is 0 or > 240 || part.EndsWith('.') || part.EndsWith(' ') ||
                    part.Equals(".git", StringComparison.OrdinalIgnoreCase) || IsDevice(part) ||
                    part.IndexOfAny(['\\', ':', '\0', '*', '?', '"', '|', '<', '>']) >= 0)
                    throw new InvalidDataException($"Unsafe project path: {relative}");
                path = Path.Combine(path, part);
                // The final component can be a file and is always checked.
                if (i + 1 < parts.Length)
                    CheckDirectory(path);
                else
                    CheckLink(path);
            }
            return path;
        }

        private void CheckDirectory(string path)
        {
            if (m_checkedDirectories.ContainsKey(path))
                return;
            FileAttributes attributes;
            try
            {
                attributes = File.GetAttributes(path);
            }
            catch (FileNotFoundException) { return; }
            catch (DirectoryNotFoundException) { return; }
            if ((attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException($"Project paths cannot contain symbolic links or junctions: {path}");
            // Remember only existing directories. A missing one could later be created as a link.
            if ((attributes & FileAttributes.Directory) != 0)
                m_checkedDirectories.TryAdd(path, 0);
        }

        private static bool IsDevice(string name)
        {
            string basename = name.Split('.')[0].TrimEnd().ToUpperInvariant();
            return basename is "CON" or "AUX" or "PRN" or "NUL" or "CONIN$" or "CONOUT$" ||
                (basename.Length == 4 && (basename.StartsWith("COM", StringComparison.Ordinal) ||
                 basename.StartsWith("LPT", StringComparison.Ordinal)) && "0123456789¹²³".Contains(basename[3]));
        }

        private static string Escape(string name)
        {
            if (name is "" or "." or ".." || name.Contains('\\') || name.Contains('\0'))
                throw new InvalidDataException($"Invalid asset path component '{name}'.");
            bool device = IsDevice(name);
            var segment = new StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if ((i == 0 && (device || c == '.')) || c < 32 || "%:*?\"<>|".Contains(c) ||
                    (i + 1 == name.Length && c is ' ' or '.'))
                    segment.Append('%').Append(((int)c).ToString("X2"));
                else
                    segment.Append(c);
            }
            return segment.ToString().Normalize();
        }

        public static string Stem(string category, string name)
        {
            if (string.IsNullOrEmpty(name) || Path.IsPathRooted(name) || (name.Length > 1 && name[1] == ':' && char.IsAsciiLetter(name[0])))
                throw new InvalidDataException($"Invalid {category} name '{name}'.");
            string escaped = string.Join('/', name.Split('/').Select(Escape));
            if (Encoding.UTF8.GetByteCount(escaped) > 160 || escaped.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                escaped = "_long/" + Digest(Encoding.UTF8.GetBytes(name));
            return category + "/" + escaped;
        }

        public static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

        public static bool Managed(string relative) => relative == Manifest ||
            (Roots.Any(d => relative.StartsWith(d + "/", StringComparison.Ordinal)) &&
             Extensions.Any(e => relative.EndsWith(e, StringComparison.OrdinalIgnoreCase)));

        public IEnumerable<string> Files() => FileInfos().Select(f => f.Key);

        // Directory enumeration already returns attributes, length and write time, so callers can
        // compare file fingerprints without opening or stat-ing every file again.
        public IEnumerable<(string Key, FileInfo Info)> FileInfos()
        {
            CheckRoots();
            var manifest = new FileInfo(Resolve(Manifest));
            if (manifest.Exists)
                yield return (Manifest, manifest);
            var pending = new Stack<string>(Roots);
            while (pending.TryPop(out string prefix))
            {
                var directory = new DirectoryInfo(Resolve(prefix));
                if (!directory.Exists)
                    continue;
                foreach (FileSystemInfo child in directory.EnumerateFileSystemInfos())
                {
                    if ((child.Attributes & FileAttributes.ReparsePoint) != 0)
                        throw new IOException($"Project paths cannot contain symbolic links or junctions: {child.FullName}");
                    string key = prefix + "/" + child.Name;
                    if (child is DirectoryInfo)
                    {
                        m_checkedDirectories.TryAdd(child.FullName, 0);
                        pending.Push(key);
                    }
                    else if (Managed(key))
                        yield return (key, (FileInfo)child);
                }
            }
        }
    }
}
