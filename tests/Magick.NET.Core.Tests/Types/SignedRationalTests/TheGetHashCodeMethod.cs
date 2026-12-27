// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class SignedRationalTests
{
    public class TheGetHashCodeMethod
    {
        [Theory]
        [InlineData(1, 2, 2, 4)]
        [InlineData(0, 1, 0, 5)]
        [InlineData(6, 4, 9, 6)]
        [InlineData(-1, 2, 2, -4)]
        [InlineData(1, 2, -2, -4)]
        public void ShouldReturnTheSameValueForEqualInstances(int firstNumerator, int firstDenominator, int secondNumerator, int secondDenominator)
        {
            var first = new SignedRational(firstNumerator, firstDenominator, false);
            var second = new SignedRational(secondNumerator, secondDenominator, false);

            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }
    }
}
