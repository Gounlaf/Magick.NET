// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class EightBimProfileTests
{
    public class TheToByteArrayMethod
    {
        [Fact]
        public void ShouldKeepTheNamesOfTheValues()
        {
            var data = new byte[] { 0x38, 0x42, 0x49, 0x4d, 0x04, 0x01, 3, 97, 98, 99, 0, 0, 0, 2, 1, 2 };
            var profile = new EightBimProfile(data);
            var value = Assert.Single(profile.Values);
            Assert.Equal("abc", value.Name);

            profile.SetXmpProfile(null);

            Assert.Equal(data, profile.ToByteArray());
        }
    }
}
