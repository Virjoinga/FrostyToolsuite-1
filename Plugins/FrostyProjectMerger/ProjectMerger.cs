using System;
using System.Windows;
using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Controls;

namespace ProjectMerger
{
    public class ProjectMergerMenuExtension : MenuExtension
    {
        public override string TopLevelMenuName { get; } = "File";
        public override string MenuItemName { get; } = "Import from Project...";

        public override RelayCommand MenuItemClicked => new RelayCommand(o =>
        {
            try
            {
                if (Frosty.Core.App.EditorWindow is not IProjectMergeHost host)
                    throw new InvalidOperationException("Open a project in a compatible Frosty Editor to import changes.");

                string path = ProjectDialogs.Open("Import from Project");
                if (path == null)
                    return;

                MessageBoxResult choice = FrostyMessageBox.Show(
                    "If an asset has changes in both projects, use the incoming changes?\r\n\r\n" +
                    "Yes — use incoming changes.\r\nNo — keep current changes.\r\nCancel — do not import.\r\n\r\n" +
                    "Save a backup first. A successful import closes open asset tabs.",
                    "Import from Project", MessageBoxButton.YesNoCancel);
                if (choice == MessageBoxResult.Yes || choice == MessageBoxResult.No)
                    host.ImportProject(path, choice == MessageBoxResult.Yes);
            }
            catch (Exception ex)
            {
                Frosty.Core.App.Logger.LogError("Project import failed. {0}", ex);
                FrostyMessageBox.Show(ex.Message, "Project import failed");
            }
        });
    }
}
