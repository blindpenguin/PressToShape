using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Brush;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the canvas shows for the Brush and the eraser: the ring at the pointer and the ends of the line it can carry on.</summary>
internal partial class CanvasAreaViewModel
{
    /// <summary>A ring smaller than this across, in screen pixels, cannot be seen, so the crosshair marks the position instead.</summary>
    private const double MinimumRingPixels = 6;

    // Where a mouse or pen last was on the canvas, in screen pixels. Null for a finger and outside the canvas.
    private (double X, double Y)? _brushPointer;

    // Whether the eraser end of a stylus is over the canvas.
    private bool _isEraserEnd;

    public bool IsBrushTool => _state.ActiveTool == Tool.Brush;

    /// <summary>Whether the active tool draws lines, so that a quick second press starts another line and is no double-click.</summary>
    public bool IsStrokeTool => IsBrushTool || _state.IsSketchLayerActive || _state.ActiveTool is Tool.Eraser or Tool.Knife or Tool.Scissors;

    /// <summary>The ring that stands for the pointer of the Brush or the eraser, or <c>null</c> when the pointer is something else.</summary>
    public ScreenBrushRing? BrushRing =>
        _brushPointer is var (x, y) && CursorType == CanvasCursorType.Hidden ? new ScreenBrushRing(x, y, RingDiameter) : null;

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

    private double RingDiameter => RingWidth * ZoomPercent / 100;

    private double RingWidth => _isEraserEnd
        ? (_state.IsSketchLayerActive ? _state.Sketch.EraserSize : _state.Cut.EraserWidth)
        : _state.ActiveTool == Tool.Eraser ? _state.Cut.EraserWidth : _state.Brush.Width;

    private void SetEraserEnd(bool isEraser)
    {
        if (_isEraserEnd != isEraser)
        {
            _isEraserEnd = isEraser;
            NotifyBrushChanged();
        }
    }

    /// <summary>
    /// The <c>[</c> and <c>]</c> keys: a narrower or wider brush, eraser or knife gap. Does nothing with another
    /// tool or during a drag.
    /// </summary>
    /// <returns>Whether the key was for one of them.</returns>
    public bool StepBrushWidth(bool wider)
    {
        if (_state.ActiveTool is not (Tool.Brush or Tool.Eraser or Tool.Knife) || _state.IsDragInProgress)
        {
            return false;
        }

        if (_state.ActiveTool == Tool.Eraser)
        {
            _state.Cut.EraserWidth = BrushPreferences.Step(_state.Cut.EraserWidth, wider, CutPreferences.MaxWidth);
            return true;
        }

        if (_state.ActiveTool == Tool.Knife)
        {
            // The gap goes down to none, which the widths of a brush do not.
            var gap = _state.Cut.KnifeGap;
            _state.Cut.KnifeGap = wider || gap > 1 ? BrushPreferences.Step(gap, wider, CutPreferences.MaxGap) : 0;
            return true;
        }

        _state.Brush.Width = BrushPreferences.Step(_state.Brush.Width, wider, BrushPreferences.MaxWidth);
        return true;
    }

    /// <summary>
    /// The pen or mouse of the Brush moved through these positions, in screen pixels, all reported by one event. The shown line is
    /// updated once, and the ring goes to the last position.
    /// </summary>
    public void BrushMoved(IReadOnlyList<(double X, double Y, double? Pressure)> positions, bool shift = false)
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
        _lastMove = _lastMove with { X = x, Y = y, Shift = shift, Pressure = positions[^1].Pressure };
        shift = WithShift(shift);
        List<BrushSample> samples = [.. positions.Select(p => new BrushSample(ToDocumentX(p.X), ToDocumentY(p.Y), p.Pressure))];
        if (_interaction.IsCutDragging)
        {
            _interaction.CutMoved(samples, shift);
        }
        else
        {
            _interaction.BrushMoved(samples, shift);
        }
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
