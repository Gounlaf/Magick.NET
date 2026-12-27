// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class ImageProfileTests
{
    public class TheGetHashCodeMethod
    {
        [Fact]
        public void ShouldReturnTheSameValueForEqualProfiles()
        {
            var first = new ImageProfile("test", [1, 2, 3]);
            var second = new ImageProfile("test", [1, 2, 3]);

            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Fact]
        public void ShouldReturnTheSameValueForEqualIptcProfiles()
        {
            var first = new IptcProfile();
            var second = new IptcProfile();

            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Fact]
        public void ShouldReturnDifferentValueForDifferentProfiles()
        {
            var first = new ImageProfile("test", [1, 2, 3]);
            var second = new ImageProfile("test", [3, 2, 1]);

            Assert.NotEqual(first.GetHashCode(), second.GetHashCode());
        }
    }
}
