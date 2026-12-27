using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The Sketch section: the color and the sizes of the sketch tools, which never change the document.</summary>
internal sealed partial class PropertiesViewModel
{
    public bool ShowSketch => Sections.HasFlag(PropertiesSection.Sketch);

    [ObservableProperty] public partial bool IsSketchExpanded { get; set; } = true;

    /// <summary>The width of the active tool: the pencil or the eraser, which each keep their own.</summary>
    public NumberFieldViewModel SketchSize { get; }

    public ColorFieldViewModel SketchColor { get; }

    /// <summary>The fill has no size.</summary>
    public bool ShowSketchSize => _state.ActiveTool is Tool.Pencil or Tool.SketchEraser;

    /// <summary>The eraser has no color.</summary>
    public bool ShowSketchColor => _state.ActiveTool is Tool.Pencil or Tool.Fill;

    /// <summary>The largest size of the active tool.</summary>
    public double MaxSketchSize => _state.ActiveTool == Tool.SketchEraser ? SketchPreferences.MaxEraserSize : SketchPreferences.MaxPencilSize;

    private void SetSketchSize(double size)
    {
        if (_state.ActiveTool == Tool.SketchEraser)
        {
            _state.Sketch.EraserSize = size;
        }
        else
        {
            _state.Sketch.PencilSize = size;
        }

        // The field may hold a number outside the range of this tool.
        RefreshSketchValues();
    }

    private void PreviewSketchColor(Color? color)
    {
        if (color is { } value)
        {
            _state.Sketch.PreviewColor(value);
        }
    }

    private void CommitSketchColor()
    {
        _state.Sketch.SaveColor();
        AddRecent(_state.Sketch.Color);
    }

    private void SetSketchColorNow(Color? color)
    {
        if (color is { } value)
        {
            _state.Sketch.Color = value;
            AddRecent(value);
        }
    }

    private void RefreshSketchValues()
    {
        SketchSize.SetValue(_state.ActiveTool == Tool.SketchEraser ? _state.Sketch.EraserSize : _state.Sketch.PencilSize);
        SketchColor.SetValue(_state.Sketch.Color, mixed: false);
        OnPropertyChanged(nameof(ShowSketchSize));
        OnPropertyChanged(nameof(ShowSketchColor));
        OnPropertyChanged(nameof(MaxSketchSize));
    }
}
