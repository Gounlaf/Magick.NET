// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickImageTests
{
    public class TheColormapSizeProperty
    {
        [Fact]
        public void ShouldReturnTheSizeOfTheColormap()
        {
            using var image = new MagickImage(Files.Builtin.Logo);

            Assert.Equal(256, image.ColormapSize);
        }

        [Fact]
        public void ShouldChangeTheSizeOfTheColormap()
        {
            using var image = new MagickImage(Files.Builtin.Logo);
            image.ColormapSize = 128;

            Assert.Equal(128, image.ColormapSize);
        }

        [Fact]
        public void ShouldNotChangeTheImageWhenTheValueIsFromAnImageWithoutColormap()
        {
            using var source = new MagickImage(MagickColors.Red, 2, 3);
            using var image = new MagickImage(Files.Builtin.Logo);

            Assert.Equal(-1, source.ColormapSize);
            image.ColormapSize = source.ColormapSize;

            Assert.Equal(256, image.ColormapSize);
        }
    }
}
