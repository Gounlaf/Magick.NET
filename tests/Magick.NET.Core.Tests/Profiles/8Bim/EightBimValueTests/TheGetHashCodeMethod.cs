// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class EightBimValueTests
{
    public class TheGetHashCodeMethod
    {
        [Fact]
        public void ShouldReturnTheSameValueForEqualValues()
        {
            var first = new EightBimValue(1028, null, [1, 2, 3]);
            var second = new EightBimValue(1028, null, [1, 2, 3]);

            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }
    }
}
