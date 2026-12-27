// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class PixelTests
{
    public class TheGetHashCodeMethod
    {
        [Fact]
        public void ShouldReturnTheSameValueForEqualPixels()
        {
            var first = new Pixel(1, 2, [1, 2, 3]);
            var second = new Pixel(1, 2, [1, 2, 3]);

            Assert.True(first.Equals(second));
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Fact]
        public void ShouldReturnDifferentValueForDifferentPixels()
        {
            var first = new Pixel(1, 2, [1, 2, 3]);
            var second = new Pixel(1, 2, [3, 2, 1]);

            Assert.NotEqual(first.GetHashCode(), second.GetHashCode());
        }
    }
}
