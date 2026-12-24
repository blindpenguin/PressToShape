using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorCopyMarkerTests
{
    private static GroupShape Make(GeneratorSettings? settings = null, bool visible = true) => new()
    {
        Children = [new RectangleShape { X = -20, Y = -20, Width = 40, Height = 40, IsVisible = visible }],
        Generator = settings ?? new GeneratorSettings(),
    };

    private static (EditorState State, GroupShape Generator) Open(CopyEndType end = CopyEndType.Last)
    {
        var generator = Make();
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        state.EditedCopy = end;
        return (state, generator);
    }

    [Fact]
    public void Markers_Grid_SitOnTheFirstAndLastCopy()
    {
        var markers = GeneratorCopyHandles.Markers(Make(), 100);

        Assert.Equal([new CopyMarker(CopyEndType.First, -100, -100), new CopyMarker(CopyEndType.Last, 100, 100)], markers);
        Assert.Equal(CopyEndType.Last, GeneratorCopyHandles.MarkerAt(Make(), 103, 98, 100));
        Assert.Equal(CopyEndType.None, GeneratorCopyHandles.MarkerAt(Make(), 0, 0, 100));
    }

    [Fact]
    public void Markers_OnOneSpot_SitSideBySide()
    {
        var markers = GeneratorCopyHandles.Markers(Make(new GeneratorSettings { SpacingX = 0, SpacingY = 0 }), 200);

        Assert.Equal([-3.5, 3.5], markers.Select(m => m.X));
    }

    [Fact]
    public void Markers_OneCopy_HasOnlyTheFirst()
    {
        var generator = Make(new GeneratorSettings { Columns = 1, Rows = 1 });

        Assert.Equal(CopyEndType.First, Assert.Single(GeneratorCopyHandles.Markers(generator, 200)).End);
    }

    [Fact]
    public void Markers_SmallOnTheScreenOrHiddenSources_AreNone()
    {
        Assert.Empty(GeneratorCopyHandles.Markers(Make(), 10));
        Assert.Empty(GeneratorCopyHandles.Markers(Make(visible: false), 100));
    }

    [Fact]
    public void EditedCopy_ClosesOnSelectionToolLayoutAndUndo()
    {
        var (state, generator) = Open();
        state.ClearSelection();
        Assert.Equal(CopyEndType.None, state.EditedCopy);

        (state, _) = Open();
        state.ActiveTool = Tool.Rectangle;
        Assert.Equal(CopyEndType.None, state.EditedCopy);

        (state, generator) = Open();
        state.Preview(GeneratorOperations.SetSettings(state.Document, generator.Id, new GeneratorSettings { Columns = 4 }).Document!);
        Assert.Equal(CopyEndType.Last, state.EditedCopy);
        state.Preview(GeneratorOperations.SetSettings(state.Document, generator.Id, new GeneratorSettings { Layout = GeneratorLayoutType.Circle }).Document!);
        Assert.Equal(CopyEndType.None, state.EditedCopy);
    }
}
