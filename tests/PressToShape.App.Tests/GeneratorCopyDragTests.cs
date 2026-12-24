using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorCopyDragTests
{
    // A grid of 3 by 3 copies of a 40 by 40 square around (600, 400): the first at (500, 300), the last at (700, 500).
    // Without a viewport the artboard origin is at 0, so screen and document positions are the same.
    private static (CanvasAreaViewModel Canvas, EditorState State) Create()
    {
        var generator = new GroupShape
        {
            Children = [new RectangleShape { X = -20, Y = -20, Width = 40, Height = 40 }],
            Generator = new GeneratorSettings { OriginX = 600, OriginY = 400 },
        };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        return (new CanvasAreaViewModel(state), state);
    }

    private static GeneratorSettings Settings(EditorState state) => ((GroupShape)state.Document.Layers[0].Shapes[0]).Generator!;

    private static void Click(CanvasAreaViewModel canvas, double x, double y)
    {
        var (atX, atY) = (CanvasMapping.ToScreen(x, canvas.OriginX, 100), CanvasMapping.ToScreen(y, canvas.OriginY, 100));
        canvas.PointerPressed(atX, atY);
        canvas.PointerReleased(atX, atY);
    }

    private static void Drag(CanvasAreaViewModel canvas, double x, double y, double toX, double toY, bool release = true)
    {
        canvas.PointerPressed(CanvasMapping.ToScreen(x, canvas.OriginX, 100), CanvasMapping.ToScreen(y, canvas.OriginY, 100));
        var (atX, atY) = (CanvasMapping.ToScreen(toX, canvas.OriginX, 100), CanvasMapping.ToScreen(toY, canvas.OriginY, 100));
        canvas.PointerMoved(atX, atY);
        if (release)
        {
            canvas.PointerReleased(atX, atY);
        }
    }

    [Fact]
    public void Click_OnAMarker_OpensOnlyItsHandlesAndRecordsNothing()
    {
        var (canvas, state) = Create();

        Click(canvas, 500, 300);

        Assert.Equal(CopyEndType.First, state.EditedCopy);
        Assert.NotEmpty(canvas.Overlay.CopyHandles);
        Assert.Empty(canvas.Overlay.Handles);
        Assert.Empty(canvas.Overlay.GeneratorHandles);
        canvas.Steppers.Refresh();
        Assert.False(canvas.Steppers.Below.IsVisible);
        Assert.False(state.CanUndo);
    }

    [Theory]
    [InlineData(500, 300, CopyEndType.None)] // the same marker again
    [InlineData(700, 500, CopyEndType.Last)] // the other marker
    [InlineData(600, 400, CopyEndType.None)] // another copy
    [InlineData(100, 100, CopyEndType.None)] // empty space
    public void Click_WhileACopyIsOpen(double x, double y, object expected)
    {
        var (canvas, state) = Create();
        Click(canvas, 500, 300);

        Click(canvas, x, y);

        Assert.Equal((CopyEndType)expected, state.EditedCopy);
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void Drag_OnAMarker_MovesTheGenerator()
    {
        var (canvas, state) = Create();

        Drag(canvas, 500, 300, 550, 300);

        Assert.Equal(CopyEndType.None, state.EditedCopy);
        Assert.Equal(650, Settings(state).OriginX, 6);
    }

    [Theory]
    [InlineData(520, 320, 530, 330)] // size, corner
    [InlineData(520, 300, 535, 300)] // width
    [InlineData(500, 320, 500, 335)] // height
    [InlineData(500, 256, 544, 300)] // rotation
    [InlineData(530, 342, 500, 342)] // opacity
    public void Drag_ACopyHandle_IsOneStep(double x, double y, double toX, double toY)
    {
        var (canvas, state) = Create();
        var before = Settings(state);
        Click(canvas, 500, 300);

        Drag(canvas, x, y, toX, toY);

        Assert.NotEqual(before, Settings(state));
        Assert.Equal(CopyEndType.First, state.EditedCopy);
        state.Undo();
        Assert.Equal(before, Settings(state));
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void Escape_CancelsTheDragThenClosesTheCopyThenDeselects()
    {
        var (canvas, state) = Create();
        var before = Settings(state);
        Click(canvas, 500, 300);
        Drag(canvas, 520, 320, 540, 340, release: false);

        Assert.True(canvas.KeyPressed(CanvasKey.Escape, false));
        Assert.Equal(before, Settings(state));
        Assert.Equal(CopyEndType.First, state.EditedCopy);
        Assert.True(canvas.KeyPressed(CanvasKey.Escape, false));
        Assert.Equal(CopyEndType.None, state.EditedCopy);
        Assert.Single(state.SelectedShapeIds);
        Assert.True(canvas.KeyPressed(CanvasKey.Escape, false));
        Assert.Empty(state.SelectedShapeIds);
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void Hover_NamesMarkersAndCopyHandlesAndADragShowsTheValue()
    {
        var (canvas, _) = Create();
        double X(double x) => CanvasMapping.ToScreen(x, canvas.OriginX, 100);
        double Y(double y) => CanvasMapping.ToScreen(y, canvas.OriginY, 100);

        canvas.PointerHover(X(500), Y(300));
        Assert.Equal("First copy", canvas.Overlay.GeneratorLabel?.Text);

        Click(canvas, 500, 300);
        canvas.PointerHover(X(520), Y(300));
        Assert.Equal("Width", canvas.Overlay.GeneratorLabel?.Text);
        Assert.Equal(CanvasCursorType.ResizeWestEast, canvas.CursorType);

        Drag(canvas, 520, 300, 530, 300, release: false);
        Assert.Equal("150 %", canvas.Overlay.GeneratorLabel?.Text);
    }
}
