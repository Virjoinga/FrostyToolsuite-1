using Frosty.Core.Projects;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;

namespace Frosty.Core.Controls
{
    // Kept separate from IEditorWindow so existing implementations continue to load.
    public interface IProjectMergeHost
    {
        void ImportProject(string path, bool overwrite);
    }

    public static class ProjectDialogs
    {
        private const string Filter = "Frosty projects (*.fbproject, project.yaml)|*.fbproject;project.yaml|Single-file projects (*.fbproject)|*.fbproject|Folder projects (project.yaml)|project.yaml";

        public static string Open(string title, string recoveryDirectory = null)
        {
            var dialog = new OpenFileDialog
            {
                Title = title,
                Filter = Filter,
                InitialDirectory = recoveryDirectory ?? Config.Get("ProjectImportPath", ""),
                RestoreDirectory = true,
                CheckFileExists = true
            };
            if (dialog.ShowDialog(Application.Current.MainWindow) != true)
                return null;

            if (!string.Equals(Path.GetExtension(dialog.FileName), ".fbproject", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(Path.GetFileName(dialog.FileName), "project.yaml", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Select a .fbproject file or the folder's project.yaml.");

            if (recoveryDirectory == null)
                Config.Add("ProjectImportPath", Path.GetDirectoryName(dialog.FileName));

            return FrostyProject.NormalizePath(dialog.FileName);
        }

        public static string SelectFolder(bool creating)
        {
            const string key = "ProjectFolderPath";
            var dialog = new OpenFolderDialog
            {
                Title = creating ? "Create or select an empty project folder" : "Open folder containing project.yaml",
                InitialDirectory = Config.Get(key, "")
            };
            if (dialog.ShowDialog(Application.Current.MainWindow) != true)
                return null;

            Config.Add(key, Path.GetDirectoryName(dialog.FolderName) ?? dialog.FolderName);
            return Path.Combine(dialog.FolderName, "project.yaml");
        }

        public static string Save(ProjectFormat format)
        {
            if (format == ProjectFormat.Folder)
                return SelectFolder(true);

            var dialog = new SaveFileDialog
            {
                Title = "Save Project As",
                Filter = "Single-file projects (*.fbproject)|*.fbproject",
                DefaultExt = ".fbproject",
                InitialDirectory = Config.Get("ProjectExportPath", ""),
                RestoreDirectory = true,
                OverwritePrompt = true
            };
            if (dialog.ShowDialog(Application.Current.MainWindow) != true)
                return null;

            if (!Path.GetExtension(dialog.FileName).Equals(".fbproject", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Choose a filename ending in .fbproject.");

            Config.Add("ProjectExportPath", Path.GetDirectoryName(dialog.FileName));
            return dialog.FileName;
        }
    }
}
