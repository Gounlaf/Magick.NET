// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class ExifProfileTests
{
    public class TheValuesProperty
    {
        [Fact]
        public void ShouldContainTheValueAfterValueWithAnUnknownDataType()
        {
            var profile = new ExifProfile(
            [
                0x45, 0x78, 0x69, 0x66, 0x00, 0x00, 0x4d, 0x4d, 0x00, 0x2a, 0x00, 0x00, 0x00, 0x08, 0x00, 0x02,
                0x01, 0x03, 0x00, 0x63, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00,
                0x01, 0x12, 0x00, 0x03, 0x00, 0x00, 0x00, 0x01, 0x00, 0x06, 0x00, 0x00,
            ]);

            var value = Assert.Single(profile.Values);
            Assert.Equal(ExifTag.Orientation, value.Tag);
            Assert.Equal((ushort)6, value.GetValue());
        }
    }
}
