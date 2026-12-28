// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class IptcProfileTests
{
    public class TheValuesProperty
    {
        [Fact]
        public void ShouldBeEmptyWhenDataIsEmpty()
        {
            var profile = new IptcProfile(Array.Empty<byte>());

            Assert.Empty(profile.Values);
        }
    }
}
