using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Shell;
using Frosty.Core;
using Frosty.Core.Managers;
using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.Interfaces;
using FrostySdk.Managers;

internal static class Program
{
    private const string Marker = "FrostyWindowsBaselineBone";

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Run(args);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void Run(string[] args)
    {
        string game = Path.GetFullPath(args[0]);
        string workspace = Path.GetFullPath(args[1]);
        string sdk = Path.GetFullPath(args[2]);
        string editor = Path.GetFullPath(args[3]);
        string profile = args[4];
        Environment.CurrentDirectory = workspace;
        string config = Path.GetFullPath("test.json");
        File.WriteAllText(config, "{}");
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string path = name.Name == "EbxClasses" ? sdk : Path.Combine(editor, "ThirdParty", name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };
        NativeLibrary.SetDllImportResolver(typeof(ProfilesLibrary).Assembly, (name, _, _) =>
        {
            string path = Path.Combine(editor, "ThirdParty", Path.GetFileName(name));
            return File.Exists(path) ? NativeLibrary.Load(path) : IntPtr.Zero;
        });

        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        foreach (string assembly in new[] { "FrostyCore", "FrostyControls", typeof(FrostyEditor.App).Assembly.GetName().Name })
            application.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri($"/{assembly};component/Themes/Generic.xaml", UriKind.Relative)
            });
        application.MainWindow = new Window
        {
            ShowActivated = false,
            ShowInTaskbar = false,
            Opacity = 0,
            TaskbarItemInfo = new TaskbarItemInfo()
        };
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
            new RoutedEventHandler((sender, _) =>
            {
                var window = (Window)sender;
                window.ShowActivated = false;
                window.ShowInTaskbar = false;
                window.Opacity = 0;
            }));
        application.MainWindow.Show();
        Config.Load(config);

        App.Logger = new ProbeLogger();
        App.PluginManager = new PluginManager(App.Logger, PluginManagerType.Editor);
        ProfilesLibrary.Initialize(App.PluginManager.Profiles);
        Require(ProfilesLibrary.Initialize(profile), "Game profile missing");
        Require(File.Exists(Path.Combine(game, profile + ".exe")), "Matching game executable missing");
        AssemblyLoadContext.Default.LoadFromAssemblyPath(sdk);
        TypeLibrary.Initialize(true);

        var fileSystem = App.FileSystemManager = new FileSystemManager(game);
        foreach (var source in ProfilesLibrary.Sources)
            fileSystem.AddSource(source.Path, source.SubDirs);
        if (ProfilesLibrary.RequiresKey)
        {
            byte[] data = File.ReadAllBytes(args[5]);
            KeyManager.Instance.AddKey("Key1", data[..16]);
            if (data.Length > 16)
            {
                KeyManager.Instance.AddKey("Key2", data[16..32]);
                KeyManager.Instance.AddKey("Key3", data[32..0x4020]);
            }
            CryptographicOperations.ZeroMemory(data);
        }
        fileSystem.Initialize(KeyManager.Instance.GetKey("Key1"));
        Console.WriteLine($"{profile} game head {fileSystem.Head}");
        var resourceManager = App.ResourceManager = new ResourceManager(fileSystem);
        resourceManager.Initialize();
        var assets = App.AssetManager = new AssetManager(fileSystem, resourceManager);
        assets.SetLogger(App.Logger);
        App.PluginManager.Initialize();
        if (ProfilesLibrary.IsLoaded(ProfileVersion.PlantsVsZombiesBattleforNeighborville))
            assets.RegisterCustomAssetManager("legacy", typeof(Frosty.Core.Legacy.LegacyFileManager));
        assets.Initialize();

#if FROSTY_FEATURE
        var sample = Open("input.fbproject");
        File.WriteAllLines("sample-graphs.txt", DescribeModifiedGraphs());
        sample.SaveAs(Path.GetFullPath("direct.fbproject"));
        Open("direct.fbproject").WriteToMod("feature-direct.fbmod", null);

        assets.Reset();
        var skeleton = assets.EnumerateEbx("SkeletonAsset").First();
        var graph = assets.GetEbx(skeleton);
        ((dynamic)graph.RootObject).BoneNames[0] = new CString(Marker);
        assets.ModifyEbx(skeleton.Name, graph);
        var folder = new FrostyProject(Frosty.Core.Projects.ProjectFormat.Folder);
        folder.ModSettings.Title = "Windows baseline folder-first comparison";
        folder.SaveAs(Path.GetFullPath("folder/project.yaml"));
        var reopened = Open("folder/project.yaml");
        reopened.WriteToMod("feature-folder-first.fbmod", null);
        reopened.SaveAs(Path.GetFullPath("folder-first.fbproject"));
        File.WriteAllLines("skeleton.txt", new[] { skeleton.Name, graph.FileGuid.ToString() });
