using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class PressPositionTests
{
    private static CanvasAreaViewModel Make()
    {
        var canvas = new CanvasAreaViewModel(new TestShell().State, localizer: FakeLocalizer.Create());
        canvas.ViewportWidth = 800;
        canvas.ViewportHeight = 600;
        return canvas;
    }

    [Theory]
    [InlineData(50, 50, true)]
    [InlineData(0, 50, true)]
    [InlineData(120, 50, true)]
    [InlineData(121, 50, false)]
    [InlineData(115, 115, false)]
    public void IsWithin_MeasuresFromTheEdge(double x, double y, bool expected) =>
        Assert.Equal(expected, Proximity.IsWithin(x, y, 20, 20, 80, 80, 20));

    [Fact]
    public void PressPosition_FollowsAPress_AndGoesOnRelease()
    {
        var canvas = Make();

        canvas.PointerPressed(10, 20, inputType: InputPointerType.Pen);
        Assert.Equal((10, 20), canvas.PressPosition);
        canvas.PointerMoved(30, 40);
        Assert.Equal((30, 40), canvas.PressPosition);
        canvas.PointerReleased(30, 40);

        Assert.Null(canvas.PressPosition);
    }

    [Fact]
    public void PressPosition_FollowsTheBrush_WhosePositionsArriveTogether()
    {
        var shell = new TestShell();
        shell.State.ActiveTool = Tool.Brush;
        var canvas = new CanvasAreaViewModel(shell.State, localizer: FakeLocalizer.Create()) { ViewportWidth = 800, ViewportHeight = 600 };
        canvas.PointerPressed(10, 20, inputType: InputPointerType.Pen);

        canvas.BrushMoved([(30, 40, null), (50, 60, null)]);

        Assert.Equal((50, 60), canvas.PressPosition);
    }

    [Fact]
    public void PressPosition_AfterCancel_IsNone()
    {
        var canvas = Make();
        canvas.PointerPressed(10, 20);

        canvas.Cancel();

        Assert.Null(canvas.PressPosition);
    }

    [Fact]
    public void PressPosition_WhenASecondFingerStartsAGesture_IsNone()
    {
        var canvas = Make();
        canvas.TouchPressed(1, 100, 100);
        Assert.NotNull(canvas.PressPosition);

        canvas.TouchPressed(2, 200, 200);

        Assert.Null(canvas.PressPosition);
    }

    [Fact]
    public void PressPosition_WithoutAPress_IsNoneWhileThePointerMoves()
    {
        var canvas = Make();

        canvas.PointerMoved(30, 40);

        Assert.Null(canvas.PressPosition);
    }
}
