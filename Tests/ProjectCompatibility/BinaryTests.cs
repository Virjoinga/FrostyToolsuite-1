using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Frosty.Core.Projects
{
    internal static class BinaryTests
    {
        private static readonly Guid Chunk = new("abcdef01-0203-0405-0607-08090a0b0c0d");
        private static readonly Guid FileId = new("cdabef01-0203-0405-0607-08090a0b0c0d");

        private static void Check(bool success, string message)
        {
            if (!success)
                throw new InvalidOperationException(message);
        }

        private static void Reject<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new InvalidOperationException($"Expected {typeof(T).Name}.");
        }

        // Independent little-endian fixtures, including the old placement of bundle lists and mip.
        private static byte[] Fixture(int version)
        {
            using var stream = new MemoryStream();
            using var w = new BinaryWriter(stream);
            void Text(string value) => w.Write(Encoding.UTF8.GetBytes(value + "\0"));
            void Blob(byte value) { w.Write(1); w.Write(value); }
            void Membership() { w.Write(1); Text("bundle"); }
            void UserData()
            {
                if (version >= 12) Text("plugin");
                if (version < 13) Membership();
            }
            void Mip() { w.Write(-3); w.Write(104); }

            w.Write("FROSTY\0\0"u8);
            w.Write(version);
            Text("game");
            w.Write(123L);
            w.Write(456L);
            w.Write(789u);
            foreach (string setting in new[] { "title", "author", "category", "1", "description" })
                Text(setting);
            for (byte i = 1; i <= 5; i++) Blob(i);

            w.Write(0);
            w.Write(1); Text("bundle"); Text("super"); w.Write(0);
            w.Write(1); Text("object"); w.Write(FileId.ToByteArray());
            w.Write(1); Text("texture"); w.Write(ulong.MaxValue); w.Write(12u); w.Write(new byte[16]);
            w.Write(1); w.Write(Chunk.ToByteArray()); w.Write(91);
            if (version >= 17)
            {
                w.Write(1); w.Write(FileId.ToByteArray()); Text("original"); Text("object");
            }

            w.Write(1); Text("object");
            w.Write(2); Text("res"); Text("texture"); Text("chunk"); w.Write(Chunk.ToByteArray());
            if (version >= 13) Membership();
            w.Write(version >= 13);
            if (version >= 13)
            {
                w.Write(true); UserData(); w.Write(true); Blob(77);
            }

            w.Write(1); Text("texture"); w.Write(0);
            if (version >= 13) Membership();
            w.Write(true);
            w.Write(Enumerable.Range(1, 20).Select(x => (byte)x).ToArray());
            w.Write(65536L); Blob(78); UserData(); Blob(79);

            w.Write(1); w.Write(Chunk.ToByteArray());
            if (version >= 13) Membership();
            if (version >= 14) { w.Write(1); Text("super"); }
            if (version >= 16) Mip();
            if (version >= 13) w.Write(true);
            w.Write(new byte[20]); w.Write(7u); w.Write(8u); w.Write(9u); w.Write(10u);
            if (version < 16) Mip();
            w.Write(false); UserData(); Blob(80);

            w.Write(version == 11 ? 2 : 1); Text("legacy"); w.Write(0);
            if (version == 11) w.Write((byte)0);
            return stream.ToArray();
        }

        internal static void Run()
        {
            var dir = Directory.CreateTempSubdirectory("fbproject-");
            try
            {
                string source = Path.Combine(dir.FullName, "source.fbproject");
                string target = Path.Combine(dir.FullName, "target.fbproject");
                var store = new SingleFileProjectStorage();
                for (int version = 9; version <= 17; version++)
                {
                    byte[] bytes = Fixture(version);
                    File.WriteAllBytes(source, bytes);
                    Check(store.Probe(source) == "game", $"Profile v{version}");
                    ProjectState state = store.Read(source);
                    Check(state.Assets.Count == 3 && state.Assets.All(a => a.Added) &&
                        state.Bundles.Single().SuperBundle == "super" && state.Settings.GetScreenshot(3).Single() == 5 &&
                        state.Settings.Icon.Single() == 1 && !state.Settings.IsDirty, $"Metadata v{version}");
                    var ebx = state.Assets[0];
                    var res = state.Assets[1];
                    var chunk = state.Assets[2];
                    Check(ebx.Id == FileId && ebx.Links[1].Name == Chunk.ToString() &&
                        ebx.OriginalName == (version >= 17 ? "original" : null) && ebx.Custom == (version >= 13) &&
                        (version < 13 ? !ebx.HasData : ebx.Transient && ebx.Data.Single() == 77), $"EBX v{version}");
                    Check(!res.Custom && res.Rid == ulong.MaxValue && res.ResMeta.Single() == 78 &&
                        res.Data.Single() == 79 && res.UserData == (version >= 12 ? "plugin" : "") &&
                        res.Bundles.Single() == "bundle" && res.OriginalSize == 65536, $"RES v{version}");
                    Check(chunk.Id == Chunk && chunk.FirstMip == -3 && chunk.H32 == 104 && chunk.AddedH32 == 91 &&
                        chunk.SuperBundles.Count == (version >= 14 ? 1 : 0) && chunk.Bundles.Single() == "bundle" &&
                        chunk.Data.Single() == 80 && !chunk.AddToChunkBundle && chunk.RangeEnd == 10, $"Chunk v{version}");
                    Check(state.Sections.Single().Type == "legacy" && state.Sections.Single().Version == version &&
                        state.Sections.Single().Count == 1 && state.Sections.Single().Bytes.Length == 11,
                        $"Section v{version}");
                    if (version >= 16)
                    {
                        store.Write(target, state, true);
                        Check(bytes.SequenceEqual(File.ReadAllBytes(target)), $"Binary output v{version}");
                    }
                }

                ProjectState active = store.Read(source);
                byte[] original = File.ReadAllBytes(source);
                var strict = new SingleFileProjectStorage(strictConversion: true);
                active.Assets[2].OriginalSize = 5;
                Reject<InvalidDataException>(() => strict.Write(target, active, true));
                Reject<InvalidDataException>(() => store.Write(target, active, false));
                active.Assets[2].OriginalSize = 0;
                active.Assets[1].AddedMeta = new byte[15];
                Reject<InvalidDataException>(() => store.Write(source, active, false));
                Check(original.SequenceEqual(File.ReadAllBytes(source)), "Failed save damaged project");
                active.Assets[1].AddedMeta = new byte[16];
                active.Settings.Title = "tést";
                Reject<InvalidDataException>(() => new SingleFileProjectStorage(strictConversion: true).Write(target, active, true));
                Check(original.SequenceEqual(File.ReadAllBytes(target)), "Failed conversion damaged destination");
                store.Write(source, active, false);
                Check(original.SequenceEqual(File.ReadAllBytes(source + ".bak")), "Incorrect replacement backup");
                Check(store.Read(source).Settings.Title == "tést", "UTF-8 title");
                File.WriteAllText(source + ".bak", "personal backup");
                store.Write(source, active, false);
                Check(File.ReadAllText(source + ".bak") == "personal backup", "Unrelated backup overwritten");
                var timestamp = File.GetLastWriteTimeUtc(source);
                byte[] changed = File.ReadAllBytes(source);
                changed[^1] ^= 1;
                File.WriteAllBytes(source, changed);
                File.SetLastWriteTimeUtc(source, timestamp);
                Reject<IOException>(() => store.Write(source, active, false));
                Check(File.ReadAllBytes(source).SequenceEqual(changed), "Same-size external edit overwritten");
                File.AppendAllText(source, "external");
                Reject<IOException>(() => store.Write(source, active, false));

                {
                    var res = active.Assets[1];
                    res.Custom = true;
                    res.Hash = Sha1.Zero;
                    res.CustomDependencies.Add(Guid.NewGuid());
                    Reject<InvalidDataException>(() => store.Write(target, active, false));
                    res.CustomDependencies.Clear();
                    var chunk = active.Assets[2];
                    chunk.Data = null;
                    active.Sections.Add(new ProjectSection("fs", 17, "fs\0\0\0\0\0"u8.ToArray()));
                    store.Write(target, active, true);
                    var reread = store.Read(target);
                    Check(reread.Assets[1].Custom && reread.Assets[1].Data.Single() == 79, "Custom RES data");
                    Check(!reread.Assets[2].HasData && reread.Assets[2].H32 == 104, "Metadata-only CHUNK");
                    Check(reread.Sections.Single().Count == 2, "Multiple custom sections");
                    active.Settings.Link = "https://example.org";
                    Reject<InvalidDataException>(() => store.Write(target, active, false));
                    active.Settings.Link = "";
                    res.RemovedBundles.Add("unsupported");
                    Reject<InvalidDataException>(() => store.Write(target, active, false));
                    res.RemovedBundles.Clear();
                    active.Assets.Add(res);
                    Reject<InvalidDataException>(() => store.Write(target, active, false));
                }
                File.WriteAllBytes(source, new byte[9]);
                Check(store.Probe(source) == null, "Legacy database detection");
                Reject<InvalidDataException>(() => store.Read(source));
                foreach (int invalid in new[] { 8, 18 })
                {
                    File.WriteAllBytes(source, Fixture(invalid));
                    Reject<InvalidDataException>(() => store.Read(source));
                }
                foreach (int length in new[] { 12, 18, 54, original.Length - 10 })
                {
                    File.WriteAllBytes(source, original[..length]);
                    Reject<InvalidDataException>(() => store.Read(source));
                }
                Check(!dir.GetFiles("*.tmp").Any() && !dir.GetFiles("*.saving").Any(), "Leaked temp files");
            }
            finally { dir.Delete(true); }
        }

        // Run in a fresh process initialized with the real PVZ.Main_Win64_Retail SDK.
        internal static void RunPvz1(Assembly sdk)
        {
            var type = sdk.GetType("FrostySdk.Ebx.SkeletonAsset", throwOnError: true);
            object root = Activator.CreateInstance(type);
            type.GetProperty("Name").SetValue(root, new CString("test"));
            ((IList)type.GetProperty("BoneNames").GetValue(root)).Add(new CString("root"));
            var hierarchy = type.GetProperty("Hierarchy");
            var values = (IList)hierarchy.GetValue(root);
            for (int i = 0; i < 100000; i++)
                values.Add(i);

            var graph = new EbxAsset(root);
            var state = new ProjectState
            {
                Profile = ProfilesLibrary.ProfileName,
                Assets = { new ProjectAsset { Kind = "ebx", Name = "test", Added = true, Id = graph.FileGuid, Graph = graph } }
            };
            var dir = Directory.CreateTempSubdirectory("pvz1-");
            try
            {
                LegacyTests.TestPvz1Graph(Path.Combine(dir.FullName, "historical.fbproject"), graph);
                string path = Path.Combine(dir.FullName, "graph.fbproject");
                var store = new SingleFileProjectStorage(strictConversion: true);
                store.Write(path, state, true);
                var copy = store.Read(path).Assets.Single().Graph;
                var restored = (IList)hierarchy.GetValue(copy.RootObject);
                Check(copy.FileGuid == graph.FileGuid && restored.Count == values.Count, "PVZ1 graph identity or count");
                for (int i = 0; i < values.Count; i++)
                    Check(restored[i].Equals(i), "PVZ1 aligned array data lost");
            }
            finally { dir.Delete(true); }
        }
    }
}
