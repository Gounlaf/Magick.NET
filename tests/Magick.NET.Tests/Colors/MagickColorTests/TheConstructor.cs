// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using ImageMagick;
using Xunit;

#if Q8
using QuantumType = System.Byte;
#elif Q16
using QuantumType = System.UInt16;
#elif Q16HDRI
using QuantumType = System.Single;
#else
#error Not implemented!
#endif

namespace Magick.NET.Tests;

public partial class MagickColorTests
{
    public class TheConstructor
    {
        [Fact]
        public void ShouldThrowExceptionWhenColorIsNull()
        {
            Assert.Throws<ArgumentNullException>("color", () =>
            {
                new MagickColor((string)null!);
            });
        }

        [Fact]
        public void ShouldThrowExceptionWhenColorIsEmpty()
        {
            Assert.Throws<ArgumentException>("color", () =>
            {
                new MagickColor(string.Empty);
            });
        }

        [Fact]
        public void ShouldThrowExceptionWhenColorDoesNotStartWithHash()
        {
            Assert.Throws<ArgumentException>("color", () =>
            {
                new MagickColor("FFFFFF");
            });
        }

        [Fact]
        public void ShouldThrowExceptionWhenColorHasInvalidLength()
        {
            Assert.Throws<ArgumentException>("color", () =>
            {
                new MagickColor("#FFFFF");
            });
        }

        [Fact]
        public void ShouldThrowExceptionWhenColorHasInvalidHexValue()
        {
            Assert.Throws<ArgumentException>("color", () =>
            {
                new MagickColor("#FGF");
            });

            Assert.Throws<ArgumentException>("color", () =>
            {
                new MagickColor("#GGFFFF");
            });

            Assert.Throws<ArgumentException>("color", () =>
            {
                new MagickColor("#FFFG000000000000");
            });
        }

        [Fact]
        public void ShouldInitializeTheInstanceCorrectly()
        {
            TestColor("#FF", Quantum.Max, Quantum.Max, Quantum.Max, false);
            TestColor("#F00", Quantum.Max, 0, 0, false);
            TestColor("#0F00", 0, Quantum.Max, 0, true);
            TestColor("#0000FF", 0, 0, Quantum.Max, false);
            TestColor("#FF00FF00", Quantum.Max, 0, Quantum.Max, true);

            TestColor("#0000FFFF0000", 0, Quantum.Max, 0, false);
            TestColor("#000080000000", 0, (QuantumType)((Quantum.Max / 2.0) + 0.5), 0, false);
            TestColor("#FFFf000000000000", Quantum.Max, 0, 0, true);

            var half = Quantum.Max * 0.5f;
            TestColor("gray(50%) ", half, half, half, false, 1);
            TestColor("rgba(100%, 0%, 0%, 0.0)", Quantum.Max, 0, 0, true);
        }

        [Theory]
        [InlineData("transparent")]
        [InlineData("TransParent")]
        public void ShouldSupportTransparent(string value)
        {
            var color = new MagickColor(value);

            Assert.Equal(Quantum.Max, color.R);
            Assert.Equal(Quantum.Max, color.G);
            Assert.Equal(Quantum.Max, color.B);
            Assert.Equal(0, color.A);
        }

        [Fact]
        public void ShouldSupportUppercaseAndLowercaseHexDigits()
        {
            TestColor("#09afAF", 0x09 / 255.0 * Quantum.Max, 0xaf / 255.0 * Quantum.Max, 0xaf / 255.0 * Quantum.Max, false);
        }

        [Theory]
        [InlineData('/')]
        [InlineData(':')]
        [InlineData('@')]
        [InlineData('G')]
        [InlineData('`')]
        [InlineData('g')]
        public void ShouldThrowExceptionForCharactersNextToTheHexDigits(char value)
            => Assert.Throws<ArgumentException>("color", () => new MagickColor($"#{value}00000"));

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(7)]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(11)]
        [InlineData(13)]
        [InlineData(14)]
        [InlineData(15)]
        [InlineData(17)]
        public void ShouldThrowExceptionForInvalidNumberOfHexDigits(int count)
            => Assert.Throws<ArgumentException>("color", () => new MagickColor("#" + new string('0', count)));

        private void TestColor(string hexValue, double red, double green, double blue, bool isTransparent)
            => TestColor(hexValue, red, green, blue, isTransparent, 0.01);

        private void TestColor(string hexValue, double red, double green, double blue, bool isTransparent, double delta)
        {
            var color = new MagickColor(hexValue);

            Assert.InRange(color.R, red - delta, red + delta);
            Assert.InRange(color.G, green - delta, green + delta);
            Assert.InRange(color.B, blue - delta, blue + delta);

            if (isTransparent)
                ColorAssert.Transparent(color.A);
            else
                ColorAssert.NotTransparent(color.A);
        }
    }
}
