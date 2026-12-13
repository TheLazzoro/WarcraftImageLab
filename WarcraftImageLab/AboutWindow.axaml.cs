using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using System.Reflection;

namespace WarcraftImageLab
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();

            // Assembly.Location is empty in Native AOT builds, so read the attribute instead of the file.
            string? version = typeof(AboutWindow).Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;

            this.lblVersion.Text = "Version: " + version;
        }

        private void btnOK_Click(object? sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Escape)
                this.Close();
        }
    }
}
