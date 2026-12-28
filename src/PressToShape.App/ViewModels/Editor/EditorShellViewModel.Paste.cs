using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

// Paste takes what was copied last: the objects of the app, or a picture or an SVG text that was put on the system clipboard afterwards.
internal abstract partial class EditorShellViewModel
{
    private readonly ISystemClipboard? _systemClipboard;

    private readonly SvgLoader _svg;

    // Whether the system clipboard held something to paste when it was last looked at. It enables Paste without copied objects.
    private bool _clipboardHasContent;

    /// <summary>Looks at the system clipboard again. The layout calls it when the app comes to the front.</summary>
    public async Task RefreshClipboardAsync()
    {
        if (_systemClipboard is not null)
        {
            _clipboardHasContent = await _systemClipboard.HasPictureAsync() || SvgLoader.IsSvgText(await _systemClipboard.ReadTextAsync());
            NotifyPasteCommands();
        }
    }

    [RelayCommand(CanExecute = nameof(CanPaste))]
    private Task PasteAsync() => PasteAsync(inPlace: false);

    [RelayCommand(CanExecute = nameof(CanPaste))]
    private Task PasteInPlaceAsync() => PasteAsync(inPlace: true);

    private bool CanPaste() => Editor.CanPaste || (_clipboardHasContent && Images.CanImport);

    private async Task PasteAsync(bool inPlace)
    {
        var pictures = _systemClipboard is null ? [] : await _systemClipboard.ReadPicturesAsync();
        var text = pictures.Count > 0 || _systemClipboard is null ? null : await _systemClipboard.ReadTextAsync();
        var isSvg = SvgLoader.IsSvgText(text);
        _clipboardHasContent = pictures.Count > 0 || isSvg;
        if (pictures.Count > 0)
        {
            await Images.ImportAsync(pictures);
        }
        else if (isSvg)
        {
            await PasteSvgAsync(text!);
        }
        else
        {
            Editor.Paste(inPlace);
        }

        NotifyPasteCommands();
    }

    // The objects of an SVG text go to the active layer, whatever layers the text has, in the middle of what is visible.
    private async Task PasteSvgAsync(string text)
    {
        if (!Images.CanImport)
        {
            return;
        }

        var start = State.Document;
        var read = await _svg.ReadAsync(Encoding.UTF8.GetBytes(text));
        if (read.Error is { } error)
        {
            await TellAsync(_svg.ReasonOf(error));
            return;
        }

        // The drawing may have been changed while the text was read.
        if (!ReferenceEquals(State.Document, start))
        {
            return;
        }

        var shapes = read.Layers.SelectMany(Flattened).ToList();
        if (shapes.Count > 0)
        {
            var layerId = State.ActiveLayerId;
            if (!State.IsSketchLayerActive && !await Task.Run(() => ProjectFile.Fits(start.AddShapes(layerId, shapes))))
            {
                await TellAsync(_localizer.T("The drawing would get too large to be saved."));
                return;
            }

            var (x, y) = Canvas.ViewCenter;
            Canvas.CommitTextEditCommand.Execute(null);
            Editor.PasteCentered(shapes, x, y);
        }

        if (_svg.MessageOf(read.Notes, null) is { } message)
        {
            await TellAsync(message);
        }
    }

    private Task TellAsync(string message) => _messages?.ShowErrorAsync(message) ?? Task.CompletedTask;

    // What the layer showed stays on the shapes, which leave it.
    private static IEnumerable<Shape> Flattened(Layer layer) => layer.Shapes.Select(shape => shape with
    {
        IsVisible = shape.IsVisible && layer.IsVisible,
        Appearance = shape.Appearance with { Opacity = shape.Appearance.Opacity * layer.Opacity },
    });

    // The objects were copied or cut: they are the newest now, so an older picture must leave the system clipboard.
    private void OnObjectsCopied(object? sender, EventArgs e)
    {
        _clipboardHasContent = false;
        _ = _systemClipboard?.WriteMarkerAsync(Guid.NewGuid().ToString());
        NotifyPasteCommands();
    }
}
