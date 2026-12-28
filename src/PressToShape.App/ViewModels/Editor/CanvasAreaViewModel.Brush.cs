using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Brush;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the canvas shows for the Brush: the ring at the pointer and the ends of the line it can carry on.</summary>
internal partial class CanvasAreaViewModel
{
    /// <summary>A ring smaller than this across, in screen pixels, cannot be seen, so the crosshair marks the position instead.</summary>
    private const double MinimumRingPixels = 6;

    // Where a mouse or pen last was on the canvas, in screen pixels. Null for a finger and outside the canvas.
    private (double X, double Y)? _brushPointer;

    public bool IsBrushTool => _state.ActiveTool == Tool.Brush;

    /// <summary>Whether the active tool draws lines, so that a quick second press starts another line and is no double-click.</summary>
    public bool IsStrokeTool => IsBrushTool || _state.IsSketchLayerActive;

    /// <summary>The ring that stands for the pointer of the Brush, or <c>null</c> when the pointer is something else.</summary>
    public ScreenBrushRing? BrushRing =>
        _brushPointer is var (x, y) && CursorType == CanvasCursorType.Hidden ? new ScreenBrushRing(x, y, BrushDiameter) : null;

    // The type of the pointer that hovers, which decides how near to an end it has to be.
    private InputPointerType _brushPointerType;

    /// <summary>The marks at the ends of the line the next stroke can carry on, or null without one. Not while something is dragged.</summary>
    public ScreenBrushEnds? BrushEnds
    {
        get
        {
            if (!IsBrushTool || _state.IsDragInProgress
                || _interaction.BrushEnds(_brushPointer is var (x, y) ? (ToDocumentX(x), ToDocumentY(y)) : null, _brushPointerType) is not { } ends)
            {
                return null;
            }

            (double X, double Y) OnScreen((double X, double Y) point) =>
                (OriginX + (point.X * ZoomPercent / 100), OriginY + (point.Y * ZoomPercent / 100));
            return new ScreenBrushEnds(OnScreen(ends.Start), OnScreen(ends.End), ends.Near);
        }
    }

    private double BrushDiameter => _state.Brush.Width * ZoomPercent / 100;

    /// <summary>
    /// The <c>[</c> and <c>]</c> keys: a narrower or wider brush. Does nothing with another
    /// tool or during a drag.
    /// </summary>
    /// <returns>Whether the key was for the Brush.</returns>
    public bool StepBrushWidth(bool wider)
    {
        if (!IsBrushTool || _state.IsDragInProgress)
        {
            return false;
        }

        _state.Brush.Width = BrushPreferences.Step(_state.Brush.Width, wider, BrushPreferences.MaxWidth);
        return true;
    }

    /// <summary>
    /// The pen or mouse of the Brush moved through these positions, in screen pixels, all reported by one event. The shown line is
    /// updated once, and the ring goes to the last position.
    /// </summary>
    public void BrushMoved(IReadOnlyList<(double X, double Y, double? Pressure)> positions)
    {
        if (_pressClaimed || !IsBrushing || positions.Count == 0)
        {
            return;
        }

        var (x, y, _) = positions[^1];
        _longPress.Move(x, y);
        PressPosition = (x, y);
        if (_brushPointer is not null)
        {
            SetBrushPointer((x, y));
        }

        TrackPointer(x, y);
        _interaction.BrushMoved([.. positions.Select(p => new BrushSample(ToDocumentX(p.X), ToDocumentY(p.Y), p.Pressure))]);
    }

    private void SetBrushPointer((double X, double Y)? position)
    {
        if (_brushPointer != position)
        {
            _brushPointer = position;
            OnPropertyChanged(nameof(BrushRing));

            // There are no marks during a drag, and a pen movement must not rebuild them.
            if (!_state.IsDragInProgress)
            {
                OnPropertyChanged(nameof(BrushEnds));
            }
        }
    }

    private void NotifyBrushChanged()
    {
        OnPropertyChanged(nameof(CursorType));
        OnPropertyChanged(nameof(BrushRing));
        OnPropertyChanged(nameof(BrushEnds));
    }
}
