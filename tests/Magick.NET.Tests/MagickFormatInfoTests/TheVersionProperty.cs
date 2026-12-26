// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickFormatInfoTests
{
    public class TheVersionProperty
    {
        [Fact]
        public void ShouldReturnTheVersion()
        {
            Assert.StartsWith("libpng ", MagickFormatInfo.Create(MagickFormat.Png)?.Version);
            Assert.Equal("version 87a", MagickFormatInfo.Create(MagickFormat.Gif87)?.Version);
        }

        [Fact]
        public void ShouldReturnNullWhenTheFormatHasNoVersion()
        {
            var info = MagickFormatInfo.Create(MagickFormat.Gif);

            Assert.NotNull(info);
            Assert.Null(info.Version);
        }
    }
}
