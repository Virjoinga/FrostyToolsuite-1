using FrostySdk;
using FrostySdk.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Frosty.Core.Projects
{
    // NativeReader trusts its stream to supply the exact number of requested bytes.
    internal sealed class ProjectInput : MemoryStream
    {
        private readonly ArraySegment<byte> m_bytes;
        public ProjectInput(byte[] data, int start = 0) : base(data, start, data.Length - start, false)
        {
            m_bytes = new ArraySegment<byte>(data, start, data.Length - start);
        }

        public ArraySegment<byte> Slice(long start, long end)
        {
            if (start < 0 || end < start || end > Length)
                throw new EndOfStreamException($"Invalid section range {start} to {end}.");
            return m_bytes.Slice((int)start, (int)(end - start));
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (count > Length - Position)
                throw new EndOfStreamException($"Project payload truncated at {Position}.");
            return base.Read(buffer, offset, count);
        }
    }

    internal static class ProjectSections
    {
        // Retain original record bytes during merge. Never reinterpret arbitrary plugin data.
        public static Dictionary<string, ArraySegment<byte>> Index(string type, ProjectInput input)
        {
            using var reader = new BinaryReader(input, System.Text.Encoding.UTF8, true);
            int count = reader.ReadInt32();
            if (count < 0 || count > input.Length - input.Position)
                throw new InvalidDataException($"Invalid {type} count.");
            var records = new Dictionary<string, ArraySegment<byte>>(StringComparer.OrdinalIgnoreCase);
            string Text()
            {
                long start = input.Position;
                while (reader.ReadByte() != 0) { }
                return System.Text.Encoding.UTF8.GetString(input.Slice(start, input.Position - 1).AsSpan());
            }
            for (int i = 0; i < count; i++)
            {
                long start = input.Position;
                string key;
                if (type == "legacy")
                {
                    key = Text();
                    int links = reader.ReadInt32();
                    if (links < 0 || links > input.Length - input.Position)
                        throw new InvalidDataException($"Invalid links on {key}.");
                    for (int n = 0; n < links; n++)
                    {
                        if (Text() == "chunk")
                            input.Position += 16;
                        else
                            Text();
                    }
                    input.Position += 16 + 4 * 8;
                }
                else if (type == "fs")
                {
                    if (reader.ReadByte() != 0x82)
                        throw new InvalidDataException("Expected an InitFS file object.");
                    long size = reader.Read7BitEncodedInt64();
                    if (size <= 0 || size > input.Length - input.Position)
                        throw new InvalidDataException("Truncated InitFS file.");
                    input.Position += size;
                    var bytes = input.Slice(start, input.Position);
                    using var document = new ProjectInput(bytes.ToArray());
                    LegacyProjectReader.CheckDocument(document);
                    document.Position = 0;
                    using var db = new DbReader(document, null);
                    key = db.ReadDbObject()?.GetValue<DbObject>("$file")?.GetValue<string>("name");
                }
                else
                    throw new InvalidDataException($"Cannot split '{type}' plugin data.");
                if (string.IsNullOrEmpty(key) || !records.TryAdd(key, input.Slice(start, input.Position)))
                    throw new InvalidDataException($"Invalid or duplicate {type} change '{key}'.");
            }
            return records;
        }

        private static IEnumerable<ProjectSection> Split(IEnumerable<ProjectSection> sections)
        {
            foreach (var section in sections)
            {
                if (section.Count == 1)
                {
                    yield return section;
                    continue;
                }
                using var input = new ProjectInput(section.Bytes);
                using var reader = new NativeReader(input);
                for (int i = 0; i < section.Count; i++)
                {
                    long start = input.Position;
                    string type = reader.ReadNullTerminatedString();
                    if (i == section.Count - 1)
                        input.Position = input.Length;
                    else
                        Index(type, input);
                    yield return new ProjectSection(type, section.Version, input.Slice(start, input.Position).ToArray());
                }
            }
        }

        public static List<ProjectSection> Merge(List<ProjectSection> current, List<ProjectSection> source, bool overwrite)
        {
            var sections = Split(current).ToDictionary(s => s.Type);
            foreach (var next in Split(source))
            {
                if (!sections.TryGetValue(next.Type, out var prior))
                {
                    sections.Add(next.Type, next);
                    continue;
                }
                if (prior.Bytes.AsSpan().SequenceEqual(next.Bytes))
                    continue;
                if (next.Type is not ("legacy" or "fs") || next.Version < 12)
                    throw new InvalidDataException($"Cannot safely combine conflicting '{next.Type}' sections of version {next.Version}.");

                Dictionary<string, ArraySegment<byte>> Parse(ProjectSection s)
                {
                    using var input = new ProjectInput(s.Bytes);
                    using var reader = new NativeReader(input);
                    if (reader.ReadNullTerminatedString() != s.Type)
                        throw new InvalidDataException($"Invalid {s.Type} header.");
                    var records = Index(s.Type, input);
                    if (input.Position != input.Length)
                        throw new InvalidDataException($"Trailing {s.Type} data.");
                    return records;
                }
                var changes = Parse(prior);
                foreach (var item in Parse(next))
                    if (overwrite || !changes.ContainsKey(item.Key))
                        changes[item.Key] = item.Value;
                using var writer = new NativeWriter(new MemoryStream());
                writer.WriteNullTerminatedString(next.Type);
                writer.Write(changes.Count);
                foreach (var record in changes.Values)
                    writer.Write(record.Array, record.Offset, record.Count);
                sections[next.Type] = prior with { Bytes = writer.ToByteArray() };
            }
            return sections.Values.ToList();
        }
    }
}
