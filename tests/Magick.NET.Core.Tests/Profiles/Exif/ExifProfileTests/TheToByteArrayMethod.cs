// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class ExifProfileTests
{
    public class TheToByteArrayMethod
    {
        [Fact]
        public void ShouldReturnEmptyArrayWhenEmpty()
        {
            var profile = new ExifProfile();

            var bytes = profile.ToByteArray();
            Assert.Empty(bytes);
        }

        [Fact]
        public void ShouldReturnArrayWhenAllValuesAreUnknown()
        {
            var bytes = new byte[] { 69, 120, 105, 102, 0, 0, 73, 73, 42, 0, 8, 0, 0, 0, 1, 0, 42, 1, 4, 0, 1, 0, 0, 0, 42, 0, 0, 0, 26, 0, 0, 0, 0, 0 };

            var profile = new ExifProfile(bytes);

            var unknownTag = new ExifTag<uint>(ExifIfds.Ifd0, (ExifTagValue)298);
            var value = profile.GetValue(unknownTag);

            Assert.NotNull(value);
            Assert.Equal(42U, value.GetValue());
            Assert.Equal("42", value.ToString());

            var result = profile.ToByteArray();
            profile = new ExifProfile(bytes);
            Assert.Single(profile.Values);

            value = profile.GetValue(unknownTag);

            Assert.NotNull(value);
            Assert.Equal(42U, value.GetValue());
            Assert.Equal("42", value.ToString());
        }

        [Fact]
        public void ShouldExcludeEmptyStrings()
        {
            var profile = new ExifProfile();
            profile.SetValue(ExifTag.ImageDescription, string.Empty);

            var data = profile.ToByteArray();

            var result = ExifReader.Read(data);

            Assert.Empty(result.Values);
        }

        [Fact]
        public void ShouldSupportUnsignedArrayThatIsStoredWithTheSignedType()
        {
            var data = new byte[]
            {
                0x4d, 0x4d, 0x00, 0x2a, 0x00, 0x00, 0x00, 0x08, 0x00, 0x01, // MM and one value
                0x01, 0x02, 0x00, 0x08, 0x00, 0x00, 0x00, 0x03, 0x00, 0x00, 0x00, 0x1a, // BitsPerSample, SignedShort, 3 values
                0x00, 0x00, 0x00, 0x00, 0x00, 0x08, 0x00, 0x09, 0x00, 0x0a,
            };
            var profile = new ExifProfile([0x45, 0x78, 0x69, 0x66, 0x00, 0x00, .. data]);
            Assert.Equal([8, 9, 10], profile.GetValue(ExifTag.BitsPerSample)?.Value);

            profile = new ExifProfile(profile.ToByteArray());

            Assert.Equal([8, 9, 10], profile.GetValue(ExifTag.BitsPerSample)?.Value);
        }
    }
}
