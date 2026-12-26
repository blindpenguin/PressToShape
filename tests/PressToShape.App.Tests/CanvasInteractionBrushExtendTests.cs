using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasInteractionBrushExtendTests
{
    private static (EditorState State, CanvasInteraction Canvas) Create()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };
        state.Brush.Smoothing = 0;
        return (state, new CanvasInteraction(state));
    }

    // A straight stroke in steps, released at its end.
    private static void Stroke(CanvasInteraction canvas, double x1, double y1, double x2, double y2)
    {
        canvas.PointerPressed(x1, y1);
        for (var i = 1; i <= 20; i++)
        {
            canvas.PointerMoved(x1 + ((x2 - x1) * i / 20), y1 + ((y2 - y1) * i / 20));
        }

        canvas.PointerReleased(x2, y2);
    }

    private static PathShape[] Lines(EditorState state) => [.. state.Document.Layers[0].Shapes.Cast<PathShape>()];

    private static (double X, double Y)[] Ends(PathShape path)
    {
        var nodes = path.ToDocumentSubPaths()[0].Nodes;
        return [(Math.Round(nodes[0].X), Math.Round(nodes[0].Y)), (Math.Round(nodes[^1].X), Math.Round(nodes[^1].Y))];
    }

    [Theory]
    [InlineData(302, 101, 400, 100, 100, 400)]
    [InlineData(99, 100, 40, 100, 300, 40)]
    public void Stroke_FromAnEnd_ExtendsTheLine(double x1, double y1, double x2, double y2, double first, double last)
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);
        var id = Lines(state)[0].Id;
        state.Brush.Width = 40;

        Stroke(canvas, x1, y1, x2, y2);

        var line = Assert.Single(Lines(state));
        Assert.Equal(id, line.Id);
        Assert.Equal(8, line.Appearance.StrokeWidth);
        Assert.Equal([(first, 100d), (last, 100d)], Ends(line));
        // Only the outer ends narrow: away from them, also at the join, the line has its full width.
        var sub = line.ToDocumentSubPaths()[0];
        var lengths = new ArcLengths(PathShape.SegmentsOf(sub));
        var inner = sub.Widths.Where(point => lengths.LengthAt(point.Position) > 32 && lengths.LengthAt(point.Position) < lengths.Total - 32);
        Assert.All(inner, point => Assert.Equal(1, point.Factor, 1));
        Assert.Equal(id, state.BrushTarget?.Id);
    }

    [Fact]
    public void Stroke_FromBesideAnEnd_LeavesNoJog()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);

        // Pressed 6 below the end, then straight on at that height.
        Stroke(canvas, 300, 106, 500, 106);

        var line = Assert.Single(Lines(state));
        var points = PathShape.SegmentsOf(line.ToDocumentSubPaths()[0])
            .SelectMany(segment => Enumerable.Range(0, 11).Select(i => Bezier.Point(segment, i / 10.0)))
            .ToList();
        Assert.All(points.Where(p => p.X is > 300 and < 310), p => Assert.InRange(p.Y, 99.5, 102.5));
        Assert.All(points.Where(p => p.X > 360), p => Assert.InRange(p.Y, 105, 107));
    }

    [Fact]
    public void Undo_AfterExtending_GivesTheLineBack()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);
        Stroke(canvas, 300, 100, 400, 100);

        state.Undo();

        Assert.Equal([(100d, 100d), (300d, 100d)], Ends(Assert.Single(Lines(state))));
        Assert.NotNull(state.BrushTarget);
    }

    [Fact]
    public void Stroke_ShortlyBeforeAnEndTowardsIt_ReplacesTheTail()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);

        Stroke(canvas, 270, 100, 370, 160);

        var line = Assert.Single(Lines(state));
        Assert.Equal([(100d, 100d), (370d, 160d)], Ends(line));
    }

    [Theory]
    [InlineData(270, 60, 270, 140)]
    [InlineData(270, 100, 170, 160)]
    [InlineData(200, 100, 300, 160)]
    [InlineData(330, 100, 430, 100)]
    public void Stroke_NotFromAnEndOrTowardsIt_IsANewLine(double x1, double y1, double x2, double y2)
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);

        Stroke(canvas, x1, y1, x2, y2);

        Assert.Equal(2, Lines(state).Length);
        Assert.Equal([(100d, 100d), (300d, 100d)], Ends(Lines(state)[0]));
        Assert.Equal(Lines(state)[1].Id, state.BrushTargetId);
    }

    [Fact]
    public void Stroke_SwitchedOff_IsANewLine()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);
        state.Brush.ExtendStrokes = false;

        Stroke(canvas, 300, 100, 400, 100);

        Assert.Equal(2, Lines(state).Length);
    }

    [Fact]
    public void Stroke_BackToTheOtherEnd_ClosesTheLine()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);
        Stroke(canvas, 300, 100, 200, 250);

        Stroke(canvas, 200, 250, 101, 101);

        var line = Assert.Single(Lines(state));
        Assert.True(line.SubPaths[0].IsClosed);
        Assert.Null(state.BrushTarget);
    }

    [Theory]
    [InlineData(400, 100, 500, 100)]
    [InlineData(500, 100, 400, 100)]
    public void Stroke_EndingOnAnotherLine_JoinsIt(double x1, double y1, double x2, double y2)
    {
        var (state, canvas) = Create();
        Stroke(canvas, x1, y1, x2, y2);
        Stroke(canvas, 100, 100, 300, 100);

        Stroke(canvas, 300, 100, 401, 100);

        Assert.Equal([(100d, 100d), (500d, 100d)], Ends(Assert.Single(Lines(state))));
    }

    [Fact]
    public void Stroke_EndingOnALineOfAnotherLayer_DoesNotJoin()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 400, 100, 500, 100);
        var second = new Layer { Name = "Two" };
        state.Edit(HistoryStepType.AddLayer, document => document.AddLayer(second));
        state.ActiveLayerId = second.Id;
        Stroke(canvas, 100, 100, 300, 100);

        Stroke(canvas, 300, 100, 400, 100);

        Assert.Equal([(400d, 100d), (500d, 100d)], Ends((PathShape)state.Document.Layers[0].Shapes[0]));
        Assert.Equal([(100d, 100d), (400d, 100d)], Ends((PathShape)Assert.Single(state.Document.Layers[1].Shapes)));
    }

    [Fact]
    public void Move_WhileExtending_HidesTheLineAndShowsItsRest()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);
        var id = Lines(state)[0].Id;

        canvas.PointerPressed(300, 100);
        canvas.PointerMoved(350, 100);

        Assert.Equal(id, state.BrushContinuedId);
        Assert.NotNull(state.Draft);
        Assert.NotNull(state.BrushStroke);
        canvas.Cancel();
        Assert.Null(state.BrushContinuedId);
        Assert.Null(state.Draft);
        Assert.Equal([(100d, 100d), (300d, 100d)], Ends(Assert.Single(Lines(state))));
        Assert.Equal(id, state.BrushTarget?.Id);
    }

    [Fact]
    public void Click_AtAnEnd_AddsADot()
    {
        var (state, canvas) = Create();
        Stroke(canvas, 100, 100, 300, 100);

        canvas.PointerPressed(300, 100);
        canvas.PointerReleased(300, 100);

        Assert.Equal(2, Lines(state).Length);
        Assert.Null(state.BrushTarget);
    }
}
