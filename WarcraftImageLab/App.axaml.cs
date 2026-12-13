using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using System;
using System.IO;
using System.Runtime.InteropServices;
using WarcraftImageLab.Dialogs;

namespace WarcraftImageLab
{
    public partial class App : Application
    {
        private bool isHandlingError;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
                Dispatcher.UIThread.UnhandledException += (sender, e) => OnUnhandledException(desktop, e);
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void OnUnhandledException(IClassicDesktopStyleApplicationLifetime desktop, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            if (isHandlingError)
                return;
            isHandlingError = true;

            if (OperatingSystem.IsWindows())
                MessageBeep(MB_ICONHAND);

            try
            {
                string errorDir = Path.Combine(Directory.GetCurrentDirectory(), "errors");
                Directory.CreateDirectory(errorDir);
                File.WriteAllText(Path.Combine(errorDir, "Error_" + DateTime.Now.ToString("yyyy-MM-dd HH.mm.ss") + ".txt"), e.Exception.ToString());
            }
            catch (Exception)
            {
                // Failing to write the log must not prevent the error from being shown.
            }

            MessageWindow window = new MessageWindow("Error", e.Exception.Message + "\n\nError log saved.");
            window.Closed += (_, _) => desktop.Shutdown();

            MainWindow? owner = MainWindow.GetMainWindow();
            if (owner != null && owner.IsVisible)
                window.ShowDialog(owner);
            else
                window.Show();
        }

        private const uint MB_ICONHAND = 0x10;

        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool MessageBeep(uint uType);
    }
}
