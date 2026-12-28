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
/// and they are selected. An SVG among them adds its layers above the active one instead, at its own coordinates, in the same step. What cannot be imported is named in one message and leaves the drawing as it was. While it runs, the editor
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

    private readonly SvgLoader? _svg;

    /// <param name="svg">Reads SVG files. Without it they are not taken.</param>
    public ImageImport(EditorState state, IPictureImporter importer, IMessageDialogs messages, ILocalizer localizer, SvgLoader? svg = null)
    {
        _svg = svg;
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
    /// <returns>Whether at least one image or layer was added, or a picture floats over a sketch.</returns>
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
        var layers = new List<Layer>();
        var notes = new List<string>();
        SetBusy(true);
        try
        {
            var known = Pictures(start).Distinct().ToDictionary(picture => picture);
            foreach (var source in sources)
            {
                var (bytes, unread) = await ReadBytesAsync(source);
                if (bytes is not null && _svg is not null && await Task.Run(() => SvgLoader.IsSvg(bytes)))
                {
                    await ReadLayersAsync(_svg, source, bytes, start, layers, notes, failures);
                    continue;
                }

                var (picture, reason) = bytes is null ? (null, unread) : await DecodeAsync(bytes);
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
        var current = ReferenceEquals(_state.Document, start);
        var added = current && images.Count + floating.Count + layers.Count > 0;
        if (added)
        {
            if (images.Count > 0 || layers.Count > 0)
            {
                Add(layerId, images, layers);
            }

            if (floating.Count > 0)
            {
                _state.BeginPictures(layerId, floating);
            }
        }

        if (failures.Count > 0)
        {
            await _messages.ShowErrorAsync(_localizer.T("These files were not imported:") + "\n\n" + string.Join("\n", failures));
        }

        foreach (var note in notes)
        {
            await _messages.ShowErrorAsync(note);
        }

        return added;
    }

    // One history step. New layers become active; without them the images are selected.
    private void Add(Guid layerId, List<ImageShape> images, List<Layer> layers)
    {
        _state.Edit(layers.Count > 0 ? HistoryStepType.ImportSvg : HistoryStepType.ImportImage, document =>
        {
            var changed = images.Count > 0 ? document.AddShapes(layerId, images) : document;
            var index = changed.Layers.Select(layer => layer.Id).ToList().IndexOf(layerId) + 1;
            foreach (var layer in layers)
            {
                changed = changed.InsertLayer(index++, layer);
            }

            return changed;
        });

        _state.ActiveTool = Tool.Select;
        if (layers.Count > 0)
        {
            _state.ActiveLayerId = layers[^1].Id;
            _state.ClearSelection();
            _state.LeaveAllGroups();
        }
        else
        {
            _state.SetSelection(images.Select(image => image.Id));
        }
    }

    // Takes the layers of an SVG, with names that are not taken yet.
    private async Task ReadLayersAsync(
        SvgLoader svg, PictureSource source, byte[] bytes, Document document, List<Layer> layers, List<string> notes, List<string> failures)
    {
        var name = NameOf(_localizer, source);
        var read = await svg.ReadAsync(bytes);
        if (read.Error is { } error)
        {
            failures.Add($"{name}: {svg.ReasonOf(error)}");
            return;
        }

        var used = document.Layers.Concat(layers).Select(layer => layer.Name).ToHashSet();
        var taken = read.Layers.Select(layer => layer with { Name = FreeName(layer.Name, used) }).ToList();
        var candidate = taken.Aggregate(document, (current, layer) => current.InsertLayer(current.Layers.Length, layer));
        if (!await Task.Run(() => ProjectFile.Fits(candidate)))
        {
            failures.Add($"{name}: {_localizer.T("The drawing would get too large to be saved.")}");
            return;
        }

        layers.AddRange(taken);
        if (svg.MessageOf(read.Notes, name) is { } message)
        {
            notes.Add(message);
        }
    }

    private string FreeName(string name, HashSet<string> used)
    {
        // A default name gets the next free default number, any other name a number behind it.
        var isDefault = name == _localizer.T("Layer 1");
        var free = name;
        for (var number = 2; !used.Add(free); number++)
        {
            free = isDefault
                ? string.Format(_localizer.Culture, _localizer.T("Layer {0}"), number)
                : string.Format(_localizer.Culture, "{0} {1}", name, number);
        }

        return free;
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
        var (bytes, reason) = await ReadBytesAsync(source);
        return bytes is null ? (null, reason) : await DecodeAsync(bytes);
    }

    private async Task<(byte[]? Bytes, string? Reason)> ReadBytesAsync(PictureSource source)
    {
        try
        {
            return (await source.Read(), null);
        }
        catch (InvalidDataException)
        {
            return (null, ReasonOf(_localizer, PictureImportError.TooLarge));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or NotSupportedException or ArgumentException)
        {
            return (null, _localizer.T("The file cannot be read."));
        }
    }

    private async Task<(PictureData? Picture, string? Reason)> DecodeAsync(byte[] bytes)
    {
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
