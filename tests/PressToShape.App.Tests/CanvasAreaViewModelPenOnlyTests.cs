using System;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasAreaViewModelPenOnlyTests
{
    private sealed class FakeGuard : ICanvasPressGuard
    {
        public int Dismissals { get; private set; }

        public bool Claims(Tool tool) => Dismissals == 0;

        public void Dismiss() => Dismissals++;
    }

    private sealed class Fixture
    {
        public Fixture(Tool tool, bool penOnly = true)
        {
            var shape = new RectangleShape { X = 100, Y = 100, Width = 200, Height = 100 };
            ShapeId = shape.Id;
            var document = Document.Create("L");
            State = new EditorState(document.AddShape(document.Layers[0].Id, shape)) { ActiveTool = tool };
            State.Pen.Decide(penOnly);
            Canvas = new CanvasAreaViewModel(State) { ViewportWidth = 2000, ViewportHeight = 1200 };
            Original = State.Document;
        }

        public Guid ShapeId { get; }

        public EditorState State { get; }

        public CanvasAreaViewModel Canvas { get; }

        public Document Original { get; }

        public double X(double documentX) => Canvas.OriginX + documentX * Canvas.ZoomPercent / 100;

        public double Y(double documentY) => Canvas.OriginY + documentY * Canvas.ZoomPercent / 100;

        public void Tap(double documentX, double documentY, int id = 1)
        {
            Canvas.TouchPressed(id, X(documentX), Y(documentY));
            Canvas.TouchReleased(id, X(documentX), Y(documentY));
        }

        public void Drag(double fromX, double fromY, double toX, double toY)
        {
            Canvas.TouchPressed(1, X(fromX), Y(fromY));
            Canvas.TouchMoved(1, X(toX), Y(toY));
            Canvas.TouchReleased(1, X(toX), Y(toY));
        }

        public void AssertUnchanged()
        {
            Assert.Same(Original, State.Document);
            Assert.Empty(State.History.Steps);
            Assert.False(State.IsDragInProgress);
        }
    }

    [Theory]
    [InlineData(nameof(Tool.Select))]
    [InlineData(nameof(Tool.DirectSelect))]
    [InlineData(nameof(Tool.Pen))]
    [InlineData(nameof(Tool.Brush))]
    [InlineData(nameof(Tool.Node))]
    [InlineData(nameof(Tool.Width))]
    [InlineData(nameof(Tool.Text))]
    [InlineData(nameof(Tool.Rectangle))]
    [InlineData(nameof(Tool.Ellipse))]
    [InlineData(nameof(Tool.Gradient))]
    public void Drag_WithOneFinger_ChangesNothing(string tool)
    {
        var f = new Fixture(Enum.Parse<Tool>(tool));
        f.State.SelectOnly(f.ShapeId);

        f.Drag(200, 150, 600, 500);
        f.Tap(500, 500);

        f.AssertUnchanged();
    }

    [Theory]
    [InlineData(nameof(Tool.Select))]
    [InlineData(nameof(Tool.DirectSelect))]
    [InlineData(nameof(Tool.Node))]
    public void Tap_WithASelectionTool_SelectsWithoutMoving(string tool)
    {
        var f = new Fixture(Enum.Parse<Tool>(tool));

        f.Tap(200, 150);

        Assert.Equal(f.ShapeId, Assert.Single(f.State.SelectedShapeIds));
        f.AssertUnchanged();
    }

    [Fact]
    public void Tap_Twice_WithTheNodeTool_DoesNotChangeTheShape()
    {
        var f = new Fixture(Tool.Node);
        f.State.SelectOnly(f.ShapeId);

        f.Tap(100, 100);
        f.Tap(100, 100);

        f.AssertUnchanged();
    }

    [Fact]
    public void Drag_WithTheHandTool_MovesTheView()
    {
        var f = new Fixture(Tool.Hand);

        f.Drag(200, 150, 300, 200);

        Assert.NotEqual((0, 0), (f.State.PanX, f.State.PanY));
        f.AssertUnchanged();
    }

    [Fact]
    public void Tap_WithTheZoomTool_Zooms()
    {
        var f = new Fixture(Tool.Zoom);
        var zoom = f.State.ZoomPercent;

        f.Tap(200, 150);

        Assert.True(f.State.ZoomPercent > zoom);
    }

    [Fact]
    public void TwoFingers_MoveTheViewAndChangeNothing()
    {
        var f = new Fixture(Tool.Rectangle);

        f.Canvas.TouchPressed(1, 500, 500);
        f.Canvas.TouchPressed(2, 700, 500);
        f.Canvas.TouchMoved(2, 900, 500);
        f.Canvas.TouchReleased(2, 900, 500);
        f.Canvas.TouchReleased(1, 500, 500);

        f.AssertUnchanged();
    }

    [Fact]
    public void Tap_WithAClaimingPanel_DismissesIt_ADragDoesNot()
    {
        var f = new Fixture(Tool.Rectangle);
        var guard = new FakeGuard();
        f.Canvas.PressGuard = guard;

        f.Drag(200, 150, 600, 500);
        var afterDrag = guard.Dismissals;
        f.Tap(500, 500);

        Assert.Equal(0, afterDrag);
        Assert.Equal(1, guard.Dismissals);
        f.AssertUnchanged();
    }

    [Fact]
    public void Pen_WithTheSwitchOn_Draws()
    {
        var f = new Fixture(Tool.Rectangle);

        f.Canvas.PointerPressed(f.X(400), f.Y(400), inputType: InputPointerType.Pen);
        f.Canvas.PointerMoved(f.X(500), f.Y(500));
        f.Canvas.PointerReleased(f.X(500), f.Y(500));

        Assert.Equal(2, f.State.Document.Layers.SelectMany(l => l.Shapes).Count());
    }

    [Fact]
    public void Finger_WithTheSwitchOff_DrawsAsBefore()
    {
        var f = new Fixture(Tool.Rectangle, penOnly: false);

        f.Drag(400, 400, 500, 500);

        Assert.Equal(2, f.State.Document.Layers.SelectMany(l => l.Shapes).Count());
    }

    [Fact]
    public void PointerPressed_FirstPen_AsksAndDrawsNothing()
    {
        var f = new Fixture(Tool.Rectangle, penOnly: false);
        var state = new EditorState(f.Original) { ActiveTool = Tool.Rectangle };
        var canvas = new CanvasAreaViewModel(state) { ViewportWidth = 2000, ViewportHeight = 1200 };
        canvas.PenQuestion = new PenQuestion(state.Pen, new FakeMessageDialogs());

        var takesFocus = canvas.TakesFocus(InputPointerType.Pen);
        canvas.PointerPressed(900, 500, inputType: InputPointerType.Pen);
        canvas.PointerMoved(1000, 600);
        canvas.PointerReleased(1000, 600);

        Assert.False(takesFocus);
        Assert.Same(f.Original, state.Document);
    }
}
