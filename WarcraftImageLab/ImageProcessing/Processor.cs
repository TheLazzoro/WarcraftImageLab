using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Collections.Generic;

namespace WarcraftImageLab.ImageProcessing
{
    internal class Processor
    {
        private Settings settings;
        private bool isPreview;
        private string outputFileName;

        public Processor(string outputFileName, bool isPreview = false)
        {
            settings = Settings.Load();
            this.outputFileName = outputFileName;
            this.isPreview = isPreview;
        }

        /// <summary>
        /// Returns a list of images with the applied filters.
        /// Selecting multiple wc3 borders results in multiple images,
        /// hence it returns a list.
        /// </summary>
        public List<ProcessedImage> ApplyFilters(Image<Rgba32> image)
        {
            image = Resize(image);
            List<ProcessedImage> images = AddIconBorders(image);

            return images;
        }

        private Image<Rgba32> Resize(Image<Rgba32> source)
        {
            if (!settings.Resize)
            {
                return source;
            }

            int width = settings.WidthNew;
            int height = settings.HeightNew;
            return source.Clone(x => x.Resize(width, height));
        }

        private List<ProcessedImage> AddIconBorders(Image<Rgba32> source)
        {
            List<ProcessedImage> list = new List<ProcessedImage>();

            bool isNone = settings.BorderMode == BorderModeEnum.None;

            bool notClassicCompatible =
                settings.BorderMode == BorderModeEnum.Classic &&
                (source.Width != 64 ||
                source.Height != 64);

            bool notReforgedCompatible =
                settings.BorderMode == BorderModeEnum.Reforged &&
                (source.Width != 256 ||
                source.Height != 256);

            if (isNone || notClassicCompatible || notReforgedCompatible)
            {
                var processedImage = new ProcessedImage(source, outputFileName);
                list.Add(processedImage);
                return list;
            }

            WC3IconFactory processor = new WC3IconFactory(settings.BorderMode);

            if (settings.BorderBTN && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> sourceCopy = source.Clone();
                Image<Rgba32> border = processor.GetBorder(IconType.BTN);
                AddIconBorderStandard(sourceCopy, border, IconType.BTN);
                var processedImage = new ProcessedImage(sourceCopy, "BTN" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderPAS && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> sourceCopy = source.Clone();
                Image<Rgba32> border = processor.GetBorder(IconType.PAS);
                AddIconBorderStandard(sourceCopy, border, IconType.PAS);
                var processedImage = new ProcessedImage(sourceCopy, "PAS" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderATC && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> sourceCopy = source.Clone();
                Image<Rgba32> border = processor.GetBorder(IconType.ATC);
                AddIconBorderStandard(sourceCopy, border, IconType.ATC);
                var processedImage = new ProcessedImage(sourceCopy, "ATC" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderInfocard && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> border = processor.GetBorder(IconType.ATT);
                Image<Rgba32> result = AddIconBorderUPG(source, border);
                var processedImage = new ProcessedImage(result, "ATT" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderInfocardUpgrade && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> border = processor.GetBorder(IconType.UPG);
                Image<Rgba32> result = AddIconBorderUPG(source, border);
                var processedImage = new ProcessedImage(result, "UPG" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderDISBTN && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> sourceCopy = source.Clone();
                Image<Rgba32> border = processor.GetBorder(IconType.DISBTN);
                AddIconBorderStandard(sourceCopy, border, IconType.DISBTN);
                var processedImage = new ProcessedImage(sourceCopy, "DISBTN" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderDISPAS && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> sourceCopy = source.Clone();
                Image<Rgba32> border = processor.GetBorder(IconType.DISPAS);
                AddIconBorderStandard(sourceCopy, border, IconType.DISPAS);
                var processedImage = new ProcessedImage(sourceCopy, "DISPAS" + outputFileName);
                list.Add(processedImage);
            }
            if (settings.BorderDISATC && !(isPreview && list.Count > 0))
            {
                Image<Rgba32> sourceCopy = source.Clone();
                Image<Rgba32> border = processor.GetBorder(IconType.DISATC);
                AddIconBorderStandard(sourceCopy, border, IconType.DISATC);
                var processedImage = new ProcessedImage(sourceCopy, "DISATC" + outputFileName);
                list.Add(processedImage);
            }

            // Failsafe if no icon is selected
            if (list.Count == 0)
            {
                var processedImage = new ProcessedImage(source, outputFileName);
                list.Add(processedImage);
            }

            return list;
        }

        private void AddIconBorderStandard(Image<Rgba32> source, Image<Rgba32> border, IconType iconType)
        {
            int width = source.Width;
            int height = source.Height;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Rgba32 color = source[x, y];
                    byte redSource = color.R;
                    byte greenSource = color.G;
                    byte blueSource = color.B;

                    // Disabled icon color saturation reduction
                    if (settings.BorderMode == BorderModeEnum.Reforged && (iconType == IconType.DISBTN || iconType == IconType.DISPAS || iconType == IconType.DISATC))
                    {
                        int greyscale = (int)(redSource * 0.3 + greenSource * 0.59 + blueSource * 0.11);

                        int redDiff = greyscale - redSource;
                        int greenDiff = greyscale - greenSource;
                        int blueDiff = greyscale - blueSource;

                        // 55% greyscale
                        double redChange = redDiff * 0.55;
                        double greenChange = greenDiff * 0.55;
                        double blueChange = blueDiff * 0.55;

                        int redInt = greyscale - (int)redChange;
                        int greenInt = greyscale - (int)greenChange;
                        int blueInt = greyscale - (int)blueChange;

                        // Further desaturation towards white (5%)
                        redInt = redInt + (int)((255 - redInt) * 0.05);
                        greenInt = greenInt + (int)((255 - greenInt) * 0.05);
                        blueInt = blueInt + (int)((255 - blueInt) * 0.05);

                        redSource = (byte)redInt;
                        greenSource = (byte)greenInt;
                        blueSource = (byte)blueInt;
                    }

                    Rgba32 colorBorder = border[x, y];

                    byte redBorder = colorBorder.R;
                    byte greenBorder = colorBorder.G;
                    byte blueBorder = colorBorder.B;
                    byte alphaBorder = colorBorder.A;

                    if (alphaBorder != 0)
                    {
                        float alphaPercent = (float)alphaBorder / 255;

                        byte redBlended = (byte)((int)redSource * (1 - alphaPercent) + (redBorder * alphaPercent));
                        byte greenBlended = (byte)((int)greenSource * (1 - alphaPercent) + (greenBorder * alphaPercent));
                        byte blueBlended = (byte)((int)blueSource * (1 - alphaPercent) + (blueBorder * alphaPercent));

                        source[x, y] = new Rgba32(redBlended, greenBlended, blueBlended, 255);
                    }
                }
            }
        }

        private Image<Rgba32> AddIconBorderUPG(Image<Rgba32> original, Image<Rgba32> border)
        {
            int width = original.Width;
            int height = original.Height;
            Image<Rgba32> canvas = new Image<Rgba32>(width, height); // transparent

            using Image<Rgba32> source = ResizeToFitUPGBorder(original);

            int widthResized = source.Width;
            int heightResized = source.Height;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Rgba32 color = new Rgba32(0, 0, 0, 255);
                    if (x < widthResized && y < heightResized)
                    {
                        color = source[x, y];
                        canvas[x, y] = color;
                    }

                    byte redSource = color.R;
                    byte greenSource = color.G;
                    byte blueSource = color.B;

                    Rgba32 colorBorder = border[x, y];

                    byte redBorder = colorBorder.R;
                    byte greenBorder = colorBorder.G;
                    byte blueBorder = colorBorder.B;
                    byte alphaBorder = colorBorder.A;

                    // The outer transparent part of the actual applied border is red or (255,0,0), so we make that part fully transparent.
                    // However, there is an unknown error when displaying the final icon. The red color seems to go down to 217 in the corners and sides?
                    // This is compensated for here.
                    if (colorBorder.R > 216 && colorBorder.G == 0 && colorBorder.B == 0)
                    {
                        canvas[x, y] = new Rgba32(0, 0, 0, 0); // The border's red color becomes 100% transparent.
                    }
                    else if (alphaBorder != 0)
                    {
                        float alphaPercent = (float)alphaBorder / 255;

                        byte redBlended = (byte)((int)redSource * (1 - alphaPercent) + (redBorder * alphaPercent));
                        byte greenBlended = (byte)((int)greenSource * (1 - alphaPercent) + (greenBorder * alphaPercent));
                        byte blueBlended = (byte)((int)blueSource * (1 - alphaPercent) + (blueBorder * alphaPercent));

                        canvas[x, y] = new Rgba32(redBlended, greenBlended, blueBlended, 255);
                    }
                }
            }

            return canvas;
        }

        private Image<Rgba32> ResizeToFitUPGBorder(Image<Rgba32> image)
        {
            int size = settings.BorderMode == BorderModeEnum.Classic ? 56 : 222;
            return image.Clone(x => x.Resize(size, size));
        }
    }
}
