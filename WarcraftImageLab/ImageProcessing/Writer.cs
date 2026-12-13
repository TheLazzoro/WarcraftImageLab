using BCnEncoder.Encoder;
using BCnEncoder.Shared;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Tga;
using SixLabors.ImageSharp.Formats.Tiff;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using WarcraftImageLab.ImageProcessing.Enums;
using WarcraftImageLab.ImageProcessing.Read;

namespace WarcraftImageLab.ImageProcessing
{
    public class Writer
    {
        public int progress { get; private set; } = 0;
        public event Action<string, string>? OnError;
        public event Action<string>? OnFileConverted;
        public event Action? OnComplete;

        private Settings settings;
        private string outputFileName;
        private string outputDir;
        private string[] files;
        private bool keepFilenames;
        private volatile bool cancel;

        private BcEncoder bcEncoder;

        /// <param name="outputFileName">File name. Not full output path.</param>
        /// <param name="files"></param>
        public Writer(string outputFileName, string outputDir, string[] files)
        {
            this.outputFileName = outputFileName;
            this.files = files;
            this.outputDir = outputDir;

            settings = Settings.Load();
            keepFilenames = settings.KeepFilename;

            #region DDS encoder
            bcEncoder = new BcEncoder();
            bcEncoder.Options.IsParallel = true;
            bcEncoder.OutputOptions.GenerateMipMaps = settings.GenerateMipmapsDDS;
            bcEncoder.OutputOptions.FileFormat = OutputFileFormat.Dds;

            bcEncoder.OutputOptions.Format = settings.CompressionDDS switch
            {
                CompressionDDS.BC1 => CompressionFormat.Bc1,
                CompressionDDS.BC1a => CompressionFormat.Bc1WithAlpha,
                CompressionDDS.BC2 => CompressionFormat.Bc2,
                CompressionDDS.BC3 => CompressionFormat.Bc3,
                _ => CompressionFormat.Bc1,
            };

            bcEncoder.OutputOptions.Quality = settings.QualityDDS switch
            {
                QualityDDS.Fastest => CompressionQuality.Fast,
                QualityDDS.Balanced => CompressionQuality.Balanced,
                QualityDDS.Highest => CompressionQuality.BestQuality,
                _ => CompressionQuality.Balanced,
            };
            #endregion
        }

        public void Cancel()
        {
            cancel = true;
        }

