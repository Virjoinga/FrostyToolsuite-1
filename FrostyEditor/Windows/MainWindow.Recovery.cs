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
            string slot;
            if (label == null)
            {
                int slots = Math.Max(1, Config.Get("AutosaveMaxCount", 10));
                int index = (m_nextSnapshotSlot ?? LastSnapshotSlot(directory, m_project.Format)) % slots;
                slot = "Snapshot-" + (index + 1).ToString("D3");
                // A corrupt or locked snapshot must not block every subsequent autosave.
                m_nextSnapshotSlot = (index + 1) % slots;
                if (m_project.Format == ProjectFormat.Folder && Directory.Exists(directory))
                {
                    // Reuse the latest replacement after a failed slot was preserved.
                    string replacement = Directory.EnumerateDirectories(directory, slot + "-*")
                        .Where(path => SnapshotSlotNumber(path) == index + 1 &&
                            File.Exists(Path.Combine(path, "project.yaml")))
                        .OrderByDescending(File.GetLastWriteTimeUtc)
                        .FirstOrDefault();
                    if (replacement != null)
                        slot = Path.GetFileName(replacement);
                }
            }
            else
            {
                slot = label + "-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
            }

            return m_project.Format == ProjectFormat.SingleFile
                ? Path.Combine(directory, slot + ".fbproject")
                : Path.Combine(directory, slot, "project.yaml");
        }

        private static int LastSnapshotSlot(string directory, ProjectFormat format)
        {
            if (!Directory.Exists(directory))
                return 0;

            // Resume after the most recent slot rather than overwriting the only good
            // snapshot each time the application restarts.
            foreach (string path in Directory.EnumerateFileSystemEntries(directory, "Snapshot-*")
                .Where(path => format == ProjectFormat.SingleFile
                    ? path.EndsWith(".fbproject", StringComparison.OrdinalIgnoreCase) && File.Exists(path)
                    : File.Exists(Path.Combine(path, "project.yaml")))
                .OrderByDescending(File.GetLastWriteTimeUtc))
            {
                int slot = SnapshotSlotNumber(path);
                if (slot > 0)
                    return slot;
            }
            return 0;
        }

        private static int SnapshotSlotNumber(string path)
        {
            string[] name = Path.GetFileNameWithoutExtension(path).Split('-', 3);
            return name.Length >= 2 && string.Equals(name[0], "Snapshot", StringComparison.OrdinalIgnoreCase) &&
                (name.Length == 2 || Guid.TryParseExact(name[2], "N", out _)) &&
                int.TryParse(name[1], out int slot) && slot > 0 ? slot : 0;
        }

        private static string ReplacementSnapshotPath(string path)
        {
            string slotPath = Path.GetDirectoryName(path);
            return Path.Combine(Path.GetDirectoryName(slotPath),
                $"Snapshot-{SnapshotSlotNumber(slotPath):D3}-{Guid.NewGuid():N}", "project.yaml");
        }

        private static void RecordSnapshotWrite(string path)
        {
            if (!string.Equals(Path.GetFileName(path), "project.yaml", StringComparison.OrdinalIgnoreCase))
                return;

            // Incremental saves may only replace files deep inside the snapshot and
            // leave the root timestamp unchanged. Keep rotation accurate on restart.
            try
            {
                Directory.SetLastWriteTimeUtc(Path.GetDirectoryName(path), DateTime.UtcNow);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                App.Logger.LogWarning("Could not record recovery snapshot time for {0}. {1}", path, ex.Message);
            }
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
                RunProjectTask("Saving recovery snapshot", path, () =>
                {
                    bool occupiedFolder = m_project.Format == ProjectFormat.Folder &&
                        Directory.Exists(Path.GetDirectoryName(path));
                    try
                    {
                        m_project.Save(path, false);
                    }
                    catch (Exception ex) when (occupiedFolder && ex is (InvalidDataException or IOException))
                    {
                        App.Logger.LogWarning("Could not reuse recovery snapshot {0}. Saving a separate copy. {1}", path, ex.Message);
                        path = ReplacementSnapshotPath(path);
                        m_project.Save(path, false);
                    }
                });
                RecordSnapshotWrite(path);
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
                    "Press Ctrl+Shift+O to open this copy.", "Recovery copy saved");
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
            if (string.IsNullOrEmpty(m_project.Filename))
                return;

            try
            {
                bool folder = m_project.Format == ProjectFormat.Folder;
                string filename = Path.GetFileName(m_project.Filename);
                var watcher = new FileSystemWatcher(Path.GetDirectoryName(m_project.Filename))
                {
                    Filter = folder ? "*" : filename,
                    IncludeSubdirectories = folder,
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
                        App.NotificationManager.Show("Project changed on disk. Press Ctrl+Shift+R to reload.");
                    });
                }

                void ProjectFileChanged(object sender, FileSystemEventArgs e)
                {
                    bool AffectsProject(string name) => folder ? Managed(name) :
                        string.Equals(name, filename, StringComparison.OrdinalIgnoreCase);
                    if (AffectsProject(e.Name) || (e is RenamedEventArgs renamed && AffectsProject(renamed.OldName)))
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
