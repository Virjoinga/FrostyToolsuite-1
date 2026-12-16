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
