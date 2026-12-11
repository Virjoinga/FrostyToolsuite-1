using Frosty.Controls;
using Frosty.Core;
using Microsoft.CSharp.RuntimeBinder;
using System.Windows;
using FrostySdk.Managers.Entries;
using FrostySdk.Resources;

namespace RenamePlugin.Windows
{
    public partial class RenameWindow : FrostyDockableWindow
    {
        private readonly EbxAssetEntry asset;

        internal RenameWindow(EbxAssetEntry asset)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            this.asset = asset;
            varNameTextBox.Text = asset.Filename;
        }

        private void RenameButton_Click(object sender, RoutedEventArgs e)
        {
            if (!asset.IsAdded)
                return;

            string fileName = varNameTextBox.Text.Replace("/", "").Replace("\\", "");
            if (string.IsNullOrWhiteSpace(fileName))
            {
                App.Logger.LogError("Name is required.");
                return;
            }
            if (fileName == asset.Filename)
            {
                App.Logger.Log("Name unchanged.");
                Close();
                return;
            }

            if (asset.ModifiedEntry?.DataObject is ModifiedResource)
            {
                App.Logger.LogError("Cannot rename {0} because it uses a custom EBX handler.", asset.Name);
                return;
            }

            var ebxAsset = App.AssetManager.GetEbx(asset);
            if (ebxAsset == null || !ebxAsset.IsValid || ebxAsset.RootObject == null)
            {
                App.Logger.LogError("Could not load {0}.", asset.Name);
                return;
            }

            string name = asset.Name[..(asset.Name.LastIndexOf('/') + 1)] + fileName;
            try
            {
                if (!App.AssetManager.TryRenameEbx(asset, name, ebxAsset))
                {
                    App.Logger.LogError("Could not rename {0} to {1}.", asset.Name, name);
                    return;
                }
            }
            catch (RuntimeBinderException)
            {
                App.Logger.LogError("{0} does not have a writable EBX root name.", asset.Name);
                return;
            }

            var explorer = App.EditorWindow.DataExplorer;
            explorer.ItemsSource = App.AssetManager.EnumerateEbx();
            explorer.SelectAsset(asset);
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
