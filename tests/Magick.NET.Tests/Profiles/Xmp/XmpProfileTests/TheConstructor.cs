// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class XmpProfileTests
{
    public class TheConstructor
    {
        [Fact]
        public void ShouldRemoveTheTrailingNullsFromTheStream()
        {
            using var stream = new MemoryStream([60, 97, 47, 62, 0, 0]);
            var profile = new XmpProfile(stream);

            Assert.Equal([60, 97, 47, 62], profile.ToByteArray());
            Assert.NotNull(profile.ToXDocument());
        }

        [Fact]
        public void ShouldRemoveTheTrailingNullsFromTheFile()
        {
            using var tempFile = new TemporaryFile([60, 97, 47, 62, 0, 0]);
            var profile = new XmpProfile(tempFile.File.FullName);

            Assert.Equal([60, 97, 47, 62], profile.ToByteArray());
        }
    }
}
