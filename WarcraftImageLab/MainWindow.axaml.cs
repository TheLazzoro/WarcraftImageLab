using Avalonia;
using WarcraftImageLab.CustomComponents;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using WarcraftImageLab.Model;

namespace WarcraftImageLab
{
    public partial class MainWindow : Window
    {
        private static MainWindow? instance;
        private Settings settings;

        public MainWindow()
        {
            InitializeComponent();
            instance = this;

            settings = Settings.Load();
            WindowStartupLocation = WindowStartupLocation.Manual;
            Position = new PixelPoint(settings.WindowX, settings.WindowY);
            WindowSize.SetOuterSize(this, settings.WindowWidth, settings.WindowHeight);

            AddHandler(DragDrop.DragOverEvent, Window_DragOver);
            AddHandler(DragDrop.DropEvent, Window_Drop);

            ChangeTab(TabMenuEnum.Import, btnTabImport);
        }

        /// <summary>
        /// The main window, used as owner for dialogs.
        /// </summary>
        public static MainWindow? GetMainWindow()
        {
            return instance;
        }

        private void btnTabImport_Click(object? sender, RoutedEventArgs e)
        {
            ChangeTab(TabMenuEnum.Import, btnTabImport);
        }

        private void btnTabFilters_Click(object? sender, RoutedEventArgs e)
        {
            ChangeTab(TabMenuEnum.Filters, btnTabFilters);
        }

        private void btnTabExport_Click(object? sender, RoutedEventArgs e)
        {
            ChangeTab(TabMenuEnum.Export, btnTabExport);
        }

        private void btnAbout_Click(object? sender, RoutedEventArgs e)
        {
            AboutWindow aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog(this);
        }

        private void ChangeTab(TabMenuEnum tab, Button selected)
        {
            mainControl.ChangeTab(tab);

            foreach (Button button in new[] { btnTabImport, btnTabFilters, btnTabExport })
            {
                bool isSelected = button == selected;
                button.Classes.Set("orange", isSelected);
                button.Classes.Set("menu", !isSelected);
            }
        }

        private void Window_DragOver(object? sender, DragEventArgs e)
        {
            e.DragEffects = e.DataTransfer.Contains(DataFormat.File) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void Window_Drop(object? sender, DragEventArgs e)
        {
            var items = e.DataTransfer.TryGetFiles();
            if (items == null)
                return;

            foreach (IStorageItem item in items)
            {
                string? path = item.TryGetLocalPath();
                if (path != null)
                {
                    mainControl.AddFileSystemEntry(path);
                }
            }
        }

        private void Window_Closing(object? sender, WindowClosingEventArgs e)
        {
            settings.WindowX = Position.X;
            settings.WindowY = Position.Y;
            Size outerSize = WindowSize.GetOuterSize(this);
            settings.WindowWidth = (int)outerSize.Width;
            settings.WindowHeight = (int)outerSize.Height;
            Settings.Save();
        }
    }
}
