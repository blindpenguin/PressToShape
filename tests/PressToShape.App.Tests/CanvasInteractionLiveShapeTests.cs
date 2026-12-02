using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasInteractionLiveShapeTests
{
    // A live ring: a 100 square at 100..200 with a 40 square cut out of the middle (130..170). A plain square sits below it, filling the hole.
    private sealed record Scene(EditorState State, CanvasInteraction Interaction, GroupShape Live, RectangleShape Base, RectangleShape Cutter, RectangleShape Below);

    private static Scene Create()
    {
        var baseShape = new RectangleShape { X = 100, Y = 100, Width = 100, Height = 100 };
        var cutter = new RectangleShape { X = 130, Y = 130, Width = 40, Height = 40, LiveOperation = PathOperationType.Difference };
        var live = new GroupShape { IsLive = true, Children = [baseShape, cutter] };
        var below = new RectangleShape { X = 120, Y = 120, Width = 60, Height = 60 };
        var document = Document.Create("Layer");
        document = document.AddShapes(document.Layers[0].Id, [below, live]);
        var state = new EditorState(document) { ActiveTool = Tool.Select };
        return new Scene(state, new CanvasInteraction(state), live, baseShape, cutter, below);
    }

    private static void Click(CanvasInteraction interaction, double x, double y)
    {
        interaction.PointerPressed(x, y);
        interaction.PointerReleased(x, y);
    }

    [Fact]
    public void Click_OnTheResult_SelectsTheLiveShape()
    {
        var scene = Create();

        Click(scene.Interaction, 110, 110);

        Assert.Equal([scene.Live.Id], scene.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void Click_InAHole_SelectsWhatIsBelow()
    {
        var scene = Create();

        Click(scene.Interaction, 150, 150);

        Assert.Equal([scene.Below.Id], scene.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void DoubleClick_OnTheResult_EntersTheLiveShapeAndSelectsTheChildUnderThePointer()
    {
        var scene = Create();

        scene.Interaction.DoubleClicked(110, 110);

        Assert.Equal(scene.Live.Id, scene.State.EnteredGroupId);
        Assert.Equal([scene.Base.Id], scene.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void Click_InTheHoleWhileEntered_SelectsTheCutter()
    {
        var scene = Create();
        scene.State.EnterGroup(scene.Live.Id);

        Click(scene.Interaction, 150, 150);

        Assert.Equal([scene.Cutter.Id], scene.State.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void Click_BesideTheEnteredLiveShape_LeavesIt()
    {
        var scene = Create();
        scene.State.EnterGroup(scene.Live.Id);

        Click(scene.Interaction, 400, 400);

        Assert.Null(scene.State.EnteredGroupId);
    }
}
