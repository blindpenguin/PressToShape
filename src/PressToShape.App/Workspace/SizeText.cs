using System.Globalization;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Workspace;

/// <summary>An artboard size as the text of a number field in a unit: what New Document and Document Settings have in common.</summary>
internal static class SizeText
{
    public static bool TryGetPx(string text, SizeUnit unit, CultureInfo culture, out double px)
    {
        px = 0;
        if (!NumberParsing.TryParse(text, culture, out var value))
        {
            return false;
        }

        px = DocumentSize.ToPx(value, unit);
        return DocumentSize.IsValidPx(px);
    }

    public static string Format(double px, SizeUnit unit, CultureInfo culture) => DocumentSize.FromPx(px, unit).ToString("0.##", culture);

    /// <summary>The text in another unit. A value that is not a number is left as the user typed it.</summary>
    public static string Convert(string text, SizeUnit from, SizeUnit to, CultureInfo culture) =>
        NumberParsing.TryParse(text, culture, out var value) ? Format(DocumentSize.ToPx(value, from), to, culture) : text;

    /// <summary>The error under a field, or <c>null</c>. An empty field shows none.</summary>
    public static string? Error(string text, SizeUnit unit, ILocalizer localizer) =>
        string.IsNullOrWhiteSpace(text) || TryGetPx(text, unit, localizer.Culture, out _)
            ? null
            : string.Format(
                localizer.Culture,
                localizer.T("Enter a size from {0} to {1} px."),
                DocumentSize.MinPx.ToString("0", localizer.Culture),
                DocumentSize.MaxPx.ToString("0", localizer.Culture));
}
