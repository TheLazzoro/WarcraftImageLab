using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace WarcraftImageLab.ImageProcessing
{
    public class ProcessedImage
    {
        public Image<Rgba32> Image { get; }
        public string FileName { get; }

        public ProcessedImage(Image<Rgba32> image, string fileName)
        {
            Image = image;
            FileName = fileName;
        }
    }
}
