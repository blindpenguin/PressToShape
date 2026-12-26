using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

// The Width section: the width at the selected width point and the line shapes for the selected lines.
internal sealed partial class PropertiesViewModel
{
    private const double DefaultNibAngle = 45;

    private double _nibAngle = DefaultNibAngle;

    /// <summary>Whether the section is shown: the tool is Width or a selection tool, and a path, rectangle or ellipse is selected.</summary>
    public bool ShowWidth => _state.ActiveTool is Tool.Width or Tool.Select or Tool.DirectSelect && _state.WidthTargets().Count > 0;

    /// <summary>Whether the field and the delete button of one point are shown.</summary>
    public bool ShowWidthPoint => _state.ActiveTool == Tool.Width && _state.SelectedWidthPoint is not null;

    [ObservableProperty] public partial bool IsWidthExpanded { get; set; } = true;

    /// <summary>The width at the selected point in percent of the stroke width.</summary>
    public NumberFieldViewModel PointWidth { get; }

    /// <summary>The angle of the Nib preset in degrees. A setting of the panel, which changes nothing by itself.</summary>
    public NumberFieldViewModel NibAngle { get; }

    [RelayCommand]
    private void ApplyWidthPreset(WidthPresetType preset) => _state.ApplyWidthPreset(preset, _nibAngle);

    [RelayCommand]
    private void DeleteWidthPoint() => _state.DeleteSelectedWidthPoint();

    private void SetPointWidth(double percent) => _state.SetSelectedWidthFactor(percent / 100);

    private void SetNibAngle(double angle)
    {
        _nibAngle = angle;
        NibAngle.SetValue(angle);
    }

    private void RefreshWidthValues()
    {
        NibAngle.SetValue(_nibAngle);
        PointWidth.SetValue(_state.SelectedWidthFactor * 100);
        OnPropertyChanged(nameof(ShowWidth));
        OnPropertyChanged(nameof(ShowWidthPoint));
    }
}
