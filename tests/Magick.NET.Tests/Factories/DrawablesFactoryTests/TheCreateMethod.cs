// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using ImageMagick.Drawing;
using ImageMagick.Factories;
using Xunit;

namespace Magick.NET.Tests;

public partial class DrawablesFactoryTests
{
    public class TheCreateMethod
    {
        [Fact]
        public void ShouldCreateInstance()
        {
            var factory = new DrawablesFactory();

            var drawables = factory.Create();

            Assert.NotNull(drawables);
            Assert.IsType<Drawables>(drawables);
        }
    }
}
