using BCnEncoder.Decoder;
using BCnEncoder.Shared;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SkiaSharp;
using Svg.Skia;
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using War3Net.Drawing.Blp;
using ImageFormat = WarcraftImageLab.ImageProcessing.Enums.ImageFormat;

namespace WarcraftImageLab.ImageProcessing.Read
{
    public static class Reader
    {
        private static readonly BcDecoder bcDecoder = new BcDecoder();

        public static Image<Rgba32> ReadImageFile(string fullPath)
        {
            string extension = fullPath.Split('.').Last().ToUpper();
            bool validFile = Enum.TryParse(extension, out ImageFormat format);
            if (!validFile)
            {
                throw new Exception($"Invalid image format '{extension}'");
            }

            switch (format)
            {
                case ImageFormat.JPG:
                case ImageFormat.JPEG:
                case ImageFormat.PNG:
                case ImageFormat.TGA:
                case ImageFormat.BMP:
                case ImageFormat.WEBP:
                case ImageFormat.TIFF:
                    return Image.Load<Rgba32>(fullPath);
                case ImageFormat.DDS:
                    return ReadDDS(fullPath);
                case ImageFormat.BLP:
                    return ReadBLP(fullPath);
                case ImageFormat.SVG:
                    return ReadSVG(fullPath);
                case ImageFormat.CR2:
                    return ReadCR2(fullPath);
                default:
                    throw new Exception($"Invalid image format '{extension}'");
            }
        }

        private static Image<Rgba32> ReadBLP(string filePath)
        {
            using BlpFile blpFile = new BlpFile(File.OpenRead(filePath));

            // The library does not determine what's BLP1 and BLP2 properly, so we pass the 'bgra' flag manually.
            // The returned bytes are laid out as BGRA.
            byte[] bytes = blpFile.GetPixels(0, out int width, out int height, blpFile._isBLP2); // 0 indicates first mipmap layer.

            return Image.LoadPixelData<Bgra32>(bytes, width, height).CloneAs<Rgba32>();
        }

        private static Image<Rgba32> ReadDDS(string filePath)
        {
            using FileStream fs = File.OpenRead(filePath);
            var pixels = bcDecoder.Decode2D(fs);

            var data = new ColorRgba32[pixels.Width * pixels.Height];
            pixels.Span.CopyTo(data);

            // ColorRgba32 has the same memory layout as Rgba32 (r, g, b, a bytes).
            ReadOnlySpan<Rgba32> span = MemoryMarshal.Cast<ColorRgba32, Rgba32>(data);
            return Image.LoadPixelData<Rgba32>(span, pixels.Width, pixels.Height);
        }

        private static Image<Rgba32> ReadCR2(string filePath)
        {
            using FileStream fs = File.OpenRead(filePath);
            using BinaryReader br = new BinaryReader(fs);

            // Start address is at offset 0x62, file size at 0x7A, orientation at 0x6E
            fs.Seek(0x62, SeekOrigin.Begin);
            uint jpgStartPosition = br.ReadUInt32();  // 62
            br.ReadUInt32();  // 66
            br.ReadUInt32();  // 6A
            uint orientation = br.ReadUInt32() & 0x000000FF; // 6E
            br.ReadUInt32();  // 72
            br.ReadUInt32();  // 76
            int fileSize = br.ReadInt32();  // 7A

            fs.Seek(jpgStartPosition, SeekOrigin.Begin);
            byte[] jpgData = br.ReadBytes(fileSize);

            Image<Rgba32> image = Image.Load<Rgba32>(jpgData);

            if (orientation == 8)
                image.Mutate(x => x.Rotate(RotateMode.Rotate270));
            else if (orientation == 6)
                image.Mutate(x => x.Rotate(RotateMode.Rotate90));

            return image;
        }

        private static Image<Rgba32> ReadSVG(string filePath)
        {
            using var svg = new SKSvg();
            SKPicture picture = svg.Load(filePath) ?? throw new Exception("Unable to read SVG file.");

            int width = (int)Math.Ceiling(picture.CullRect.Width);
            int height = (int)Math.Ceiling(picture.CullRect.Height);
            if (width <= 0 || height <= 0)
            {
                throw new Exception("SVG file has no size.");
            }

            var info = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            using var bitmap = new SKBitmap(info);
            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.Translate(-picture.CullRect.Left, -picture.CullRect.Top);
                canvas.DrawPicture(picture);
            }

            ReadOnlySpan<byte> source = bitmap.GetPixelSpan();
            int rowBytes = bitmap.RowBytes;
            byte[] data = new byte[width * height * 4];
            for (int y = 0; y < height; y++)
            {
                source.Slice(y * rowBytes, width * 4).CopyTo(data.AsSpan(y * width * 4));
            }
            return Image.LoadPixelData<Rgba32>(MemoryMarshal.Cast<byte, Rgba32>(data), width, height);
        }
    }
}
