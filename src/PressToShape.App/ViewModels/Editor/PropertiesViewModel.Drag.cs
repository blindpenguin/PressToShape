using PressToShape.Core.Brush;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The values the settings bar of the tablet changes with a slider.</summary>
internal enum SliderTargetType
{
    StrokeWidth,
    Opacity,
    FontSize,
    BrushWidth,
    BrushSmoothing,
    SketchSize,
    EraserSize,
    KnifeGap,
}

/// <summary>
/// Slider drags: the canvas shows every value, and letting go records one step. The brush settings are preferences without a history, and
/// with the Brush a change of width or color also goes to the one selected line.
/// </summary>
internal sealed partial class PropertiesViewModel
{
    private SliderTargetType? _sliderDrag;
    private double? _sliderValue;

    /// <summary>The width of the next stroke, or of the selected line. Changing it sets both.</summary>
    public NumberFieldViewModel BarBrushWidth { get; }

    /// <summary>The color of the next stroke, or of the selected line. Changing it sets both.</summary>
    public ColorFieldViewModel BrushColor { get; }

    /// <summary>The one selected open line, which the brush settings change too.</summary>
    private PathShape? SelectedLine => SelectedShapes() is [PathShape path] && PathExtension.IsSimpleOpen(path) ? path : null;

    /// <summary>A slider started to move. The changes until <see cref="EndSliderDrag"/> are one step.</summary>
    public void BeginSliderDrag(SliderTargetType target)
    {
        _sliderDrag = target;
        _sliderValue = null;
        if (target == SliderTargetType.Opacity)
        {
            BeginOpacityDrag();
        }
    }

    /// <summary>Shows the slider's value. Ignored unless a drag began.</summary>
    public void PreviewSlider(double value)
    {
        if (_sliderDrag is not { } target || !double.IsFinite(value))
        {
            return;
        }

        _sliderValue = value;
        switch (target)
        {
            case SliderTargetType.Opacity:
                PreviewOpacity(value);
                break;
            case SliderTargetType.StrokeWidth:
                PreviewColor(appearance => appearance with { StrokeWidth = value });
                break;
            case SliderTargetType.FontSize:
                PreviewFontSize(value);
                break;
            case SliderTargetType.BrushWidth when SelectedLine is not null:
                Preview(shape => shape with { Appearance = shape.Appearance with { StrokeWidth = value } });
                break;
        }
    }

    /// <summary>The slider was let go. Records what was shown.</summary>
    public void EndSliderDrag()
    {
        if (_sliderDrag is not { } target)
        {
            return;
        }

        _sliderDrag = null;
        if (target == SliderTargetType.Opacity)
        {
            EndOpacityDrag();
            return;
        }

        if (_sliderValue is not { } value)
        {
            return;
        }

        var previewed = _previewBase is not null;
        switch (target)
        {
            case SliderTargetType.StrokeWidth when previewed:
                CommitPreview(HistoryStepType.ChangeStrokeWidth);
                break;
            case SliderTargetType.FontSize when previewed:
                CommitPreview(HistoryStepType.FormatText);
                break;
            case SliderTargetType.BrushWidth:
                _state.Brush.Width = value;
                if (previewed)
                {
                    CommitPreview(HistoryStepType.ChangeStrokeWidth);
                }

                break;
            case SliderTargetType.BrushSmoothing:
                _state.Brush.Smoothing = value;
                break;
            case SliderTargetType.EraserSize:
                _state.Cut.EraserWidth = value;
                break;
            case SliderTargetType.KnifeGap:
                _state.Cut.KnifeGap = value;
                break;
            case SliderTargetType.SketchSize:
                SetSketchSize(value);
                break;
        }
    }

    private void PreviewFontSize(double size)
    {
        var change = new TextFormatChange(FontSize: size);
        _state.RememberTextFormat(change);
        if (_state.TextEdit is { } edit)
        {
            FormatDraft(edit, change);
            return;
        }

        var texts = SelectedTexts();
        if (texts.Count == 0)
        {
            return;
        }

        _previewBase ??= _state.Document;
        _state.Preview(Formatted(_previewBase, _state.SelectedShapeIds, texts, change));
    }

    private void SetBarBrushWidth(double width)
    {
        _state.Brush.Width = width;
        if (SelectedLine is not null)
        {
            _editor.Apply(HistoryStepType.ChangeStrokeWidth, shape => shape with { Appearance = shape.Appearance with { StrokeWidth = width } });
        }
    }

    private void PreviewBrushColor(Color? color)
    {
        _state.DefaultAppearance = _state.DefaultAppearance with { Stroke = color };
        if (SelectedLine is not null)
        {
            Preview(shape => shape with { Appearance = shape.Appearance with { Stroke = color } });
        }
    }

    private void SetBrushColorNow(Color? color)
    {
        _state.DefaultAppearance = _state.DefaultAppearance with { Stroke = color };
        if (SelectedLine is not null)
        {
            _editor.Apply(HistoryStepType.ChangeStroke, shape => shape with { Appearance = shape.Appearance with { Stroke = color } });
        }

        if (color is { } value)
        {
            AddRecent(value);
        }

        RefreshBarBrushValues();
    }

    private void RefreshBarBrushValues()
    {
        var line = SelectedLine;
        BarBrushWidth.SetValue(line?.Appearance.StrokeWidth ?? _state.Brush.Width);

        // As the Brush paints: the stroke, or the fill without one.
        var defaults = _state.DefaultAppearance;
        BrushColor.SetValue(line?.Appearance.Stroke ?? defaults.Stroke ?? defaults.Fill, mixed: false);
    }
}
