using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorDragTests
{
    private sealed record Fixture(EditorState State, CanvasInteraction Canvas, System.Guid Id)
    {
        public GeneratorSettings Settings => ((GroupShape)State.Document.FindShape(Id)!.Shape).Generator!;
    }

    private static Fixture Create(bool locked = false)
    {
        var generator = new GroupShape
        {
            Children = [new RectangleShape { Width = 10, Height = 10 }],
            Generator = new GeneratorSettings { Layout = GeneratorLayoutType.Scatter },
            IsLocked = locked,
        };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        return new Fixture(state, new CanvasInteraction(state), generator.Id);
    }

    [Fact]
    public void Drag_Handle_IsOneStep()
    {
        var f = Create();

        f.Canvas.PointerPressed(200, 200);
        Assert.True(f.Canvas.IsGeneratorDragging);
        f.Canvas.PointerMoved(250, 210);
        Assert.Equal(500, f.Settings.AreaWidth);
        f.Canvas.PointerReleased(300, 150);

        Assert.Equal((600, 300), (f.Settings.AreaWidth, f.Settings.AreaHeight));
        f.State.Undo();
        Assert.Equal(400, f.Settings.AreaWidth);
        Assert.False(f.State.CanUndo);
    }

    [Fact]
    public void Press_WithoutMove_RecordsNothing()
    {
        var f = Create();

        f.Canvas.PointerPressed(203, 198);
        f.Canvas.PointerReleased(203, 198);

        Assert.False(f.State.CanUndo);
        Assert.Equal(f.Id, f.State.SelectedShapeId);
    }

    [Fact]
    public void Abort_PutsTheSettingsBack()
    {
        var f = Create();

        f.Canvas.PointerPressed(200, 200);
        f.Canvas.PointerMoved(300, 300);
        f.Canvas.Abort();

        Assert.Equal(400, f.Settings.AreaWidth);
        Assert.False(f.State.CanUndo);
    }

    [Fact]
    public void Press_LockedGenerator_StartsNoDrag()
    {
        var f = Create(locked: true);

        f.Canvas.PointerPressed(200, 200);

        Assert.False(f.Canvas.IsGeneratorDragging);
    }
}
