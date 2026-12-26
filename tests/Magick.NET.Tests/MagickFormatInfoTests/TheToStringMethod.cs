// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickFormatInfoTests
{
    public class TheToStringMethod
    {
        [Theory]
        [InlineData(MagickFormat.Png, "(+R+W-M)")]
        [InlineData(MagickFormat.Json, "(-R+W+M)")]
        [InlineData(MagickFormat.Cr2, "(+R-W+M)")]
        [InlineData(MagickFormat.Xc, "(+R-W-M)")]
        public void ShouldReturnWhatTheFormatSupports(MagickFormat format, string expected)
        {
            var info = MagickFormatInfo.Create(format);
            Assert.NotNull(info);

            var value = info.ToString();

            Assert.StartsWith($"{format}: {info.Description} ", value);
            Assert.EndsWith(expected, value);
        }
    }
}
