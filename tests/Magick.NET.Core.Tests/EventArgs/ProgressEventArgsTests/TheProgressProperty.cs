// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class ProgressEventArgsTests
{
    public class TheProgressProperty
    {
        [Theory]
        [InlineData(0, 25)]
        [InlineData(2, 75)]
        [InlineData(3, 100)]
        [InlineData(4, 100)]
        public void ShouldNotBeMoreThanOneHundredPercent(int offset, int expected)
        {
            var eventArgs = new ProgressEventArgs("Resize/Image", offset, 4);

            Assert.Equal(expected, eventArgs.Progress.ToDouble());
        }
    }
}
