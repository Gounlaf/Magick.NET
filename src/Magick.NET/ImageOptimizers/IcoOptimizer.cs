// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using System.Linq;

#if Q8
using QuantumType = System.Byte;
#elif Q16
using QuantumType = System.UInt16;
#elif Q16HDRI
using QuantumType = System.Single;
#else
#error Not implemented!
#endif

namespace ImageMagick.ImageOptimizers;

/// <summary>
/// Class that can be used to optimize ico files.
/// </summary>
public sealed class IcoOptimizer : IImageOptimizer
{
    /// <summary>
    /// Gets the format that the optimizer supports.
    /// </summary>
    public IMagickFormatInfo Format
        => MagickFormatInfo.Create(MagickFormat.Icon)!;

    /// <summary>
    /// Gets or sets a value indicating whether various compression types will be used to find
    /// the smallest file. This process will take extra time because the file has to be written
    /// multiple times.
    /// </summary>
    public bool OptimalCompression { get; set; }

    /// <summary>
    /// Performs compression on the specified file. With some formats the image will be decoded
    /// and encoded and this will result in a small quality reduction. If the new file size is not
    /// smaller the file won't be overwritten.
    /// </summary>
    /// <param name="file">The ico file to compress.</param>
    /// <returns>True when the image could be compressed otherwise false.</returns>
    public bool Compress(FileInfo file)
        => DoCompress(file, false);

    /// <summary>
    /// Performs compression on the specified file. With some formats the image will be decoded
    /// and encoded and this will result in a small quality reduction. If the new file size is not
    /// smaller the file won't be overwritten.
    /// </summary>
    /// <param name="fileName">The file name of the ico image to compress.</param>
    /// <returns>True when the image could be compressed otherwise false.</returns>
    public bool Compress(string fileName)
    {
        var filePath = FileHelper.CheckForBaseDirectory(fileName);

        return DoCompress(new FileInfo(filePath), false);
    }

    /// <summary>
    /// Performs compression on the specified stream. With some formats the image will be decoded
    /// and encoded and this will result in a small quality reduction. If the new size is not
    /// smaller the stream won't be overwritten.
    /// </summary>
    /// <param name="stream">The stream of the ico image to compress.</param>
    /// <returns>True when the image could be compressed otherwise false.</returns>
    public bool Compress(Stream stream)
        => DoCompress(stream, false);

    /// <summary>
    /// Performs lossless compression on the specified file. If the new file size is not smaller
    /// the file won't be overwritten.
    /// </summary>
    /// <param name="file">The ico file to optimize.</param>
    /// <returns>True when the image could be compressed otherwise false.</returns>
    public bool LosslessCompress(FileInfo file)
    {
        Throw.IfNull(file);

        return DoCompress(file, true);
    }

    /// <summary>
    /// Performs lossless compression on the specified file. If the new file size is not smaller
    /// the file won't be overwritten.
    /// </summary>
    /// <param name="fileName">The ico file to optimize.</param>
    /// <returns>True when the image could be compressed otherwise false.</returns>
    public bool LosslessCompress(string fileName)
    {
        var filePath = FileHelper.CheckForBaseDirectory(fileName);

        return DoCompress(new FileInfo(filePath), true);
    }

    /// <summary>
    /// Performs lossless compression on the specified stream. If the new stream size is not smaller
    /// the stream won't be overwritten.
    /// </summary>
    /// <param name="stream">The stream of the ico image to compress.</param>
    /// <returns>True when the image could be compressed otherwise false.</returns>
    public bool LosslessCompress(Stream stream)
        => DoCompress(stream, true);

    private static bool CanUseColormap(IMagickImage<QuantumType> image, bool lossless)
    {
        var histogram = image.Histogram();
        if (histogram.Count > 256)
            return false;

        if (!image.HasAlpha)
            return true;

        var max = Quantum.Max;
        var min = (QuantumType)(Quantum.Max * 0.125);
        if (lossless)
            min = 0;
        else
            max -= min;

        var fixAlpha = false;
        foreach (var color in histogram.Keys)
        {
            if (color.A != 0 && color.A != Quantum.Max)
            {
                fixAlpha = true;
                if (color.A > min && color.A < max)
                {
                    return false;
                }
            }
        }

        if (fixAlpha)
            FixAlpha(image, min, max);

        return true;
    }

