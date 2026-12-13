using Avalonia;
using Avalonia.Controls;
using System;

namespace WarcraftImageLab.CustomComponents
{
    /// <summary>
    /// WPF's Window.Width/Height include the window frame, while Avalonia's describe the client area.
    /// These helpers size windows by their outer frame so they match the WPF version (and its saved settings).
    /// </summary>
    internal static class WindowSize
    {
        // Frame size of a standard window on Windows 10/11 at 100% scaling, used until the real frame is known.
        private const double DefaultFrameWidth = 16;
        private const double DefaultFrameHeight = 39;

        public static void SetOuterSize(Window window, double width, double height)
        {
            window.Width = Math.Max(0, width - DefaultFrameWidth);
            window.Height = Math.Max(0, height - DefaultFrameHeight);

            void OnOpened(object? sender, EventArgs e)
            {
                window.Opened -= OnOpened;
                if (window.FrameSize is Size frame)
                {
                    double frameWidth = frame.Width - window.ClientSize.Width;
                    double frameHeight = frame.Height - window.ClientSize.Height;
                    window.Width = Math.Max(0, width - frameWidth);
                    window.Height = Math.Max(0, height - frameHeight);
                }
            }
            window.Opened += OnOpened;
        }

        public static Size GetOuterSize(Window window)
        {
            return window.FrameSize ?? window.ClientSize;
        }
    }
}
