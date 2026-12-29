// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class ColorProfileTests
{
    public class TheColorSpaceProperty
    {
        [Fact]
        public void ShouldReturnTheCorrectValue()
        {
            Assert.Equal(ColorSpace.sRGB, ColorProfiles.AdobeRGB1998.ColorSpace);
            Assert.Equal(ColorSpace.sRGB, ColorProfiles.AppleRGB.ColorSpace);
            Assert.Equal(ColorSpace.CMYK, ColorProfiles.CoatedFOGRA39.ColorSpace);
            Assert.Equal(ColorSpace.sRGB, ColorProfiles.ColorMatchRGB.ColorSpace);
            Assert.Equal(ColorSpace.sRGB, ColorProfiles.SRGB.ColorSpace);
            Assert.Equal(ColorSpace.CMYK, ColorProfiles.USWebCoatedSWOP.ColorSpace);
        }

        [Theory]
        [InlineData("HLS ", ColorSpace.HSL)]
        [InlineData("HSL ", ColorSpace.HSL)]
        [InlineData("Luv ", ColorSpace.Luv)]
        [InlineData("Yxy ", ColorSpace.XyY)]
        public void ShouldSupportTheSignaturesOfTheSpecification(string signature, ColorSpace expected)
        {
            var data = new byte[20];
            System.Text.Encoding.ASCII.GetBytes(signature).CopyTo(data, 16);

            var profile = new ColorProfile(data);

            Assert.Equal(expected, profile.ColorSpace);
        }
    }
}