#else
        var failures = new List<string>();
        var sampleGraphs = File.ReadAllLines("sample-graphs.txt");
        foreach (string path in new[] { "input.fbproject", "direct.fbproject" })
        {
            var project = Open(path);
            var originalGraphs = DescribeModifiedGraphs();
            if (Check(originalGraphs.SequenceEqual(sampleGraphs), $"{path}: original reader changed modified EBX identities or object counts"))
                project.WriteToMod(path + ".fbmod", null);
        }
        if (failures.Count == 0)
        {
            CompareMods("input.fbproject.fbmod", "direct.fbproject.fbmod");
            CompareMods("feature-direct.fbmod", "direct.fbproject.fbmod");
        }

        var folderFirst = Open("folder-first.fbproject");
        var expected = File.ReadAllLines("skeleton.txt");
        var graph = assets.GetEbx(expected[0]);
        if (Check(graph.Objects.Any(), "folder-first.fbproject: original reader returned an empty modified EBX graph"))
        {
            Require(graph.FileGuid == Guid.Parse(expected[1]), "Folder-first EBX GUID changed");
            Require(((dynamic)graph.RootObject).BoneNames[0].ToString() == Marker, "Folder-first EBX edit lost");
            folderFirst.WriteToMod("original-folder-first.fbmod", null);
            CompareMods("feature-folder-first.fbmod", "original-folder-first.fbmod");
        }
        if (failures.Count != 0)
        {
            assets.Reset();
            var baselineSkeleton = assets.GetEbx(expected[0]);
            ((dynamic)baselineSkeleton.RootObject).BoneNames[0] = new CString(Marker);
            assets.ModifyEbx(expected[0], baselineSkeleton);
            var originalControl = new FrostyProject();
            originalControl.Save(Path.GetFullPath("original-control.fbproject"));
            Open("original-control.fbproject");
            Check(assets.GetEbx(expected[0]).Objects.Any(),
                "original-control.fbproject: original reader lost the EBX graph saved by the original writer");
            throw new InvalidDataException("Original Windows editor compatibility checks failed for modified EBX.");
        }
        Console.WriteLine("PASS D/E with the unmodified Windows editor assemblies");

        bool Check(bool success, string failure)
        {
            if (!success)
            {
                failures.Add(failure);
                Console.Error.WriteLine(failure);
            }
            return success;
        }
#endif
        application.Shutdown();
    }

    private static FrostyProject Open(string path)
    {
        var project = new FrostyProject();
        Require(project.Load(Path.GetFullPath(path)), $"Project open failed ({path})");
        Console.WriteLine($"Opened {path}, {App.AssetManager.GetModifiedCount()} modifications");
        return project;
    }

    private static void CompareMods(string first, string second)
    {
        using var a = File.OpenRead(first);
        using var b = File.OpenRead(second);
        Require(a.Length > 150 && a.Length == b.Length && SHA256.HashData(a).SequenceEqual(SHA256.HashData(b)),
            $"Mod bytes differ ({first}, {second})");
        Console.WriteLine($"Matched {second} ({b.Length} bytes)");
    }

    private static IEnumerable<string> DescribeModifiedGraphs() => App.AssetManager.EnumerateEbx(modifiedOnly: true)
        .Where(entry => entry.ModifiedEntry?.DataObject is FrostySdk.IO.EbxAsset)
        .OrderBy(entry => entry.Name, StringComparer.Ordinal)
        .Select(entry =>
        {
            var graph = (FrostySdk.IO.EbxAsset)entry.ModifiedEntry.DataObject;
            return $"{entry.Name}\t{graph.FileGuid:D}\t{graph.Objects.Count()}";
        });

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidDataException(message);
    }

    private sealed class ProbeLogger : ILogger
    {
        public void Log(string text, params object[] vars) { }
        public void LogWarning(string text, params object[] vars) => Console.Error.WriteLine(text, vars);
        public void LogError(string text, params object[] vars) => Console.Error.WriteLine(text, vars);
    }
}
