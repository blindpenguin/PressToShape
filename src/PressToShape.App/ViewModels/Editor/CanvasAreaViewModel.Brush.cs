using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the canvas shows for the Brush: the filled stroke being drawn and the ring at the pointer.</summary>
internal partial class CanvasAreaViewModel
{
    /// <summary>A ring smaller than this across, in screen pixels, cannot be seen, so the crosshair marks the position instead.</summary>
    private const double MinimumRingPixels = 6;

    private const double MaxLineWidth = 1000;

    // Where a mouse or pen last was on the canvas, in screen pixels. Null for a finger and outside the canvas.
    private (double X, double Y)? _brushPointer;

    public bool IsBrushTool => _state.ActiveTool == Tool.Brush;

    /// <summary>The filled stroke being drawn, in screen pixels.</summary>
    public ScreenBrushStroke? BrushStroke =>
        _state.BrushStroke is { } stroke ? CanvasScene.BuildBrushStroke(stroke, ZoomPercent, OriginX, OriginY) : null;

    /// <summary>The ring that stands for the pointer of the Brush, or <c>null</c> when the pointer is something else.</summary>
    public ScreenBrushRing? BrushRing =>
        _brushPointer is var (x, y) && CursorType == CanvasCursorType.Hidden ? new ScreenBrushRing(x, y, BrushDiameter) : null;

    private double BrushDiameter =>
        (_state.Brush.Mode == BrushModeType.Filled ? _state.Brush.Width : _state.DefaultAppearance.StrokeWidth) * ZoomPercent / 100;

    /// <summary>
    /// The <c>[</c> and <c>]</c> keys: a narrower or wider brush, or line while the Brush draws lines. Does nothing with another
    /// tool or during a drag.
    /// </summary>
    /// <returns>Whether the key was for the Brush.</returns>
    public bool StepBrushWidth(bool wider)
    {
        if (!IsBrushTool || _state.IsDragInProgress)
        {
            return false;
        }

        if (_state.Brush.Mode == BrushModeType.Filled)
        {
            _state.Brush.Width = BrushPreferences.Step(_state.Brush.Width, wider, BrushPreferences.MaxWidth);
        }
        else
        {
            var appearance = _state.DefaultAppearance;
            _state.DefaultAppearance = appearance with { StrokeWidth = BrushPreferences.Step(appearance.StrokeWidth, wider, MaxLineWidth) };
        }

        return true;
    }

    private void SetBrushPointer((double X, double Y)? position)
    {
        if (_brushPointer != position)
        {
            _brushPointer = position;
            OnPropertyChanged(nameof(BrushRing));
        }
    }

    private void NotifyBrushChanged()
    {
        OnPropertyChanged(nameof(BrushStroke));
        OnPropertyChanged(nameof(CursorType));
        OnPropertyChanged(nameof(BrushRing));
    }
}
