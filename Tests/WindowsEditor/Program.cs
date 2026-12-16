using Frosty.Core;
using Frosty.Core.Projects;
using Frosty.Core.Sdk;
using FrostySdk.IO;
using System.Collections.Generic;
using FrostyEditor.Windows;
using FrostySdk;
using FrostySdk.Managers;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using EditorApp = FrostyEditor.App;

internal static class Program
{
    private static string Profile = "PVZ.Main_Win64_Retail";
    private const BindingFlags Internal = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    [STAThread]
    private static int Main(string[] args)
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        AppDomain.CurrentDomain.AssemblyResolve += (_, args) =>
        {
            string filename = new AssemblyName(args.Name).Name + ".dll";
            foreach (string directory in new[] { AppContext.BaseDirectory, Path.Combine(AppContext.BaseDirectory, "ThirdParty") })
            {
                string path = Path.Combine(directory, filename);
                if (File.Exists(path))
                    return Assembly.LoadFrom(path);
            }
            return null;
        };
        try
        {
            if (args.Length == 2) Profile = "PVZBattleforNeighborville";
            TestEditor(args);
            Console.WriteLine("Windows WPF project lifecycle smoke tests passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void TestEditor(string[] args)
    {
        var app = new EditorApp();
        app.InitializeComponent();
        var startup = typeof(EditorApp).GetMethod("Application_Startup", Internal)!;
        app.Startup -= startup.CreateDelegate<StartupEventHandler>(app);
        // Keep the WPF dispatcher available without starting the real profile picker.
        typeof(Application).GetField("_startupUri", Internal)!.SetValue(app, null);
        app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

        string config = Path.GetFullPath("smoke-config.json");
        File.WriteAllText(config, JsonSerializer.Serialize(new
        {
            Games = new System.Collections.Generic.Dictionary<string, object>
            {
                [Profile] = new { GamePath = args.Length == 2 ? args[0] : AppContext.BaseDirectory, BookmarkDb = "" }
            },
            GlobalOptions = new { AutosaveEnabled = true, AutosavePeriod = 5, AutosaveMaxCount = 2 }
        }));
        Config.Load(config);
        Check(ProfilesLibrary.HasProfile(Profile) && ProfilesLibrary.Initialize(Profile), "Built-in profile unavailable.");
        Check(!Directory.Exists("Profiles"), "Expected a first startup after SDK generation.");
        if (args.Length == 2)
        {
            Directory.CreateDirectory("Caches");
            var keys = File.ReadAllBytes(args[1]);
            KeyManager.Instance.AddKey("Key1", keys[..16]);
            KeyManager.Instance.AddKey("Key2", keys[16..32]);
            KeyManager.Instance.AddKey("Key3", keys[32..16416]);
            var splash = new SplashWindow();
            void RunStage(string method, params object[] parameters)
            {
                var task = (System.Threading.Tasks.Task)typeof(SplashWindow).GetMethod(method, Internal)!.Invoke(splash, parameters)!;
                var frame = new DispatcherFrame();
                task.GetAwaiter().OnCompleted(() => app.Dispatcher.BeginInvoke(() => frame.Continue = false));
                Dispatcher.PushFrame(frame);
                task.GetAwaiter().GetResult();
                Console.WriteLine(method + " passed");
            }
            RunStage("LoadData", EditorApp.Logger, KeyManager.Instance.GetKey("Key1"), new AssetManagerImportResult());
            Check(TypeLibrary.GetSdkVersion() == EditorApp.FileSystem.Head, "SDK version mismatch.");
            RunStage("LoadLocalizedStringResourceTables", EditorApp.Logger);
            RunStage("LoadStringList", EditorApp.Logger);
            foreach (var action in EditorApp.PluginManager.StartupActions)
                action.Action(EditorApp.Logger);
            string log = ((FrostyCore.FrostyLogger)EditorApp.Logger).LogText;
            if (log.Contains("Network registry scan incomplete"))
            {
                Check(!File.Exists(EditorApp.FileSystem.CacheName + ".bundlecache"), "Incomplete registry scan was cached.");
                Console.WriteLine(log.Split((char)10).Last(l => l.Contains("Network registry scan incomplete")));
            }
            Check(EditorApp.AssetManager.EnumerateEbx().Any(), "No installed EBX assets.");
        }
        else
        {
            TestSdkDescriptors();
            TypeLibrary.Initialize();
            EditorApp.AssetManager = new AssetManager(null, null);
        }
        string sdk = ProfilesLibrary.SDKFilename + ".dll";
        Check(File.Exists(Path.Combine("Profiles", sdk)) && !File.Exists(Path.Combine("TmpProfiles", sdk)) &&
            TypeLibrary.GetSdkVersion() != 0, "Generated SDK was not installed and loaded.");
        var formatException = typeof(Frosty.Core.Controls.FrostyExceptionBox).GetMethod("UnlocalizeException", Internal)!;
        var error = new DirectoryNotFoundException("Missing SDK directory");
        Check(((string)formatException.Invoke(null, new object[] { error })!).Contains(error.Message),
            "The crash reporter lost the startup error.");
        Check(EditorApp.PluginManager.GetPluginAssembly("MeshSetPlugin") != null &&
            EditorApp.PluginManager.GetPluginAssembly("TestPlugin") != null &&
            EditorApp.PluginManager.GetPluginAssembly("FsLocalizationPlugin") != null,
            "The editor failed to discover one or more production plugins.");

        var window = new MainWindow();
        if (args.Length == 2)
        {
            app.MainWindow = window;
            Invoke(window, "FrostyWindow_Loaded", window, EventArgs.Empty);
            Console.WriteLine("Main window plugin extensions and asset explorers loaded.");
        }
        // Keep the hidden window out of the notification owner's path during dispatch.
        app.MainWindow = null;
        Check(window.Project.Format == ProjectFormat.SingleFile && window.Title.Contains("[New Project.fbproject]"),
            "The default project or its title changed.");

        TestYamlAlert(window);
        var newProject = Command(window, Key.N, ModifierKeys.Control);
        _ = Command(window, Key.O, ModifierKeys.Control);
        _ = Command(window, Key.S, ModifierKeys.Control);
        _ = Command(window, Key.S, ModifierKeys.Control | ModifierKeys.Shift);
        var fileMenu = ((Menu)window.FindName("menu")).Items.OfType<MenuItem>().Single(item => Equals(item.Header, "File"));
        var newFolder = Item(fileMenu, "New Folder Project");
        _ = Item(fileMenu, "Open");
        foreach (var header in new[] { "Open Project Folder...", "Reload Project", "Save Recovery Copy", "Recover Autosave...", "Project Properties...", "Close Project" })
            Check(!fileMenu.Items.OfType<MenuItem>().Any(item => Equals(item.Header, header)), $"Unexpected File entry {header}");
        const ModifierKeys projectKeys = ModifierKeys.Control | ModifierKeys.Shift;
        Check(!Command(window, Key.R, projectKeys).CanExecute(null, window), "Reload enabled on an unsaved project.");
        foreach (var key in new[] { Key.K, Key.O, Key.P })
            Check(Command(window, key, projectKeys).CanExecute(null, window), $"Project shortcut {key} disabled.");
        newFolder.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Check(window.Project.Format == ProjectFormat.Folder && window.Title.Contains("[Folder]"),
            "The folder project menu did not activate folder format.");
        var active = window.Project;
        var picker = new ProjectFormatWindow(active.Format);
        Check(picker.SelectedFormat == ProjectFormat.Folder, "Save As forgot the active format.");
        ((RadioButton)picker.FindName("binary")).IsChecked = true;
        Check(picker.SelectedFormat == ProjectFormat.SingleFile, "Single-file selection failed.");
        picker.Close();
        Check(window.Project == active && active.Format == ProjectFormat.Folder,
            "Closing the chooser changed the active project.");

        // A nested dispatcher loop may deliver commands and timer ticks during a task.
        bool nestedAccepted = true;
        bool nestedRan = false;
        var completed = (bool)Invoke(window, "ProjectOperation", "Lifecycle test", (Action)(() =>
        {
            nestedAccepted = (bool)Invoke(window, "ProjectOperation", "Nested task",
                (Action)(() => nestedRan = true))!;
            Invoke(window, "Autosave_Tick", window, EventArgs.Empty);
            newProject.Execute(null, window);
        }))!;
        Check(completed && !nestedAccepted && !nestedRan && window.Project == active,
            "A nested command switched or saved the active session.");
        newProject.Execute(null, window);
        Check(window.Project.Format == ProjectFormat.SingleFile && window.Project != active,
            "Closing a clean folder did not reset to an empty single-file session.");
        newFolder.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        newProject.Execute(null, window);
        Check(window.Project.Format == ProjectFormat.SingleFile && !window.Title.Contains("[Folder]"),
            "Ctrl+N did not restore the default single-file format.");

        try
        {
            TestWatchedProject(window, ProjectFormat.SingleFile);
            TestWatchedProject(window, ProjectFormat.Folder);
            TestRotation(window);
        }
        finally
        {
            Invoke(window, "StopWatching");
        }
    }

    private static void TestYamlAlert(MainWindow window)
    {
        var current = window.Project;
        string file = Path.GetFullPath("Invalid/project.yaml");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, "format: frosty-folder\nschema: \"broken");
        string OpenInvalid(out string log)
        {
            var logger = (FrostyCore.FrostyLogger)EditorApp.Logger;
            int start = logger.LogText.Length;
            string? message = null;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
            timer.Tick += (_, _) =>
            {
                var dialog = Application.Current.Windows.OfType<Frosty.Controls.FrostyMessageBox>().SingleOrDefault();
                if (dialog == null)
                    return;
                message = (string)dialog.GetValue(Frosty.Controls.FrostyMessageBox.TextProperty);
                dialog.Close();
            };
            timer.Start();
            try { Invoke(window, "OpenProject", (Func<string>)(() => file), false); }
            finally { timer.Stop(); }
            log = logger.LogText[start..];
            Check(window.Project == current && message != null, "A failed open replaced the active project or omitted the dialog.");
            return message!;
        }

        string message = OpenInvalid(out string log);
        Check(message.Contains(file) && message.Contains("line 2, column 9") && log.Contains("(ERROR)") && log.Contains(message),
            $"The error dialog and log must identify the faulty YAML file and location. Got {message}");

        string[] files = [file, Path.GetFullPath("Invalid/EBX/test.yaml"),
            Path.GetFullPath("Invalid/EBX/test.meta.yaml"), Path.GetFullPath("Invalid/ModSettings/settings.yaml")];
        foreach (var path in files.Skip(1))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "key: 1\nkey: 2\n");
        }
        message = OpenInvalid(out log);
        var entries = log.Split('\n').Where(line => line.Contains("(ERROR)")).ToArray();
        Check(message.Contains("4 YAML files") && entries.Length == files.Length, $"Wrong batch summary or log count. {message} {log}");
        foreach (var path in files)
            Check(entries.Count(line => line.Contains(path) && line.Contains("line 2, column")) == 1,
                $"Missing or duplicated log entry for {path}. {log}");
        // Once the manifest is repaired, the other faults must also cross the WPF worker boundary.
        File.WriteAllText(file, $"format: frosty-folder\nschema: 1\nprofile: {Profile}\ngameHead: 0\ncreatedTicks: 0\nmodifiedTicks: 0\n");
        var owner = new Window { TaskbarItemInfo = new System.Windows.Shell.TaskbarItemInfo() };
        new System.Windows.Interop.WindowInteropHelper(owner).EnsureHandle();
        Application.Current.MainWindow = owner;
        try { message = OpenInvalid(out log); }
        finally
        {
            Application.Current.MainWindow = null;
            owner.Close();
        }
        Check(message.Contains("3 YAML files") && log.Split('\n').Count(line => line.Contains("(ERROR)")) == 3 &&
            files.Skip(1).All(log.Contains), $"Incorrect worker diagnostics. {message} {log}");
        Console.WriteLine("PASS one summary dialog and individual YAML log entries before and after manifest repair.");
    }

    private static void TestSdkDescriptors()
    {
        // Both descriptors name one class. A third class exists only in the game's type list.
        static byte[] Descriptor(Guid guid, int size)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(0x0FB4D1CE); // Version 4
            writer.Write((ushort)1);
            writer.Write((ushort)0);
            writer.Write(guid.ToByteArray());
            writer.Write(123); // Class name hash
            writer.Write(8);
            writer.Write((byte)0);
            writer.Write((byte)4);
            writer.Write((ushort)((int)EbxFieldType.Struct << 5));
            writer.Write(size);
            return stream.ToArray();
        }

        var patchId = Guid.NewGuid();
        var baseId = Guid.NewGuid();
        var fs = new FileSystemManager(AppContext.BaseDirectory);
        var files = (Dictionary<string, byte[]>)typeof(FileSystemManager).GetField("memoryFs", Internal)!.GetValue(fs)!;
        files["SharedTypeDescriptors_patch.ebx"] = Descriptor(patchId, 16);
        files["SharedTypeDescriptors.ebx"] = Descriptor(baseId, 8);
        var types = DbObject.CreateList();
        foreach (var (name, hash) in new[] { ("Shared", 123), ("Embedded", 456) })
        {
            var type = DbObject.CreateObject();
            type.SetValue("name", name);
            type.SetValue("nameHash", hash);
            type.SetValue("type", (int)EbxFieldType.Struct);
            type.SetValue("flags", (int)EbxFieldType.Struct << 4);
            type.SetValue("fields", DbObject.CreateList());
            types.Add(type);
        }
        var creator = new ClassesSdkCreator(new Frosty.Core.Windows.SdkUpdateState());
        typeof(ClassesSdkCreator).GetField("m_classList", Internal)!.SetValue(creator, types);
        var previous = EditorApp.FileSystem;
        try
        {
            EditorApp.FileSystem = fs;
            Check(creator.CrossReferenceAssets(new Frosty.Core.Windows.SdkUpdateTask()), "Descriptor cross-reference failed.");
            var mappings = (Dictionary<string, Tuple<EbxClass, DbObject>>)typeof(ClassesSdkCreator)
                .GetField("m_classMappings", Internal)!.GetValue(creator)!;
            var shared = mappings["Shared"];
            var ids = shared.Item2.GetValue<DbObject>("typeInfoGuid");
            Check(shared.Item1.Size == 16 && ids.Count == 2 && (Guid)ids[0] == patchId && (Guid)ids[1] == baseId,
                "Shared class lost a GUID or the patch layout.");
            Check(mappings["Embedded"].Item1.NameHash == 456 && !mappings["Embedded"].Item2.HasValue("typeInfoGuid"),
                "Embedded class was omitted or assigned a shared GUID.");
        }
        finally
        {
            EditorApp.FileSystem = previous;
        }
    }

    private static MenuItem Item(MenuItem menu, string title) =>
        menu.Items.OfType<MenuItem>().Single(item => Equals(item.Header, title));

    private static RoutedCommand Command(MainWindow window, Key key, ModifierKeys modifiers) =>
        window.CommandBindings.OfType<CommandBinding>().Select(binding => binding.Command).OfType<RoutedCommand>()
            .Single(command => command.InputGestures.OfType<KeyGesture>().Any(gesture =>
                gesture.Key == key && gesture.Modifiers == modifiers));

    private static void TestWatchedProject(MainWindow window, ProjectFormat format)
    {
        string root = Path.GetFullPath(format == ProjectFormat.Folder ? "Watched.folder" : "Watched.binary");
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, format == ProjectFormat.Folder ? "project.yaml" : "Watched.fbproject");
        File.WriteAllText(path, "Initial");
        var project = new FrostyProject(format) { Filename = path };
        // Recovered projects skip persisting recents to the ordinary user configuration.
        Invoke(window, "ActivateProject", project, true);
        Check(window.Title.Contains("[Recovered]") && Command(window, Key.R, ModifierKeys.Control | ModifierKeys.Shift).CanExecute(null, window),
            "Recovery state did not appear on the active project.");
        File.WriteAllText(path, "External change");
        var frame = new DispatcherFrame();
        var timeout = DateTime.UtcNow.AddSeconds(5);
        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(20) };
        timer.Tick += (_, _) =>
        {
            if (window.Title.Contains("[Changed on disk]") || DateTime.UtcNow >= timeout)
                frame.Continue = false;
        };
        timer.Start();
        try
        {
            Dispatcher.PushFrame(frame);
        }
        finally
        {
            timer.Stop();
        }
        Check(window.Title.Contains("[Changed on disk]"), $"The {format} watcher did not signal an external change.");
    }

    private static void TestRotation(MainWindow window)
    {
        Invoke(window, "ActivateProject", new FrostyProject(ProjectFormat.Folder), false);
        string first = (string)Invoke(window, "SnapshotPath", (object?)null)!;
        string second = (string)Invoke(window, "SnapshotPath", (object?)null)!;
        string third = (string)Invoke(window, "SnapshotPath", (object?)null)!;
        Check(first.EndsWith(Path.Combine("Snapshot-001", "project.yaml")) &&
            second.EndsWith(Path.Combine("Snapshot-002", "project.yaml")) && first == third,
            "Folder snapshots did not rotate after two attempts.");

        string directory = Path.GetFullPath("rotation");
        string damaged = Path.Combine(directory, "Snapshot-001", "project.yaml");
        string replacement = (string)Invoke(null, "ReplacementSnapshotPath", damaged)!;
        WriteSnapshot(damaged, "damaged snapshot", -10);
        WriteSnapshot(replacement, "replacement snapshot", -9);
        WriteSnapshot(Path.Combine(directory, "Snapshot-002", "project.yaml"), "newer snapshot", -8);
        Check((int)Invoke(null, "LastSnapshotSlot", directory, ProjectFormat.Folder)! == 2,
            "The newest folder snapshot was not picked on restart.");
        Invoke(null, "RecordSnapshotWrite", replacement);
        Check((int)Invoke(null, "LastSnapshotSlot", directory, ProjectFormat.Folder)! == 1 &&
            File.ReadAllText(damaged) == "damaged snapshot" && replacement != damaged,
            "Recording the replacement did not advance rotation or preserve the previous slot.");

        File.WriteAllText(Path.Combine(directory, "Snapshot-005.fbproject"), "snapshot");
        Check((int)Invoke(null, "LastSnapshotSlot", directory, ProjectFormat.SingleFile)! == 5,
            "The single-file rotation included folder snapshots.");
    }

    private static void WriteSnapshot(string path, string contents, int minutesAgo)
    {
        string directory = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(directory);
        File.WriteAllText(path, contents);
        Directory.SetLastWriteTimeUtc(directory, DateTime.UtcNow.AddMinutes(minutesAgo));
    }

    private static object? Invoke(MainWindow? window, string method, params object?[] args) =>
        typeof(MainWindow).GetMethod(method, Internal)!.Invoke(window, args);

    private static void Check(bool condition, string error)
    {
        if (!condition)
            throw new InvalidOperationException(error);
    }
}
