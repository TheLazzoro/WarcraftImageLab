using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Linq;
using WarcraftImageLab.ImageProcessing.Enums;

namespace WarcraftImageLab.Export
{
    public partial class ExportControl : UserControl
    {
        public event Action? OnExport;

        private Settings settings;
        private UserControl emptySettingsControl;
        private UserControl? currentFormatSettingsControl;

        public ExportControl()
        {
            InitializeComponent();

            emptySettingsControl = new UserControl();
            Grid.SetRow(emptySettingsControl, 4);
            Grid.SetColumn(emptySettingsControl, 2);
            gridGroupBox.Children.Add(emptySettingsControl);

            settings = Settings.Load();
            foreach (var imageFormat in Enum.GetNames<ImageFormatExportable>())
            {
                comboboxFormat.Items.Add(new ComboBoxItem
                {
                    Content = imageFormat,
                });
            }
            comboboxFormat.SelectedIndex = (int)settings.ImageFormat;
            checkBoxKeepFilename.IsChecked = settings.KeepFilename;
            textboxFilename.IsEnabled = !settings.KeepFilename;
        }

        private void EnableExportButton()
        {
            btnExportAll.IsEnabled = !string.IsNullOrEmpty(textblockOutputDir.Text);
        }

        private async void btnChooseOutput_Click(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null)
                return;

            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                AllowMultiple = false,
            });

            string? path = folders.FirstOrDefault()?.TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                textblockOutputDir.Text = path;
                EnableExportButton();
            }
        }

        private void comboboxFormat_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (comboboxFormat.SelectedIndex < 0)
                return;

            ImageFormatExportable format = (ImageFormatExportable)(comboboxFormat.SelectedIndex);
            settings.ImageFormat = format;
            textBlockExtension.Text = "." + format.ToString().ToLower();

            if (currentFormatSettingsControl != null)
            {
                currentFormatSettingsControl.IsVisible = false;
            }
            switch (format)
            {
                case ImageFormatExportable.JPG:
                    currentFormatSettingsControl = jpgControl;
                    break;
                case ImageFormatExportable.DDS:
                    currentFormatSettingsControl = ddsControl;
                    break;
                case ImageFormatExportable.BLP:
                    currentFormatSettingsControl = blpControl;
                    break;
                case ImageFormatExportable.WEBP:
                    currentFormatSettingsControl = webpControl;
                    break;
                default:
                    // PNG, TGA, BMP and TIFF have no settings.
                    currentFormatSettingsControl = emptySettingsControl;
                    break;
            }
            currentFormatSettingsControl.IsVisible = true;
        }

        private void checkBoxKeepFilename_Click(object? sender, RoutedEventArgs e)
        {
            settings.KeepFilename = checkBoxKeepFilename.IsChecked == true;
            textboxFilename.IsEnabled = !settings.KeepFilename;
        }

        private void btnExportAll_Click(object? sender, RoutedEventArgs e)
        {
            OnExport?.Invoke();
        }
    }
}
