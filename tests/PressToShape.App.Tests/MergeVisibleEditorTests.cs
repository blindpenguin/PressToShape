using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using Xunit;

namespace PressToShape.App.Tests;

public class MergeVisibleEditorTests
{
    [Fact]
    public async Task MergeVisible_ActiveLayerMergedAway_ActivatesTheLayerThatTookItsPlace_AsOneStep()
    {
        var document = Document.Create("hidden");
        document = document.UpdateLayer(document.Layers[0].Id, layer => layer with { IsVisible = false })
            .AddLayer(new Layer { Name = "low" })
            .AddLayer(new Layer { Name = "up" });
        var state = new EditorState(document);
        var editor = new LayerEditor(state, FakeLocalizer.Create());

        await editor.MergeVisibleAsync();

        Assert.Equal(["hidden", "low"], state.Document.Layers.Select(layer => layer.Name));
        Assert.Equal(state.Document.Layers[1].Id, state.ActiveLayerId);
        Assert.Equal(HistoryStepType.MergeLayers, state.History.Steps.Single());
    }

    [Fact]
    public void CanMergeVisible_OneLayer_IsFalse() =>
        Assert.False(new LayerEditor(new EditorState(Document.Create("L")), FakeLocalizer.Create()).CanMergeVisible);
}
