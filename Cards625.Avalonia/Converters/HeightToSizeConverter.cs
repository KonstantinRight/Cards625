using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Cards625.Avalonia.Converters;
class HeightToSizeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        (double? height, double? multiplier) = Extract(value, parameter);
        if (height is null || multiplier is null)
            return null;

        return multiplier * height;
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        (double? height, double? multiplier) = Extract(value, parameter);
        if (height is null || multiplier is null)
            return null;

        return (1 - multiplier) * height;
    }

    private (double? Height, double? Multiplier) Extract(object? value, object? parameter)
    {
        if (value is null || parameter is null)
            return (null, null);

        var height = (double)value;
        if (double.IsNaN(height) || height == 0)
            return (null, null);

        if (!double.TryParse((string)parameter, new CultureInfo("en-US"), out var multiplier))
            return (null, null);

        return (height, multiplier);
    }
}
