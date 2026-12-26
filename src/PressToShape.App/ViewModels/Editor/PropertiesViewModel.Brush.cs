using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The Brush section: the settings of the tool, which never change the document.</summary>
internal partial class PropertiesViewModel
{
    public bool ShowBrush => Sections.HasFlag(PropertiesSection.Brush);

    [ObservableProperty] public partial bool IsBrushExpanded { get; set; } = true;

    /// <summary>The stroke width of the next line.</summary>
    public NumberFieldViewModel BrushWidth { get; }

    public NumberFieldViewModel BrushSmoothing { get; }

    public bool TaperEnds
    {
        get => _state.Brush.TaperEnds;
        set => _state.Brush.TaperEnds = value;
    }

    public bool UsePressure
    {
        get => _state.Brush.UsePressure;
        set => _state.Brush.UsePressure = value;
    }

    public bool ExtendStrokes
    {
        get => _state.Brush.ExtendStrokes;
        set => _state.Brush.ExtendStrokes = value;
    }

    private void RefreshBrushValues()
    {
        BrushWidth.SetValue(_state.Brush.Width);
        BrushSmoothing.SetValue(_state.Brush.Smoothing);
        OnPropertyChanged(nameof(TaperEnds));
        OnPropertyChanged(nameof(UsePressure));
        OnPropertyChanged(nameof(ExtendStrokes));
        RefreshBarBrushValues();
    }
}
