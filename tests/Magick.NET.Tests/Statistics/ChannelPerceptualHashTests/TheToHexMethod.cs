// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class ChannelPerceptualHashTests
{
    public class TheToHexMethod
    {
        [Theory]
        [InlineData(6.55354, "8ffff")]
        [InlineData(6.55355, "6199a")]
        [InlineData(6.5536, "6199a")]
        [InlineData(-6.55354, "9ffff")]
        [InlineData(-6.55355, "7199a")]
        [InlineData(0.655355, "8199a")]
        public void ShouldNotOverflowIntoTheSignWhenRounding(double value, string expected)
            => Assert.Equal(expected, ChannelPerceptualHash.ToHex(value));
    }
}
