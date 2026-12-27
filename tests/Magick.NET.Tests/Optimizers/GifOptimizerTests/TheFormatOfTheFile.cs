// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using ImageMagick;
using ImageMagick.ImageOptimizers;
using Xunit;

namespace Magick.NET.Tests;

public partial class GifOptimizerTests
{
    public class TheFormatOfTheFile
    {
        [Fact]
        public void ShouldNotRemoveTheTransparencyBecauseOfTheExtension()
        {
            using var input = new MagickImage(MagickColors.Transparent, 20, 30);
            var gif = input.ToByteArray(MagickFormat.Gif);
            var data = new byte[gif.Length + 1000];
            gif.CopyTo(data, 0);

            using var tempFile = new TemporaryFile(".gif87");
            File.WriteAllBytes(tempFile.File.FullName, data);
            var optimizer = new GifOptimizer();

            Assert.True(optimizer.LosslessCompress(tempFile.File.FullName));

            using var image = new MagickImage(File.ReadAllBytes(tempFile.File.FullName));
            Assert.False(image.IsOpaque);
        }
    }
}
