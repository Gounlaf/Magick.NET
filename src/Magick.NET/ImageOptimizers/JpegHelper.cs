// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using System.Text;

namespace ImageMagick.ImageOptimizers;

internal static class JpegHelper
{
    private const int App2 = 0xe2;
    private const int EndOfImage = 0xd9;
    private const uint FileTypeBox = 0x66747970;

    // The jpeg library only reads the first image. The other images of a multi-picture file and the video of a motion
    // photo are stored after that image and would be lost.
    public static bool HasOtherContent(Stream stream)
    {
        int marker;
        while ((marker = ReadMarker(stream)) != EndOfImage)
        {
            if (marker == -1)
                return false;

            // These markers have no data: TEM, RST0 - RST7 and SOI.
            if (marker == 0x01 || (marker >= 0xd0 && marker <= 0xd8))
                continue;

            var length = ((stream.ReadByte() << 8) | stream.ReadByte()) - 2;
            if (length < 0)
                return true;

            var data = new byte[length];
            var count = 0;
            int bytesRead;
            while (count < length && (bytesRead = stream.Read(data, count, length - count)) != 0)
                count += bytesRead;

            if (marker == App2 && count >= 4 && Encoding.ASCII.GetString(data, 0, 4) == "MPF\0")
                return true;
        }

        return HasVideo(stream);
    }

    private static int ReadMarker(Stream stream)
    {
        var previous = 0;
        int value;
        while ((value = stream.ReadByte()) != -1)
        {
            if (previous == 0xff && value != 0 && value != 0xff)
                return value;

            previous = value;
        }

        return -1;
    }

    private static bool HasVideo(Stream stream)
    {
        var box = 0U;
        int value;
        while ((value = stream.ReadByte()) != -1)
        {
            box = (box << 8) | (uint)value;
            if (box == FileTypeBox)
                return true;
        }

        return false;
    }
}
