namespace PressToShape.App.Services;

/// <summary>The file formats a drawing can be exported to, in the order the dialog lists them.</summary>
internal enum ExportFormat
{
    Png,
    Jpeg,
    Webp,
    Svg,
    Pdf,
}

/// <summary>What to export. A format that has no use for a value ignores it.</summary>
/// <param name="Width">The width of a picture in pixels.</param>
/// <param name="Height">The height of a picture in pixels.</param>
/// <param name="Transparent">Whether the background is left empty instead of white. JPEG is always white.</param>
/// <param name="Quality">From 1 to 100, for JPEG and WebP.</param>
/// <param name="IncludeSketches">Whether the visible sketch layers are exported too. Their reference pictures never are.</param>
internal sealed record ExportOptions(ExportFormat Format, int Width, int Height, bool Transparent, int Quality, bool IncludeSketches = false);

/// <summary>What the formats differ in.</summary>
internal static class ExportFormats
{
    public static string Name(this ExportFormat format) => format switch
    {
        ExportFormat.Jpeg => "JPEG",
        ExportFormat.Webp => "WebP",
        ExportFormat.Svg => "SVG",
        ExportFormat.Pdf => "PDF",
        _ => "PNG",
    };

    /// <summary>The file ending with its dot.</summary>
    public static string Extension(this ExportFormat format) => format switch
    {
        ExportFormat.Jpeg => ".jpg",
        ExportFormat.Webp => ".webp",
        ExportFormat.Svg => ".svg",
        ExportFormat.Pdf => ".pdf",
        _ => ".png",
    };

    /// <summary>Whether the format is a picture of pixels, so it has a size.</summary>
    public static bool HasSize(this ExportFormat format) => format is ExportFormat.Png or ExportFormat.Jpeg or ExportFormat.Webp;

    public static bool HasTransparency(this ExportFormat format) => format != ExportFormat.Jpeg;

    public static bool HasQuality(this ExportFormat format) => format is ExportFormat.Jpeg or ExportFormat.Webp;
}
