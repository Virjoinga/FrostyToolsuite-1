using FrostySdk;
using System;
using System.IO;
using System.Security.Cryptography;

namespace Frosty.Core.Projects
{
    // The caller owns the profile, catalog and handler lifecycle. No reads here change the session.
    internal sealed class SingleFileProjectStorage : IProjectStorage
    {
        internal const ulong Magic = 0x00005954534F5246;
        private readonly FileSystemManager m_fileSystem;
        private readonly bool m_strictConversion;
        private string m_loadedPath;
        private FileStamp m_stamp;

        private readonly record struct FileStamp(long Size, DateTime Modified, string Digest)
        {
            public static FileStamp Read(string path)
            {
                FileInfo file = new FileInfo(path);
                if (!file.Exists)
                    return new FileStamp(-1, default, null);
                using var input = file.OpenRead();
                return new FileStamp(input.Length, file.LastWriteTimeUtc, Convert.ToHexString(SHA256.HashData(input)));
            }
        }

        public SingleFileProjectStorage(FileSystemManager fileSystem = null, bool strictConversion = false)
        {
            m_fileSystem = fileSystem;
            m_strictConversion = strictConversion;
        }

        public string Probe(string path)
        {
            using var file = File.OpenRead(path);
            using var reader = new BinaryProjectReader(file);
            return reader.ReadProfile();
        }

        public ProjectState Read(string path) => Read(path, false);

        internal ProjectState Read(string path, bool legacy)
        {
            path = Path.GetFullPath(path);
            using var file = File.OpenRead(path);
            using var reader = new BinaryProjectReader(file);
            try
            {
                FileStamp stamp = FileStamp.Read(path);
                ProjectState state = legacy ? LegacyProjectReader.Read(path, m_fileSystem) : reader.ReadProject(m_fileSystem);
                // The read handle denies writes and replacement on Windows.
                if (!OperatingSystem.IsWindows())
                    CheckUnchanged(path, stamp);
                m_loadedPath = path;
                m_stamp = stamp;
                return state;
            }
            catch (Exception error) when (error is EndOfStreamException or InvalidDataException or OverflowException)
            {
                throw new InvalidDataException($"Cannot read '{path}' at byte {file.Position}: {error.Message}", error);
            }
        }

        public void Write(string path, ProjectState state, bool saveAs)
        {
            path = Path.GetFullPath(path);
            string directory = Path.GetDirectoryName(path);
            Directory.CreateDirectory(directory);

            // CreateNew avoids truncating another editor's temp file or a pre-existing user file.
            using var gate = new FileStream(path + ".saving", FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 1, FileOptions.DeleteOnClose);
            FileStamp before = FileStamp.Read(path);
            if (!saveAs && StringComparer.OrdinalIgnoreCase.Equals(path, m_loadedPath))
                EnsureMatch(path, before, m_stamp);

            string temporary = Path.Combine(directory, $".{Guid.NewGuid():N}.tmp");
            var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                using (output)
                {
                    using (var writer = new BinaryProjectWriter(output, m_fileSystem, m_strictConversion && saveAs))
                        writer.WriteProject(state);
                    output.Flush(flushToDisk: true);
                }

                var published = FileStamp.Read(temporary);
                CheckUnchanged(path, before);
                if (before.Size < 0)
                    File.Move(temporary, path);
                else
                    File.Replace(temporary, path, BackupPath(path));

                m_loadedPath = path;
                m_stamp = published;
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        // Never replace a pre-existing unrelated .bak file or a backup symlink.
        private static string BackupPath(string path)
        {
            string backup = path + ".bak";
            var info = new FileInfo(backup);
            if (info.LinkTarget == null && !Directory.Exists(backup))
            {
                if (!info.Exists)
                    return backup;
                using var input = new BinaryReader(File.OpenRead(backup));
                if (input.BaseStream.Length >= sizeof(ulong) && input.ReadUInt64() == Magic)
                    return backup;
            }
            return path + "." + Guid.NewGuid().ToString("N") + ".bak";
        }

        private static void CheckUnchanged(string path, FileStamp expected) =>
            EnsureMatch(path, FileStamp.Read(path), expected);

        private static void EnsureMatch(string path, FileStamp actual, FileStamp expected)
        {
            if (actual != expected)
                throw new IOException($"'{path}' changed externally. Reopen it or save to a different location.");
        }
    }
}
