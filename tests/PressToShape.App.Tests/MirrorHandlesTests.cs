using System;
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

    [Theory]
    [InlineData(0, false)]
    [InlineData(30, false)]
    [InlineData(90, false)]
    [InlineData(180, false)]
    [InlineData(45, true)]
    [InlineData(0, true)]
    public void Positions_TouchLayout_StayClearOfTheRotateHandle(double angle, bool secondAxis)
    {
        var mirror = new MirrorFixture().Mirror;
        mirror = mirror with { Mirror = mirror.Mirror! with { Angle = angle, SecondAxis = secondAxis } };
        var rotate = SelectionGeometry.HandlePosition(SelectionGeometry.FrameOf([mirror])!, HandleType.Rotate, 100);

        foreach (var handle in MirrorHandles.Positions(mirror, 100, HandleLayout.Touch))
        {
            var distance = Math.Sqrt(Math.Pow(handle.X - rotate.X, 2) + Math.Pow(handle.Y - rotate.Y, 2));
            Assert.True(distance >= RadiusHandles.TouchGrabSize - 1e-9, $"{handle.Type} of axis {handle.Axis}: {distance}");
        }
    }

    [Fact]
    public void PressOnTheRotateHandle_TouchLayout_RotatesTheMirror()
    {
        var fixture = new MirrorFixture();
        fixture.Select();
        var canvas = new CanvasInteraction(fixture.State) { HandleLayout = HandleLayout.Touch };
        var (x, y) = SelectionGeometry.HandlePosition(SelectionGeometry.FrameOf([fixture.Mirror])!, HandleType.Rotate, 100);

        canvas.PointerPressed(x, y, inputType: InputPointerType.Touch);

        Assert.False(canvas.IsMirrorDragging);
        Assert.Equal(HandleType.Rotate, canvas.DraggedHandle);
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
