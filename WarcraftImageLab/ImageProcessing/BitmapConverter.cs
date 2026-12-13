using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Runtime.InteropServices;

namespace WarcraftImageLab.ImageProcessing
{
    internal static class BitmapConverter
    {
        /// <summary>
        /// Copies an ImageSharp image into an Avalonia bitmap that can be displayed in the UI.
        /// </summary>
        internal static unsafe WriteableBitmap ToAvaloniaBitmap(Image<Rgba32> image)
        {
            var bitmap = new WriteableBitmap(
                new PixelSize(image.Width, image.Height),
                new Vector(96, 96),
                PixelFormat.Rgba8888,
                AlphaFormat.Unpremul);

            using (ILockedFramebuffer framebuffer = bitmap.Lock())
            {
                IntPtr address = framebuffer.Address;
                int rowBytes = framebuffer.RowBytes;
                image.ProcessPixelRows(accessor =>
                {
                    for (int y = 0; y < accessor.Height; y++)
                    {
                        Span<byte> source = MemoryMarshal.AsBytes(accessor.GetRowSpan(y));
                        var destination = new Span<byte>((byte*)address + (y * rowBytes), source.Length);
                        source.CopyTo(destination);
                    }
                });
            }

            return bitmap;
        }
    }
}