    private static void FixAlpha(IMagickImage<QuantumType> image, QuantumType min, QuantumType max)
    {
        using var pixels = image.GetPixelsUnsafe();
        var alphaIndex = pixels.GetChannelIndex(PixelChannel.Alpha);
        if (alphaIndex is null)
            return;

        var channels = (int)pixels.Channels;

        for (var y = 0; y < image.Height; y++)
        {
            var row = pixels.GetArea(0, y, image.Width, 1);
            if (row is null)
                continue;

            for (var i = (int)alphaIndex; i < row.Length; i += channels)
            {
                if (row[i] <= min)
                    row[i] = 0;
                else if (row[i] >= max)
                    row[i] = Quantum.Max;
            }

            pixels.SetArea(0, y, image.Width, 1, row);
        }
    }

    private static bool IsCursor(FileInfo file)
    {
        using var stream = file.OpenRead();

        return IsCursor(stream);
    }

    private static bool IsCursor(Stream stream)
    {
        // A cursor is read as an icon but it would be written without the hotspot.
        var buffer = new byte[4];
        var count = stream.Read(buffer, 0, buffer.Length);

        return count == buffer.Length && buffer[0] == 0 && buffer[1] == 0 && buffer[2] == 2 && buffer[3] == 0;
    }

    private static bool HasOnlyTransparentPixels(IMagickImage<QuantumType> image)
    {
        // The shape of an older 32-bit image can be stored in the mask that is not read, the colors would be lost.
        var alpha = image.HasAlpha ? image.Statistics().GetChannel(PixelChannel.Alpha) : null;

        return alpha is not null && alpha.Maximum == 0.0;
    }

    private void OptimizeImages(MagickImageCollection images, bool lossless)
    {
        foreach (var image in images)
        {
            if (image.Width > 256)
            {
                image.Format = MagickFormat.Png;

                var pngHelper = new PngHelper(this);
                var memoryStream = pngHelper.FindBestStreamQuality(image, out var bestQuality);
                image.Format = MagickFormat.Ico;

                if (memoryStream is not null)
                {
                    memoryStream.Dispose();
                    image.Quality = bestQuality;
                }

                // An image that is not written as png would lose the partial transparency when it has a colormap.
                if (image.ClassType == ClassType.Pseudo && !CanUseColormap(image, true))
                    image.ClassType = ClassType.Direct;
            }
            else
            {
                image.ClassType = CanUseColormap(image, lossless) ? ClassType.Pseudo : ClassType.Direct;
            }
        }
    }

    private bool DoCompress(FileInfo file, bool lossless)
    {
        var settings = new MagickReadSettings() { Format = MagickFormat.Ico };
        using var images = new MagickImageCollection(file, settings);
        if (IsCursor(file) || images.Any(HasOnlyTransparentPixels))
            return false;

        OptimizeImages(images, lossless);

        using var tempFile = new TemporaryFile();
        images.Write(tempFile.FullName, MagickFormat.Ico);

        var isCompressed = tempFile.Length < file.Length;
        if (isCompressed)
            tempFile.CopyTo(file);

        return isCompressed;
    }

    private bool DoCompress(Stream stream, bool lossless)
    {
        ImageOptimizerHelper.CheckStream(stream);

        var startPosition = stream.Position;

        if (IsCursor(stream))
        {
            stream.Position = startPosition;
            return false;
        }

        stream.Position = startPosition;

        using var images = new MagickImageCollection(stream, new MagickReadSettings() { Format = MagickFormat.Ico });
        if (images.Any(HasOnlyTransparentPixels))
        {
            stream.Position = startPosition;
            return false;
        }

        OptimizeImages(images, lossless);

        using var output = new MemoryStream();
        images.Write(output, MagickFormat.Ico);

        var isCompressed = output.Length < (stream.Length - startPosition);
        if (isCompressed)
        {
            stream.Position = startPosition;
            output.Position = 0;
            output.CopyTo(stream);
            stream.SetLength(startPosition + output.Length);
        }

        stream.Position = startPosition;

        return isCompressed;
    }
}
