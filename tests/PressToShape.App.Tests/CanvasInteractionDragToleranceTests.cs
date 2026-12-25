using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasInteractionDragToleranceTests
{
    private static (EditorState State, CanvasInteraction Interaction) Create(double zoomPercent = 100)
    {
        var shape = new RectangleShape { X = 100, Y = 100, Width = 200, Height = 100, Appearance = Appearance.Default };
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [shape] }] };
        var state = new EditorState(document) { ActiveTool = Tool.Select, ZoomPercent = zoomPercent };
        return (state, new CanvasInteraction(state));
    }

    private static Shape OnlyShape(EditorState state) => Assert.Single(state.Document.Layers.SelectMany(l => l.Shapes));

    [Theory]
    [InlineData((int)InputPointerType.Mouse, 2)]
    [InlineData((int)InputPointerType.Pen, 5)]
    [InlineData((int)InputPointerType.Touch, 9)]
    public void Press_MovedWithinTolerance_SelectsWithoutMoving(int type, double distance)
    {
        var inputType = (InputPointerType)type;
        var (state, interaction) = Create();
        var before = state.Document;

        interaction.PointerPressed(150, 150, inputType: inputType);
        interaction.PointerMoved(150 + distance, 150);
        interaction.PointerReleased(150 + distance, 150);

        Assert.Same(before, state.Document);
        Assert.Single(state.SelectedShapeIds);
    }

    [Theory]
    [InlineData((int)InputPointerType.Mouse, 3)]
    [InlineData((int)InputPointerType.Pen, 6)]
    [InlineData((int)InputPointerType.Touch, 10)]
    public void PressOnSelected_MovedByTolerance_MovesByTheWholeDistance(int type, double distance)
    {
        var inputType = (InputPointerType)type;
        var (state, interaction) = Create();
        state.SelectOnly(OnlyShape(state).Id);

        interaction.PointerPressed(150, 150, inputType: inputType);
        interaction.PointerMoved(150 + distance, 150);
        interaction.PointerReleased(150 + distance, 150);

        Assert.Equal(100 + distance, OnlyShape(state).X);
    }

    [Fact]
    public void Press_DraggedBackNearTheStart_KeepsMoving()
    {
        var (state, interaction) = Create();
        state.SelectOnly(OnlyShape(state).Id);

        interaction.PointerPressed(150, 150, inputType: InputPointerType.Touch);
        interaction.PointerMoved(190, 150);
        interaction.PointerMoved(152, 150);
        interaction.PointerReleased(152, 150);

        Assert.Equal(102, OnlyShape(state).X);
    }

    [Fact]
    public void Press_ZoomedIn_ToleranceIsInScreenPixels()
    {
        var (state, interaction) = Create(zoomPercent: 400);
        state.SelectOnly(OnlyShape(state).Id);

        interaction.PointerPressed(150, 150, inputType: InputPointerType.Touch);
        interaction.PointerMoved(153, 150);
        interaction.PointerReleased(153, 150);

        Assert.Equal(103, OnlyShape(state).X);
    }

    [Theory]
    [InlineData((int)InputPointerType.Pen)]
    [InlineData((int)InputPointerType.Touch)]
    public void PressOnUnselected_Dragged_DrawsABoxThatLeavesThatShapeOut(int type)
    {
        var (state, interaction) = Create();
        var background = OnlyShape(state);
        var small = new RectangleShape { X = 150, Y = 130, Width = 20, Height = 20, Appearance = Appearance.Default };
        state.Edit(HistoryStepType.DrawRectangle, d => d.AddShapes(d.Layers[0].Id, [small]));
        var before = state.Document;

        interaction.PointerPressed(120, 110, inputType: (InputPointerType)type);
        interaction.PointerMoved(200, 180);
        interaction.PointerReleased(200, 180);

        Assert.Same(before, state.Document);
        Assert.Equal(small.Id, Assert.Single(state.SelectedShapeIds));
        Assert.NotEqual(background.Id, small.Id);
    }

    [Fact]
    public void PressOnUnselected_WithTheMouse_MovesAtOnce()
    {
        var (state, interaction) = Create();

        interaction.PointerPressed(150, 150);
        interaction.PointerMoved(170, 150);
        interaction.PointerReleased(170, 150);

        Assert.Equal(120, OnlyShape(state).X);
    }

    [Fact]
    public void PressOnResizeHandle_MovedWithinTolerance_DoesNotResize()
    {
        var (state, interaction) = Create();
        state.SelectOnly(OnlyShape(state).Id);
        var before = state.Document;

        interaction.PointerPressed(300, 200, inputType: InputPointerType.Touch);
        interaction.PointerMoved(306, 204);
        interaction.PointerReleased(306, 204);

        Assert.Same(before, state.Document);
    }
}
