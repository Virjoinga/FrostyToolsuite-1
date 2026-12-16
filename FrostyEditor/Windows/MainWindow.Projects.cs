using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Projects;
using Frosty.Core.Windows;
using FrostySdk;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace FrostyEditor.Windows
{
    public partial class MainWindow
    {
        private readonly DispatcherTimer m_autoSaveTimer = new DispatcherTimer(DispatcherPriority.Background);
        private FileSystemWatcher m_projectWatcher;
        private Guid m_sessionId = Guid.NewGuid();
        private int? m_nextSnapshotSlot;
        private bool m_projectBusy;
        private bool m_recovering;
        private bool m_externalChanges;

        private static void RunProjectTask(string title, string path, Action action)
        {
            FrostyTaskWindow.ShowProjectTask(title, path, task =>
            {
                task.SetIndeterminate(true);
                action();
            });
        }

        private static void ReportProjectError(string title, Exception error)
        {
            if (error is InvalidDataException { InnerException: AggregateException batch })
            {
                foreach (var failure in batch.InnerExceptions)
                    App.Logger.LogError("{0}. {1}", title, failure.Message);
            }
            else
                App.Logger.LogError("{0}. {1}", title, error);
            FrostyMessageBox.Show(error.Message, title);
        }

        private bool ProjectOperation(string failureTitle, Action operation)
        {
            if (m_projectBusy)
                return false;
            m_projectBusy = true;
            try
            {
                operation();
                return true;
            }
            catch (Exception ex)
            {
                ReportProjectError(failureTitle, ex);
                return false;
            }
            finally
            {
                m_projectBusy = false;
            }
        }

        private void UpdateWindowTitle()
        {
            Title = "Frosty Editor - " + Frosty.Core.App.Version;
            if (ProfilesLibrary.HasLoadedProfile)
            {
                Title += " (" + ProfilesLibrary.DisplayName + ") ";
                Title += ProfilesLibrary.EnableExecution ? "[" + m_project.DisplayName + "]" : "[Read Only]";
                if (m_project.Format == ProjectFormat.Folder)
                    Title += " [Folder]";
                if (m_recovering)
                    Title += " [Recovered]";
                if (m_externalChanges)
                    Title += " [Changed on disk]";
            }
        }

        private void NewFolderProject_Click(object sender, RoutedEventArgs e) => NewProject(ProjectFormat.Folder);

        private void NewProject(ProjectFormat format = ProjectFormat.SingleFile)
        {
            ProjectOperation("Could not start a new project", () =>
            {
                if (AskIfShouldSaveProject() == MessageBoxResult.Cancel)
                    return;
                RemoveAllTabs();
                App.AssetManager.Reset();
                ActivateProject(new FrostyProject(format), false);
                App.Logger.Log("New project started");
                App.NotificationManager.Show("New project started");
            });
        }

        private void ActivateProject(FrostyProject project, bool recovering)
        {
            m_project = project;
            m_sessionId = Guid.NewGuid();
            m_nextSnapshotSlot = null;
            m_recovering = recovering;
            m_externalChanges = false;
            ResetItemsSources();
            dataExplorer.ShowOnlyModified = false;
            legacyExplorer.ShowOnlyModified = false;
            if (!string.IsNullOrEmpty(project.Filename))
            {
                dataExplorer.ShowOnlyModified = true;
                legacyExplorer.ShowOnlyModified = true;
                if (!recovering)
                    AddRecentProject(project.Filename);
            }
            WatchProject();
            UpdateWindowTitle();
            UpdateDiscordState();
        }

        private void openModMenuItem_Click(object sender, RoutedEventArgs e) =>
            OpenProject(() => ProjectDialogs.Open("Open Project"));

        private void OpenFolderProject_Click(object sender, RoutedEventArgs e) =>
            OpenProject(() => ProjectDialogs.SelectFolder(false));

        private void ReloadProject_Click(object sender, RoutedEventArgs e)
        {
            string path = m_project.Filename;
            OpenProject(() => path, m_recovering);
        }

        private void RecoverProject_Click(object sender, RoutedEventArgs e) =>
            OpenProject(() =>
            {
                Directory.CreateDirectory(RecoveryRoot);
                return ProjectDialogs.Open("Recover Autosave", RecoveryRoot);
            }, true);

        private void OpenProject(Func<string> select, bool recovery = false)
        {
            ProjectOperation("Could not open project", () =>
            {
                string path = select();
                if (string.IsNullOrEmpty(path))
                    return;
                path = FrostyProject.NormalizePath(path);
                if (AskIfShouldSaveProject() == MessageBoxResult.Cancel)
                    return;

                FrostyProject incoming = new FrostyProject();
                if (!incoming.Load(path))
                    throw new InvalidDataException($"Unable to load {path}. Check the game profile and project version.");

                bool recovered = recovery || IsRecoveryPath(path);
                // Load has committed the incoming catalog. Keep the active project aligned
                // with it even if one of the previous editors throws during shutdown.
                try
                {
                    if (incoming.RequiresNewProfile)
                        InitialUILoad();
                    RemoveAllTabs(catalogReplaced: true);
                }
                finally
                {
                    ActivateProject(incoming, recovered);
                }
                App.Logger.Log("Loaded {0}", path);
                App.NotificationManager.Show(recovered ? "Snapshot recovered. Save As to keep this copy." : $"Loaded {path}");
            });
        }

        private void saveModMenuItem_Click(object sender, RoutedEventArgs e) =>
            ProjectOperation("Could not save project", () => SaveProject(false));

        private void saveAsModMenuItem_Click(object sender, RoutedEventArgs e) =>
            ProjectOperation("Could not save project", () => SaveProject(true));

        private bool SaveProject(bool saveAs, bool silent = false)
        {
            string target = m_project.Filename;
            bool select = saveAs || m_recovering || string.IsNullOrEmpty(target);
            if (select)
            {
                ProjectFormat format = m_project.Format;
                if (saveAs || m_recovering)
                {
                    var chooser = new ProjectFormatWindow(format) { Owner = this };
                    if (chooser.ShowDialog() != true)
                        return false;
                    format = chooser.SelectedFormat;
                }

                target = ProjectDialogs.Save(format);
                if (target == null)
                    return false;
                if (IsRecoveryPath(target))
                    throw new IOException("Choose a permanent project location outside the autosave directory.");
            }

            // Keep the active location, watcher, dirty flags and recents until persistence succeeds.
            void Persist()
            {
                if (select)
                    m_project.SaveAs(target);
                else
                    m_project.Save();
            }

            StopWatching();
            try
            {
                if (silent)
                    Persist();
                else
                    RunProjectTask("Saving Project", target, Persist);
                m_externalChanges = false;
                m_recovering = false;
                if (select)
                    m_nextSnapshotSlot = null;
            }
            finally
            {
                WatchProject();
            }

            AddRecentProject(m_project.Filename);
            dataExplorer.RefreshItems();
            legacyExplorer.RefreshItems();
            RefreshTabs();
            UpdateWindowTitle();
            UpdateDiscordState();
            App.Logger.Log("Project saved to {0}", m_project.Filename);
            return true;
        }

        public MessageBoxResult AskIfShouldSaveProject(bool isSilent = false)
        {
            if (!m_project.IsDirty)
                return MessageBoxResult.None;

            string message = $"Save changes to {m_project.DisplayName}?";
            if (m_externalChanges)
                message += "\n\nFiles may have changed on disk. To preserve both versions, cancel and press Ctrl+Shift+K to save a recovery copy. Choose No to discard unsaved edits.";
            MessageBoxResult answer = FrostyMessageBox.Show(message, "Frosty Editor", MessageBoxButton.YesNoCancel);
            if (answer == MessageBoxResult.Yes && !SaveProject(false, isSilent))
                return MessageBoxResult.Cancel;
            return answer;
        }

        private void FrostyWindow_Closing(object sender, CancelEventArgs e)
        {
            bool proceed = false;
            if (!ProjectOperation("Could not close project", () =>
            {
                proceed = AskIfShouldSaveProject() != MessageBoxResult.Cancel;
                if (proceed && ProfilesLibrary.HasLoadedProfile)
                    Frosty.Core.Bookmarks.BookmarkDb.SaveDb();
            }) || !proceed)
            {
                e.Cancel = true;
                return;
            }
            m_autoSaveTimer.Stop();
            StopWatching();
        }

        private void ProjectProperties_Click(object sender, RoutedEventArgs e)
        {
            ProjectOperation("Could not open project properties", () =>
            {
                var settings = new ModSettingsWindow(m_project) { Owner = this };
                settings.ShowProjectProperties();
            });
        }

        public void ImportProject(string path, bool overwrite)
        {
            ProjectOperation("Project import failed", () =>
            {
                RunProjectTask("Importing project", path, () => m_project.Merge(path, overwrite));
                RemoveAllTabs(catalogReplaced: true);
                ResetItemsSources();
                dataExplorer.RefreshItems();
                legacyExplorer.RefreshItems();
                UpdateWindowTitle();
                App.NotificationManager.Show("Project imported. Save to keep the changes.");
            });
        }

        private bool ConfirmExport()
        {
            if (m_projectBusy)
                return false;
            return !m_externalChanges || FrostyMessageBox.Show(
                "Files may have changed on disk. Continue only if the project still matches the saved files? " +
                "Press Ctrl+Shift+K to save a recovery copy of local edits, then Ctrl+Shift+R to reload.",
                "Check project before export", MessageBoxButton.YesNo) == MessageBoxResult.Yes;
        }

        internal void ExportProjectMod()
        {
            if (!ConfirmExport())
                return;

            ProjectOperation("Mod export failed", () =>
            {
                var settings = new ModSettingsWindow(m_project) { Owner = this };
                if (settings.ShowDialog() != true)
                    return;

                var dialog = new FrostySaveFileDialog("Save Mod", "*.fbmod (Frosty Mod)|*.fbmod", "Mod");
                if (!dialog.ShowDialog())
                    return;

                string path = dialog.FileName;
                if (!string.Equals(Path.GetExtension(path), ".fbmod", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Choose a filename ending in .fbmod.");
                RunProjectTask("Saving Mod", path, () => ExportMod(m_project.GetModSettings(), path, false));
            });
        }

        public void AddRecentProject(string path)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(() => AddRecentProject(path));
                return;
            }
            string canonical = FrostyProject.NormalizePath(path);
            m_recentProjects.RemoveAll(p => string.Equals(p, canonical, StringComparison.OrdinalIgnoreCase));
            m_recentProjects.Insert(0, canonical);
            if (m_recentProjects.Count > 10)
                m_recentProjects.RemoveRange(10, m_recentProjects.Count - 10);
            SaveRecents();
        }

        private void SaveRecents()
        {
            try
            {
                Config.Add("RecentProjects", m_recentProjects, ConfigScope.Game);
                Config.Save();
            }
            catch (Exception ex)
            {
                App.Logger.LogWarning("Could not update recent projects. {0}", ex.Message);
            }
            RefreshRecentProjects();
        }

        public void RefreshRecentProjects()
        {
            recentProjectsMenuItem.Items.Clear();
            foreach (string path in m_recentProjects.Where(p => !string.IsNullOrWhiteSpace(p)).Take(10))
            {
                bool folder = string.Equals(Path.GetFileName(path), "project.yaml", StringComparison.OrdinalIgnoreCase);
                string label = folder ? Path.GetDirectoryName(path) + " [Folder]" : path;
                MenuItem item = new MenuItem
                {
                    Header = new TextBlock { Text = label, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 580 },
                    ToolTip = path,
                    Height = 22
                };
                item.Click += (_, _) =>
                {
                    if (File.Exists(path) || Directory.Exists(path))
                        OpenProject(() => path);
                    else if (FrostyMessageBox.Show($"Cannot find {path}. Remove it from recent projects?",
                        "Project unavailable", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        m_recentProjects.Remove(path);
                        SaveRecents();
                    }
                };
                recentProjectsMenuItem.Items.Add(item);
            }
            recentProjectsMenuItem.IsEnabled = recentProjectsMenuItem.Items.Count != 0;
            if (recentProjectsMenuItem.IsEnabled)
            {
                recentProjectsMenuItem.Items.Add(new Separator());
                recentProjectsMenuItem.Items.Add(m_clearRecentsMenuItem);
            }
        }

        internal static bool IsProjectPath(string path)
        {
            if (Directory.Exists(path))
                return File.Exists(Path.Combine(path, "project.yaml"));
            return string.Equals(Path.GetExtension(path), ".fbproject", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Path.GetFileName(path), "project.yaml", StringComparison.OrdinalIgnoreCase);
        }

        private static string DroppedProject(DragEventArgs e)
        {
            return e.Data.GetDataPresent(DataFormats.FileDrop, false) &&
                e.Data.GetData(DataFormats.FileDrop, false) is string[] paths && paths.Length == 1 &&
                IsProjectPath(paths[0]) ? paths[0] : null;
        }

        private void Project_DragOver(object sender, DragEventArgs e)
        {
            if (DroppedProject(e) == null)
                return;
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }

        private void Project_Drop(object sender, DragEventArgs e)
        {
            string path = DroppedProject(e);
            if (path == null)
                return;
            e.Handled = true;
            OpenProject(() => path);
        }
    }
}
