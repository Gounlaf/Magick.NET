// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class ClipPathReaderTests
{
    public class TheReadMethod
    {
        [Fact]
        public void ShouldSupportPointsOutsideTheImage()
        {
            // The point is 25% of the width to the left and 50% of the height above the image.
            var point = new byte[] { 0xff, 0x80, 0, 0, 0xff, 0xc0, 0, 0 };

            var data = new byte[52];
            data[3] = 1;
            data[27] = 1;
            for (var i = 0; i < 3; i++)
                point.CopyTo(data, 28 + (i * 8));

            var path = ClipPathReader.Read(100, 200, data);

            Assert.StartsWith("M -25 -100\n", path);
        }
    }
}
