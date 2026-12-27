// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickImageTests
{
    public class TheFrameMethod
    {
        public class WithWidthAndHeight
        {
            [Fact]
            public void ShouldThrowExceptionWhenFrameIsLessThanImageSize()
            {
                using var image = new MagickImage(Files.MagickNETIconPNG);
                var exception = Assert.Throws<MagickOptionErrorException>(() => { image.Frame(6, 6, 7, 7); });

                ExceptionAssert.Contains("frame is less than image size", exception);
            }

            [Fact]
            public void ShouldFrameTheImage()
            {
                var frameSize = 100U;

                using var image = new MagickImage(Files.MagickNETIconPNG);
                var expectedWidth = frameSize + image.Width + frameSize;
                var expectedHeight = frameSize + image.Height + frameSize;

                image.Frame(frameSize, frameSize);
                Assert.Equal(expectedWidth, image.Width);
                Assert.Equal(expectedHeight, image.Height);
            }
        }

        public class WithWidthAndHeightAndBevel
        {
            [Fact]
            public void ShouldNotMakeImageLarger()
            {
                var frameSize = 100U;

                using var image = new MagickImage(Files.MagickNETIconPNG);
                var expectedWidth = frameSize + image.Width + frameSize;
                var expectedHeight = frameSize + image.Height + frameSize;

                image.Frame(frameSize, frameSize, 6, 6);
                Assert.Equal(expectedWidth, image.Width);
                Assert.Equal(expectedHeight, image.Height);
            }

            [Fact]
            public void ShouldUseTheSpecifiedBevels()
            {
                using var image = new MagickImage(MagickColors.White, 10, 10);
                image.MatteColor = MagickColors.Purple;

                image.Frame(20, 20, 2, 8);

                ColorAssert.NotEqual(MagickColors.Purple, image, 5, 25);
                ColorAssert.Equal(MagickColors.Purple, image, 14, 25);
            }
        }
    }
}
