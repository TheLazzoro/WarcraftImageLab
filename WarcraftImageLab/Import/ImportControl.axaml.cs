using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace WarcraftImageLab.Import
{
    public partial class ImportControl : UserControl
    {
        public event Action? OnClickImportFile;
        public event Action? OnClickImportFolder;

        public ImportControl()
        {
            InitializeComponent();
        }

        private void btnImportFile_Click(object? sender, RoutedEventArgs e)
        {
            OnClickImportFile?.Invoke();
        }

        private void btnImportFolder_Click(object? sender, RoutedEventArgs e)
        {
            OnClickImportFolder?.Invoke();
        }
    }
}
