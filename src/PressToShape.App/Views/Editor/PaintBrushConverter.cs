using System;
using System.Globalization;
using Avalonia.Data.Converters;
using PressToShape.App.Controls;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Views.Editor;

/// <summary>The brush of a swatch for a color or a gradient.</summary>
internal sealed class PaintBrushConverter : IValueConverter
{
    public static PaintBrushConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => PaintBrushes.CreateSwatch(value as Paint);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
