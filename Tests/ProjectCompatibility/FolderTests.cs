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
                InterruptedSave(Path.Combine(root, "InterruptedSave"));
                OrphanStaging(Path.Combine(root, "OrphanStaging"));
            }
            finally { Directory.Delete(root, true); }
        }

        private static void OrphanStaging(string root)
        {
            var paths = new ProjectPathMap(Path.Combine(root, "project.yaml"));
            string staging = paths.Resolve(".frosty/staging");
            Directory.CreateDirectory(staging);
            string orphan = Path.Combine(staging, Guid.NewGuid().ToString("N") + ".new");
            File.WriteAllBytes(orphan, [2]);
            var empty = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var tx = new FolderSaveTransaction(paths, empty))
                Reject(() => tx.Put("RES/example.res", [1]), "Adopted an unowned staging directory.");
            Check(File.ReadAllBytes(orphan).Single() == 2, "Deleted a file from an unowned staging directory.");
            File.Delete(orphan);
            using (var tx = new FolderSaveTransaction(paths, empty))
                tx.Put("RES/example.res", [1]);
            File.WriteAllBytes(orphan, [2]);
            string unknown = Path.Combine(staging, "unknown.new");
            File.WriteAllBytes(unknown, [3]);

            string journal = paths.Resolve(FolderSaveTransaction.Journal);
            string token = Guid.NewGuid().ToString("N");
            string target = paths.Resolve("RES/example.res");
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.WriteAllBytes(target, [3]);
            File.WriteAllBytes(journal, JsonSerializer.SerializeToUtf8Bytes(new[]
            {
                new FolderSaveTransaction.Change("RES/example.res", token, null, ProjectPathMap.Digest([2]))
            }));
            Reject(() => { using var tx = new FolderSaveTransaction(paths, null); },
                "Recovery accepted an external change before cleaning staging.");
            Check(File.Exists(journal) && File.Exists(orphan), "Recovery removed staging evidence despite a live journal.");
            File.Delete(target);
            using (var tx = new FolderSaveTransaction(paths, null))
                Check(File.ReadAllBytes(unknown).Single() == 3 && !File.Exists(orphan) && !File.Exists(journal),
                    "Recovery failed to clean an owned orphan or deleted an unrelated file.");
        }

        private static void InterruptedSave(string root)
        {
            var paths = new ProjectPathMap(Path.Combine(root, "project.yaml"));
            string FileAt(string key) => paths.Resolve(key);
            Directory.CreateDirectory(FileAt(".frosty"));
            Directory.CreateDirectory(FileAt("RES"));
            string oldHash = ProjectPathMap.Digest([1]);
            string newHash = ProjectPathMap.Digest([2]);
            string first = Guid.NewGuid().ToString("N");
            string second = Guid.NewGuid().ToString("N");
            string journal = FileAt(FolderSaveTransaction.Journal);
            byte[] pending = JsonSerializer.SerializeToUtf8Bytes(new[]
            {
                new FolderSaveTransaction.Change("RES/first.res", first, oldHash, newHash),
                new FolderSaveTransaction.Change("RES/second.res", second, null, newHash)
            });

            void Recover()
            {
                using var tx = new FolderSaveTransaction(paths, null);
            }

            File.WriteAllBytes(FileAt("RES/first.res"), [1]);
            File.WriteAllBytes(FileAt($".frosty/{first}.new"), [2]);
            File.WriteAllBytes(FileAt($".frosty/{second}.new"), [2]);
            File.WriteAllBytes(journal, pending);
            Recover();
            Check(File.ReadAllBytes(FileAt("RES/first.res")).SequenceEqual(new byte[] { 1 }) &&
                !File.Exists(FileAt("RES/second.res")) && !File.Exists(journal) &&
                !File.Exists(FileAt($".frosty/{first}.new")) && !File.Exists(FileAt($".frosty/{second}.new")),
                "Recovery before publication did not restore the pre-save state and remove staged files.");

            File.WriteAllBytes(FileAt("RES/first.res"), [3]);
            File.WriteAllBytes(FileAt("RES/second.res"), [2]);
            File.WriteAllBytes(FileAt($".frosty/{first}.old"), [1]);
            File.WriteAllBytes(journal, pending);
            Reject(Recover, "Recovery accepted an external edit to a journal target.");
            Check(File.ReadAllBytes(FileAt("RES/first.res")).Single() == 3 &&
                File.ReadAllBytes(FileAt("RES/second.res")).Single() == 2 &&
                File.Exists(journal) && File.Exists(FileAt($".frosty/{first}.old")),
                "Conflicting recovery modified the project before reporting the conflict.");

            File.WriteAllBytes(FileAt("RES/first.res"), [2]);
            Recover();
            Check(File.ReadAllBytes(FileAt("RES/first.res")).Single() == 1 &&
                !File.Exists(FileAt("RES/second.res")) && !File.Exists(journal) &&
                !File.Exists(FileAt($".frosty/{first}.aborted")) && !File.Exists(FileAt($".frosty/{second}.aborted")),
                "Recovered transaction retained published data or discarded rollback data.");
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
            if (OperatingSystem.IsWindows())
            {
                using var reader = File.Open(second, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var tx = new FolderSaveTransaction(paths, hashes);
                tx.CheckInventory();
                tx.Put("RES/a.res", [5]);
                tx.Put("RES/b.res", [6]);
                Reject(tx.Commit, "Published over a file without shared delete access.");
                Check(File.ReadAllBytes(first).Single() == 1 && File.ReadAllBytes(second).Single() == 2 &&
                    !File.Exists(paths.Resolve(FolderSaveTransaction.Journal)), "A Windows sharing violation left a partial save.");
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

        private static void CheckYamlDiagnostics(string manifest, FolderProjectStorage storage)
        {
            void Invalid(string relative, string text, string detail, bool probe = false)
            {
                string file = Path.GetFullPath(relative, Path.GetDirectoryName(manifest));
                byte[] original = File.ReadAllBytes(file);
                try
                {
                    File.WriteAllText(file, text);
                    try
                    {
                        if (probe) storage.Probe(manifest);
                        else storage.Read(manifest);
                        throw new Exception($"Accepted malformed YAML in {relative}");
                    }
                    catch (InvalidDataException error)
                    {
                        Check(error.Message.Contains(file) && error.Message.Contains(detail, StringComparison.OrdinalIgnoreCase),
                            $"Incorrect YAML diagnostic for {relative}: {error.Message}");
                    }
                    Check(File.ReadAllText(file) == text, $"Rewrote malformed YAML in {relative}");
                }
                finally { File.WriteAllBytes(file, original); }
            }

            Invalid("project.yaml", "format: frosty-folder\nschema: \"broken", "line 2, column 9", true);
            Invalid("project.yaml", "schema: 1\nschema: 2", "line 2, column 1");
            Invalid("project.yaml", "format: frosty-folder\nschema: invalid", "line 2, column 1", true);
            Invalid("Bundles/changes.yaml", "superBundles: wrong", "line 1, column 1");
            Invalid("ModSettings/settings.yaml", "title: one\n\tauthor: two", "indentation");
            Invalid("ModSettings/settings.yaml", "title:\nauthor: two", "missing value");
            Invalid("Bundles/changes.yaml", "names: [one, two", "column");
            Invalid("EBX/Gameplay/Example.yaml", "schema: 1\nobjects: [", "column");
            Invalid("EBX/Gameplay/Example.yaml", "schema: 1\nschema: 1", "line 2, column 1");
            const string sidecar = "EBX/Gameplay/Example.meta.yaml";
            Invalid(sidecar, "name: one\n  kind: two", "line 2");
            Invalid(sidecar, File.ReadAllText(Path.Combine(Path.GetDirectoryName(manifest), sidecar)) + "unknown: 1\n",
                "unknown fields");

            string root = Path.GetDirectoryName(manifest);
            var faults = new Dictionary<string, string>
            {
                ["project.yaml"] = "format: frosty-folder\nschema: \"broken",
                ["ModSettings/settings.yaml"] = "title: 1\ntitle: 2",
                ["Bundles/changes.yaml"] = "names: [unfinished",
                [sidecar] = "name: asset\n  kind: ebx",
                ["EBX/Gameplay/Example.yaml"] = "schema: 1\nobjects: [",
                ["EBX/Gameplay/Unchanged.yaml"] = "schema: 1\nschema: 1"
            };
            var saved = faults.Keys.ToDictionary(k => k, k => File.ReadAllBytes(Path.Combine(root, k)));
            void ExpectBatch(Action read, IEnumerable<string> expected)
            {
                try { read(); }
                catch (InvalidDataException ex) when (ex.InnerException is AggregateException batch)
                {
                    var keys = expected.ToArray();
                    Check(batch.InnerExceptions.Count == keys.Length && ex.Message.Contains($"{keys.Length} YAML files"),
                        $"Unexpected YAML error count. {ex}");
                    foreach (string key in keys)
                    {
                        string path = Path.GetFullPath(key, root);
                        Check(batch.InnerExceptions.Count(e => e.Message.Contains(path) && e.Message.Contains("column")) == 1,
                            $"Expected exactly one error with a location for {path}. {ex}");
                        Check(File.ReadAllText(path) == faults[key], $"Rewrote malformed YAML in {key}");
                    }
                    return;
                }
                throw new Exception("Accepted a project containing multiple invalid YAML files.");
            }

            foreach (var (key, text) in faults)
                File.WriteAllText(Path.Combine(root, key), text);
            ExpectBatch(() => storage.Probe(manifest), faults.Keys);
            ExpectBatch(() => storage.Read(manifest), faults.Keys);
            File.WriteAllBytes(manifest, saved["project.yaml"]);
            Check(storage.Probe(manifest) == ProfilesLibrary.ProfileName, "Could not probe the repaired manifest.");
            ExpectBatch(() => storage.Read(manifest), faults.Keys.Skip(1));
            foreach (var (key, bytes) in saved)
                File.WriteAllBytes(Path.Combine(root, key), bytes);
            Check(storage.Read(manifest).Assets.Count == 2, "A corrected project failed to reload.");
            Console.WriteLine("PASS batch YAML diagnostics with six faults, five after partial repair, then successful reload.");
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
            CheckYamlDiagnostics(manifest, storage);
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
            string annotated = File.ReadAllText(file);
            DateTime annotatedTime = File.GetLastWriteTimeUtc(file);
            storage.Write(manifest, reopened, false);
            Check(File.ReadAllText(file) == annotated && File.GetLastWriteTimeUtc(file) == annotatedTime,
                "A repeated save rewrote a graph with external formatting.");
            File.WriteAllText(file, annotated.Replace("# annotation", "# annotation".ToUpperInvariant()));
            File.SetLastWriteTimeUtc(file, annotatedTime);
            Reject(() => storage.Write(manifest, reopened, false),
                "An external graph edit with identical length and timestamp bypassed the save checks.");
            Check(File.ReadAllText(file).Contains("# ANNOTATION"), "The failed save altered the external edit.");
            File.WriteAllText(file, annotated);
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
            if (OperatingSystem.IsWindows() && File.Exists(FileAt(ProjectPathMap.Manifest).ToUpperInvariant()))
            {
                string alias = manifest.ToUpperInvariant();
                storage.CheckForExternalChanges(alias);
                storage.Write(alias, state, true);
            }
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
