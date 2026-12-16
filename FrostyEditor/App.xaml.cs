using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Managers;
using FrostyCore;
using FrostyEditor.Windows;
using FrostySdk;
using FrostySdk.Interfaces;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Managers.Entries;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Windows;

namespace FrostyEditor
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static AssetManager AssetManager { get => Frosty.Core.App.AssetManager; set => Frosty.Core.App.AssetManager = value; }
        public static ResourceManager ResourceManager { get => Frosty.Core.App.ResourceManager; set => Frosty.Core.App.ResourceManager = value; }
        public static FileSystemManager FileSystem { get => Frosty.Core.App.FileSystemManager; set => Frosty.Core.App.FileSystemManager = value; }
        public static PluginManager PluginManager { get => Frosty.Core.App.PluginManager; set => Frosty.Core.App.PluginManager = value; }
        public static NotificationManager NotificationManager { get => Frosty.Core.App.NotificationManager; set => Frosty.Core.App.NotificationManager = value; }

        public static EbxAssetEntry SelectedAsset { get => Frosty.Core.App.SelectedAsset; set => Frosty.Core.App.SelectedAsset = value; }
        public static ILogger Logger { get => Frosty.Core.App.Logger; set => Frosty.Core.App.Logger = value; }

        public static string SelectedPack { get => Frosty.Core.App.SelectedPack; set => Frosty.Core.App.SelectedPack = value; }

        public static long StartTime;

        public static bool OpenProject {
            get => m_openProject;
            set => m_openProject = value;
        }

        public static string LaunchArgs { get; private set; }

        private static bool m_openProject;
        private readonly string m_launchDirectory = Environment.CurrentDirectory;

        private FrostyConfiguration m_defaultConfig;

        public App()
        {
            Assembly entryAssembly = Assembly.GetEntryAssembly();
            Frosty.Core.App.Version = entryAssembly.GetName().Version.ToString() + " — Virjoinga's Fork" + Frosty.Core.App.AlphaVersion;

            Environment.CurrentDirectory = System.AppDomain.CurrentDomain.BaseDirectory;

            Logger = new FrostyLogger();
            Logger.Log("Frosty Editor v{0}", Frosty.Core.App.Version);

            FileUnblocker.UnblockDirectory(".\\");
            AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;

            TypeLibrary.Initialize();
            PluginManager = new PluginManager(App.Logger, PluginManagerType.Editor);
            ProfilesLibrary.Initialize(PluginManager.Profiles);

            NotificationManager = new NotificationManager();

#if !FROSTY_DEVELOPER
            // for displaying exception box on all unhandled exceptions
            DispatcherUnhandledException += App_DispatcherUnhandledException;
#endif
            Exit += Application_Exit;

#if FROSTY_DEVELOPER
            Frosty.Core.App.Version += " (Developer)";
#elif FROSTY_ALPHA
            Frosty.Core.App.Version += $" (ALPHA {Frosty.Core.App.Version})";
#elif FROSTY_BETA
            Frosty.Core.App.Version += $" (BETA {Frosty.Core.App.Version})";
#endif
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            if (MainWindow is MainWindow win)
                win.TryEmergencySave();

            Exception exp = e.Exception;

            FrostyExceptionBox.Show(exp, "Frosty Editor");
            Environment.Exit(0);
        }

        private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            ReadOnlySpan<char> dllName = args.Name;
            int commaIndex = dllName.IndexOf(',');
            if (commaIndex is not -1)
                dllName = dllName.Slice(0, commaIndex);

            if (dllName is "EbxClasses")
            {
                return AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(
                    AppContext.BaseDirectory, $"Profiles/{ProfilesLibrary.SDKFilename}.dll"));
            }

            /* Otherwise, check if we've got an existing assembly within the ThirdParty directory. */
            string thirdPartyPath = Path.Combine(AppContext.BaseDirectory, $"ThirdParty/{dllName}.dll");
            if (File.Exists(thirdPartyPath))
                return AssemblyLoadContext.Default.LoadFromAssemblyPath(thirdPartyPath);

            return PluginManager?.GetPluginAssembly(dllName.ToString());
        }

        public static void UpdateDiscordRpc(string state)
        {
            if (!Config.Get<bool>("DiscordRPCEnabled", false))
                return;

            DiscordRichPresence discordPresence = new DiscordRichPresence
            {
                details = ProfilesLibrary.DisplayName?.Replace("™", ""),
                state = state,
                startTimestamp = App.StartTime,
                largeImageKey = "frostylogobig",
                largeImageText = "Frosty Editor v" + Frosty.Core.App.Version.Replace(" (Developer)", "")
            };

            if (Current.MainWindow is MainWindow window)
            {
                if (ProfilesLibrary.EnableExecution)
                {
                    discordPresence.smallImageKey = "frostyprojectsmall";
                    var project = window.Project;
                    discordPresence.smallImageText = project.Format == Frosty.Core.Projects.ProjectFormat.Folder
                        ? project.DisplayName
                        : Path.GetFileNameWithoutExtension(project.DisplayName);
                }
                else
                {
                    discordPresence.smallImageKey = "frostyreadonlysmall";
                    discordPresence.smallImageText = "Read-Only Profile";
                }
            }

            DiscordRPC.Discord_UpdatePresence(ref discordPresence);
        }

        public static void InitDiscordRpc()
        {
            if (Config.Get<bool>("DiscordRPCEnabled", false))
            {
                DiscordEventHandlers handlers = new DiscordEventHandlers
                {
                    ready = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<ReadyCallback>(DiscordReady),
                    disconnected = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<DisconnectedCallback>(DiscordDisconnected),
                    errored = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<ErroredCallback>(DiscordErrored),
                    joinGame = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<JoinGameCallback>(DiscordJoinGame),
                    spectateGame = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<SpectateGameCallback>(DiscordSpectateGame),
                    joinRequest = System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate<JoinRequestCallback>(DiscordJoinRequest)
                };

                StartTime = DateTimeOffset.Now.ToUnixTimeSeconds();
                DiscordRPC.Discord_Initialize("478035914132815883", ref handlers, 1);
            }
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            if (!File.Exists($"{Frosty.Core.App.GlobalSettingsPath}/editor_config.json"))
            {
                Config.UpgradeConfigs();
            }

            Config.Load();

            if (Config.Get<bool>("UpdateCheck", true) || Config.Get<bool>("UpdateCheckPrerelease", false))
            {
                CheckVersion();
            }

            // get startup profile (if one exists)
            if (Config.Get<bool>("UseDefaultProfile", false))
            {
                string prof = Config.Get<string>("DefaultProfile", null);
                if (!string.IsNullOrEmpty(prof))
                {
                    try
                    {
                        m_defaultConfig = new FrostyConfiguration(prof);
                    }
                    catch (System.IO.FileNotFoundException)
                    {
                        Config.RemoveGame(prof); // couldn't find the exe, so remove it from the profile list
                        Config.Save();
                    }
                }
                else
                {
                    Config.Add("UseDefaultProfile", false);
                    Config.Save();
                }
            }

            // Resolve relative paths against the caller's original working directory.
            if (e.Args.Length > 0 && !string.IsNullOrWhiteSpace(e.Args[0]))
            {
                try
                {
                    string path = Path.GetFullPath(e.Args[0], m_launchDirectory);
                    if (FrostyEditor.Windows.MainWindow.IsProjectPath(path))
                    {
                        LaunchArgs = path;
                        m_openProject = true;
                    }
                }
                catch (Exception ex) when (ex is ArgumentException or NotSupportedException or IOException)
                {
                    Logger.LogError("Invalid startup path. {0}", ex.Message);
                }
            }
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            // disable DiscordRPC
            if (Config.Current != null && Config.Get<bool>("DiscordRPCEnabled", false))
            {
                DiscordRPC.Discord_Shutdown();
            }
        }

        private void CheckVersion()
        {
            bool checkPrerelease = Config.Get<bool>("UpdateCheckPrerelease", false);
            Version localVersion = Assembly.GetEntryAssembly().GetName().Version;

            try
            {
                if (UpdateCheckerUtils.CheckVersion(checkPrerelease, localVersion))
                {
                    System.Threading.Tasks.Task.Run(() =>
                    {
                        MessageBoxResult mbResult = FrostyMessageBox.Show("You are using an outdated version of Frosty." + Environment.NewLine + "Would you like to download the latest version?", "Frosty Editor", MessageBoxButton.YesNo);
                        if (mbResult == MessageBoxResult.Yes)
                        {
                            System.Diagnostics.Process.Start("https://github.com/CadeEvs/FrostyToolsuite/releases/latest");
                        }
                    });
                }
            }
            catch (Exception e)
            {
                System.Threading.Tasks.Task.Run(() => {
                    FrostyMessageBox.Show("Frosty Update Checker returned with an error:" + Environment.NewLine + e.Message, "Frosty Editor", MessageBoxButton.OK);
                });
            }
        }

        private static void DiscordReady(DiscordUser user)
        {
            //throw new NotImplementedException();
        }

        private static void DiscordDisconnected(int errorCode, string message)
        {
            //throw new NotImplementedException();
        }

        private static void DiscordErrored(int errorCode, string message)
        {
            //throw new NotImplementedException();
        }

        private static void DiscordJoinGame(string joinSecret)
        {
            //throw new NotImplementedException();
        }

        private static void DiscordSpectateGame(string spectateSecret)
        {
            //throw new NotImplementedException();
        }

        private static void DiscordJoinRequest(DiscordUser request)
        {
            //throw new NotImplementedException();
        }
    }
}
