using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasInteractionBrushTests
{
    private static (EditorState State, CanvasInteraction Canvas) Create(BrushModeType mode = BrushModeType.Line)
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };
        state.Brush.Mode = mode;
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
    public void Release_LineMode_AddsAnUnselectedPathWithoutFill()
    {
        var (state, canvas) = Create();

        Stroke(canvas);

        var path = Single(state);
        Assert.Null(path.Appearance.Fill);
        Assert.Equal(Appearance.Default.Stroke, path.Appearance.Stroke);
        Assert.Empty(state.SelectedShapeIds);
        Assert.Equal(1, path.Number);
        Assert.Null(state.Draft);
    }

    [Fact]
    public void Release_FilledMode_FillsWithTheStrokeColor()
    {
        var (state, canvas) = Create(BrushModeType.Filled);

        Stroke(canvas);

        var path = Single(state);
        Assert.Equal(Appearance.Default.Stroke, path.Appearance.Fill);
        Assert.Null(path.Appearance.Stroke);
        Assert.All(path.SubPaths, subPath => Assert.True(subPath.IsClosed));
        Assert.Null(state.BrushStroke);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Release_FilledModeWithoutStrokeColor_UsesTheFillOrTheDefault(bool hasFill)
    {
        var (state, canvas) = Create(BrushModeType.Filled);
        var fill = hasFill ? Color.FromRgb(200, 0, 0) : (Color?)null;
        state.DefaultAppearance = state.DefaultAppearance with { Fill = fill, Stroke = null };

        Stroke(canvas);

        Assert.Equal((Paint?)fill ?? Appearance.Default.Stroke, Single(state).Appearance.Fill);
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

    [Theory]
    [InlineData((int)BrushModeType.Line, 0)]
    [InlineData((int)BrushModeType.Filled, 1)]
    public void Release_Click_AddsADotOnlyWhenFilled(int mode, int shapes)
    {
        var (state, canvas) = Create((BrushModeType)mode);

        canvas.PointerPressed(50, 50);
        canvas.PointerReleased(50.5, 50);

        Assert.Equal(shapes, state.Document.Layers[0].Shapes.Length);
    }

    [Fact]
    public void Drag_ShowsTheStrokeWithoutChangingTheDocument()
    {
        var (state, canvas) = Create(BrushModeType.Filled);
        var document = state.Document;

        canvas.PointerPressed(100, 100);
        canvas.PointerMoved(200, 100);

        Assert.NotEmpty(state.BrushStroke!.Pieces);
        Assert.Same(document, state.Document);

        state.Brush.Mode = BrushModeType.Line;
        canvas.Cancel();
        canvas.PointerPressed(100, 100);
        canvas.PointerMoved(200, 100);

        Assert.NotNull(state.Draft);
        Assert.Same(document, state.Document);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Interrupted_Stroke_AddsNothing(bool abort)
    {
        var (state, canvas) = Create(BrushModeType.Filled);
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

    [Theory]
    [InlineData((int)BrushModeType.Line)]
    [InlineData((int)BrushModeType.Filled)]
    public void Release_InEnteredMirror_AddsASource(int mode)
    {
        var fixture = new MirrorFixture();
        fixture.Enter();
        fixture.State.ActiveTool = Tool.Brush;
        fixture.State.Brush.Mode = (BrushModeType)mode;

        fixture.Canvas.PointerPressed(40, 40);
        fixture.Canvas.PointerMoved(70, 60);
        var previewed = mode == (int)BrushModeType.Line
            ? Assert.IsType<PathShape>(fixture.State.Draft).SubPaths.Length
            : fixture.State.BrushStroke!.Pieces.Count;
        fixture.Canvas.PointerReleased(70, 60);

        Assert.Equal(0, previewed % 2);
        Assert.Equal(2, fixture.Mirror.Children.Length);
        Assert.Single(fixture.Shapes);
    }
}
