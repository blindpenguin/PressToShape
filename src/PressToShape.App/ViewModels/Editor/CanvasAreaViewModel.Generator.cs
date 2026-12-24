using System;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// What the handles of a generator tell: their name on hover, their value while dragged, and the cursor.
internal sealed partial class CanvasAreaViewModel
{
    // How far the label lies from the pointer, in screen pixels.
    private const double LabelOffset = 20;

    private GeneratorHandleType? _hoverGenerator;
    private CopyHandle? _hoverCopy;
    private CopyEndType _hoverMarker;
    private double _pointerX;
    private double _pointerY;

    private void TrackPointer(double screenX, double screenY)
    {
        var moved = screenX != _pointerX || screenY != _pointerY;
        (_pointerX, _pointerY) = (screenX, screenY);
        if (moved && (_hoverMirror is not null || _interaction.IsMirrorDragging || _hoverGenerator is not null || _hoverCopy is not null || _hoverMarker != CopyEndType.None
            || _interaction.IsGeneratorDragging || _interaction.IsCopyDragging))
        {
            OnPropertyChanged(nameof(Overlay));
            OnPropertyChanged(nameof(CursorType));
        }
    }

    private void SetGeneratorHover(GeneratorHandleType? handle)
    {
        if (_hoverGenerator != handle)
        {
            _hoverGenerator = handle;
            OnPropertyChanged(nameof(Overlay));
            OnPropertyChanged(nameof(CursorType));
        }
    }

    private void SetCopyHover(CopyHandle? handle, CopyEndType marker)
    {
        if (_hoverCopy != handle || _hoverMarker != marker)
        {
            (_hoverCopy, _hoverMarker) = (handle, marker);
            OnPropertyChanged(nameof(Overlay));
            OnPropertyChanged(nameof(CursorType));
        }
    }

    // The label of a marker or of a handle of the open copy: the name on hover, the first or last value while dragged.
    private string? CopyText()
    {
        if (_interaction.DraggedCopyHandle is { } dragged)
        {
            if (_interaction.SelectedGenerator()?.Generator is not { } settings)
            {
                return null;
            }

            var variation = dragged switch
            {
                CopyHandleType.Size => settings.Size,
                CopyHandleType.Width => settings.Width,
                CopyHandleType.Height => settings.Height,
                CopyHandleType.Rotation => settings.Rotation,
                _ => settings.Opacity,
            };
            var value = _state.EditedCopy == CopyEndType.First ? variation.Start : variation.End;
            return value.ToString("0.#", _localizer?.Culture ?? System.Globalization.CultureInfo.InvariantCulture)
                + (dragged == CopyHandleType.Rotation ? "°" : " %");
        }

        if (_hoverCopy is { } handle)
        {
            return Translate(handle.Type switch
            {
                CopyHandleType.Size => Localizer.N("Size"),
                CopyHandleType.Width => Localizer.N("Width"),
                CopyHandleType.Height => Localizer.N("Height"),
                CopyHandleType.Rotation => Localizer.N("Rotation"),
                _ => Localizer.N("Opacity"),
            });
        }

        return _hoverMarker switch
        {
            CopyEndType.First => Translate(Localizer.N("First copy")),
            CopyEndType.Last => Translate(Localizer.N("Last copy")),
            _ => null,
        };
    }

    private CanvasCursorType CursorForCopyHandle(CopyHandleType handle)
    {
        if (handle == CopyHandleType.Rotation)
        {
            return CanvasCursorType.Rotate;
        }

        if (handle == CopyHandleType.Opacity)
        {
            return CanvasCursorType.ResizeWestEast;
        }

        if (_interaction.SelectedGenerator() is not { } generator || GeneratorCopyHandles.CopyOf(generator, _state.EditedCopy) is not { } copy)
        {
            return CanvasCursorType.Arrow;
        }

        // Out from the center of the copy to the pointer is the way a corner or a side is dragged.
        var degrees = Math.Atan2(ToDocumentY(_pointerY) - copy.CenterY, ToDocumentX(_pointerX) - copy.CenterX) * 180 / Math.PI;
        return ResizeCursor(degrees);
    }

