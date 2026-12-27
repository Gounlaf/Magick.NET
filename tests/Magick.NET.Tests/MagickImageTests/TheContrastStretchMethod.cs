// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickImageTests
{
    public class TheContrastStretchMethod
    {
        [Fact]
        public void ShouldImproveTheContrast()
        {
            using var image = new MagickImage(Files.Builtin.Wizard);
            image.ContrastStretch(new Percentage(50), new Percentage(80));
            image.Alpha(AlphaAction.Opaque);

            ColorAssert.Equal(MagickColors.Black, image, 160, 300);
            ColorAssert.Equal(MagickColors.Red, image, 325, 175);
        }

        [Fact]
        public void ShouldImproveTheContrastForTheSpecifiedChannels()
        {
            using var image = new MagickImage(Files.Builtin.Wizard);
            image.ContrastStretch(new Percentage(50), new Percentage(80), Channels.Red);
            image.Alpha(AlphaAction.Opaque);

            ColorAssert.Equal(new MagickColor("#005bc9ff"), image, 160, 300);
            ColorAssert.Equal(new MagickColor("#fffcdcff"), image, 325, 175);
        }

        [Fact]
        public void ShouldUseTheBlackPointAndTheWhitePoint()
        {
            using var image = new MagickImage("gradient:black-white", 3, 100);
            image.ContrastStretch(new Percentage(10), new Percentage(30));

            ColorAssert.Equal(MagickColors.Black, image, 1, 5);
            ColorAssert.NotEqual(MagickColors.Black, image, 1, 15);
            ColorAssert.NotEqual(MagickColors.White, image, 1, 65);
            ColorAssert.Equal(MagickColors.White, image, 1, 75);
        }
    }
}
