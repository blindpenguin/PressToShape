using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>A picture that is about to be imported: the name the user knows it by, and how to get its content.</summary>
internal sealed record PictureSource(string Name, Func<Task<byte[]>> Read);

/// <summary>
/// Puts pictures into the drawing, from wherever they come: each becomes an image on the active layer, all of them as one history step,
/// and they are selected. What cannot be imported is named in one message and leaves the drawing as it was. While it runs, the editor
/// state counts it as a drag in progress, which keeps other edits from running.
/// </summary>
internal sealed class ImageImport
{
    /// <summary>The distance in document units between pictures that are imported together.</summary>
    public const double Offset = 10;

    private readonly EditorState _state;
    private readonly IPictureImporter _importer;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;

    public ImageImport(EditorState state, IPictureImporter importer, IMessageDialogs messages, ILocalizer localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _importer = importer ?? throw new ArgumentNullException(nameof(importer));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
    }

    /// <summary>Raised when <see cref="IsBusy"/> changes.</summary>
    public event EventHandler? BusyChanged;

    public bool IsBusy { get; private set; }

    /// <summary>Whether pictures can be imported now: the active layer is visible and not locked, and nothing else is going on.</summary>
    public bool CanImport => !IsBusy && !_state.IsDragInProgress && ActiveLayerAcceptsShapes();

    /// <summary>Imports the pictures. Does nothing when <see cref="CanImport"/> is false.</summary>
    /// <param name="sources">The pictures, in the order they are stacked, bottom first.</param>
    /// <param name="center">Where the first picture is centered, in document units. <c>null</c> is the middle of the artboard.</param>
    /// <returns>Whether at least one image was added, or floats over a sketch.</returns>
    public async Task<bool> ImportAsync(IReadOnlyList<PictureSource> sources, (double X, double Y)? center = null)
    {
        ArgumentNullException.ThrowIfNull(sources);
        if (!CanImport || sources.Count == 0)
        {
            return false;
        }

        var intoSketch = _state.IsSketchLayerActive;
        var start = _state.Document;
        var layerId = _state.ActiveLayerId;
        var images = new List<ImageShape>();
        var floating = new List<FloatingSketch>();
        var failures = new List<string>();
        SetBusy(true);
        try
        {
            var known = Pictures(start).Distinct().ToDictionary(picture => picture);
            foreach (var source in sources)
            {
                var (picture, reason) = await ReadAsync(source);
                if (picture is null)
                {
                    failures.Add($"{NameOf(_localizer, source)}: {reason}");
                    continue;
                }

                // A sketch takes the pixels, so nothing of the file stays.
                if (intoSketch)
                {
                    if (await Task.Run(() => SketchPicture.TryDecode(picture)) is not { } pixels)
                    {
                        failures.Add($"{NameOf(_localizer, source)}: {ReasonOf(_localizer, PictureImportError.Damaged)}");
                        continue;
                    }

                    var box = Placed(picture, start, center, floating.Count * Offset);
                    floating.Add(new FloatingSketch(pixels, box.X, box.Y, box.Width, box.Height));
                    continue;
                }

                // One instance for equal pictures, so their bytes and bitmap exist once.
                if (!known.TryAdd(picture, picture))
                {
                    picture = known[picture];
                }

                var image = Placed(picture, start, center, images.Count * Offset);
                if (!await FitsInAFileAsync(start, layerId, [.. images, image]))
                {
                    failures.Add($"{NameOf(_localizer, source)}: {_localizer.T("The drawing would get too large to be saved.")}");
                    continue;
                }

                images.Add(image);
            }
        }
        finally
        {
            SetBusy(false);
        }

        // The drawing may have been replaced while the pictures were read.
        var added = images.Count + floating.Count > 0 && ReferenceEquals(_state.Document, start);
        if (added && intoSketch)
        {
            _state.BeginPictures(layerId, floating);
        }
        else if (added)
        {
            _state.Edit(HistoryStepType.ImportImage, document => document.AddShapes(layerId, images));
            _state.ActiveTool = Tool.Select;
            _state.SetSelection(images.Select(image => image.Id));
        }

        if (failures.Count > 0)
        {
            await _messages.ShowErrorAsync(_localizer.T("These pictures were not imported:") + "\n\n" + string.Join("\n", failures));
        }

        return added;
    }

