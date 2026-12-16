using Frosty.Core.IO;
using Frosty.Core.Mod;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Frosty.Core.Projects
{
    internal static class ModComparison
    {
        private record Entry(string Key, string Metadata, string Payload);
        private static IEnumerable<Entry> Read(string path)
        {
            var bytes = File.ReadAllBytes(path);
            using var reader = new FrostyModReader(new MemoryStream(bytes));
            if (!reader.IsValid) throw new InvalidDataException("Invalid mod header");
            for (int i = 0; i < 6; i++) reader.ReadNullTerminatedString();
            int start = checked((int)reader.Position);
            var resources = reader.ReadResources();
            // Ignore only the manifest offset. Keep the data count and all header fields.
            Array.Clear(bytes, 12, 8);
            yield return new Entry("Header", Hash(bytes.AsSpan(0, start + 4)), "");
            reader.Position = start + 4;
            foreach (var resource in resources)
            {
                // Replay the record to measure its exact serialized range, including subclass fields.
                int offset = checked((int)reader.Position);
                if (reader.ReadByte() != (byte)resource.Type) throw new InvalidDataException("Resource type mismatch");
                var copy = (BaseModResource)Activator.CreateInstance(resource.GetType(), true);
                copy.Read(reader);
                int end = checked((int)reader.Position);
                var payload = reader.GetResourceData(resource);
                reader.Position = end;
                // Compare referenced payloads instead of their physical manifest indices.
                yield return new Entry($"{resource.Type}/{resource.Name}", Hash(bytes.AsSpan(offset + 5, end - offset - 5)),
                    payload == null ? "absent" : Hash(payload));
            }
        }

        private static string Hash(ReadOnlySpan<byte> data) => Convert.ToHexString(SHA256.HashData(data));

        public static void Compare(string original, string other)
        {
            var a = Read(original).ToArray();
            var b = Read(other).ToArray();
            int reordered = a.Zip(b).Count(pair => pair.First.Key != pair.Second.Key);
            foreach (var group in a.Zip(b).Where(p => p.First.Key != p.Second.Key).GroupBy(p => p.First.Key.Split('/')[0]))
                Console.WriteLine($"{group.Key} reordered positions {group.Count()}");
            var diff = a.Except(b).ToArray();
            Console.WriteLine($"{a.Length - 1} resources, {reordered} positions differ, {diff.Length} unmatched records");
            foreach (var item in diff.Take(5))
            {
                var match = b.FirstOrDefault(entry => entry.Key == item.Key);
                Console.WriteLine($"{item.Key} metadata equal {item.Metadata == match?.Metadata}, payload equal {item.Payload == match?.Payload}");
            }
            // Preserve action order and duplicated identities. Only independent asset records may move.
            static bool Independent(Entry item) => item.Key.StartsWith("Ebx/", StringComparison.Ordinal)
                || item.Key.StartsWith("Res/", StringComparison.Ordinal) || item.Key.StartsWith("Chunk/", StringComparison.Ordinal);
            if (!a.Where(item => !Independent(item)).SequenceEqual(b.Where(item => !Independent(item))))
                throw new InvalidDataException("Mod action order differs");
            if (!a.OrderBy(e => e.Key, StringComparer.Ordinal).SequenceEqual(b.OrderBy(e => e.Key, StringComparer.Ordinal)))
                throw new InvalidDataException("Mod resources differ");
        }
    }
}
