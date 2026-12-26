using System.Collections.Immutable;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>The built-in palette: greys, and a light and a dark shade of the main hues.</summary>
public static class DefaultPalette
{
    /// <summary>The colors, light shades before the dark ones of each group.</summary>
    public static ImmutableArray<Color> Colors { get; } =
    [
        Rgb(0xFFFFFF), Rgb(0xC7C7C7), Rgb(0x8C8C8C), Rgb(0x555555), Rgb(0x2B2B2B), Rgb(0x000000),
        Rgb(0xE5484D), Rgb(0xF7861C), Rgb(0xFFD13B), Rgb(0x9B1C22), Rgb(0xA8500A), Rgb(0xB58600),
        Rgb(0xA4D65E), Rgb(0x3DB46D), Rgb(0x2EC4B6), Rgb(0x5C8A1E), Rgb(0x1C6B3C), Rgb(0x12736A),
        Rgb(0x5BC8F5), Rgb(0x4A90D9), Rgb(0x7C7CE8), Rgb(0x12749C), Rgb(0x1F4E8C), Rgb(0x3B3B99),
        Rgb(0xA873D6), Rgb(0xF178B6), Rgb(0x62338C), Rgb(0xA3286B),
        Rgb(0xB98A62), Rgb(0xF5CBA7), Rgb(0x6B4528), Rgb(0xC68863),
    ];

    private static Color Rgb(int value) => Color.FromRgb((byte)(value >> 16), (byte)(value >> 8), (byte)value);
}