    private static CanvasCursorType ResizeCursor(double direction)
    {
        var degrees = (direction % 180 + 180) % 180;
        return ((int)Math.Round(degrees / 45) % 4) switch
        {
            0 => CanvasCursorType.ResizeWestEast,
            1 => CanvasCursorType.ResizeNorthWestSouthEast,
            2 => CanvasCursorType.ResizeNorthSouth,
            _ => CanvasCursorType.ResizeNorthEastSouthWest,
        };
    }

    private void NotifyGeneratorDragEnded()
    {
        OnPropertyChanged(nameof(Overlay));
        OnPropertyChanged(nameof(CursorType));
    }

    // Adds the label and the measured spacing of the hovered or dragged handle.
    private SelectionOverlay WithGeneratorHint(SelectionOverlay overlay)
    {
        if (CopyText() is { } copyText)
        {
            return overlay with { GeneratorLabel = new ScreenLabel(new ScreenPoint(_pointerX + LabelOffset, _pointerY + LabelOffset), copyText) };
        }

        var dragged = _interaction.DraggedGeneratorHandle;
        if ((dragged ?? _hoverGenerator) is not { } handle || overlay.GeneratorHandles.Count == 0
            || _interaction.SelectedGenerator()?.Generator is not { } settings)
        {
            return overlay;
        }

        ScreenPoint ToScreen((double X, double Y) point) =>
            new(CanvasMapping.ToScreen(point.X, OriginX, ZoomPercent), CanvasMapping.ToScreen(point.Y, OriginY, ZoomPercent));

        var text = dragged is null ? Translate(NameOf(handle)) : ValueText(handle, GeneratorHandles.ValueOf(settings, handle));
        return overlay with
        {
            GeneratorLabel = new ScreenLabel(new ScreenPoint(_pointerX + LabelOffset, _pointerY + LabelOffset), text),
            GeneratorMeasure = GeneratorHandles.Measure(settings, handle) is var (from, to) ? new ScreenLine(ToScreen(from), ToScreen(to)) : null,
        };
    }

    private string Translate(string text) => _localizer?.T(text) ?? text;

    private static string NameOf(GeneratorHandleType handle) => handle switch
    {
        GeneratorHandleType.SpacingX => Localizer.N("Horizontal spacing"),
        GeneratorHandleType.SpacingY => Localizer.N("Vertical spacing"),
        GeneratorHandleType.Ring => Localizer.N("Radius"),
        GeneratorHandleType.SpiralRadius => Localizer.N("Spiral end radius"),
        GeneratorHandleType.ArcStart => Localizer.N("Starts at"),
        GeneratorHandleType.ArcEnd => Localizer.N("Arc"),
        GeneratorHandleType.AreaWidth => Localizer.N("Area width"),
        _ => Localizer.N("Area height"),
    };

    private string ValueText(GeneratorHandleType handle, double value)
    {
        var number = value.ToString("0.#", _localizer?.Culture ?? System.Globalization.CultureInfo.InvariantCulture);
        return handle switch
        {
            GeneratorHandleType.ArcStart or GeneratorHandleType.ArcEnd => number + "°",
            _ => number + " px",
        };
    }

    // The resize cursor that points along the drag, or a hand for what is moved along a ring.
    private CanvasCursorType CursorForGeneratorHandle(GeneratorHandleType handle)
    {
        if (handle is GeneratorHandleType.ArcStart or GeneratorHandleType.ArcEnd)
        {
            return _interaction.IsGeneratorDragging ? CanvasCursorType.ClosedHand : CanvasCursorType.OpenHand;
        }

        if (_interaction.SelectedGenerator()?.Generator is not { } settings)
        {
            return CanvasCursorType.Arrow;
        }

        return ResizeCursor(GeneratorHandles.DirectionOf(settings, handle, ToDocumentX(_pointerX), ToDocumentY(_pointerY)));
    }
}
