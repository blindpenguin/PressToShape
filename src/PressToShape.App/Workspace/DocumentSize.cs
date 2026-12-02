using System;

namespace PressToShape.App.Workspace;

/// <summary>A unit in which the user enters a document size.</summary>
public enum SizeUnit
{
    Px,
    Mm,
    In,
}

/// <summary>Conversion of document sizes between units and the limits of an artboard size. 96 px are one inch, one inch is 25.4 mm.</summary>
internal static class DocumentSize
{
    /// <summary>The smallest width or height of a new document, in px.</summary>
    public const double MinPx = 1;

    /// <summary>The largest width or height of a new document, in px.</summary>
    public const double MaxPx = 16384;

    private const double PxPerInch = 96;
    private const double MmPerInch = 25.4;

    /// <summary>Converts a value in the unit to px.</summary>
    public static double ToPx(double value, SizeUnit unit) => unit switch
    {
        SizeUnit.Px => value,
        SizeUnit.Mm => value * PxPerInch / MmPerInch,
        SizeUnit.In => value * PxPerInch,
        _ => throw new ArgumentOutOfRangeException(nameof(unit)),
    };

    /// <summary>Converts a value in px to the unit.</summary>
    public static double FromPx(double px, SizeUnit unit) => unit switch
    {
        SizeUnit.Px => px,
        SizeUnit.Mm => px * MmPerInch / PxPerInch,
        SizeUnit.In => px / PxPerInch,
        _ => throw new ArgumentOutOfRangeException(nameof(unit)),
    };

    /// <summary>Whether a size in px is finite and between <see cref="MinPx"/> and <see cref="MaxPx"/>.</summary>
    public static bool IsValidPx(double px) => double.IsFinite(px) && px >= MinPx && px <= MaxPx;
}
