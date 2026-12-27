// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class ExifProfileTests
{
    public class TheThumbnail
    {
        [Fact]
        public void ShouldNotBeRemovedWhenTheValuesAreOnlyRead()
        {
            using var image = new MagickImage(Files.FujiFilmFinePixS1ProJPG);
            var profile = image.GetExifProfile();
            Assert.NotNull(profile);

            var expected = profile.ToByteArray();
            Assert.NotEmpty(profile.Values);

            Assert.Equal(expected, profile.ToByteArray());
            Assert.NotEqual(0U, profile.ThumbnailLength);
        }

        [Fact]
        public void ShouldBeRemovedWhenAValueIsChanged()
        {
            using var image = new MagickImage(Files.FujiFilmFinePixS1ProJPG);
            var profile = image.GetExifProfile();
            Assert.NotNull(profile);

            var length = profile.ToByteArray().Length;
            profile.SetValue(ExifTag.Copyright, "test");

            Assert.True(profile.ToByteArray().Length < length);
            Assert.Equal(0U, profile.ThumbnailLength);
            Assert.Equal(0U, profile.ThumbnailOffset);
        }
    }
}
