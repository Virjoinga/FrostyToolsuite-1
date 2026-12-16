using Frosty.Controls;
using Frosty.Core.Projects;
using System.Windows;

namespace FrostyEditor.Windows
{
    public partial class ProjectFormatWindow : FrostyDockableWindow
    {
        public ProjectFormat SelectedFormat => folder.IsChecked == true ? ProjectFormat.Folder : ProjectFormat.SingleFile;

        public ProjectFormatWindow(ProjectFormat current)
        {
            InitializeComponent();
            binary.IsChecked = current == ProjectFormat.SingleFile;
            folder.IsChecked = current == ProjectFormat.Folder;
        }

        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
