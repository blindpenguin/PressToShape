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

    [Fact]
    public void Drag_OnTheResult_MovesTheLiveShapeWithAllItsChildren()
    {
        var scene = Create();

        scene.Interaction.PointerPressed(110, 110);
        scene.Interaction.PointerMoved(140, 125);
        scene.Interaction.PointerReleased(140, 125);

        var live = Assert.IsType<GroupShape>(scene.State.Document.Layers[0].Shapes[1]);
        Assert.True(live.IsLive);
        Assert.Equal(130, live.X);
        Assert.Equal(115, live.Y);
        Assert.Equal([130.0, 160.0], live.Children.Select(c => c.X).ToArray());
        Assert.Equal([115.0, 145.0], live.Children.Select(c => c.Y).ToArray());
    }

    [Fact]
    public void ChangePosition_OfTheLiveShape_MovesItsChildren()
    {
        var scene = Create();
        var editor = new SelectionEditor(scene.State);
        scene.State.SelectOnly(scene.Live.Id);

        editor.ApplyTransformWithFrame(PressToShape.Core.History.HistoryStepType.ChangePosition, (shapes, frame) => SelectionTransforms.SetPosition(shapes, frame, 300, null));

        var live = Assert.IsType<GroupShape>(scene.State.Document.Layers[0].Shapes[1]);
        Assert.Equal(300, live.X);
        Assert.Equal([300.0, 330.0], live.Children.Select(c => c.X).ToArray());
    }

    [Fact]
    public void Nudge_TheLiveShape_MovesItsChildren()
    {
        var scene = Create();
        var editor = new SelectionEditor(scene.State);
        scene.State.SelectOnly(scene.Live.Id);

        editor.Nudge(10, 0);

        var live = Assert.IsType<GroupShape>(scene.State.Document.Layers[0].Shapes[1]);
        Assert.Equal([110.0, 140.0], live.Children.Select(c => c.X).ToArray());
    }

    [Fact]
    public void Resize_TheLiveShape_ScalesItsChildren()
    {
        var scene = Create();
        var editor = new SelectionEditor(scene.State);
        scene.State.SelectOnly(scene.Live.Id);

        editor.ApplyTransformWithFrame(PressToShape.Core.History.HistoryStepType.ChangeSize, (shapes, frame) => SelectionTransforms.SetSize(shapes, frame, 200, null, false));

        var live = Assert.IsType<GroupShape>(scene.State.Document.Layers[0].Shapes[1]);
        Assert.Equal(200, live.Width);
        Assert.Equal(80, live.Children[1].Width);
    }

    [Fact]
    public void Rotate_TheLiveShape_KeepsAValidGroup()
    {
        var scene = Create();
        var editor = new SelectionEditor(scene.State);
        scene.State.SelectOnly(scene.Live.Id);

        editor.ApplyTransformWithFrame(PressToShape.Core.History.HistoryStepType.ChangeRotation, (shapes, frame) => SelectionTransforms.SetRotation(shapes, frame, 30));

        var live = Assert.IsType<GroupShape>(scene.State.Document.Layers[0].Shapes[1]);
        Assert.True(live.IsLive);
        Assert.All(live.Children, c => Assert.Equal(30, c.Rotation));
    }
}
