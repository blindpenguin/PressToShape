using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Mirroring;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorHandlesTests
{
    private static readonly MirrorSettings Vertical = new() { X = 100, Y = 15 };

    [Fact]
    public void Positions_OneAxis_HasAMoveAndATurnHandleAtItsEnds()
    {
        var handles = MirrorHandles.Positions(new MirrorFixture().Mirror, 100).ToList();

        Assert.Equal([MirrorHandleType.Move, MirrorHandleType.Turn], handles.Select(handle => handle.Type));
        Assert.All(handles, handle => Assert.Equal(100, handle.X, 6));
        Assert.True(handles[0].Y < 10 && handles[1].Y > 20);
    }

    [Fact]
    public void Move_VerticalAxis_OnlyMovesAcross()
    {
        var moved = MirrorHandles.Move(Vertical, 0, 5, 9);

        Assert.Equal((105, 15), (moved.X, moved.Y));
    }

    [Theory]
    [InlineData(102, 115, false, 0)]
    [InlineData(0, 17, false, 90)]
    [InlineData(70, 115, false, 16.699)]
    [InlineData(70, 115, true, 15)]
    public void Turn_ToPointer_SnapsWhenClose(double x, double y, bool steps, double angle) =>
        Assert.Equal(angle, MirrorHandles.Turn(Vertical, 0, x, y, steps).Angle, 3);

    [Fact]
    public void Drag_MoveHandle_IsOneStepAndEscapeRestores()
    {
        var fixture = new MirrorFixture();
        fixture.Select();
        var handle = MirrorHandles.Positions(fixture.Mirror, 100).First();

        fixture.Canvas.PointerPressed(handle.X, handle.Y);
        Assert.True(fixture.Canvas.IsMirrorDragging);
        fixture.Canvas.PointerMoved(handle.X + 40, handle.Y);
        fixture.Canvas.Abort();
        Assert.Equal(100, fixture.Settings.X);

        fixture.Canvas.PointerPressed(handle.X, handle.Y);
        fixture.Canvas.PointerMoved(handle.X + 30, handle.Y);
        fixture.Canvas.PointerReleased(handle.X + 40, handle.Y);

        Assert.Equal(140, fixture.Settings.X);
        fixture.State.Undo();
        Assert.Equal(100, fixture.Settings.X);
        Assert.False(fixture.State.CanUndo);
    }
}
