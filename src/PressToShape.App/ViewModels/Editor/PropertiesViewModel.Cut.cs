using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The settings of the eraser and the knife, which never change the document.</summary>
internal sealed partial class PropertiesViewModel
{
    public bool ShowEraser => Sections.HasFlag(PropertiesSection.Eraser);

    [ObservableProperty] public partial bool IsEraserExpanded { get; set; } = true;

    public NumberFieldViewModel EraserSize { get; }

    public bool ShowKnife => Sections.HasFlag(PropertiesSection.Knife);

    [ObservableProperty] public partial bool IsKnifeExpanded { get; set; } = true;

    public NumberFieldViewModel KnifeGap { get; }

    private void RefreshCutValues()
    {
        EraserSize.SetValue(_state.Cut.EraserWidth);
        KnifeGap.SetValue(_state.Cut.KnifeGap);
    }
}
