using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The settings of the eraser, which never change the document.</summary>
internal sealed partial class PropertiesViewModel
{
    public bool ShowEraser => Sections.HasFlag(PropertiesSection.Eraser);

    [ObservableProperty] public partial bool IsEraserExpanded { get; set; } = true;

    public NumberFieldViewModel EraserSize { get; }

    private void RefreshCutValues() => EraserSize.SetValue(_state.Cut.EraserWidth);
}
