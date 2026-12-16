using Frosty.Hash;
using FrostySdk;
using FrostySdk.IO;
using System;
using System.IO;
using System.Linq;

namespace Frosty.Core.Projects
{
    internal static class LegacyTests
    {
        private static readonly Guid Id = new("01234567-89ab-cdef-1020-304050607080");

        private static DbObject Map(params (string Name, object Value)[] fields)
        {
            var result = DbObject.CreateObject();
            foreach (var (key, value) in fields)
                result.AddValue(key, value);
            return result;
        }

        private static DbObject List(params object[] values)
        {
            var result = DbObject.CreateList();
            foreach (var value in values)
                result.Add(value);
            return result;
        }

        private static byte[] Encode(DbObject document)
        {
            using var writer = new DbWriter(new MemoryStream());
            writer.Write(document);
            return writer.ToByteArray();
        }

        private static DbObject Fixture(int version)
        {
            var res = Map(("name", "MyTexture"), ("data", new byte[] { 4, 7 }),
                ("meta", new byte[16]), ("originalSize", 65536L),
                ("sha1", new Sha1(Enumerable.Repeat((byte)1, 20).ToArray())), ("bundles", List("bundle")));
            if (version == 2)
            {
                res.AddValue("linkedAssetType", "chunk");
                res.AddValue("linkedAssetId", Id);
            }
            else
                res.AddValue("linkedAssets", List(Map(("type", "chunk"), ("id", Id))));
            var chunk = Map(("id", Id), ("h32", 345), ("logicalOffset", uint.MaxValue),
                ("rangeEnd", 999), ("data", new byte[] { 1 }), ("firstMip", -2), ("added", version < 6));
            var entries = Map(("chunks", List(chunk)), ("res", List(res)));
            var doc = version < 6 ? entries : Map(("modified", entries), ("added", Map(
                ("chunks", List(Map(("id", Id), ("H32", 123)))),
                ("res", List(Map(("name", "MyTexture"), ("resType", uint.MaxValue), ("resRid", ulong.MaxValue)))))));
            doc.AddValue("creationDate", 123L);
            doc.AddValue("modifiedDate", 456L);
            doc.AddValue("version", version);
            doc.AddValue("gameProfile", "game");
            doc.AddValue("gameVersion", uint.MaxValue);
            doc.AddValue("modSettings", Map(("title", "Historical project"), ("screenshot3", new byte[] { 2 })));
            return doc;
        }

        private static void Reject(string path, byte[] data)
        {
            File.WriteAllBytes(path, data);
            try { LegacyProjectReader.Read(path, null); }
            catch (InvalidDataException) { return; }
            throw new InvalidOperationException("Invalid DB project accepted.");
        }

        internal static void TestPvz1Graph(string path, EbxAsset graph)
        {
            using var writer = EbxBaseWriter.CreateWriter(new MemoryStream(), EbxWriteFlags.IncludeTransient);
            writer.WriteAsset(graph);
            byte[] ebx = writer.ToByteArray();
            using var cas = new NativeWriter(new MemoryStream());
            // Stored CAS blocks exercise the pre-v7 framing without native decompression libraries.
            for (int offset = 0; offset < ebx.Length; offset += 32768)
            {
                int length = Math.Min(ebx.Length - offset, 32768);
                cas.Write(length, Endian.Big);
                cas.Write((ushort)0);
                cas.Write((ushort)length, Endian.Big);
                cas.Write(ebx, offset, length);
            }
            foreach (int version in new[] { 6, 7 })
            {
                var doc = Fixture(version);
                doc.GetValue<DbObject>("modified").AddValue("ebx", List(
                    Map(("name", "test"), ("data", version == 6 ? cas.ToByteArray() : ebx), ("transient", true))));
                File.WriteAllBytes(path, Encode(doc));
                var asset = LegacyProjectReader.Read(path, null).Assets.Single(a => a.Kind == "ebx");
                if (asset.Id != graph.FileGuid || !asset.Transient)
                    throw new InvalidOperationException($"DB EBX identity mismatch v{version}.");
                BinaryGraphVerifier.Verify(graph, asset.Graph);
            }
        }

        internal static void Run()
        {
            var directory = Directory.CreateTempSubdirectory("frosty-db-");
            try
            {
                string path = Path.Combine(directory.FullName, "legacy.fbproject");
                string upgraded = Path.Combine(directory.FullName, "modern.fbproject");
                var store = new SingleFileProjectStorage();
                for (int v = 1; v <= 8; v++)
                {
                    byte[] bytes = Encode(Fixture(v));
                    File.WriteAllBytes(path, bytes);
                    if (store.Probe(path) != null || LegacyProjectReader.Probe(path) != "game")
                        throw new InvalidOperationException($"Incorrect DB routing v{v}.");
                    var state = store.Read(path, true);
                    File.AppendAllText(path, "external");
                    try
                    {
                        store.Write(path, state, false);
                        throw new InvalidOperationException($"External DB change overwritten for v{v}.");
                    }
                    catch (IOException) { }
                    File.WriteAllBytes(path, bytes);
                    var chunk = state.Assets.Single(a => a.Kind == "chunk");
                    var res = state.Assets.Single(a => a.Kind == "res");
                    if (state.CreatedTicks != 123 || state.ModifiedTicks != 456 || state.GameVersion != uint.MaxValue ||
                        state.Settings.GetScreenshot(2).Single() != 2 || !chunk.Added || chunk.Id != Id ||
                        chunk.H32 != (v < 8 ? Fnv1.HashString("mytexture") : 345) || chunk.LogicalOffset != uint.MaxValue ||
                        chunk.FirstMip != -2 || res.Links.Single() != new ProjectLink("chunk", Id.ToString()) ||
                        res.Bundles.Single() != "bundle" || res.Added != (v >= 6) ||
                        (v >= 6 && (res.ResType != uint.MaxValue || res.Rid != ulong.MaxValue || res.AddedMeta.Length != 16)))
                        throw new InvalidOperationException($"Incorrect DB migration v{v}.");
                    store.Write(upgraded, state, true);
                    var restored = store.Read(upgraded);
                    if (!File.ReadAllBytes(path).SequenceEqual(bytes) ||
                        !restored.Assets.Single(a => a.Kind == "res").Data.SequenceEqual(res.Data))
                        throw new InvalidOperationException($"Incorrect DB upgrade v{v}.");
                }

                byte[] valid = Encode(Fixture(8));
                Reject(path, valid[..^1]);
                Reject(path, valid.Concat(new byte[] { 0 }).ToArray());
                Reject(path, Encode(Fixture(18)));
                Reject(path, new byte[] { 0x82, 9, 19, (byte)'x', 0, 255, 255, 255, 255, 7, 0 });
                var nested = Fixture(8);
                for (int i = 0; i < 70; i++)
                    nested = Map(("child", nested));
                Reject(path, Encode(nested));
                Reject(path, Encode(Map(("version", 8), ("gameProfile", "game"), ("chunks", List(
                    Map(("id", Id)), Map(("id", Id)))))));
            }
            finally { directory.Delete(true); }
        }
    }
}
