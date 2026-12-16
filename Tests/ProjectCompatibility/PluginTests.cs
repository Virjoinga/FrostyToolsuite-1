using Frosty.Core.IO;
using Frosty.Core.Mod;
using Frosty.Hash;
using FrostySdk;
using FrostySdk;
using FrostySdk.Managers;
using FrostySdk.Managers.Entries;
using FrostySdk.IO;
using FrostySdk.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Frosty.Core.Projects
{
    internal static class PluginTests
    {
        // Register only the production non-UI handlers. Full plugin discovery instantiates
        // WPF menu extensions and requires the editor's Windows application dispatcher.
        private static T Field<T>(object host, string name) =>
            (T)host.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(host);

        private static void Check(bool ok, string message)
        {
            if (!ok)
                throw new InvalidDataException(message);
        }

        private static Assembly Plugin(string name) =>
            Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, "Plugins", name + ".dll"));

        public static void Run()
        {
            var originalManager = App.AssetManager;
            var originalPlugins = App.PluginManager;
            var temp = Directory.CreateTempSubdirectory("frosty-plugins-");
            try
            {
                App.AssetManager = new AssetManager(App.FileSystemManager, App.ResourceManager);
                App.PluginManager = new PluginManager(PluginManagerType.Editor);
                RunHandlers(temp.FullName);
            }
            finally
            {
                App.AssetManager = originalManager;
                App.PluginManager = originalPlugins;
                temp.Delete(true);
            }
        }

        private static void RunHandlers(string directory)
        {
            var files = Plugin("TestPlugin");
            var strings = Plugin("FsLocalizationPlugin");
            var manager = App.AssetManager;
            var handlers = Field<Dictionary<string, Type>>(App.PluginManager, "m_customAssetHandlers");
            Type fsHandler = files.GetType("TestPlugin.Handlers.InitFsCustomActionHandler", true);
            handlers.Add("fs", fsHandler);
            manager.RegisterCustomAssetManager("fs", files.GetType("TestPlugin.Managers.FsFileManager", true));
            var fs = Field<Dictionary<string, ICustomAssetManager>>(manager, "m_customAssetManagers")["fs"];
            var entries = Field<System.Collections.IDictionary>(fs, "entries");
            foreach (string name in new[] { "test/a.txt", "test/b.txt", "test/c.txt" })
            {
                var file = (AssetEntry)Activator.CreateInstance(files.GetType("TestPlugin.Managers.FsFileEntry", true));
                file.Name = name;
                entries.Add(Fnv1.HashString(name), file);
            }

            void Edit(string path, byte value)
            {
                var file = DbObject.CreateObject();
                file.AddValue("name", path);
                file.AddValue("payload", new byte[] { value, 0, 255 });
                var stub = DbObject.CreateObject();
                stub.AddValue("$file", file);
                using var writer = new DbWriter(new MemoryStream());
                writer.Write(stub);
                manager.ModifyCustomAsset("fs", path, writer.ToByteArray());
            }

            void Verify(string path, byte value)
            {
                using var file = fs.GetAsset(fs.GetAssetEntry(path));
                Check(file.ReadByte() == value && file.ReadByte() == 0 && file.ReadByte() == 255 &&
                    file.ReadByte() == -1, "InitFS content mismatch for " + path);
            }

            const string language = "localization/test";
            const string ebxType = "UITextDatabase";
            const string message = "café — ヤ";
            var registry = Field<Dictionary<uint, Type>>(App.PluginManager, "m_customHandlers");
            registry.Add((uint)Fnv1.HashString(ebxType.ToLowerInvariant()),
                strings.GetType("FsLocalizationPlugin.FsLocalizationCustomActionHandler", true));
            var delta = (ModifiedResource)Activator.CreateInstance(strings.GetType("FsLocalizationPlugin.ModifiedFsLocalizationAsset", true));
            ((dynamic)delta).AddString(42u, message);
            var ebx = new EbxAssetEntry { Name = language, Type = ebxType, Guid = Guid.NewGuid() };
            manager.AddEbx(ebx);
            ebx.IsAdded = false; // Simulated installed game entry without requiring game archives.
            ebx.ModifiedEntry = new ModifiedAssetEntry { DataObject = delta };
            ebx.IsDirty = true;
            Edit("test/a.txt", 10);
            Edit("test/b.txt", 20);

            // ShaderBlockMeshVariationEntry stores an offset table at the end and seeks
            // backwards to its data. A valid ReadInternal need not leave its cursor at EOF.
            var mesh = Plugin("MeshSetPlugin");
            var resHandlers = Field<Dictionary<ResourceType, Type>>(App.PluginManager, "m_resCustomHandlers");
            resHandlers.Add(ResourceType.ShaderBlockDepot,
                mesh.GetType("MeshSetPlugin.Handlers.ShaderBlockDepotCustomActionHandler", true));
            dynamic block = Activator.CreateInstance(mesh.GetType("MeshSetPlugin.Resources.ShaderBlockMeshVariationEntry", true));
            block.Hash = 123UL;
            block.RvmShaderRefGuids.Add(Guid.NewGuid());
            block.RvmShaderRefInts.Add(9);
            var depot = (ModifiedResource)Activator.CreateInstance(mesh.GetType("MeshSetPlugin.Resources.ModifiedShaderBlockDepot", true));
            depot.GetType().GetMethod("AddResource", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(depot, new object[] { 123UL, block });
            var shader = new ResAssetEntry
            {
                Name = "mesh/depot", ResRid = 123, ResType = (uint)ResourceType.ShaderBlockDepot, ResMeta = new byte[16],
                ModifiedEntry = new ModifiedAssetEntry { DataObject = depot }
            };
            manager.AddRes(shader);
            shader.IsAdded = false;
            var project = new FrostyProject();
            string binary = Path.Combine(directory, "plugins.fbproject");
            string folder = Path.Combine(directory, "copy", "project.yaml");
            string source = Path.Combine(directory, "incoming", "project.yaml");
            var bridge = new ProjectPlugins();
            try
            {
                bridge.ReadDelta(shader, [.. depot.Save(), 0xff]);
                throw new Exception("Accepted unknown trailing bytes after a shader block");
            }
            catch (InvalidDataException error) when (error.Message.Contains("complete modification")) { }
            byte[] original = bridge.Capture(17).Single(s => s.Type == "fs").Bytes;
            Check(project.IsDirty && fs.GetAssetEntry("test/a.txt").IsDirty, "Capture cleared plugin dirty flags");
            project.SaveAs(binary);

            byte[] ReopenAndExport(string path)
            {
                manager.Reset();
                project = new FrostyProject();
                project.LoadState(path, path.EndsWith(".fbproject", StringComparison.Ordinal)
                    ? new SingleFileProjectStorage(App.FileSystemManager) : new FolderProjectStorage());
                Verify("test/a.txt", 10);
                Verify("test/b.txt", 20);
                Check(!project.IsDirty && bridge.Capture(17).Single(s => s.Type == "fs").Bytes.SequenceEqual(original),
                    "Project did not preserve InitFS bytes and clean state");
                var restored = (ModifiedResource)manager.GetEbxEntry(language).ModifiedEntry.DataObject;
                Check(restored.Save().SequenceEqual(delta.Save()) && ((dynamic)restored).GetString(42u) == message,
                    "Localization did not round trip");
                Check(((ModifiedResource)shader.ModifiedEntry.DataObject).Save().SequenceEqual(depot.Save()),
                    "MeshSetPlugin offset-based payload changed");
                string mod = Path.Combine(directory, "output.fbmod");
                project.WriteToMod(mod, null);
                return File.ReadAllBytes(mod);
            }

            byte[] expected = ReopenAndExport(binary);
            using (var reader = new FrostyModReader(new MemoryStream(expected)))
            {
                Check(reader.IsValid, "Invalid plugin mod header");
                // ReadModDetails constructs a WPF image collection, unavailable on Linux.
                var settings = project.ModSettings;
                foreach (string field in new[] { settings.Title, settings.Author, settings.Category,
                    settings.Version, settings.Description, settings.Link })
                    Check(reader.ReadNullTerminatedString() == field, "Unexpected mod metadata");
                var resources = reader.ReadResources();
                var res = resources.Single(r => r.Type == ModResourceType.Res && r.Name == shader.Name);
                Check(reader.GetResourceData(res).SequenceEqual(depot.Save()), "Shader block mod payload");
                var localized = resources.Single(r => r.Type == ModResourceType.Ebx && r.Name == language);
                Check(localized.Handler == Fnv1.HashString(ebxType.ToLowerInvariant()) &&
                    reader.GetResourceData(localized).SequenceEqual(delta.Save()), "Localization mod payload");
                var exported = resources.Where(r => r.Type == ModResourceType.FsFile).ToDictionary(r => r.Name);
                Check(exported.Count == 2, "Expected two exported InitFS modifications");
                foreach (var pair in new[] { ("test/a.txt", (byte)10), ("test/b.txt", (byte)20) })
                {
                    using var file = new DbReader(new MemoryStream(reader.GetResourceData(exported[pair.Item1])), null);
                    var payload = file.ReadDbObject().GetValue<DbObject>("$file");
                    Check(payload.GetValue<string>("name") == pair.Item1 &&
                        payload.GetValue<byte[]>("payload").SequenceEqual(new byte[] { pair.Item2, 0, 255 }),
                        "InitFS mod payload for " + pair.Item1);
                }
            }
            project.SaveAs(folder);
            Check(ReopenAndExport(folder).SequenceEqual(expected), "Plugin mod output differs");
            string back = Path.Combine(directory, "back.fbproject");
            project.SaveAs(back);
            Check(ReopenAndExport(back).SequenceEqual(expected), "Round-tripped plugin mod output differs");

            manager.Reset();
            Edit("test/a.txt", 11);
            Edit("test/c.txt", 30);
            new FrostyProject().SaveAs(source);
            foreach (bool overwrite in new[] { true, false })
            {
                ReopenAndExport(binary);
                project.Merge(source, overwrite);
                Verify("test/a.txt", overwrite ? (byte)11 : (byte)10);
                Verify("test/b.txt", 20);
                Verify("test/c.txt", 30);
                Check(project.IsDirty, "Merged InitFS changes marked clean");
            }

            ReopenAndExport(folder);
            Guid dependency = Guid.NewGuid();
            ebx.ModifiedEntry.DependentAssets.Add(dependency);
            project.Save();
            ReopenAndExport(folder);
            Check(ebx.ModifiedEntry.DependentAssets.Single() == dependency, "Missing custom dependency");
            try
            {
                project.SaveAs(Path.Combine(directory, "missing-dependency.fbproject"));
                throw new Exception("Unrepresentable custom dependency silently lost");
            }
            catch (InvalidDataException error) when (error.Message.Contains("dependency lists")) { }

            handlers.Remove("fs");
            try
            {
                bridge.Apply([new ProjectSection("fs", 17, original)]);
                throw new Exception("Missing plugin silently accepted");
            }
            catch (InvalidDataException error) when (error.Message.Contains("Missing project handler")) { }

            Console.WriteLine($"Production MeshSet, InitFS and localization handlers, conversion, merge and identical {expected.Length} byte mods passed");
        }
    }
}
