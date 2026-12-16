using Frosty.Controls;
using Frosty.Core;
using Frosty.Core.Mod;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

namespace FrostyEditor.Windows
{
    /// <summary>
    /// Interaction logic for ModSettingsWindow.xaml
    /// </summary>
    public partial class ModSettingsWindow : FrostyDockableWindow
    {
        private ModSettings ModSettings => project.GetModSettings();
        private FrostyProject project;

        private List<string> categories = new List<string>()
        {
            "Custom",
            "Audio",
            "Cosmetic",
            "Gameplay",
            "Graphic",
            "Map",
            "Miscellaneous",
            "User Interface",
            "Visuals"
        };

        public ModSettingsWindow(FrostyProject inProject = null)
        {
            InitializeComponent();

            project = inProject;
            Loaded += ModSettingsWindow_Loaded;
        }

        internal void ShowProjectProperties()
        {
            Title = "Project Properties — " + project.DisplayName;
            string location = string.IsNullOrEmpty(project.Filename) ? "Unsaved project" : project.Filename;
            string format = project.Format == Frosty.Core.Projects.ProjectFormat.Folder ? "Folder" : "Single file";
            projectDetails.Text = $"{FrostySdk.ProfilesLibrary.DisplayName}  ·  {format}\r\n{location}";
            projectDetails.Visibility = System.Windows.Visibility.Visible;
            Height += 60;
            ShowDialog();
        }

        private void ModSettingsWindow_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            modCategoryComboBox.ItemsSource = categories;
            
            modTitleTextBox.Text = ModSettings.Title;
            modAuthorTextBox.Text = ModSettings.Author;
            int category = ModSettings.SelectedCategory;
            if (category < 0 || category >= categories.Count ||
                (category > 0 && categories[category] != ModSettings.Category) ||
                project.Format == Frosty.Core.Projects.ProjectFormat.SingleFile)
                category = Math.Max(0, categories.IndexOf(ModSettings.Category));
            modCategoryComboBox.SelectedIndex = category;
            modPageLinkTextBox.Text = ModSettings.Link;
            modPageLinkTextBox.IsReadOnly = project.Format == Frosty.Core.Projects.ProjectFormat.SingleFile;
            if (modPageLinkTextBox.IsReadOnly)
                modPageLinkTextBox.ToolTip = "The .fbproject format does not store a link.";
            modVersionTextBox.Text = ModSettings.Version;
            modDescriptionTextBox.Text = ModSettings.Description;

            if (modCategoryComboBox.SelectedItem == null)
                return;
            if (modCategoryComboBox.SelectedItem.ToString() == "Custom")
            {
                modCategoryTextBox.Text = ModSettings.Category;
                modCategoryTextBox.IsEnabled = true;
            }
            else
            {
                modCategoryTextBox.Text = categories[category];
                modCategoryTextBox.IsEnabled = false;
            }

            iconImageButton.SetImage(ModSettings.Icon);
            ssImageButton1.SetImage(ModSettings.GetScreenshot(0));
            ssImageButton2.SetImage(ModSettings.GetScreenshot(1));
            ssImageButton3.SetImage(ModSettings.GetScreenshot(2));
            ssImageButton4.SetImage(ModSettings.GetScreenshot(3));
        }

        private void cancelButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void saveButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            string mTTB = modTitleTextBox.Text;
            string mATB = modAuthorTextBox.Text;
            string mCTB = modCategoryTextBox.Text;
            string mVTB = modVersionTextBox.Text;

            if (projectDetails.Visibility != System.Windows.Visibility.Visible &&
                (string.IsNullOrWhiteSpace(mTTB) || string.IsNullOrWhiteSpace(mATB) || string.IsNullOrWhiteSpace(mCTB) || string.IsNullOrWhiteSpace(mVTB)))
            {
                FrostyMessageBox.Show("Title, Author, Category and Version are mandatory fields", "Frosty Editor");
                return;
            }

            string[] invalidChars = { "{", "}" };

            if (invalidChars.Any(mTTB.Contains) || invalidChars.Any(mATB.Contains) || invalidChars.Any(mCTB.Contains) || invalidChars.Any(mVTB.Contains))
            {
                FrostyMessageBox.Show("Invalid Characters: {, }", "Frosty Editor");
                return;
            }

            ModSettings.Title = modTitleTextBox.Text;
            ModSettings.Author = modAuthorTextBox.Text;
            ModSettings.Category = modCategoryTextBox.Text;
            ModSettings.SelectedCategory = modCategoryComboBox.SelectedIndex;
            ModSettings.Version = modVersionTextBox.Text;
            ModSettings.Description = modDescriptionTextBox.Text;
            ModSettings.Link = modPageLinkTextBox.Text;
            // Each button retains the original array until the user chooses or clears an image.
            if (ModSettings.Icon != iconImageButton.GetImage())
                ModSettings.Icon = iconImageButton.GetImage();
            FrostyImageButton[] screenshots = { ssImageButton1, ssImageButton2, ssImageButton3, ssImageButton4 };
            for (int i = 0; i < screenshots.Length; i++)
            {
                if (ModSettings.GetScreenshot(i) != screenshots[i].GetImage())
                    ModSettings.SetScreenshot(i, screenshots[i].GetImage());
            }

            DialogResult = true;
            Close();
        }

        private bool FrostyImageButton_OnValidate(object sender, FileInfo fi, BitmapImage bimage)
        {
            FrostyImageButton btn = sender as FrostyImageButton;
            if (btn == iconImageButton)
            {
                if (bimage.PixelWidth > 128 || bimage.PixelHeight > 128)
                {
                    FrostyMessageBox.Show("Icon cannot be larger than 128x128");
                    return false;
                }
            }
            else
            {
                if (fi.Length > (5 * 1024 * 1024))
                {
                    FrostyMessageBox.Show("Screenshots cannot be larger than 5mb each");
                    return false;
                }
            }

            return true;
        }

        private void modCategoryComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (modCategoryComboBox.SelectedItem == null)
                return;
            if (modCategoryComboBox.SelectedItem.ToString() == "Custom")
            {
                modCategoryTextBox.Text = "";
                modCategoryTextBox.IsEnabled = true;
            }
            else
            {
                modCategoryTextBox.Text = modCategoryComboBox.SelectedItem.ToString();
                modCategoryTextBox.IsEnabled = false;
            }
        }
    }
}
