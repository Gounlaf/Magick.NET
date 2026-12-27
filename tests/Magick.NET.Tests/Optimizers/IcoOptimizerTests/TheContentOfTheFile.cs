// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using ImageMagick;
using ImageMagick.ImageOptimizers;
using Xunit;

#if Q8
using QuantumType = System.Byte;
#elif Q16
using QuantumType = System.UInt16;
#elif Q16HDRI
using QuantumType = System.Single;
#else
#error Not implemented!
#endif

namespace Magick.NET.Tests;

public partial class IcoOptimizerTests
{
    public class TheContentOfTheFile
    {
        [Fact]
        public void ShouldUseTheSameLimitForAStreamAndAFile()
        {
            var data = CreateIcon(CreateEntry(256, MagickColors.Red));

            Assert.Equal(CompressFile(data, lossless: true), CompressStream(data, lossless: true));
        }

        [Theory]
        [InlineData(256, 32)]
        [InlineData(128, 16)]
        public void ShouldKeepAllTheImagesOfAnIconWithPngEntries(int firstSize, int secondSize)
        {
            var data = CreateIcon(CreateEntry((uint)firstSize, MagickColors.Red), CreateEntry((uint)secondSize, MagickColors.Red));

            foreach (var result in new[] { CompressFile(data, lossless: false), CompressStream(data, lossless: false) })
            {
                using var images = new MagickImageCollection(result, MagickFormat.Ico);
                Assert.Equal(2, images.Count);
                Assert.Equal((uint)firstSize, images[0].Width);
                Assert.Equal((uint)secondSize, images[1].Width);
            }
        }

        [Theory]
        [InlineData(16, 16)]
        [InlineData(300, 200)]
        public void ShouldKeepThePartialTransparencyOfAnImageWithAColormap(int width, int height)
        {
            var color = new MagickColor("#ff000080");
            using var input = new MagickImage(color, (uint)width, (uint)height);
            var data = CreateIcon(input.ToByteArray(MagickFormat.Png));

            foreach (var result in new[] { CompressFile(data, lossless: true), CompressStream(data, lossless: true) })
            {
                using var image = new MagickImage(result, MagickFormat.Ico);
                ColorAssert.Equal(color, image, 15, 15);
            }
        }

        [Fact]
        public void ShouldNotCompressACursor()
        {
            var data = CreateIcon(2, CreateEntry(32, MagickColors.Red), CreateEntry(16, MagickColors.Red));

            AssertNotCompressed(data);
        }

        [Fact]
        public void ShouldNotCompressAnIconWithAnImageThatIsFullyTransparent()
        {
            var data = CreateIcon(CreateEntry(16, MagickColors.Red), CreateBitmapWithoutAlpha(16));

            AssertNotCompressed(data);
        }

        private static void AssertNotCompressed(byte[] data)
        {
            using var tempFile = new TemporaryFile(data);
            using var stream = new MemoryStream();
            stream.Write(data, 0, data.Length);
            stream.Position = 0;
            var optimizer = new IcoOptimizer();

            Assert.False(optimizer.Compress(tempFile.File));
            Assert.False(optimizer.LosslessCompress(tempFile.File));
            Assert.Equal(data, File.ReadAllBytes(tempFile.File.FullName));

            Assert.False(optimizer.Compress(stream));
            Assert.False(optimizer.LosslessCompress(stream));
            Assert.Equal(data, stream.ToArray());
        }

        private static byte[] CompressFile(byte[] data, bool lossless)
        {
            using var tempFile = new TemporaryFile(data);
            var optimizer = new IcoOptimizer();

            Assert.True(lossless ? optimizer.LosslessCompress(tempFile.File) : optimizer.Compress(tempFile.File));

            return File.ReadAllBytes(tempFile.File.FullName);
        }

        private static byte[] CompressStream(byte[] data, bool lossless)
        {
            using var stream = new MemoryStream();
            stream.Write(data, 0, data.Length);
            stream.Position = 0;
            var optimizer = new IcoOptimizer();

            Assert.True(lossless ? optimizer.LosslessCompress(stream) : optimizer.Compress(stream));

            return stream.ToArray();
        }

        private static byte[] CreateEntry(uint size, IMagickColor<QuantumType> color)
        {
            using var image = new MagickImage(color, size, size);
            return image.ToByteArray(MagickFormat.Png32);
        }

        private static byte[] CreateBitmapWithoutAlpha(int size)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(40);
            writer.Write(size);
            writer.Write(2 * size);
            writer.Write((short)1);
            writer.Write((short)32);
            writer.Write(new byte[24]);
            for (var i = 0; i < size * size; i++)
                writer.Write(0x00ff0000);

            writer.Write(new byte[(size + 31) / 32 * 4 * size]);
            writer.Flush();

            return stream.ToArray();
        }

        private static byte[] CreateIcon(params byte[][] entries)
            => CreateIcon(1, entries);

        private static byte[] CreateIcon(short type, params byte[][] entries)
        {
            // Unused bytes before the first entry make sure that the optimized file is smaller.
            var offset = 500000;

            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write((short)0);
            writer.Write(type);
            writer.Write((short)entries.Length);
            foreach (var entry in entries)
            {
                writer.Write(0);
                writer.Write((short)1);
                writer.Write((short)32);
                writer.Write(entry.Length);
                writer.Write(offset);
                offset += entry.Length;
            }

            writer.Write(new byte[500000 - (int)stream.Position]);
            foreach (var entry in entries)
                writer.Write(entry);

            writer.Flush();
            return stream.ToArray();
        }
    }
}
