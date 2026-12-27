// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace ImageMagick;

internal sealed class TemporaryDefines : IDisposable
{
    private readonly INativeMagickImage _image;
    private readonly Dictionary<string, string?> _originalValues = new();

    public TemporaryDefines(IMagickImage image)
    {
        _image = MagickImage.GetNativeImage(image);
    }

    public TemporaryDefines(INativeMagickImage image)
    {
        _image = image;
    }

    public void Dispose()
    {
        foreach (var originalValue in _originalValues)
        {
            if (originalValue.Value is null)
                _image.RemoveArtifact(originalValue.Key);
            else
                _image.SetArtifact(originalValue.Key, originalValue.Value);
        }
    }

    public void SetArtifact(string name, string? value)
    {
        if (value is null || value.Length < 1)
            return;

        SetTemporaryArtifact(name, value);
    }

    public void SetArtifact(string name, bool flag)
    {
        SetTemporaryArtifact(name, flag ? "true" : "false");
    }

    public void SetArtifact<TValue>(string name, TValue? value)
    {
        if (value is null)
            return;

        string? stringValue;
        if (value is IConvertible convertible)
            stringValue = convertible.ToString(CultureInfo.InvariantCulture);
        else
            stringValue = value.ToString();

        if (stringValue is not null)
            SetTemporaryArtifact(name, stringValue);
    }

    private void SetTemporaryArtifact(string name, string value)
    {
        if (!_originalValues.ContainsKey(name))
            _originalValues[name] = _image.GetArtifact(name);

        _image.SetArtifact(name, value);
    }
}
