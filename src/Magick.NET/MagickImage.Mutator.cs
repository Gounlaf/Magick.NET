// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;

namespace ImageMagick;

/// <content />
public partial class MagickImage
{
    private sealed class Mutator : CloneMutator
    {
        public Mutator(NativeMagickImage nativeMagickImage)
            : base(nativeMagickImage)
        {
        }

        protected override void SetResult(IntPtr result)
        {
            // There is no result when nothing is left or when the operation is canceled, the image should not be disposed then.
            if (result != IntPtr.Zero)
                NativeMagickImage.Instance = result;
        }
    }
}
