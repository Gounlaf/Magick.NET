// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickImageTests
{
    public class TheHasAlphaProperty
    {
        [Fact]
        public void ShouldMakeTheImageOpaqueWhenSetToTrue()
        {
            using var image = new MagickImage(Files.SnakewarePNG);
            Assert.False(image.IsOpaque);

            image.HasAlpha = false;
            image.HasAlpha = true;

            Assert.True(image.HasAlpha);
            Assert.True(image.IsOpaque);
        }
    }
}
