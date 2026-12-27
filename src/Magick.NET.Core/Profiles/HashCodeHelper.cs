// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;

namespace ImageMagick;

internal static class HashCodeHelper
{
    public static int GetHashCode(Array? values)
    {
        if (values is null)
            return 0;

        var hashCode = values.Length;
        foreach (var value in values)
            hashCode = (hashCode * 397) ^ (value?.GetHashCode() ?? 0);

        return hashCode;
    }
}
