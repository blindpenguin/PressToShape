namespace PressToShape.Core.IO.Svg;

/// <summary>Lengths in the units of CSS, as pixels at 96 per inch.</summary>
internal static class SvgLength
{
    /// <param name="text">The length, or <c>null</c>.</param>
    /// <param name="percentOf">What 100 % stands for.</param>
    /// <param name="fontSize">What 1 em stands for.</param>
    public static double? Parse(string? text, double percentOf = 0, double fontSize = 16)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var scanner = new SvgScanner(text);
        if (!scanner.TryNumber(out var number))
        {
            return null;
        }

        double? factor = scanner.Rest().ToUpperInvariant() switch
        {
            "" or "PX" => 1,
            "PT" => 96.0 / 72,
            "PC" => 16,
            "MM" => 96 / 25.4,
            "CM" => 96 / 2.54,
            "Q" => 96 / 101.6,
            "IN" => 96,
            "EM" or "REM" => fontSize,
            "EX" => fontSize / 2,
            "%" => percentOf / 100,
            _ => null,
        };
        var result = number * factor;
        return result is { } value && double.IsFinite(value) ? value : null;
    }
}
