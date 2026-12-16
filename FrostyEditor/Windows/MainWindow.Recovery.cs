using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Projects;
using Frosty.Core.Windows;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows;

namespace FrostyEditor.Windows
{
    public partial class MainWindow
    {
        private static string RecoveryRoot => Path.Combine(Frosty.Core.App.ProfileSettingsPath, "Autosave");

        private static bool IsRecoveryPath(string path)
        {
            static bool IsWithin(string path, string root) =>
                Path.GetFullPath(path).StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) +
                    Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

            return IsWithin(path, RecoveryRoot) || IsWithin(path, Path.Combine(AppContext.BaseDirectory, "Autosave"));
        }

        private void ConfigureAutosave()
        {
            m_autoSaveTimer.Stop();
            m_autoSaveTimer.Tick -= Autosave_Tick;
            int minutes = Config.Get("AutosavePeriod", 5);
            if (Config.Get("AutosaveEnabled", true) && minutes > 0)
            {
                m_autoSaveTimer.Interval = TimeSpan.FromMinutes(Math.Min(minutes, int.MaxValue / 60000));
                m_autoSaveTimer.Tick += Autosave_Tick;
                m_autoSaveTimer.Start();
            }
        }

        private string SnapshotPath(string label = null)
        {
            string identity = string.IsNullOrEmpty(m_project.Filename)
                ? m_sessionId.ToString("N")
                : Path.GetFullPath(m_project.Filename).ToUpperInvariant();
            string key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity)))[..16];
            string name = m_project.Format == ProjectFormat.SingleFile
                ? Path.GetFileNameWithoutExtension(m_project.DisplayName)
                : m_project.DisplayName;
            if (name.Length > 48)
                name = name[..(char.IsHighSurrogate(name[47]) ? 47 : 48)];
            foreach (char invalid in Path.GetInvalidFileNameChars())
                name = name.Replace(invalid, '_');

            string directory = Path.Combine(RecoveryRoot, name + "-" + key);
            int slots = Math.Max(1, Config.Get("AutosaveMaxCount", 10));
            if (label == null && m_saveIndex == 0 && Directory.Exists(directory))
            {
                // Resume after the most recent slot rather than overwriting the only good
                // snapshot each time the application restarts.
                string latest = Directory.EnumerateFileSystemEntries(directory, "Snapshot-*")
                    .Where(p => m_project.Format == ProjectFormat.SingleFile
                        ? p.EndsWith(".fbproject", StringComparison.OrdinalIgnoreCase)
                        : Directory.Exists(p))
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault();
                if (latest != null && int.TryParse(Path.GetFileNameWithoutExtension(latest).Substring(9), out int index)
                    && index > 0)
                    m_saveIndex = index % slots;
            }

            string slot = label != null ? label + "-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")
                : "Snapshot-" + (m_saveIndex % slots + 1).ToString("D3");
            return m_project.Format == ProjectFormat.SingleFile
                ? Path.Combine(directory, slot + ".fbproject")
                : Path.Combine(directory, slot, "project.yaml");
        }

        private void Autosave_Tick(object sender, EventArgs e)
        {
            // Modal windows use nested dispatcher loops. Do not start a second operation
            // during an asset import, an export, a transition or a plugin's task window.
            if (m_projectBusy || Application.Current.Windows.OfType<FrostyTaskWindow>().Any() ||
                Application.Current.Windows.OfType<Window>().Any(window => window != this && window.IsActive) ||
                !m_project.IsDirty)
                return;

            m_projectBusy = true;
            m_autoSaveTimer.Stop();
            try
            {
                string path = SnapshotPath();
                RunProjectTask("Saving recovery snapshot", path, () => m_project.Save(path, false));
                m_saveIndex++;
                App.Logger.Log("Project autosaved to {0}", path);
            }
            catch (Exception ex)
            {
                App.Logger.LogError("Autosave failed. {0}", ex);
                App.NotificationManager.Show("Autosave failed. See the log for details.");
            }
            finally
            {
                m_projectBusy = false;
                m_autoSaveTimer.Start();
            }
        }

        private void SaveRecoveryCopy_Click(object sender, RoutedEventArgs e)
        {
            ProjectOperation("Could not save a recovery copy", () =>
            {
                string path = SnapshotPath("Manual");
                RunProjectTask("Saving recovery copy", path, () => m_project.Save(path, false));
                App.Logger.Log("Saved recovery copy to {0}", path);
                FrostyMessageBox.Show($"Saved a copy of your in-memory edits at {path}\n\n" +
                    "Use File → Recover Autosave to open this copy.", "Recovery copy saved");
            });
        }

        internal void TryEmergencySave()
        {
            if (m_projectBusy)
                return;

            m_projectBusy = true;
            try
            {
                if (m_project.IsDirty && !Application.Current.Windows.OfType<FrostyTaskWindow>().Any())
                    m_project.Save(SnapshotPath("Emergency"), false);
            }
            catch (Exception ex)
            {
                // Preserve the original dispatcher failure.
                App.Logger.LogError("Emergency snapshot failed. {0}", ex);
            }
            finally
            {
                m_projectBusy = false;
            }
        }

        private void StopWatching()
        {
            FileSystemWatcher watcher = m_projectWatcher;
            m_projectWatcher = null;
            watcher?.Dispose();
        }

        private void WatchProject()
        {
            StopWatching();
            if (m_project.Format != ProjectFormat.Folder || string.IsNullOrEmpty(m_project.Filename))
                return;

            try
            {
                var watcher = new FileSystemWatcher(Path.GetDirectoryName(m_project.Filename))
                {
                    IncludeSubdirectories = true,
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.Size
                };

                // Coalesce a burst (for example a branch checkout) into a single UI update.
                // Dispose and disable watchers only on the dispatcher.
                int notified = 0;
                void Notify()
                {
                    if (Interlocked.Exchange(ref notified, 1) != 0)
                        return;
                    Dispatcher.InvokeAsync(() =>
                    {
                        if (m_projectWatcher != watcher || m_externalChanges)
                            return;
                        watcher.EnableRaisingEvents = false;
                        m_externalChanges = true;
                        UpdateWindowTitle();
                        App.NotificationManager.Show("Project changed on disk. Choose File → Reload Project to review.");
                    });
                }

                void ProjectFileChanged(object sender, FileSystemEventArgs e)
                {
                    if (Managed(e.Name) || (e is RenamedEventArgs renamed && Managed(renamed.OldName)))
                        Notify();
                }

                m_projectWatcher = watcher;
                watcher.Changed += ProjectFileChanged;
                watcher.Created += ProjectFileChanged;
                watcher.Deleted += ProjectFileChanged;
                watcher.Renamed += ProjectFileChanged;
                watcher.Error += (_, _) => Notify();
                watcher.EnableRaisingEvents = true;
            }
            catch (Exception ex)
            {
                StopWatching();
                App.Logger.LogWarning("Cannot monitor this directory. Reload to review external changes. {0}", ex.Message);
            }
        }

        private static bool Managed(string path)
        {
            if (string.IsNullOrEmpty(path))
                return true;
            int separator = path.IndexOf(Path.DirectorySeparatorChar);
            string first = separator < 0 ? path : path[..separator];
            return first.ToUpperInvariant() is "PROJECT.YAML" or "EBX" or "RES" or "CHUNK"
                or "BUNDLES" or "CUSTOMASSETS" or "MODSETTINGS";
        }
    }
}
