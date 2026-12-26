using System.Linq;
using System;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasInteractionBrushTests
{
    private static (EditorState State, CanvasInteraction Canvas) Create()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };
        return (state, new CanvasInteraction(state));
    }

    // A wave from 100/100 to 300/100.
    private static void Stroke(CanvasInteraction canvas, double? pressure = null)
    {
        canvas.PointerPressed(100, 100, pressure: pressure);
        for (var x = 105; x <= 300; x += 5)
        {
            canvas.PointerMoved(x, 100 + 30 * System.Math.Sin((x - 100) / 40.0), pressure: pressure);
        }

        canvas.PointerReleased(300, 100 + 30 * System.Math.Sin(5));
    }

    private static PathShape Single(EditorState state) => Assert.IsType<PathShape>(Assert.Single(state.Document.Layers[0].Shapes));

    [Fact]
    public void Release_Stroke_AddsAnUnselectedPathWithoutFillInTheBrushWidth()
    {
        var (state, canvas) = Create();
        state.Brush.Width = 12;

        Stroke(canvas);

        var path = Single(state);
        Assert.Null(path.Appearance.Fill);
        Assert.Equal(Appearance.Default.Stroke, path.Appearance.Stroke);
        Assert.Equal(12, path.Appearance.StrokeWidth);
        Assert.Empty(state.SelectedShapeIds);
        Assert.Equal(1, path.Number);
        Assert.Null(state.Draft);
    }

    [Fact]
    public void Release_PenPressure_AddsWidthPoints()
    {
        var (state, canvas) = Create();
        state.Brush.TaperEnds = false;

        Stroke(canvas, pressure: 0.5);

        Assert.All(Single(state).SubPaths[0].Widths, point => Assert.Equal(0.55, point.Factor, 0.06));
        Assert.NotEmpty(Single(state).SubPaths[0].Widths);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Release_WithoutStrokeColor_UsesTheFillColorOrTheDefault(bool hasFill)
    {
        var (state, canvas) = Create();
        var fill = hasFill ? Color.FromRgb(200, 0, 0) : (Color?)null;
        state.DefaultAppearance = state.DefaultAppearance with { Fill = fill, Stroke = null };

        Stroke(canvas);

        Assert.Equal((Paint?)fill ?? Appearance.Default.Stroke, Single(state).Appearance.Stroke);
    }

    // The artboard of a new document is 1200 by 800.
    [Theory]
    [InlineData(-5, 100, 0)]
    [InlineData(100, 805, 0)]
    [InlineData(1201, 100, 0)]
    [InlineData(0, 0, 1)]
    [InlineData(1200, 800, 1)]
    public void Release_Click_AddsADotOnlyOnTheArtboard(double x, double y, int shapes)
    {
        var (state, canvas) = Create();
        var steps = state.History.Steps.Count;

        canvas.PointerPressed(x, y);
        var previewShown = state.Draft is not null;
        canvas.PointerReleased(x, y);

        Assert.Equal(shapes == 1, previewShown);
        Assert.Equal(shapes, state.Document.Layers[0].Shapes.Length);
        Assert.Equal(steps + shapes, state.History.Steps.Count);
    }

    [Fact]
    public void Release_DragOutsideTheArtboard_AddsTheStroke()
    {
        var (state, canvas) = Create();

        canvas.PointerPressed(-200, -100);
        canvas.PointerMoved(-100, -100);
        var previewShown = state.BrushStroke is not null;
        canvas.PointerReleased(-50, -100);

        Assert.True(previewShown);
        Single(state);
    }

    [Fact]
    public void Release_Stroke_IsOneUndoStep()
    {
        var (state, canvas) = Create();

        Stroke(canvas);

        Assert.Equal(HistoryStepType.DrawBrush, state.History.Steps[^1]);
        state.Undo();
        Assert.Empty(state.Document.Layers[0].Shapes);
    }

    [Fact]
    public void Release_Click_AddsAFilledDotOfTheBrushWidth()
    {
        var (state, canvas) = Create();
        state.Brush.Width = 20;

        canvas.PointerPressed(50, 60);
        canvas.PointerReleased(50.5, 60);

        var dot = Single(state);
        Assert.Equal((40, 50, 20, 20), (dot.X, dot.Y, dot.Width, dot.Height));
        Assert.Equal(Appearance.Default.Stroke, dot.Appearance.Fill);
        Assert.Null(dot.Appearance.Stroke);
    }

    [Fact]
    public void Drag_ShowsTheStrokeWithoutChangingTheDocument()
    {
        var (state, canvas) = Create();
        var document = state.Document;

        canvas.PointerPressed(100, 100);
        canvas.PointerMoved(200, 100);

        Assert.NotNull(state.BrushStroke);
        Assert.Null(state.Draft);
        Assert.Same(document, state.Document);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Interrupted_Stroke_AddsNothing(bool abort)
    {
        var (state, canvas) = Create();
        canvas.PointerPressed(100, 100);
        canvas.PointerMoved(200, 100);

        if (abort)
        {
            canvas.Abort();
        }
        else
        {
            canvas.Cancel();
        }

        canvas.PointerReleased(250, 100);

        Assert.Empty(state.Document.Layers[0].Shapes);
        Assert.Null(state.Draft);
        Assert.Null(state.BrushStroke);
        Assert.False(state.History.CanUndo);
    }

    [Fact]
    public void Press_WithASelection_ClearsIt()
    {
        var (state, canvas) = Create();
        Stroke(canvas);
        state.SelectOnly(Single(state).Id);

        canvas.PointerPressed(10, 10);

        Assert.Empty(state.SelectedShapeIds);
    }

    [Fact]
    public void Release_SnappingOn_KeepsThePositions()
    {
        var (state, canvas) = Create();
        state.Snapping.SnapToGrid = true;
        state.Snapping.GridSpacing = 100;

        canvas.PointerPressed(13, 17);
        canvas.PointerMoved(60, 17);
        canvas.PointerReleased(113, 17);

        var path = Single(state);
        Assert.Equal((13, 17, 100), (path.X, path.Y, path.Width));
    }

    [Fact]
    public void Press_LockedLayer_DrawsNothing()
    {
        var (state, canvas) = Create();
        state.UpdateLayer(state.ActiveLayerId, layer => layer with { IsLocked = true }, HistoryStepType.LockLayer);

        Stroke(canvas);

        Assert.Empty(state.Document.Layers[0].Shapes);
    }

    [Fact]
    public void Release_InEnteredMirror_AddsASource()
    {
        var fixture = new MirrorFixture();
        fixture.Enter();
        fixture.State.ActiveTool = Tool.Brush;

        fixture.Canvas.PointerPressed(40, 40);
        fixture.Canvas.PointerMoved(70, 60);
        var previewedAxes = fixture.State.BrushStroke!.Axes.Count;
        fixture.Canvas.PointerReleased(70, 60);

        Assert.InRange(previewedAxes, 1, 2);
        Assert.Equal(2, fixture.Mirror.Children.Length);
        Assert.Single(fixture.Shapes);
    }

    [Fact]
    public void Release_AfterBatches_AddsTheSamePathAsSinglePositions()
    {
        var (single, one) = Create();
        var (batched, many) = Create();
        var samples = Enumerable.Range(1, 60).Select(i => new PressToShape.Core.Brush.BrushSample(100 + (i * 4), 100 + (30 * Math.Sin(i / 8.0)), 0.5)).ToList();

        one.PointerPressed(100, 100, pressure: 0.5);
        many.PointerPressed(100, 100, pressure: 0.5);
        foreach (var sample in samples)
        {
            one.PointerMoved(sample.X, sample.Y, pressure: sample.Pressure);
        }

        foreach (var batch in samples.Chunk(7))
        {
            many.BrushMoved(batch);
        }

        one.PointerReleased(samples[^1].X, samples[^1].Y);
        many.PointerReleased(samples[^1].X, samples[^1].Y);

        var expected = Assert.Single(Single(single).ToDocumentSubPaths());
        var actual = Assert.Single(Single(batched).ToDocumentSubPaths());
        Assert.Equal(expected.Nodes, actual.Nodes);
        Assert.Equal(expected.Widths.Length, actual.Widths.Length);
        Assert.All(expected.Widths.Zip(actual.Widths), pair => Assert.Equal(pair.First, pair.Second));
    }
}
