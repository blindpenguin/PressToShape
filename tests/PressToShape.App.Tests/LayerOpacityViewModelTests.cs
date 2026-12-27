using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LayerOpacityViewModelTests
{
    [Fact]
    public void TypedOpacity_FadesTheActiveLayerAsOneStep()
    {
        var (state, list) = Setup();

        list.LayerOpacity.Text = "40";
        list.LayerOpacity.Commit();

        Assert.Equal(0.4, state.Document.Layers[0].Opacity);
        Assert.Equal(40, list.LayerOpacitySliderValue);
        Assert.Equal(HistoryStepType.ChangeLayerOpacity, state.History.Steps.Single());
    }

    [Fact]
    public void SliderDrag_RecordsOneStepWhenLetGo()
    {
        var (state, list) = Setup();

        list.BeginOpacityDrag();
        list.PreviewOpacity(80);
        list.PreviewOpacity(30);
        Assert.Empty(state.History.Steps);
        list.EndOpacityDrag();

        Assert.Equal(0.3, state.Document.Layers[0].Opacity);
        Assert.Single(state.History.Steps);
    }

    [Fact]
    public void Undo_ShowsTheEarlierOpacity()
    {
        var (state, list) = Setup();
        list.LayerOpacity.Text = "40";
        list.LayerOpacity.Commit();

        state.Undo();

        Assert.Equal(100, list.LayerOpacitySliderValue);
    }

    [Fact]
    public void PreviewOpacity_WithoutADrag_ChangesNothing()
    {
        var (state, list) = Setup();

        list.PreviewOpacity(10);

        Assert.Equal(1, state.Document.Layers[0].Opacity);
    }

    [Fact]
    public void Build_FadedLayer_PutsItsShapesInOneLayer()
    {
        var document = Document.Create("L");
        var layer = document.Layers[0].Id;
        document = document.AddShape(layer, new RectangleShape { Width = 10, Height = 10 });
        document = document.AddShape(layer, new RectangleShape { Width = 10, Height = 10 });

        var shapes = CanvasScene.Build(document.SetLayerOpacity(layer, 0.5), 100, 0, 0);

        Assert.Equal(2, shapes.Count);
        Assert.NotNull(shapes[0].DocumentLayer);
        Assert.Same(shapes[0].DocumentLayer, shapes[1].DocumentLayer);
    }

    private static (EditorState State, LayersViewModel List) Setup()
    {
        var state = new EditorState(Document.Create("L"));
        return (state, new LayersViewModel(state, new ObjectEditor(state), FakeLocalizer.Create()));
    }
}
