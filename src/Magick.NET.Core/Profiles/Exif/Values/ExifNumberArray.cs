// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;

namespace ImageMagick;

internal sealed class ExifNumberArray : ExifArrayValue<Number>
{
    public ExifNumberArray(ExifTag<Number[]> tag)
        : base(tag)
    {
    }

    public override ExifDataType DataType
    {
        get
        {
            if (Value is null)
                return ExifDataType.Short;

            for (var i = 0; i < Value.Length; i++)
            {
                if (Value[i] > (Number)ushort.MaxValue)
                    return ExifDataType.Long;
            }

            return ExifDataType.Short;
        }
    }

    public override bool SetValue(object value)
    {
        if (base.SetValue(value))
            return true;

        // The value is an array of one of these types when it has been read from the data of the profile.
        switch (value)
        {
            case uint[] uintArray when value.GetType() == typeof(uint[]):
                Value = Array.ConvertAll(uintArray, number => (Number)number);
                return true;
            case ushort[] ushortArray when value.GetType() == typeof(ushort[]):
                Value = Array.ConvertAll(ushortArray, number => (Number)number);
                return true;
            case uint uintValue:
                Value = [(Number)uintValue];
                return true;
            case ushort ushortValue:
                Value = [(Number)ushortValue];
                return true;
            default:
                return false;
        }
    }
}
