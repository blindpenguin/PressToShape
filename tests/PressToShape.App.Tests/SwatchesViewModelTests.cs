using PressToShape.Core.Images;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SwatchesViewModelTests
{
    private static (EditorState State, SwatchesViewModel Swatches) Create()
    {
        var state = new EditorState(Document.Create("L"));
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create());
        return (state, new SwatchesViewModel(properties));
    }

    [Fact]
    public void Commands_NothingSelected_ChangeThePreset()
    {
        var (state, swatches) = Create();

        swatches.SwapColorsCommand.Execute(null);

        Assert.Equal(Appearance.Default.Stroke, state.DefaultAppearance.Fill);

        swatches.ResetColorsCommand.Execute(null);

        Assert.Equal(Appearance.Default, state.DefaultAppearance);
    }

    [Fact]
    public void Commands_OnlyAnImageSelected_AreDisabled()
    {
        var (state, swatches) = Create();
        var image = new ImageShape { Picture = PictureData.TryCreate(ImageImportTests.Png(10, 10))!, Width = 10, Height = 10 };

        state.Edit(HistoryStepType.ImportImage, d => d.AddShape(state.ActiveLayerId, image));
        state.SetSelection([image.Id]);

        Assert.False(swatches.IsEnabled);
        Assert.False(swatches.SwapColorsCommand.CanExecute(null));
        Assert.False(swatches.ResetColorsCommand.CanExecute(null));
    }
}
