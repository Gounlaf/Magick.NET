// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class IptcValueTests
{
    public class TheGetHashCodeMethod
    {
        [Fact]
        public void ShouldReturnTheSameValueForEqualValues()
        {
            var first = new IptcValue(IptcTag.Title, "test");
            var second = new IptcValue(IptcTag.Title, "test");

            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }
    }
}
