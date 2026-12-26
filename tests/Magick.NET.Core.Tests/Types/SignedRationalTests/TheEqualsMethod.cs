// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using ImageMagick;
using Xunit;

namespace Magick.NET.Core.Tests;

public partial class SignedRationalTests
{
    public class TheEqualsMethod
    {
        [Fact]
        public void ShouldReturnFalseWhenInstanceIsNull()
        {
            var rational = new SignedRational(-3, 2);

            Assert.False(rational.Equals(null));
        }

        [Fact]
        public void ShouldReturnTrueWhenInstanceIsTheSame()
        {
            var rational = new SignedRational(-3, 2);

            Assert.True(rational.Equals(rational));
        }

        [Fact]
        public void ShouldReturnTrueWhenObjectIsTheSame()
        {
            var rational = new SignedRational(-3, 2);

            Assert.True(rational.Equals((object)rational));
        }

        [Fact]
        public void ShouldReturnTrueWhenInstanceIsEqual()
        {
            var first = new SignedRational(-3, 2);
            var second = new SignedRational(-3, 2);

            Assert.True(first.Equals(second));
        }

        [Fact]
        public void ShouldReturnTrueWhenObjectIsEqual()
        {
            var first = new SignedRational(-3, 2);
            var second = new SignedRational(-3, 2);

            Assert.True(first.Equals((object)second));
        }

        [Fact]
        public void ShouldReturnFalseWhenInstanceIsNotEqual()
        {
            var first = new SignedRational(-3, 2);
            var second = new SignedRational(-2, 3);

            Assert.False(first.Equals(second));
        }

        [Fact]
        public void ShouldReturnFalseWhenObjectIsNotEqual()
        {
            var first = new SignedRational(-3, 2);
            var second = new SignedRational(-2, 3);

            Assert.False(first.Equals((object)second));
        }

        [Fact]
        public void ShouldHandleFractionCorrectly()
        {
            var first = new SignedRational(-Math.PI);
            var second = new SignedRational(-Math.PI, true);

            Assert.False(first.Equals(second));
        }
    }
}