    /// <summary>Reads the picture for a reference. Null if it cannot be used, which the user is told.</summary>
    public async Task<PictureData?> ReadReferenceAsync(PictureSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var start = _state.Document;
        var layerId = _state.ActiveLayerId;
        var (picture, reason) = await ReadAsync(source);
        if (picture is not null)
        {
            var candidate = start.UpdateLayer(layerId, layer => layer.Sketch is { } sketch
                ? layer with { Sketch = sketch with { Reference = Placed(picture, start, center: null, offset: 0) } }
                : layer);
            if (await Task.Run(() => ProjectFile.Fits(candidate)))
            {
                return picture;
            }

            reason = _localizer.T("The drawing would get too large to be saved.");
        }

        await _messages.ShowErrorAsync($"{NameOf(_localizer, source)}: {reason}");
        return null;
    }

    private async Task<(PictureData? Picture, string? Reason)> ReadAsync(PictureSource source)
    {
        byte[] bytes;
        try
        {
            bytes = await source.Read();
        }
        catch (InvalidDataException)
        {
            return (null, ReasonOf(_localizer, PictureImportError.TooLarge));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or NotSupportedException or ArgumentException)
        {
            return (null, _localizer.T("The file cannot be read."));
        }

        var result = await _importer.ImportAsync(bytes);
        return result.Picture is { } picture ? (picture, null) : (null, ReasonOf(_localizer, result.Error!.Value));
    }

    /// <summary>What to call a picture in a message. A shared file may come without a name.</summary>
    public static string NameOf(ILocalizer localizer, PictureSource source) =>
        string.IsNullOrWhiteSpace(source.Name) ? localizer.T("Picture") : source.Name;

    /// <summary>Why a picture was not imported, in the user's language.</summary>
    public static string ReasonOf(ILocalizer localizer, PictureImportError error) => error switch
    {
        PictureImportError.TooLarge => localizer.T("The picture is too large."),
        PictureImportError.Damaged => localizer.T("The picture is damaged."),
        _ => localizer.T("This is not a PNG, JPEG or WebP picture."),
    };

    // At one picture pixel for each document unit, made smaller only if it does not fit on the artboard.
    internal static ImageShape Placed(PictureData picture, Document document, (double X, double Y)? center, double offset)
    {
        var scale = Math.Min(1, Math.Min(document.ArtboardWidth / picture.Width, document.ArtboardHeight / picture.Height));
        var width = picture.Width * scale;
        var height = picture.Height * scale;
        var (x, y) = center ?? (document.ArtboardWidth / 2, document.ArtboardHeight / 2);
        return new ImageShape { Picture = picture, X = x - width / 2 + offset, Y = y - height / 2 + offset, Width = width, Height = height };
    }

    private static async Task<bool> FitsInAFileAsync(Document document, Guid layerId, IReadOnlyList<ImageShape> images)
    {
        var candidate = document.AddShapes(layerId, images);
        return await Task.Run(() => ProjectFile.Fits(candidate));
    }

    private static IEnumerable<PictureData> Pictures(Document document) =>
        document.Layers.SelectMany(layer => layer.Shapes).SelectMany(Pictures);

    private static IEnumerable<PictureData> Pictures(Shape shape) => shape switch
    {
        ImageShape image => [image.Picture],
        GroupShape group => group.Children.SelectMany(Pictures),
        _ => [],
    };

    private bool ActiveLayerAcceptsShapes() =>
        _state.Document.Layers.FirstOrDefault(layer => layer.Id == _state.ActiveLayerId) is { IsVisible: true, IsLocked: false };

    private void SetBusy(bool busy)
    {
        IsBusy = busy;
        _state.IsDragInProgress = busy;
        BusyChanged?.Invoke(this, EventArgs.Empty);
    }
}
