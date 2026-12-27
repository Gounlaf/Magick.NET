// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class IptcProfileTests
{
    public class TheToByteArrayMethod
    {
        [Fact]
        public void ShouldReturnTheOriginalDataWhenTheValuesAreNotUsed()
        {
            // This contains a value of record 3 that is not supported by the IptcProfile class.
            var data = new byte[] { 0x1c, 0x02, 0x78, 0x00, 0x01, 0x61, 0x1c, 0x03, 0x0a, 0x00, 0x02, 0x01, 0x02 };

            var profile = new IptcProfile(data);

            Assert.Equal(data, profile.ToByteArray());
        }
    }
}
