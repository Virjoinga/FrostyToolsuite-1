using FrostySdk;
using FrostySdk.Managers;
using FrostySdk.Managers.Entries;
using FrostySdk.IO;
using FrostySdk.Ebx;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Frosty.Core.Projects
{
    internal static class IntegrationTests
    {
        private sealed class GameLogger : FrostySdk.Interfaces.ILogger
        {
            public void Log(string text, params object[] vars) { }
            public void LogWarning(string text, params object[] vars) => Console.Error.WriteLine(text, vars);
            public void LogError(string text, params object[] vars) => Console.Error.WriteLine(text, vars);
        }

        public static void InstalledGame(string game, string[] options)
        {
            Check(File.Exists(Path.Combine(game, ProfilesLibrary.ProfileName + ".exe")), "Expected matching game installation");
            var editor = options.Length > 0 ? Path.GetFullPath(options[0]) : null;
            var sample = options.Length > 1 ? Path.GetFullPath(options[1]) : null;
            var dir = Directory.CreateTempSubdirectory("frosty-game-");
            var previous = Environment.CurrentDirectory;
            try
            {
                Environment.CurrentDirectory = dir.FullName;
                File.WriteAllText("test.json", "{}");
                Config.Load(Path.GetFullPath("test.json"));
                var fs = App.FileSystemManager = new FileSystemManager(game);
                foreach (var source in ProfilesLibrary.Sources)
                    fs.AddSource(source.Path, source.SubDirs);
                if (ProfilesLibrary.RequiresKey)
                {
                    Check(editor != null, "Specify the configured editor directory for this profile");
                    var data = File.ReadAllBytes(Path.Combine(editor, ProfilesLibrary.CacheName + ".key"));
                    KeyManager.Instance.AddKey("Key1", data[..16]);
                    if (data.Length > 16)
                    {
                        KeyManager.Instance.AddKey("Key2", data[16..32]);
                        KeyManager.Instance.AddKey("Key3", data[32..0x4020]);
                    }
                }
                fs.Initialize(KeyManager.Instance.GetKey("Key1"));
                if (editor != null)
                {
                    Directory.CreateDirectory("Caches");
                    foreach (var suffix in new[] { ".cache", "_sbdata.cas" })
                    {
                        var source = Path.Combine(editor, fs.CacheName + suffix);
                        if (File.Exists(source))
                            File.Copy(source, fs.CacheName + suffix);
                    }
                }
                Console.WriteLine($"Game head {fs.Head}");
                var resources = App.ResourceManager = new ResourceManager(fs);
                resources.Initialize();
                App.PluginManager = new PluginManager(PluginManagerType.Editor);
                var assets = App.AssetManager = new AssetManager(fs, resources);
                assets.SetLogger(new GameLogger());
                PluginTests.RegisterGameHandlers();
                if (ProfilesLibrary.IsLoaded(ProfileVersion.PlantsVsZombiesBattleforNeighborville))
                    assets.RegisterCustomAssetManager("legacy", typeof(Legacy.LegacyFileManager));
                assets.Initialize();
                if (sample != null)
                {
                    var input = Path.GetFullPath("input.fbproject");
                    File.Copy(sample, input);
                    var timer = System.Diagnostics.Stopwatch.StartNew();
                    var loaded = Open(input);
                    Console.WriteLine($"Opened sample in {timer.Elapsed}");
                    var manifest = Path.GetFullPath("folder/project.yaml");
                    loaded.SaveAs(manifest);
                    Console.WriteLine($"Saved folder at {timer.Elapsed}");
                    var files = Directory.GetFiles("folder", "*", SearchOption.AllDirectories)
                        .Where(f => !f.StartsWith(Path.Combine("folder", ".frosty") + Path.DirectorySeparatorChar))
                        .ToDictionary(f => f, File.GetLastWriteTimeUtc);
                    loaded.Save();
                    Check(files.All(pair => File.GetLastWriteTimeUtc(pair.Key) == pair.Value), "No-op rewrote project files");
                    Console.WriteLine($"No-op checked {files.Count} files at {timer.Elapsed}");
                    var output = Path.GetFullPath("output.fbproject");
                    Open(manifest).SaveAs(output);
                    Console.WriteLine($"Converted at {timer.Elapsed}");

                    byte[] expectedHash = null;
                    foreach (var path in new[] { input, manifest, output })
                    {
                        Open(path).WriteToMod(path + ".fbmod", null);
                        using var stream = File.OpenRead(path + ".fbmod");
                        var hash = SHA256.HashData(stream);
                        expectedHash ??= hash;
                        Console.WriteLine($"Export at {timer.Elapsed}, {stream.Length} bytes, {Convert.ToHexString(hash)}");
                        Check(stream.Length > 150, "Empty mod");
                        if (!hash.SequenceEqual(expectedHash))
                            ModComparison.Compare(input + ".fbmod", path + ".fbmod");
                    }
                    if (options is [_, _, "--matrix"])
                        InstalledMatrix(assets, input, manifest, output);
                    timer.Restart();
                    var warm = Open(manifest);
                    Console.WriteLine($"Warm reopen at {timer.Elapsed}");
                    timer.Restart();
                    warm.ModSettings.Title += " (test)";
                    warm.Save();
                    var changed = files.Keys.Where(f => File.GetLastWriteTimeUtc(f) != files[f]).ToArray();
                    Check(changed.Length == 1, "Title edit rewrote unrelated files");
                    Console.WriteLine($"One title edit wrote {new FileInfo(changed[0]).Length} bytes at {timer.Elapsed}");
                    using (var process = System.Diagnostics.Process.GetCurrentProcess())
                    {
                        Console.WriteLine($"PASS sample conversion, peak working set {process.PeakWorkingSet64} bytes");
                    }
                    return;
                }
                var entry = assets.EnumerateEbx("SkeletonAsset").First();
                var graph = assets.GetEbx(entry);
                const string marker = "FrostyRegressionBone";
                ((dynamic)graph.RootObject).BoneNames[0] = new CString(marker);
                assets.ModifyEbx(entry.Name, graph);
                var project = new FrostyProject();
                project.ModSettings.Title = "Installed game regression";
                var binary = Path.GetFullPath("test.fbproject");
                var folder = Path.GetFullPath("copy/project.yaml");
                var converted = Path.GetFullPath("converted.fbproject");
                project.SaveAs(binary);
                Open(binary).SaveAs(folder);
                Open(folder).SaveAs(converted);
                byte[] Export(string path)
                {
                    var current = Open(path);
                    Check(assets.GetEbx(entry.Name).FileGuid == graph.FileGuid, "Installed asset identity changed");
                    Check(((dynamic)assets.GetEbx(entry.Name).RootObject).BoneNames[0].ToString() == marker, "Bone edit lost");
                    current.WriteToMod(path + ".fbmod", null);
                    return File.ReadAllBytes(path + ".fbmod");
                }
                var mod = Export(binary);
                Check(mod.Length > 150 && Export(folder).SequenceEqual(mod) && Export(converted).SequenceEqual(mod),
                    "Installed game mod output differs");
                Console.WriteLine($"PASS installed SkeletonAsset conversion and identical {mod.Length} byte mods");
            }
            finally
            {
                App.ResourceManager?.CloseCachedReaders();
                Environment.CurrentDirectory = previous;
                dir.Delete(true);
            }
        }

        private static void InstalledMatrix(AssetManager assets, string input, string manifest, string converted)
        {
            var second = Path.GetFullPath("second/project.yaml");
            Open(converted).SaveAs(second);
            Open(second).WriteToMod(second + ".fbmod", null);
            ModComparison.Compare(input + ".fbmod", second + ".fbmod");
            Console.WriteLine("PASS installed folder to binary to folder");

            // Use a real unmodified base asset so the incoming project adds a distinct edit.
            string name = assets.EnumerateEbx("SkeletonAsset").First(e => !e.IsModified).Name;
            assets.Reset();
            var incoming = new FrostyProject(ProjectFormat.Folder);
            var graph = assets.GetEbx(name);
            const string marker = "MergeRegressionBone";
            ((dynamic)graph.RootObject).BoneNames[0] = new CString(marker);
            assets.ModifyEbx(name, graph);
            string incomingFolder = Path.GetFullPath("incoming/project.yaml");
            string incomingBinary = Path.GetFullPath("incoming.fbproject");
            incoming.SaveAs(incomingFolder);
            Open(incomingFolder).SaveAs(incomingBinary);

            string expected = null;
            int index = 0;
            foreach (var destination in new[] { input, manifest })
            foreach (var source in new[] { incomingBinary, incomingFolder })
            {
                var current = Open(destination);
                var format = current.Format;
                var title = current.ModSettings.Title;
                current.Merge(source, true);
                Check(current.Format == format && current.Filename == destination && current.IsDirty, "Merge changed binding");
                var stem = Path.GetFullPath($"merged-{++index}");
                var path = format == ProjectFormat.Folder ? Path.Combine(stem, "project.yaml") : stem + ".fbproject";
                if (expected == null)
                {
                    expected = Path.GetFullPath("before-save.fbmod");
                    current.WriteToMod(expected, null);
                }
                current.SaveAs(path);
                var reopened = Open(path);
                Check(reopened.Format == format && reopened.ModSettings.Title == title &&
                    (string)((dynamic)assets.GetEbx(name).RootObject).BoneNames[0] == marker, "Installed merge lost changes");
                var export = stem + ".fbmod";
                reopened.WriteToMod(export, null);
                ModComparison.Compare(expected, export);
                Console.WriteLine($"PASS installed merge {Path.GetFileName(source)} into {format}");
            }
        }

        public static void Run()
        {
            var dir = Directory.CreateTempSubdirectory("frosty-session-");
            try
            {
                var config = Path.Combine(dir.FullName, "test.json");
                File.WriteAllText(config, "{}");
                Config.Load(config);
                App.FileSystemManager = new FileSystemManager(dir.FullName);
                App.ResourceManager = new ResourceManager(App.FileSystemManager);
                App.AssetManager = new AssetManager(App.FileSystemManager, App.ResourceManager);
                App.PluginManager = new PluginManager(PluginManagerType.Editor);
                TestSession(dir.FullName);
            }
            finally { dir.Delete(true); }
        }

        private static void Check(bool value, string message)
        {
            if (!value)
                throw new Exception(message);
        }

        private static void Reject(Action operation)
        {
            try { operation(); }
            catch (InvalidDataException) { return; }
            catch (IOException) { return; }
            throw new Exception("Invalid project operation succeeded");
        }

        private static ProjectAsset Resource(string name, ulong rid, byte value)
        {
            byte[] data = [0, 0, 0, 1, 0, 0, 0, 1, value];
            return new ProjectAsset
            {
                Name = name, Kind = "res", Rid = rid, ResType = 123, Added = true, AddedMeta = new byte[16],
                Data = data, Hash = new Sha1(SHA1.HashData(data)), OriginalSize = 1, ResMeta = new byte[16], UserData = "test"
            };
        }

        private static FrostyProject Open(string path)
        {
            var project = new FrostyProject();
            IProjectStorage provider = path.EndsWith(".fbproject") ? new SingleFileProjectStorage(App.FileSystemManager) : new FolderProjectStorage();
            Check(provider.Probe(path) == ProfilesLibrary.ProfileName, "profile probe");
            project.LoadState(path, provider);
            Check(!project.IsDirty && path == project.Filename, "open dirtied or relocated project");
            return project;
        }

        private static void TestSession(string root)
        {
            string FileAt(string name) => Path.Combine(root, name);
            string Folder(string name) => FileAt(Path.Combine(name, "project.yaml"));
            string binary = FileAt("original.fbproject");
            string manifest = Folder("copy");
            var project = new FrostyProject();
            var manager = App.AssetManager;
            var catalog = new ProjectCatalog(manager, new ProjectPlugins());
            var chunk = Guid.NewGuid();
            var res = Resource("Meshes/Test", 100, 42);
            res.Links.Add(new ProjectLink("chunk", chunk.ToString()));
            byte[] block = [0, 0, 0, 1, 0, 0, 0, 1, 11];
            dynamic skeleton = TypeLibrary.CreateObject("SkeletonAsset");
            skeleton.Name = new CString("Gameplay/Example");
            skeleton.Hierarchy.Add(254);
            var graph = new EbxAsset((object)skeleton);
            var state = new ProjectState
            {
                Profile = ProfilesLibrary.ProfileName,
                Assets =
                {
                    new ProjectAsset { Kind = "ebx", Name = "Gameplay/Example", Added = true, Graph = graph, Id = graph.FileGuid },
                    res,
                    new ProjectAsset { Kind = "chunk", Name = chunk.ToString(), Id = chunk, Added = true, Data = block,
                        LogicalSize = 1, Hash = new Sha1(SHA1.HashData(block)), H32 = -99, AddedH32 = 7 }
                }
            };
            catalog.Replace(state, true);
            project.ModSettings.Title = "Example";
            project.ModSettings.Icon = [5, 8];
            project.ModSettings.SetScreenshot(2, [6]);
            Check(project.IsDirty && project.Format == ProjectFormat.SingleFile, "default project");
            project.SaveAs(binary);
            byte[] source = File.ReadAllBytes(binary);
            void Verify()
            {
                var captured = catalog.Capture();
                var resource = captured.Assets.Single(a => a.Kind == "res");
                var data = captured.Assets.Single(a => a.Kind == "chunk");
                var ebx = captured.Assets.Single(a => a.Kind == "ebx");
                Check(resource.Data.SequenceEqual(res.Data) && resource.Links.Single().Name == chunk.ToString()
                    && resource.Rid == 100 && resource.UserData == "test" && resource.ResMeta.Length == 16, "resource and links");
                Check(data.Data.SequenceEqual(block) && data.H32 == -99 && data.Id == chunk, "chunk payload");
                Check(ebx.Graph.FileGuid == graph.FileGuid && ((dynamic)ebx.Graph.RootObject).Hierarchy[0] == 254, "graph identity");
                Check(project.ModSettings.Title == "Example" && project.ModSettings.Icon[1] == 8 &&
                    project.ModSettings.GetScreenshot(2)[0] == 6, "settings");
            }
            project = Open(binary);
            Verify();
            project.SaveAs(manifest);
            Check(project.Format == ProjectFormat.Folder && File.ReadAllBytes(binary).SequenceEqual(source), "source modified");
            // A failed reload or import must not replace an unsaved edit or any live catalog entries.
            string broken = Folder("broken");
            project.SaveAs(broken);
            project = Open(manifest);
            project.ModSettings.Title = "Unsaved title";
            var beforeFailure = manager.GetEbxEntry(graph.FileGuid);
            File.WriteAllText(FileAt("broken/ModSettings/settings.yaml"), "title: [");
            File.WriteAllText(FileAt("broken/EBX/Gameplay/Example.yaml"), "schema: 1\nobjects: [");
            void RejectBatch(Action operation)
            {
                try { operation(); }
                catch (InvalidDataException ex) when (ex.InnerException is AggregateException batch && batch.InnerExceptions.Count == 2)
                {
                    Check(project.Filename == manifest && project.IsDirty && project.ModSettings.Title == "Unsaved title" &&
                        manager.GetEbxEntry(graph.FileGuid) == beforeFailure, "Batch validation changed the live session.");
                    return;
                }
                throw new InvalidOperationException("Expected two YAML faults.");
            }
            RejectBatch(() => project.LoadState(broken, new FolderProjectStorage()));
            RejectBatch(() => project.Merge(broken, true));
            Console.WriteLine("PASS failed YAML load and merge preserved the active project, dirty edits and catalog.");

            project = Open(manifest);
            Verify();
            project.Save();
            project.SaveAs(FileAt("roundtrip.fbproject"));
            project = Open(project.Filename);
            Verify();
            project.SaveAs(Folder("again"));
            project = Open(project.Filename);
            Verify();
            project.SaveAs(Folder("second"));
            project = Open(project.Filename);
            Verify();
            project.ModSettings.Link = "https://example.org";
            string target = FileAt("protected.fbproject");
            File.WriteAllBytes(target, source);
            Reject(() => project.SaveAs(target));
            Check(project.IsDirty && project.Filename == Folder("second") && File.ReadAllBytes(target).SequenceEqual(source),
                "failed Save As damaged destination or editor");
            project.ModSettings.Link = "";
            project.Save(Folder("snapshot"), false);
            Check(project.IsDirty && project.Filename == Folder("second"), "autosave changed active state");
            project = Open(Folder("snapshot"));
            Verify();
            project = Open(binary);
            project.SaveAs(FileAt("copy.fbproject"));
            project.ModSettings.Author = "new author";
            project.Save(FileAt("autosave.fbproject"), false);
            Check(project.IsDirty && project.Filename == FileAt("copy.fbproject"), "binary autosave");
            project.Save();
            Check(File.Exists(project.Filename + ".bak") && Open(project.Filename).ModSettings.Author == "new author", "binary backup");
            Console.WriteLine("A/B and same-format Save As, autosave, backup, unsupported conversion passed");

            foreach (string destination in new[] { binary, manifest })
            foreach (string incoming in new[] { FileAt("source.fbproject"), Folder("source") })
            {
                manager.Reset();
                var added = new FrostyProject();
                catalog.Replace(new ProjectState { Profile = ProfilesLibrary.ProfileName,
                    Assets = { Resource("New", 222, 7), Resource("Meshes/Test", 100, 8) } }, true);
                if (!File.Exists(incoming)) added.SaveAs(incoming);
                foreach (bool replace in new[] { false, true })
                {
                    project = Open(destination);
                    var format = project.Format;
                    project.Merge(incoming, replace);
                    Check(project.Format == format && project.Filename == destination && project.IsDirty, "merge switched destination");
                    Check(manager.GetResEntry("New").ModifiedEntry.Data[^1] == 7 &&
                        manager.GetResEntry("Meshes/Test").ModifiedEntry.Data[^1] == (replace ? 8 : 42), "merge conflict policy");
                    string name = Guid.NewGuid().ToString();
                    project.SaveAs(format == ProjectFormat.Folder ? Folder(name) : FileAt(name + ".fbproject"));
                    Check(Open(project.Filename).ModSettings.Title == "Example" && catalog.Capture().Assets.Count == 4, "merge persistence");
                }
            }
            Console.WriteLine("F all four merge combinations, both conflict choices passed");
            project = Open(binary);
            var priorTab = manager.GetEbxEntry(graph.FileGuid);
            var invalid = catalog.Capture();
            invalid.Assets.Add(new ProjectAsset { Kind = "res", Name = "missing" });
            Reject(() => catalog.Replace(invalid, true));
            Verify();
            Check(!project.IsDirty, "rollback changed dirty flags");
            Check(ReferenceEquals(priorTab, manager.GetEbxEntry(graph.FileGuid)), "rollback detached editor tab");

            byte[] Export(string path)
            {
                var current = Open(path);
                string mod = FileAt("output.fbmod");
                current.WriteToMod(mod, null);
                return File.ReadAllBytes(mod);
            }
            byte[] originalMod = Export(binary);
            Check(originalMod.Length > 150 && Export(manifest).SequenceEqual(originalMod), "mod output differs");
            Console.WriteLine($"C byte-identical {originalMod.Length} byte .fbmod");
            manager.Reset();
            manager.AddSuperBundle("base").Added = false;
            manager.AddBundle("original", BundleType.SharedBundle, 0).Added = false;
            var observed = new ResAssetEntry { Name = "observed", ResRid = 222, ResType = 123, ResMeta = new byte[16] };
            manager.AddRes(observed);
            observed.IsAdded = false;
            byte[] lastNotification = null;
            observed.AssetModified += (_, _) => lastNotification = observed.ModifiedEntry?.Data;
            var replacement = Resource(observed.Name, observed.ResRid, 48);
            replacement.Added = false;
            catalog.Replace(new ProjectState { Profile = ProfilesLibrary.ProfileName, Assets = { replacement } }, true);
            var notifications = new FrostyProject();
            notifications.SaveAs(FileAt("notifications.fbproject"));
            notifications.SaveAs(Folder("notifications"));
            foreach (var path in new[] { FileAt("notifications.fbproject"), Folder("notifications") })
            {
                lastNotification = null;
                var clean = Open(path);
                Check(lastNotification?.Last() == 48 && !clean.IsDirty, "Plugin missed clean project load");
                var failed = catalog.Capture();
                failed.Assets.Add(new ProjectAsset { Kind = "res", Name = "absent" });
                Reject(() => catalog.Replace(failed, false));
                Check(lastNotification?.Last() == 48 && !clean.IsDirty, "Plugin missed rollback restoration");
            }
            manager.Reset();
            var entry = new EbxAssetEntry { Name = "old", Guid = Guid.NewGuid(), Type = "SkeletonAsset" };
            manager.AddEbx(entry);
            entry.IsAdded = false;
            entry.Bundles.Add(0);
            manager.Reset();

            project = new FrostyProject(ProjectFormat.Folder);
            manager.AddBundle("extra", BundleType.SharedBundle, 0);
            Check(manager.TryRenameEbx(entry, "renamed") && entry.AddToBundle(1), "base rename and membership");
            string v17 = FileAt("rename.fbproject");
            project.SaveAs(Folder("rename"));
            project = Open(project.Filename);
            project.SaveAs(v17);
            Check(BitConverter.ToUInt32(File.ReadAllBytes(v17), 8) == 17, "missing v17 layout");
            project = Open(v17);
            Check(manager.GetEbxEntry("old") == entry && manager.GetEbxEntry("renamed") == entry &&
                entry.OriginalName == "old" && entry.AddedBundles.Single() == 1, "v17 rename lost");
            project.SaveAs(Folder("reverts"));
            manager.RevertAsset(entry);
            Check(project.IsDirty && entry.Name == "old" && entry.OriginalName == null, "revert did not dirty project");
            project.Save();
            project = Open(project.Filename);
            Check(!entry.IsModified && !Directory.EnumerateFiles(Path.Combine(root, "reverts", "EBX"), "*.yaml",
                SearchOption.AllDirectories).Any(), "reverted sidecar remains");
            entry.RemBundles.Add(0);
            entry.IsDirty = true;
            project.Save();
            project = Open(project.Filename);
            Check(entry.RemBundles.Single() == 0, "folder bundle removal");
            Reject(() => project.SaveAs(FileAt("unrepresentable.fbproject")));
            Reject(() => project.WriteToMod(FileAt("output.fbmod"), null));
            Check(File.ReadAllBytes(FileAt("output.fbmod")).SequenceEqual(originalMod), "failed export replaced mod");
            string removal = project.Filename;
            project = Open(v17);
            Reject(() => project.Merge(removal, true));
            Check(entry.Name == "renamed" && !project.IsDirty, "invalid merge touched catalog");
            project = Open(manifest);
            File.AppendAllText(manifest, "# external edit\n");
            Reject(() => project.Save());
            Reject(() => project.Merge(binary, true));
            Reject(() => project.WriteToMod(FileAt("conflict.fbmod"), null));
            project.Save(Folder("rescue"), false);
            Check(Open(Folder("rescue")).ModSettings.Title == "Example", "external edit recovery copy");
            Console.WriteLine("Renames, membership, reverts, unsupported edits and recovery passed");
        }
    }
}
