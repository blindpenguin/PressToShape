using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// Reads SVG files and texts for opening, importing and pasting, off the calling context, and words what the user is told about them.
/// </summary>
internal sealed class SvgLoader
{
    private readonly ITextMeasurer _measurer;
    private readonly IPictureImporter _pictures;
    private readonly ILocalizer _localizer;

    public SvgLoader(ITextMeasurer measurer, IPictureImporter pictures, ILocalizer localizer)
    {
        _measurer = measurer ?? throw new ArgumentNullException(nameof(measurer));
        _pictures = pictures ?? throw new ArgumentNullException(nameof(pictures));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
    }

    /// <summary>Whether the content of a file is SVG, plain or compressed.</summary>
    public static bool IsSvg(byte[] file) => SvgImport.IsSvg(file);

    /// <summary>Whether a text, such as one on the clipboard, is SVG.</summary>
    public static bool IsSvgText(string? text) =>
        text is not null && text.AsSpan().TrimStart().StartsWith("<", StringComparison.Ordinal) && IsSvg(Encoding.UTF8.GetBytes(text));

    public Task<SvgImportResult> ReadAsync(byte[] file, CancellationToken cancellation = default)
    {
        var options = new SvgImportOptions(
            _measurer,
            async (bytes, token) => (await _pictures.ImportAsync(bytes, token).ConfigureAwait(false)).Picture,
            DocumentSize.MaxPx,
            _localizer.T("Layer 1"));
        return Task.Run(() => SvgImport.ReadAsync(file, options, cancellation), cancellation);
    }

    /// <summary>Why nothing was read.</summary>
    public string ReasonOf(SvgImportError error) => error switch
    {
        SvgImportError.TooLarge => _localizer.T("The file is too large."),
        SvgImportError.TooManyObjects => _localizer.T("The file has too many objects."),
        SvgImportError.TooManyNodes => _localizer.T("The file has too many path points."),
        SvgImportError.TooDeep => _localizer.T("The file has groups nested too deeply."),
        SvgImportError.PageTooLarge => _localizer.T("The page of the file is too large."),
        _ => _localizer.T("This is not an SVG file."),
    };

    /// <summary>The one message about what was left out or changed, or <c>null</c> if everything was read as it was.</summary>
    /// <param name="name">The name of the file, or <c>null</c> for pasted text.</param>
    public string? MessageOf(IReadOnlyList<SvgNote> notes, string? name)
    {
        ArgumentNullException.ThrowIfNull(notes);
        if (notes.Count == 0)
        {
            return null;
        }

        var heading = name is null
            ? _localizer.T("Some things in the pasted SVG were left out or changed:")
            : string.Format(_localizer.Culture, _localizer.T("Some things in “{0}” were left out or changed:"), name);
        return heading + "\n\n" + string.Join("\n", notes.Select(LineOf));
    }

    private string LineOf(SvgNote note)
    {
        var pattern = note.Type switch
        {
            SvgNoteType.Filter => _localizer.T("Filters were left out ({0})."),
            SvgNoteType.Pattern => _localizer.T("Pattern fills were replaced ({0})."),
            SvgNoteType.Marker => _localizer.T("Line markers such as arrow heads were left out ({0})."),
            SvgNoteType.GradientSpread => _localizer.T("Repeating gradients end in their last color instead ({0})."),
            SvgNoteType.DashPattern => _localizer.T("Dash patterns were shortened to one dash and gap ({0})."),
            SvgNoteType.Slant => _localizer.T("Slanted rectangles, ellipses, texts or pictures were straightened ({0})."),
            SvgNoteType.MirroredText => _localizer.T("Mirrored texts are not mirrored ({0})."),
            SvgNoteType.UnevenScale => _localizer.T("Unevenly stretched line widths or texts were made even ({0})."),
            SvgNoteType.MixedTextStyle => _localizer.T("Texts with mixed styles use the style of their start ({0})."),
            SvgNoteType.TextOnPath => _localizer.T("Texts on a path are straight ({0})."),
            SvgNoteType.LinkedPicture => _localizer.T("Linked pictures were left out: {0}"),
            SvgNoteType.UnreadablePicture => _localizer.T("Embedded pictures could not be read ({0})."),
            SvgNoteType.StyleRule => _localizer.T("Style rules that are not supported were ignored ({0})."),
            SvgNoteType.UnsupportedElement => _localizer.T("Unsupported elements were left out: {0}"),
            SvgNoteType.DamagedElement => _localizer.T("Damaged elements were left out ({0})."),
            _ => _localizer.T("Objects over the limits of a drawing were left out or shortened ({0})."),
        };
        object argument = note.Type is SvgNoteType.LinkedPicture or SvgNoteType.UnsupportedElement
            ? string.Join(", ", note.Details)
            : note.Count;
        return string.Format(_localizer.Culture, pattern, argument);
    }
}
