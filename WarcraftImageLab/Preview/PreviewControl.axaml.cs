using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using WarcraftImageLab.ImageProcessing;
using WarcraftImageLab.ImageProcessing.Read;
using Color = Avalonia.Media.Color;
using Point = Avalonia.Point;

namespace WarcraftImageLab.Preview
{
    public partial class PreviewControl : UserControl
    {
        private string? imageFilePath;
        private readonly IBrush? transparencyBrush;

        /// <summary>
        /// The processed image currently displayed, kept for the color picker.
        /// </summary>
        private Image<Rgba32>? currentImage;

        public PreviewControl()
        {
            InitializeComponent();
            transparencyBrush = rectBackground.Fill;
        }

        /// <summary>
        /// Updates the file path and loads the image.
        /// </summary>
        public void UpdateImage(string? fullPath)
        {
            imageFilePath = fullPath;
            ReloadImage();
        }

        /// <summary>
        /// Reloads the last selected image.
        /// </summary>
        public void ReloadImage()
        {
            textBlockError.IsVisible = false;
            if (string.IsNullOrEmpty(imageFilePath))
                return;

            try
            {
                Image<Rgba32> loaded = Reader.ReadImageFile(imageFilePath);
                Processor processor = new Processor(string.Empty, true);
                var list = processor.ApplyFilters(loaded);
                var processedImage = list[0].Image;
                if (!ReferenceEquals(loaded, processedImage))
                    loaded.Dispose();

                SetCurrentImage(processedImage);
                image.Source = BitmapConverter.ToAvaloniaBitmap(processedImage);

                textBlockResolution.Text = $"Resolution: {processedImage.Width}x{processedImage.Height}";
            }
            catch (Exception ex)
            {
                SetErrorMessage(ex.Message);
            }
        }

        public void SetErrorMessage(string errorMsg)
        {
            textBlockError.IsVisible = true;
            textBlockError.Text = "Error: " + errorMsg;
            image.Source = null;
            SetCurrentImage(null);
        }

        private void SetCurrentImage(Image<Rgba32>? newImage)
        {
            if (currentImage != null && !ReferenceEquals(currentImage, newImage))
            {
                currentImage.Dispose();
            }
            currentImage = newImage;
        }

        private Point GetImageCoordsAt(PointerEventArgs e)
        {
            if (currentImage != null && image.Bounds.Width > 0 && image.Bounds.Height > 0)
            {
                var controlSpacePosition = e.GetPosition(image);

                // Convert from control space to image space
                var x = Math.Floor(controlSpacePosition.X * (currentImage.Width / image.Bounds.Width));
                var y = Math.Floor(controlSpacePosition.Y * (currentImage.Height / image.Bounds.Height));

                return new Point(x, y);
            }
            return new Point(-1, -1);
        }

        private void image_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (currentImage == null)
                return;

            Point point = GetImageCoordsAt(e);
            int X = (int)point.X;
            int Y = (int)point.Y;
            if (X < 0 || Y < 0 || X >= currentImage.Width || Y >= currentImage.Height)
                return;

            Rgba32 pixel = currentImage[X, Y];
            Color color = Color.FromArgb(pixel.A, pixel.R, pixel.G, pixel.B);
            rectColor.Fill = new SolidColorBrush(color);
            textColor.Text = $"R:{pixel.R} G:{pixel.G} B:{pixel.B} A:{pixel.A}   #{pixel.A:X2}{pixel.R:X2}{pixel.G:X2}{pixel.B:X2}";
        }

        private void image_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            var size = e.NewSize;
            rectBackground.Width = size.Width;
            rectBackground.Height = size.Height;
        }

        private void checkBoxTransparency_Click(object? sender, RoutedEventArgs e)
        {
            if (checkBoxTransparency.IsChecked == true)
                rectBackground.Fill = transparencyBrush;
            else
                rectBackground.Fill = Brushes.Black;
        }
    }
}
