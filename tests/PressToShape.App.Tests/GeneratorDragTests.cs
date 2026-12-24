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

        f.Canvas.PointerPressed(200, 0);
        Assert.True(f.Canvas.IsGeneratorDragging);
        f.Canvas.PointerMoved(250, 10);
        Assert.Equal(500, f.Settings.AreaWidth);
        f.Canvas.PointerReleased(300, -50);

        Assert.Equal((600, 400), (f.Settings.AreaWidth, f.Settings.AreaHeight));
        f.State.Undo();
        Assert.Equal(400, f.Settings.AreaWidth);
        Assert.False(f.State.CanUndo);
    }

    [Fact]
    public void Press_WithoutMove_RecordsNothing()
    {
        var f = Create();

        f.Canvas.PointerPressed(203, -2);
        f.Canvas.PointerReleased(203, -2);

        Assert.False(f.State.CanUndo);
        Assert.Equal(f.Id, f.State.SelectedShapeId);
    }

    [Fact]
    public void Abort_PutsTheSettingsBack()
    {
        var f = Create();

        f.Canvas.PointerPressed(200, 0);
        f.Canvas.PointerMoved(300, 0);
        f.Canvas.Abort();

        Assert.Equal(400, f.Settings.AreaWidth);
        Assert.False(f.State.CanUndo);
    }

    [Fact]
    public void Press_LockedGenerator_StartsNoDrag()
    {
        var f = Create(locked: true);

        f.Canvas.PointerPressed(200, 0);

        Assert.False(f.Canvas.IsGeneratorDragging);
    }

    // Drags an end of the arc of a circle along the ring, in small moves as a pointer does.
    private static GeneratorSettings DragArc(double sweep, GeneratorHandleType end, params double[] turns)
    {
        var generator = new GroupShape
        {
            Children = [new RectangleShape { Width = 10, Height = 10 }],
            Generator = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, SweepAngle = sweep },
        };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        var canvas = new CanvasInteraction(state);
        var handle = GeneratorHandles.Positions(generator, 100).Single(h => h.Type == end);
        var radius = System.Math.Sqrt(handle.X * handle.X + handle.Y * handle.Y);
        var angle = System.Math.Atan2(handle.Y, handle.X);

        canvas.PointerPressed(handle.X, handle.Y);
        var from = 0.0;
        foreach (var turn in turns)
        {
            var steps = (int)System.Math.Ceiling(System.Math.Abs(turn - from) / 10);
            for (var i = 1; i <= steps; i++)
            {
                var at = angle + (from + (turn - from) * i / steps) * System.Math.PI / 180;
                canvas.PointerMoved(radius * System.Math.Cos(at), radius * System.Math.Sin(at));
            }

            from = turn;
        }

        return ((GroupShape)state.Document.FindShape(generator.Id)!.Shape).Generator!;
    }

    [Theory]
    [InlineData(270, 140, 360)] // past the start: stays closed
    [InlineData(270, -300, 0)] // back past the start: stays empty
    [InlineData(90, 230, 320)] // more than half a turn in one drag
    public void Drag_ArcEnd_StopsWhereTheEndsMeet(double sweep, double turn, double expected) =>
        Assert.Equal(expected, DragArc(sweep, GeneratorHandleType.ArcEnd, turn).SweepAngle, 6);

    [Fact]
    public void Drag_ArcEnd_ClosedAndBack_OpensWhereThePointerComesBackToTheStart()
    {
        Assert.Equal(360, DragArc(270, GeneratorHandleType.ArcEnd, 140, 100).SweepAngle, 6);
        Assert.Equal(330, DragArc(270, GeneratorHandleType.ArcEnd, 140, 60).SweepAngle, 6);
    }

    [Fact]
    public void Drag_ArcStart_BackPastTheEnd_StaysClosed()
    {
        var dragged = DragArc(270, GeneratorHandleType.ArcStart, -200);

        Assert.Equal(360, dragged.SweepAngle, 6);
        Assert.Equal(-90, dragged.StartAngle, 6);
    }
}
