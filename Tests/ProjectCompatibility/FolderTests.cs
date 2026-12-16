using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Frosty.Core.Projects
{
    internal static class FolderTests
    {
        private static void Check(bool condition, string reason)
        {
            if (!condition)
                throw new Exception(reason);
        }

        private static void Reject(Action action, string reason)
        {
            try { action(); }
            catch (Exception ex) when (ex is IOException or InvalidDataException) { return; }
            throw new Exception(reason);
        }

        public static void Run()
        {
            string root = Directory.CreateTempSubdirectory("frosty-folder-").FullName;
            try
            {
                Exercise(root);
                GraphEdits(Path.Combine(root, "GraphTest"));
                ConcurrentEdits(Path.Combine(root, "ConcurrentTest"));
            }
            finally { Directory.Delete(root, true); }
        }

        private static void ConcurrentEdits(string root)
        {
            var paths = new ProjectPathMap(Path.Combine(root, "project.yaml"));
            Directory.CreateDirectory(Path.Combine(root, "RES"));
            string first = paths.Resolve("RES/a.res");
            string second = paths.Resolve("RES/b.res");
            File.WriteAllBytes(first, [1]);
            File.WriteAllBytes(second, [2]);
            var hashes = paths.Files().ToDictionary(k => k, k => ProjectPathMap.Digest(File.ReadAllBytes(paths.Resolve(k))));
            foreach (bool changeSecond in new[] { false, true })
            {
                using var tx = new FolderSaveTransaction(paths, hashes);
                tx.CheckInventory();
                tx.Put("RES/a.res", [5]);
                tx.Put("RES/b.res", changeSecond ? [6] : [2]);
                File.WriteAllBytes(second, [7]);
                Reject(tx.Commit, "Concurrent changes during publication were ignored.");
                Check(File.ReadAllBytes(first).Single() == 1 && File.ReadAllBytes(second).Single() == 7 &&
                    !File.Exists(paths.Resolve(FolderSaveTransaction.Journal)), "Failed rollback over a concurrent edit");
                File.WriteAllBytes(second, [2]);
            }
            using var conflict = new FolderSaveTransaction(paths, hashes);
            conflict.Put("RES/A.res", [3]);
            Reject(() => conflict.Put("RES/a.res", [4]), "Accepted duplicate case-insensitive paths");
            Reject(() => conflict.Put("RES/A.res/b.res", [5]), "Accepted file/directory conflict");
            conflict.Put("RES/Nested/a.res", [1]);
            conflict.Put("RES/nested/b.res", [2]);
            Check(conflict.Next.Keys.Contains("RES/Nested/b.res", StringComparer.Ordinal), "Split case-insensitive directories.");
            Check(ProjectPathMap.Stem("EBX", new string('x', 300)).StartsWith("EBX/_long/", StringComparison.Ordinal),
                "Missing long path fallback");
        }

        private static void GraphEdits(string root)
        {
            string manifest = Path.Combine(root, "project.yaml");
            var project = new ProjectState { Profile = ProfilesLibrary.ProfileName };
            foreach (string name in new[] { "Gameplay/Example", "Gameplay/Unchanged" })
            {
                dynamic skeleton = TypeLibrary.CreateObject("SkeletonAsset");
                skeleton.Name = new CString(name);
                skeleton.BoneNames.Add(new CString("first"));
                var graph = new EbxAsset((object)skeleton);
                project.Assets.Add(new ProjectAsset { Name = name, Kind = "ebx", Id = graph.FileGuid, Graph = graph });
            }
            var storage = new FolderProjectStorage();
            storage.Write(manifest, project, true);
            var reopened = storage.Read(manifest);
            var tracked = new ProjectPathMap(manifest).Files()
                .ToDictionary(k => k, k => File.ReadAllBytes(Path.Combine(root, k)));
            var asset = reopened.Assets.Single(a => a.Name == "Gameplay/Example");
            ((dynamic)asset.Graph.RootObject).BoneNames[0] = new CString("second");
            asset.Dirty = true;
            storage.Write(manifest, reopened, false);
            string yaml = "EBX/Gameplay/Example.yaml";
            Check(tracked.Where(p => !p.Value.SequenceEqual(File.ReadAllBytes(Path.Combine(root, p.Key))))
                .Select(p => p.Key).Single() == yaml, "An EBX edit affected unrelated files.");

            string file = Path.Combine(root, yaml);
            File.WriteAllText(file, File.ReadAllText(file).Replace("second", "external"));
            Reject(() => storage.Write(manifest, reopened, false), "Overwrote an external graph edit.");
            reopened = storage.Read(manifest);
            asset = reopened.Assets.Single(a => a.Name == "Gameplay/Example");
            Check((string)((dynamic)asset.Graph.RootObject).BoneNames[0] == "external", "External EBX reload failed.");

            File.AppendAllText(file, "# annotation\n");
            reopened = storage.Read(manifest);
            storage.Write(manifest, reopened, false);
            Check(File.ReadAllText(file).Contains("# annotation"), "Reformatted unchanged graph.");
            asset = reopened.Assets.Single(a => a.Name == "Gameplay/Example");
            ((dynamic)asset.Graph.RootObject).BoneNames[0] = new CString("plugin");
            Check(!asset.Dirty, "Test setup unexpectedly dirty");
            storage.Write(manifest, reopened, false);
            Check(File.ReadAllText(file).Contains("plugin"), "Dropped in-place graph change with no dirty notification.");
            var snapshot = new FolderProjectStorage();
            string slot = Path.Combine(root, "Snapshots", "1", "project.yaml");
            snapshot.Write(slot, reopened, false);
            snapshot = new FolderProjectStorage();
            snapshot.Read(slot);
            snapshot.Write(slot, project, false);
            var original = snapshot.Read(slot).Assets.Single(a => a.Name == "Gameplay/Example");
            Check((string)((dynamic)original.Graph.RootObject).BoneNames[0] == "first", "Recovery slot did not rotate.");
        }

        private static void Exercise(string root)
        {
            string FileAt(string key) => Path.Combine(root, key);
            string manifest = FileAt("project.yaml");
            var storage = new FolderProjectStorage();
            var state = new ProjectState { Profile = "PVZ", CreatedTicks = 101, ModifiedTicks = 102, GameVersion = 9 };
            state.Settings.Title = "😀\nquote 'a': #b\r\n☃";
            state.Settings.Author = "on";
            state.Settings.Icon = [0, 2, 4];
            state.Settings.SetScreenshot(3, [128, 255]);
            state.Bundles.Add(new ProjectBundle("bundle", "base", BundleType.SharedBundle));
            state.SuperBundles.Add("base");
            var entry = new ProjectAsset
            {
                Kind = "res", Name = "Meshes/Example", Added = true, Rid = ulong.MaxValue,
                ResType = 131, AddedMeta = new byte[16], ResMeta = [7], OriginalSize = 45, Data = [1, 2, 3],
                Hash = new Sha1(Enumerable.Range(0, 20).Select(i => (byte)i).ToArray())
            };
            var chunk = new ProjectAsset
            {
                Id = Guid.NewGuid(), Kind = "chunk", Added = true, H32 = -1, AddedH32 = 34,
                FirstMip = 1, LogicalSize = uint.MaxValue, RangeEnd = 98765432, AddToChunkBundle = false,
                SuperBundles = ["base"], Data = [6, 7, 8]
            };
            chunk.Name = chunk.Id.ToString();
            entry.Links.Add(new ProjectLink("chunk", chunk.Name));
            state.Assets.AddRange([entry, chunk, new ProjectAsset
            {
                Name = "a/b/NUL", Kind = "ebx", Id = Guid.NewGuid(), RemovedBundles = ["base"],
                OriginalName = "a/b/old", UserData = "001", Transient = true, Custom = true, Data = [9]
            }]);
            state.Sections.Add(new ProjectSection("legacy", 17, Encoding.ASCII.GetBytes("legacy\0\0\0\0\0")));
            state.Sections.Add(new ProjectSection("fs", 17, Encoding.ASCII.GetBytes("fs\0\0\0\0\0")));
            File.WriteAllText(FileAt("README.md"), "unrelated");
            File.WriteAllText(FileAt(".gitignore"), "retain");
            storage.Write(manifest, state, true);
            Check(storage.Probe(manifest) == state.Profile, "Folder probe lost the profile");
            Check(File.ReadAllText(FileAt(".gitignore")) == "retain", "Replaced user gitignore");
            string binary = FileAt("RES/Meshes/Example.res");
            Check(File.ReadAllBytes(binary).SequenceEqual(entry.Data), "Changed RES bytes");
            File.AppendAllText(FileAt("RES/Meshes/Example.meta.yaml"), "# preserve unchanged annotation\n");
            var opened = storage.Read(manifest);
            var loaded = opened.Assets.Single(a => a.Kind == "res");
            Check(loaded.Rid == entry.Rid && loaded.ResMeta.SequenceEqual(entry.ResMeta) && loaded.Hash == entry.Hash &&
                loaded.Links.Single().Name == chunk.Name && loaded.AddedMeta.Length == 16, "RES metadata mismatch");
            var c = opened.Assets.Single(a => a.Kind == "chunk");
            Check(c.AddedH32 == 34 && c.H32 == -1 && c.Data.SequenceEqual(chunk.Data) && c.LogicalSize == uint.MaxValue &&
                c.SuperBundles.Single() == "base" && !c.AddToChunkBundle, "Chunk mismatch");
            var custom = opened.Assets.Single(a => a.Kind == "ebx");
            Check(custom.RemovedBundles.Single() == "base" && custom.Custom && custom.Transient && custom.UserData == "001" &&
                custom.Data.Single() == 9 && custom.OriginalName == "a/b/old", "Plugin payload mismatch");
            Check(opened.Settings.Title == state.Settings.Title && opened.Settings.Author == "on" &&
                opened.Settings.GetScreenshot(3).SequenceEqual(state.Settings.GetScreenshot(3)) &&
                opened.Settings.GetScreenshot(0) == null && opened.Settings.Icon.SequenceEqual(state.Settings.Icon), "Settings mismatch");
            Check(opened.Bundles.Single() == state.Bundles.Single() && opened.Sections.Count == 2 &&
                opened.Sections.Last().Bytes.SequenceEqual(state.Sections.Last().Bytes), "Custom sections or bundle lost");

            var files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
            foreach (var file in files)
                File.SetLastWriteTimeUtc(file, new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            var baseline = files.ToDictionary(f => f, File.GetLastWriteTimeUtc);
            storage.Write(manifest, opened, false);
            Check(baseline.All(p => File.GetLastWriteTimeUtc(p.Key) == p.Value), "Unchanged file rewritten");
            loaded.Data = [99];
            storage.Write(manifest, opened, false);
            Check(File.ReadAllBytes(binary).Single() == 99 && File.GetLastWriteTimeUtc(manifest) == baseline[manifest],
                "Incremental binary update changed manifest or failed");
            Check(File.ReadAllText(FileAt("README.md")) == "unrelated", "Removed unrelated file");

            using (File.Open(FileAt(".frosty/write.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Reject(() => storage.Write(manifest, opened, false), "Concurrent writer accepted");
            Reject(() => new FolderProjectStorage().Write(manifest, opened, true), "Overwrote existing project");
            loaded.Name = "../escape";
            Reject(() => storage.Write(manifest, opened, false), "Traversal accepted");
            string settings = FileAt("ModSettings/settings.yaml");
            string before = File.ReadAllText(settings);
            File.WriteAllText(FileAt("RES/blocked"), "unrelated");
            loaded.Name = "blocked/Example";
            opened.Settings.Title = "uncommitted";
            Reject(() => storage.Write(manifest, opened, false), "Failed transaction reported success");
            Check(File.ReadAllText(settings) == before && File.ReadAllText(FileAt("RES/blocked")) == "unrelated" &&
                File.Exists(binary), "Partial publication was not rolled back");
            loaded.Name = "Renamed/Example";
            storage.Write(manifest, opened, false);
            Check(!File.Exists(binary), "Renamed RES left an orphan");
            loaded.Name = "renamed/example";
            storage.Write(manifest, opened, false);
            Check(new FolderProjectStorage().Read(manifest).Assets.Single(a => a.Kind == "res").Name == loaded.Name,
                "Lost case-only rename");
            opened.Assets.Remove(loaded);
            storage.Write(manifest, opened, false);
            Check(!File.Exists(FileAt("RES/Renamed/Example.res")), "Revert left an orphan");

            string id = Guid.NewGuid().ToString("N");
            byte[] original = File.ReadAllBytes(manifest);
            File.WriteAllBytes(FileAt($".frosty/{id}.old"), original);
            File.WriteAllBytes(manifest, [1]);
            File.WriteAllBytes(FileAt(".frosty/pending.json"), JsonSerializer.SerializeToUtf8Bytes(new[]
            {
                new FolderSaveTransaction.Change("project.yaml", id, ProjectPathMap.Digest(original), ProjectPathMap.Digest([1]))
            }));
            Check(storage.Read(manifest).Profile == "PVZ" && File.ReadAllBytes(manifest).SequenceEqual(original), "Failed journal recovery");
            File.AppendAllText(manifest, "profile: duplicate\n");
            Reject(() => storage.Write(manifest, opened, false), "Overwrote external edit");
            Reject(() => storage.Read(manifest), "Accepted duplicate key");
            File.WriteAllBytes(manifest, original);
            string payload = FileAt("CHUNK/" + chunk.Name + ".chunk");
            File.WriteAllBytes(payload, [33]);
            Reject(() => storage.Read(manifest), "Accepted corrupted binary");
            File.Delete(payload);
            Reject(() => storage.Read(manifest), "Accepted missing binary");
        }
    }
}
