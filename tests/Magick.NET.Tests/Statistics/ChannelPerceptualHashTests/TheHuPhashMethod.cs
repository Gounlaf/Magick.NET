// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class ChannelPerceptualHashTests
{
    public class TheHclpHuPhashMethod
    {
        [Fact]
        public void ShouldThrowExceptionForInvalidIndex()
        {
            using var image = new MagickImage(Files.ImageMagickJPG);
            var phash = image.PerceptualHash();

            Assert.NotNull(phash);

            var channel = phash.GetChannel(PixelChannel.Red);

            Assert.NotNull(channel);
            Assert.Throws<ArgumentOutOfRangeException>(() => channel.HuPhash(ColorSpace.HCLp, 7));
        }

        [Theory]
        [InlineData("02710", 10000)]
        [InlineData("22710", 1000)]
        [InlineData("c2710", 0.01)]
        [InlineData("e2710", 0.001)]
        [InlineData("f2710", -0.001)]
        public void ShouldUseTheCorrectPower(string value, double expected)
        {
            var phash = new PerceptualHash(string.Concat(System.Linq.Enumerable.Repeat(value, 21)), ColorSpace.HSB);
            var channel = phash.GetChannel(PixelChannel.Red);

            Assert.NotNull(channel);
            Assert.Equal(expected, channel.HuPhash(ColorSpace.HSB, 0), 6);
        }
    }
}
