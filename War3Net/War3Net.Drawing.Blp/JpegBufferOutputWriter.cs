using System;
using JpegLibrary;

namespace War3Net.Drawing.Blp
{
    /// <summary>
    /// Writes decoded 8x8 JPEG blocks into an interleaved 8-bit buffer, one byte per component,
    /// without applying any color conversion.
    /// </summary>
    internal sealed class JpegBufferOutputWriter : JpegBlockOutputWriter
    {
        private readonly int _width;
        private readonly int _height;
        private readonly int _componentCount;
        private readonly byte[] _output;

        public JpegBufferOutputWriter(int width, int height, int componentCount, byte[] output)
        {
            if (output.Length < width * height * componentCount)
            {
                throw new ArgumentException("Output buffer is too small.", nameof(output));
            }

            _width = width;
            _height = height;
            _componentCount = componentCount;
            _output = output;
        }

        public override void WriteBlock(ref short blockRef, int componentIndex, int x, int y)
        {
            if (x >= _width || y >= _height)
            {
                return;
            }

            var block = System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan(ref blockRef, 64);
            var writeWidth = Math.Min(_width - x, 8);
            var writeHeight = Math.Min(_height - y, 8);

            for (var blockY = 0; blockY < writeHeight; blockY++)
            {
                var rowStart = (((y + blockY) * _width) + x) * _componentCount + componentIndex;
                for (var blockX = 0; blockX < writeWidth; blockX++)
                {
                    _output[rowStart + (blockX * _componentCount)] = (byte)Math.Clamp(block[(blockY * 8) + blockX], (short)0, (short)255);
                }
            }
        }
    }
}
