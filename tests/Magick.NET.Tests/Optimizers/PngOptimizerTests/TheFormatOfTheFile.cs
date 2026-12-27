// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using ImageMagick;
using ImageMagick.ImageOptimizers;
using Xunit;

namespace Magick.NET.Tests;

public partial class PngOptimizerTests
{
    public class TheFormatOfTheFile
    {
        [Fact]
        public void ShouldNotCompressAnMngFile()
        {
            using var images = new MagickImageCollection
            {
                new MagickImage(MagickColors.Red, 20, 30),
                new MagickImage(MagickColors.Green, 20, 30),
                new MagickImage(MagickColors.Blue, 20, 30),
            };

            AssertNotCompressed(images.ToByteArray(MagickFormat.Mng));
        }

        [Fact]
        public void ShouldNotCompressAJngFile()
        {
            using var image = new MagickImage(Files.SnakewarePNG);
            var jng = image.ToByteArray(MagickFormat.Jng);
            var data = new byte[jng.Length + 100000];
            jng.CopyTo(data, 0);

            AssertNotCompressed(data);
        }

        [Theory]
        [InlineData(".png8")]
        [InlineData(".png24")]
        public void ShouldNotChangeTheAlphaChannelBecauseOfTheExtension(string extension)
        {
            using var input = new MagickImage(new MagickColor("#ff000080"), 20, 30);
            var png = input.ToByteArray(MagickFormat.Png);
            var data = new byte[png.Length + 1000];
            png.CopyTo(data, 0);

            using var tempFile = new TemporaryFile(extension);
            File.WriteAllBytes(tempFile.File.FullName, data);
            var optimizer = new PngOptimizer();

            Assert.True(optimizer.LosslessCompress(tempFile.File.FullName));

            using var image = new MagickImage(File.ReadAllBytes(tempFile.File.FullName));
            ColorAssert.Equal(new MagickColor("#ff000080"), image, 19, 29);
        }

        private static void AssertNotCompressed(byte[] data)
        {
            var optimizer = new PngOptimizer();
            using var stream = new MemoryStream();
            stream.Write(data, 0, data.Length);
            stream.Position = 0;

            Assert.False(optimizer.Compress(stream));
            Assert.False(optimizer.LosslessCompress(stream));
            Assert.Equal(data, stream.ToArray());

            using var tempFile = new TemporaryFile(data);

            Assert.False(optimizer.Compress(tempFile.File));
            Assert.False(optimizer.LosslessCompress(tempFile.File));
            Assert.Equal(data, File.ReadAllBytes(tempFile.File.FullName));
        }
    }
}
