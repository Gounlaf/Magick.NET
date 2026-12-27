// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using System.IO;
using ImageMagick;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickNETTests
{
    public class TheSetGhostscriptDirectoryMethod
    {
        [Fact]
        public void ShouldThrowExceptionWhenPathIsNull()
        {
            Assert.Throws<ArgumentNullException>("path", () =>
            {
                MagickNET.SetGhostscriptDirectory(null!);
            });
        }

        [Fact]
        public void ShouldThrowExceptionWhenPathIsInvalid()
        {
            Assert.Throws<ArgumentException>("path", () =>
            {
                MagickNET.SetGhostscriptDirectory("Invalid");
            });
        }

        [Fact]
        public void ShouldSetTheEnvironmentVariable()
        {
            var before = MagickNET.GetEnvironmentVariable("MAGICK_GHOSTSCRIPT_PATH");
            var directory = Path.GetTempPath();

            try
            {
                MagickNET.SetGhostscriptDirectory(directory);

                Assert.Equal(Path.GetFullPath(directory), MagickNET.GetEnvironmentVariable("MAGICK_GHOSTSCRIPT_PATH"));
            }
            finally
            {
                MagickNET.SetEnvironmentVariable("MAGICK_GHOSTSCRIPT_PATH", before ?? string.Empty);
            }
        }
    }
}
