using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasInteractionShiftHandleTests
{
    private static readonly RectangleShape Selected = new() { X = 100, Y = 100, Width = 100, Height = 100 };

    // Lies on the bottom right handle of the selected rectangle.
    private static readonly RectangleShape Under = new() { X = 180, Y = 180, Width = 100, Height = 100 };

    private static (EditorState State, CanvasInteraction Canvas) Create(params Shape[] shapes)
    {
        var document = Document.Create("x");
        document = shapes.Aggregate(document, (current, shape) => current.AddShape(current.Layers[0].Id, shape));
        var state = new EditorState(document) { ActiveTool = Tool.Select };
        state.SelectOnly(Selected.Id);
        return (state, new CanvasInteraction(state));
    }

    [Fact]
    public void ShiftClick_OnAResizeHandle_AddsAndRemovesTheObjectUnderIt()
    {
        var (state, canvas) = Create(Selected, Under);
        var document = state.Document;

        canvas.PointerPressed(200, 200, shift: true);
        canvas.PointerReleased(200, 200, shift: true);

        Assert.Equal([Selected.Id, Under.Id], state.SelectedShapeIds.ToArray());

        // The bottom right handle of both together lies on the second rectangle.
        canvas.PointerPressed(280, 280, shift: true);
        canvas.PointerReleased(280, 280, shift: true);

        Assert.Equal([Selected.Id], state.SelectedShapeIds.ToArray());
        Assert.Same(document, state.Document);
    }

    [Fact]
    public void ShiftClick_OnTheHandleOfTheOnlyObjectThere_RemovesIt()
    {
        var (state, canvas) = Create(Selected);

        canvas.PointerPressed(200, 200, shift: true);
        canvas.PointerReleased(200, 200, shift: true);

        Assert.Empty(state.SelectedShapeIds);
    }

    [Fact]
    public void ShiftClick_OnTheRotateHandle_AddsTheObjectUnderIt()
    {
        var (state, canvas) = Create(Selected);
        var (x, y) = SelectionGeometry.HandlePosition(SelectionGeometry.FrameOf([Selected])!, HandleType.Rotate, state.ZoomPercent);
        var above = new RectangleShape { X = x - 10, Y = y - 10, Width = 20, Height = 20 };
        (state, canvas) = Create(Selected, above);
        var document = state.Document;

        canvas.PointerPressed(x, y, shift: true);
        canvas.PointerReleased(x, y, shift: true);

        Assert.Equal([Selected.Id, above.Id], state.SelectedShapeIds.ToArray());
        Assert.Same(document, state.Document);
    }

    [Fact]
    public void ShiftClick_OnAHandleOverNothing_KeepsTheSelection()
    {
        var (state, canvas) = Create(Selected);
        var document = state.Document;

        canvas.PointerPressed(202, 202, shift: true);
        canvas.PointerReleased(202, 202, shift: true);

        Assert.Equal([Selected.Id], state.SelectedShapeIds.ToArray());
        Assert.Same(document, state.Document);
    }

    [Fact]
    public void ShiftClick_WithJitter_ChangesNoShape()
    {
        var (state, canvas) = Create(Selected, Under);
        var document = state.Document;
        var steps = state.History.Steps.Count;

        canvas.PointerPressed(200, 200, shift: true);
        canvas.PointerMoved(202, 201, shift: true);
        Assert.Same(document, state.Document);
        canvas.PointerReleased(202, 201, shift: true);

        Assert.Same(document, state.Document);
        Assert.Equal(steps, state.History.Steps.Count);
        Assert.Equal([Selected.Id, Under.Id], state.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void ShiftDrag_OnAHandle_ResizesAlsoWhenItComesBack()
    {
        var (state, canvas) = Create(Selected, Under);

        canvas.PointerPressed(200, 200, shift: true);
        canvas.PointerMoved(250, 250, shift: true);
        canvas.PointerReleased(250, 250, shift: true);

        Assert.Equal(150, state.Document.Layers[0].Shapes[0].Width);
        Assert.Equal([Selected.Id], state.SelectedShapeIds.ToArray());

        canvas.PointerPressed(250, 250, shift: true);
        canvas.PointerMoved(300, 300, shift: true);
        canvas.PointerMoved(250, 250, shift: true);
        canvas.PointerReleased(250, 250, shift: true);

        Assert.Equal([Selected.Id], state.SelectedShapeIds.ToArray());
    }

    [Fact]
    public void Cancel_DuringAShiftPressOnAHandle_DoesNotToggleLater()
    {
        var (state, canvas) = Create(Selected, Under);
        canvas.PointerPressed(200, 200, shift: true);

        canvas.Abort();
        canvas.PointerReleased(200, 200, shift: true);

        Assert.Equal([Selected.Id], state.SelectedShapeIds.ToArray());
    }
}
