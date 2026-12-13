using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WarcraftImageLab.Dialogs;
using WarcraftImageLab.Export;
using WarcraftImageLab.Filters;
using WarcraftImageLab.Import;
using WarcraftImageLab.Model;

namespace WarcraftImageLab.Content
{
    public partial class MainControl : UserControl
    {
        private MainControlViewModel viewModel;

        private ImportControl importControl;
        private FiltersControl filtersControl;
        private ExportControl exportControl;

        private UserControl? currentTab;

        public MainControl()
        {
            InitializeComponent();

            viewModel = new MainControlViewModel();
            listViewFiles.ItemsSource = viewModel.FileItems;

            importControl = new();
            filtersControl = new();
            exportControl = new();

            Grid.SetColumn(importControl, 0);
            Grid.SetColumn(filtersControl, 0);
            Grid.SetColumn(exportControl, 0);
            Grid.SetRow(importControl, 0);
            Grid.SetRow(filtersControl, 0);
            Grid.SetRow(exportControl, 0);
            ChangeTab(TabMenuEnum.Import);

            importControl.OnClickImportFile += ImportControl_OnClickImportFile;
            importControl.OnClickImportFolder += ImportControl_OnClickImportFolder;
            filtersControl.OnFiltersChanged += FiltersControl_OnFiltersChanged;
            exportControl.OnExport += ExportControl_OnExport;
            viewModel.FileItems.CollectionChanged += FileItems_CollectionChanged;
        }

        public void ChangeTab(TabMenuEnum tabToShow)
        {
            if (currentTab != null)
            {
                grid.Children.Remove(currentTab);
            }

            UserControl control;
            switch (tabToShow)
            {
                case TabMenuEnum.Import:
                    control = importControl;
                    break;
                case TabMenuEnum.Filters:
                    control = filtersControl;
                    break;
                case TabMenuEnum.Export:
                    control = exportControl;
                    break;
                default:
                    control = importControl;
                    break;
            }

            grid.Children.Add(control);
            currentTab = control;
        }

        public void AddFileSystemEntry(string fullPath)
        {
            if (Directory.Exists(fullPath))
            {
                string[] files = Directory.GetFiles(fullPath, "*.*", SearchOption.AllDirectories);
                viewModel.AddFilesToList(files);
            }
            else
            {
                viewModel.AddFileToList(fullPath);
            }
        }

        private IStorageProvider StorageProvider => TopLevel.GetTopLevel(this)!.StorageProvider;

        private async void ImportControl_OnClickImportFile()
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                AllowMultiple = false,
            });

            string? selectedFileName = files.FirstOrDefault()?.TryGetLocalPath();
            if (selectedFileName != null)
            {
                viewModel.AddFileToList(selectedFileName);
            }
        }

        private async void ImportControl_OnClickImportFolder()
        {
            var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                AllowMultiple = false,
            });

            string? directory = folders.FirstOrDefault()?.TryGetLocalPath();
            if (string.IsNullOrWhiteSpace(directory))
                return;

            SearchOption searchOption = importControl.checkBoxSubfolders.IsChecked == true
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

            string[] files = Directory.GetFiles(directory, "*.*", searchOption);
            viewModel.AddFilesToList(files);
        }

        private void FiltersControl_OnFiltersChanged()
        {
            previewControl.ReloadImage();
        }

        private void FileItems_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            textBlockItemCount.Text = "Items: " + viewModel.FileItems.Count;
        }

        private async void btnClearList_Click(object? sender, RoutedEventArgs e)
        {
            DialogWindow dialog = new DialogWindow("Confirm", "Are you sure you want to clear the list?");
            bool ok = await dialog.ShowDialog<bool>(MainWindow.GetMainWindow()!);
            if (ok)
            {
                viewModel.FileItems.Clear();
            }
        }

        private bool suppressSelection = false;
        private void listViewFiles_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (suppressSelection)
                return;

            int index = listViewFiles.SelectedIndex;
            if (viewModel.FileItems.Count == 0 || index < 0)
            {
                return;
            }

            FileItem item = viewModel.FileItems[index];
            try
            {
                previewControl.UpdateImage(item.FullPath);
            }
            catch (Exception ex)
            {
                previewControl.SetErrorMessage(ex.Message);
            }
        }

        private Task ShowExportWindow(string[] files)
        {
            string outputFileName = exportControl.textboxFilename.Text ?? string.Empty;
            string outputDir = exportControl.textblockOutputDir.Text ?? string.Empty;

            ExportWindow exportWindow = new ExportWindow(outputFileName, outputDir, files);
            return exportWindow.ShowDialog(MainWindow.GetMainWindow()!);
        }

        private void ExportControl_OnExport()
        {
            string[] files = viewModel.FileItems.Select(f => f.FullPath).ToArray();
            ShowExportWindow(files);
        }

        private void SelectNearestItemAt(int index)
        {
            // Select next item after removal
            int count = viewModel.FileItems.Count;
            if (count == 0)
            {
                return;
            }

            if (count > index)
            {
                listViewFiles.SelectedIndex = index;
            }
            else
            {
                listViewFiles.SelectedIndex = index - 1;
            }
        }

        private void listViewFiles_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                if (listViewFiles.SelectedItem == null)
                    return;

                suppressSelection = true;

                int index = listViewFiles.SelectedIndex;
                List<FileItem> itemsToRemove = listViewFiles.SelectedItems!.OfType<FileItem>().ToList();
                for (int i = 0; i < itemsToRemove.Count; i++)
                {
                    index = viewModel.FileItems.IndexOf(itemsToRemove[i]);
                    viewModel.RemoveFileAt(index);
                }

                suppressSelection = false;
                SelectNearestItemAt(index);
            }
        }

        private void menuExport_Click(object? sender, RoutedEventArgs e)
        {
            int index = listViewFiles.SelectedIndex;
            if (index < 0)
                return;

            var item = viewModel.FileItems[index];
            ShowExportWindow(new string[] { item.FullPath });
        }

        private void menuOpenFileLocation_Click(object? sender, RoutedEventArgs e)
        {
            int index = listViewFiles.SelectedIndex;
            if (index < 0)
                return;

            var item = viewModel.FileItems[index];
            string filePath = item.FullPath;
            if (File.Exists(filePath))
            {
                Process.Start("explorer.exe", "/select, \"" + filePath + "\"");
            }
        }

        private void menuRemoveItem_Click(object? sender, RoutedEventArgs e)
        {
            int index = listViewFiles.SelectedIndex;
            if (index < 0)
                return;

            viewModel.RemoveFileAt(index);
            SelectNearestItemAt(index);
        }

        private void listViewFiles_ContextMenuOpening(object? sender, CancelEventArgs e)
        {
            bool hasSelection = listViewFiles.SelectedItem != null;
            menuExport.IsEnabled = hasSelection;
            menuOpenFileLocation.IsEnabled = hasSelection;
            menuRemoveItem.IsEnabled = hasSelection;

            if (string.IsNullOrEmpty(exportControl.textblockOutputDir.Text))
            {
                menuExport.IsEnabled = false;
            }
        }
    }
}
