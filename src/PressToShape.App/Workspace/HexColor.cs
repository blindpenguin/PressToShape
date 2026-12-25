using System;
using System.Globalization;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A color as the user types it: RRGGBB or RRGGBBAA, with or without '#'.</summary>
internal static class HexColor
{
    public static bool TryParse(string? text, out Color color)
    {
        color = default;
        var digits = text?.Trim() ?? string.Empty;
        if (digits.StartsWith('#'))
        {
            digits = digits[1..];
        }

        if (digits.Length is not (6 or 8) || !digits.All(char.IsAsciiHexDigit))
        {
            return false;
        }

        byte Channel(int index) => byte.Parse(digits.AsSpan(index * 2, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
        color = new Color(Channel(0), Channel(1), Channel(2), digits.Length == 8 ? Channel(3) : (byte)255);
        return true;
    }

    /// <summary>"#RRGGBB", or "#RRGGBBAA" if the color is not opaque.</summary>
    public static string Format(Color color) =>
        color.A == 255 ? $"#{color.R:X2}{color.G:X2}{color.B:X2}" : $"#{color.R:X2}{color.G:X2}{color.B:X2}{color.A:X2}";
}
