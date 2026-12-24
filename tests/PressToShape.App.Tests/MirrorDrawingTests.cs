using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorDrawingTests
{
    private static void Drag(MirrorFixture fixture, double fromX, double fromY, double toX, double toY)
    {
        fixture.Canvas.PointerPressed(fromX, fromY);
        fixture.Canvas.PointerMoved(toX, toY);
        fixture.Canvas.PointerReleased(toX, toY);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Draw_InEnteredMirror_AddsASource(bool ellipse)
    {
        var fixture = new MirrorFixture();
        fixture.Enter();
        fixture.State.ActiveTool = ellipse ? Tool.Ellipse : Tool.Rectangle;
        Assert.Equal(fixture.Id, fixture.State.EnteredGroupId);

        Drag(fixture, 40, 40, 60, 60);

        Assert.Equal(2, fixture.Mirror.Children.Length);
        Assert.Single(fixture.Shapes);
    }

    [Fact]
    public void Draw_OutsideTheMirror_AddsToTheLayer()
    {
        var fixture = new MirrorFixture();
        fixture.State.ActiveTool = Tool.Rectangle;

        Drag(fixture, 40, 40, 60, 60);

        Assert.Equal(2, fixture.Shapes.Count);
    }

    [Fact]
    public void Draw_NearTheAxis_EndsExactlyOnIt()
    {
        var fixture = new MirrorFixture();
        fixture.State.Snapping.SnapToGrid = false;
        fixture.State.Snapping.SnapToObjects = false;
        fixture.Enter();
        fixture.State.ActiveTool = Tool.Rectangle;

        Drag(fixture, 60, 40, 97, 60);

        var drawn = fixture.Mirror.Children.Last();
        Assert.Equal(100, drawn.X + drawn.Width, 6);
    }

    [Fact]
    public void Move_SourceNearTheAxis_PutsItsEdgeOnIt()
    {
        var fixture = new MirrorFixture();
        fixture.State.Snapping.SnapToGrid = false;
        fixture.State.Snapping.SnapToObjects = false;
        fixture.Enter();

        // The square ends at x = 30, so a move by 67 leaves a gap of 3.
        Drag(fixture, 20, 15, 87, 15);

        Assert.Equal(100, fixture.Source.X + fixture.Source.Width, 6);
    }

    [Fact]
    public void Pen_InEnteredMirror_PreviewShowsTheReflection()
    {
        var fixture = new MirrorFixture();
        fixture.Enter();
        fixture.State.ActiveTool = Tool.Pen;

        foreach (var (x, y) in new[] { (60.0, 40.0), (70.0, 60.0) })
        {
            fixture.Canvas.PointerPressed(x, y);
            fixture.Canvas.PointerReleased(x, y);
        }

        var draft = Assert.IsType<PathShape>(fixture.State.Draft);
        Assert.Equal(2, draft.SubPaths.Length);
        Assert.Equal(60, draft.X, 6);
        Assert.Equal(140, draft.X + draft.Width, 6);
    }

    [Fact]
    public void Pen_InEnteredMirror_AddsAPathSource()
    {
        var fixture = new MirrorFixture();
        fixture.Enter();
        fixture.State.ActiveTool = Tool.Pen;

        foreach (var (x, y) in new[] { (98.0, 40.0), (60.0, 60.0) })
        {
            fixture.Canvas.PointerPressed(x, y);
            fixture.Canvas.PointerReleased(x, y);
        }

        Assert.True(fixture.Canvas.FinishPen());

        var path = Assert.IsType<PathShape>(fixture.Mirror.Children.Last());
        Assert.Equal(100, path.X + path.Width, 6);
    }
}
