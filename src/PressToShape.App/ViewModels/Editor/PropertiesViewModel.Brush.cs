using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The Brush section: the settings of the tool, which never change the document.</summary>
internal partial class PropertiesViewModel
{
    public bool ShowBrush => Sections.HasFlag(PropertiesSection.Brush);

    [ObservableProperty] public partial bool IsBrushExpanded { get; set; } = true;

    public bool IsLineMode => _state.Brush.Mode == BrushModeType.Line;

    public bool IsFilledMode => _state.Brush.Mode == BrushModeType.Filled;

    /// <summary>The width of a filled stroke.</summary>
    public NumberFieldViewModel BrushWidth { get; }

    public NumberFieldViewModel BrushSmoothing { get; }

    /// <summary>The stroke width of the next line. The field of the Appearance section is empty without a selection.</summary>
    public NumberFieldViewModel LineWidth { get; }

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

    [RelayCommand]
    private void UseLineMode() => _state.Brush.Mode = BrushModeType.Line;

    [RelayCommand]
    private void UseFilledMode() => _state.Brush.Mode = BrushModeType.Filled;

    private void RefreshBrushValues()
    {
        BrushWidth.SetValue(_state.Brush.Width);
        BrushSmoothing.SetValue(_state.Brush.Smoothing);
        LineWidth.SetValue(_state.DefaultAppearance.StrokeWidth);
        OnPropertyChanged(nameof(IsLineMode));
        OnPropertyChanged(nameof(IsFilledMode));
        OnPropertyChanged(nameof(TaperEnds));
        OnPropertyChanged(nameof(UsePressure));
    }
}
