// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MomentsTests
{
    public class TheCompositeMethod
    {
        [Fact]
        public void ShouldReturnTheMomentsOfTheCompositeChannel()
        {
            using var image = new MagickImage(Files.ImageMagickJPG);
            var moments = image.Moments().Composite();

            Assert.NotNull(moments);
            Assert.Equal(PixelChannel.Composite, moments.Channel);
            Assert.NotEqual(0.0, moments.HuInvariants(0));
        }
    }
}
