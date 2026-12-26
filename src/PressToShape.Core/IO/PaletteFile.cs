using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

/// <summary>The formats of a palette file.</summary>
public enum PaletteFormat
{
    /// <summary>The GIMP palette text format (<c>.gpl</c>). It has no alpha.</summary>
    Gpl,

    /// <summary>One color per line as <c>rrggbb</c> or <c>rrggbbaa</c> (<c>.hex</c>).</summary>
    Hex,
}

/// <summary>Why a palette file was refused.</summary>
public enum PaletteReadError
{
    /// <summary>The file was read.</summary>
    None,

    /// <summary>The content is larger than <see cref="PaletteFile.MaxBytes"/>.</summary>
    TooLarge,

    /// <summary>A line is not a color.</summary>
    BadLine,

    /// <summary>The file has no colors.</summary>
    NoColors,

    /// <summary>The file has more than <see cref="PaletteFile.MaxColors"/> distinct colors.</summary>
    TooManyColors,
}

/// <summary>The outcome of <see cref="PaletteFile.Read"/>.</summary>
/// <param name="Colors">The distinct colors in file order. Empty if the file was refused.</param>
/// <param name="Error">Why the file was refused, or <see cref="PaletteReadError.None"/>.</param>
/// <param name="Line">The line that is not a color, counted from 1. 0 for any other outcome.</param>
/// <param name="Name">The name of a GPL file that has one.</param>
public sealed record PaletteReadResult(ImmutableArray<Color> Colors, PaletteReadError Error, int Line = 0, string? Name = null);

/// <summary>Reads and writes palette files. The content of a file is untrusted: <see cref="Read"/> returns an error for bad content.</summary>
public static class PaletteFile
{
    /// <summary>The largest content <see cref="Read"/> accepts, in bytes.</summary>
    public const int MaxBytes = 1024 * 1024;

    /// <summary>The most distinct colors a file may have.</summary>
    public const int MaxColors = 256;

    private const string GplHeader = "GIMP Palette";

    /// <summary>
    /// Reads a palette. The format is taken from the content: a first line <c>GIMP Palette</c> means GPL, anything else is HEX.
    /// A color that appears twice is kept once.
    /// </summary>
    public static PaletteReadResult Read(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length > MaxBytes)
        {
            return Failure(PaletteReadError.TooLarge);
        }

        // Names in a GPL file may use another encoding. Bytes that are not UTF-8 then only garble the name.
        var lines = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF').Split('\n');
        var isGpl = lines[0].Trim() == GplHeader;
        var colors = ImmutableArray.CreateBuilder<Color>();
        var seen = new HashSet<Color>();
        string? name = null;
        for (var i = isGpl ? 1 : 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (isGpl && line.StartsWith("Name:", StringComparison.Ordinal) && line["Name:".Length..].Trim() is { Length: > 0 } written)
            {
                name ??= written;
            }

            if (line.Length == 0 || (isGpl && IsGplComment(line)))
            {
                continue;
            }

            if ((isGpl ? ParseGpl(line) : ParseHex(line)) is not { } color)
            {
                return Failure(PaletteReadError.BadLine, i + 1);
            }

            if (seen.Add(color))
            {
                if (colors.Count == MaxColors)
                {
                    return Failure(PaletteReadError.TooManyColors);
                }

                colors.Add(color);
            }
        }

        return colors.Count == 0 ? Failure(PaletteReadError.NoColors) : new PaletteReadResult(colors.ToImmutable(), PaletteReadError.None, Name: name);
    }

    /// <summary>
    /// Writes a palette as UTF-8 with LF line ends. GPL drops alpha; HEX writes it for colors that are not opaque.
    /// </summary>
    /// <param name="colors">The colors, in order.</param>
    /// <param name="format">The format to write.</param>
    /// <param name="name">The palette name of a GPL file. HEX has none.</param>
    public static byte[] Write(IReadOnlyList<Color> colors, PaletteFormat format, string name)
    {
        ArgumentNullException.ThrowIfNull(colors);
        ArgumentNullException.ThrowIfNull(name);

        var text = new StringBuilder();
        if (format == PaletteFormat.Gpl)
        {
            var oneLine = string.Join(' ', name.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries));
            text.Append(GplHeader).Append('\n').Append("Name: ").Append(oneLine).Append("\n#\n");
        }

        foreach (var color in colors)
        {
            text.Append(format == PaletteFormat.Gpl ? GplLine(color) : HexLine(color)).Append('\n');
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    private static PaletteReadResult Failure(PaletteReadError error, int line = 0) => new([], error, line);

    private static bool IsGplComment(string line) =>
        line.StartsWith('#') || line.StartsWith("Name:", StringComparison.Ordinal) || line.StartsWith("Columns:", StringComparison.Ordinal);

    // Three numbers, then an optional color name.
    private static Color? ParseGpl(string line)
    {
        var parts = line.Split((char[]?)null, 4, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 3 && TryChannel(parts[0], out var r) && TryChannel(parts[1], out var g) && TryChannel(parts[2], out var b)
            ? Color.FromRgb(r, g, b)
            : null;

        static bool TryChannel(string text, out byte value) => byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }

    private static Color? ParseHex(string line)
    {
        var digits = line.StartsWith('#') ? line[1..] : line;
        if (digits.Length is not (6 or 8) || !digits.All(char.IsAsciiHexDigit))
        {
            return null;
        }

        var channels = Convert.FromHexString(digits);
        return new Color(channels[0], channels[1], channels[2], channels.Length == 4 ? channels[3] : (byte)255);
    }

    private static string GplLine(Color color) => string.Create(CultureInfo.InvariantCulture, $"{color.R,3} {color.G,3} {color.B,3}");

    private static string HexLine(Color color)
    {
        var opaque = string.Create(CultureInfo.InvariantCulture, $"{color.R:x2}{color.G:x2}{color.B:x2}");
        return color.A == 255 ? opaque : string.Create(CultureInfo.InvariantCulture, $"{opaque}{color.A:x2}");
    }
}