        public void Write()
        {
            string extension = "." + settings.ImageFormat.ToString().ToLower();
            for (int i = 0; i < files.Length; i++)
            {
                if (cancel)
                    break;

                string fullPath = files[i];
                string outputFileName = this.outputFileName;
                if (keepFilenames)
                {
                    outputFileName = Path.GetFileNameWithoutExtension(fullPath);
                }

                try
                {
                    using Image<Rgba32> image = Reader.ReadImageFile(fullPath);
                    Processor processor = new Processor(outputFileName);
                    var processedImages = processor.ApplyFilters(image);
                    for (int j = 0; j < processedImages.Count; j++)
                    {
                        var processedImage = processedImages[j];
                        Image<Rgba32> imageToSave = processedImage.Image;
                        string fileName;
                        if (keepFilenames || files.Length == 1)
                            fileName = processedImage.FileName;
                        else
                            fileName = processedImage.FileName + progress;

                        string outputPath = Path.Combine(outputDir, fileName) + extension;

                        if (File.Exists(outputPath))
                        {
                            OnError?.Invoke(outputPath, "File already exists.");
                            continue;
                        }

                        switch (settings.ImageFormat)
                        {
                            case ImageFormatExportable.JPG:
                                WriteJPG(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.PNG:
                                WritePng(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.DDS:
                                WriteDds(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.BLP:
                                WriteBLP(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.TGA:
                                WriteTga(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.BMP:
                                WriteBmp(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.WEBP:
                                WriteWebP(imageToSave, outputPath);
                                break;
                            case ImageFormatExportable.TIFF:
                                WriteTiff(imageToSave, outputPath);
                                break;
                        }

                        OnFileConverted?.Invoke(fullPath);
                    }
                }
                catch (Exception ex)
                {
                    OnError?.Invoke(fullPath, ex.Message);
                }

                progress++;
            }

            OnComplete?.Invoke();
        }

        private void WriteJPG(Image<Rgba32> image, string outputPath)
        {
            image.SaveAsJpeg(outputPath, new JpegEncoder { Quality = Math.Clamp(settings.QualityJPG, 1, 100) });
        }

        private void WritePng(Image<Rgba32> image, string outputPath)
        {
            image.SaveAsPng(outputPath, new PngEncoder());
        }

        private void WriteBmp(Image<Rgba32> image, string outputPath)
        {
            image.SaveAsBmp(outputPath, new BmpEncoder
            {
                BitsPerPixel = BmpBitsPerPixel.Pixel32,
                SupportTransparency = true,
            });
        }

        private void WriteTiff(Image<Rgba32> image, string outputPath)
        {
            image.SaveAsTiff(outputPath, new TiffEncoder());
        }

        private void WriteTga(Image<Rgba32> image, string outputPath)
        {
            image.SaveAsTga(outputPath, new TgaEncoder
            {
                Compression = TgaCompression.None,
                BitsPerPixel = TgaBitsPerPixel.Pixel32,
            });
        }

        private void WriteDds(Image<Rgba32> image, string outputPath)
        {
            byte[] pixels = new byte[image.Width * image.Height * 4];
            image.CopyPixelDataTo(MemoryMarshal.Cast<byte, Rgba32>(pixels));

            using FileStream fs = File.Create(outputPath);
            bcEncoder.EncodeToStream(pixels, image.Width, image.Height, PixelFormat.Rgba32, fs);
        }

        private void WriteWebP(Image<Rgba32> image, string outputPath)
        {
            image.SaveAsWebp(outputPath, new WebpEncoder
            {
                FileFormat = WebpFileFormatType.Lossy,
                Quality = Math.Clamp(settings.QualityWebP, 0, 100),
            });
        }

        /// <summary>
        /// BLP files are written with BLPLAB's command line tool.
        /// The image is first saved as a temporary TGA file, which is then converted.
        /// </summary>
        private void WriteBLP(Image<Rgba32> image, string outputPath)
        {
            string tmpPath = Path.Combine(Path.GetTempPath(), $"WarcraftImageLab_{Guid.NewGuid():N}.tga");
            try
            {
                WriteTga(image, tmpPath);

                string blpPath = Path.Combine(AppContext.BaseDirectory, "Resources", "BLPLAB", "blplabcl.exe");

                int type = (int)settings.BlpType;
                int q = settings.BlpType == BlpType.Compressed ? settings.BlpQuality : settings.BlpPalettedColors;
                int mm = settings.BlpMipmapCount;
                string opt1 = string.Empty;
                string opt2 = string.Empty;
                if (
                    (settings.BlpType == BlpType.Compressed && settings.BlpMergeHeaders) ||
                    (settings.BlpType == BlpType.Paletted && settings.BlpCompressPalette)
                    )
                {
                    opt1 = "-opt1";
                }
                if (
                    (settings.BlpType == BlpType.Compressed && settings.BlpProgressiveEncoding) ||
                    (settings.BlpType == BlpType.Paletted && settings.BlpErrorDiffusion)
                    )
                {
                    opt2 = "-opt2";
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    FileName = blpPath,
                    Arguments = $"\"{tmpPath}\" \"{outputPath}\" -type{type} -q{q} -mm{mm} {opt1} {opt2}",
                };

                using Process p = Process.Start(startInfo) ?? throw new Exception("Unable to start BLPLAB.");
                p.WaitForExit();
            }
            finally
            {
                if (File.Exists(tmpPath))
                    File.Delete(tmpPath);
            }
        }
    }
}
