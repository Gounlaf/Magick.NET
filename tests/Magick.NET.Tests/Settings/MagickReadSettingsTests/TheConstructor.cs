// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using System.Collections.Generic;
using ImageMagick;
using ImageMagick.Formats;
using Xunit;

namespace Magick.NET.Tests;

public partial class MagickReadSettingsTests
{
    public class TheConstructor
    {
        [Fact]
        public void ShouldThrowExceptionWhenDefinesIsNull()
        {
            Assert.Throws<ArgumentNullException>("defines", () => new MagickReadSettings((IReadDefines)null!));
        }

        [Fact]
        public void ShouldNotThrowExceptionWhenDefineIsNull()
        {
            var defines = new TestReadDefines([null!]);

            new MagickReadSettings(defines);
        }

        [Fact]
        public void ShouldKeepTheValuesThatAreSet()
        {
            var defines = new JpegReadDefines();
            var settings = new MagickReadSettings
            {
                Width = 20,
                Height = 30,
                FrameIndex = 2,
                FrameCount = 3,
                Defines = defines,
            };

            Assert.Equal(20U, settings.Width);
            Assert.Equal(30U, settings.Height);
            Assert.Equal(2U, settings.FrameIndex);
            Assert.Equal(3U, settings.FrameCount);
            Assert.Same(defines, settings.Defines);
        }

        private class TestReadDefines : IReadDefines
        {
            public TestReadDefines(IEnumerable<IDefine> defines)
            {
                Defines = defines;
            }

            public MagickFormat Format { get; set; }

            public IEnumerable<IDefine> Defines { get; set; }
        }
    }
}
