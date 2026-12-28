using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The settings of the eraser and the knife, which never change the document.</summary>
internal sealed partial class PropertiesViewModel
{
    public bool ShowEraser => Sections.HasFlag(PropertiesSection.Eraser);

    [ObservableProperty] public partial bool IsEraserExpanded { get; set; } = true;

    public NumberFieldViewModel EraserSize { get; }

    /// <summary>Whether the knife cuts straight lines, as with Shift.</summary>
    public bool IsKnifeStraight
    {
        get => _state.Cut.IsKnifeStraight;
        set => _state.Cut.IsKnifeStraight = value;
    }

    private void RefreshCutValues()
    {
        EraserSize.SetValue(_state.Cut.EraserWidth);
        OnPropertyChanged(nameof(IsKnifeStraight));
    }
}
