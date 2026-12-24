using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorSelectionTransformTests
{
    private static GroupShape Moved(MirrorFixture fixture) => fixture.Mirror;

    [Fact]
    public void Move_Mirror_MovesAxisAndSource()
    {
        var fixture = new MirrorFixture();

        var moved = (GroupShape)SelectionTransforms.Move([Moved(fixture)], 5, 7)[0];

        Assert.Equal((105, 22), (moved.Mirror!.X, moved.Mirror.Y));
        Assert.Equal((15, 17), (moved.Children[0].X, moved.Children[0].Y));
    }

    [Fact]
    public void NeedsUniformScale_Mirror_True() => Assert.True(SelectionTransforms.NeedsUniformScale([new MirrorFixture().Mirror]));

    [Fact]
    public void Flip_Mirror_MirrorsAxisAndSwapsSide()
    {
        var fixture = new MirrorFixture();
        var mirror = fixture.Mirror;

        var flipped = (GroupShape)SelectionTransforms.Flip([mirror], SelectionGeometry.FrameOf([mirror])!, FlipAxis.Horizontal)[0];

        Assert.Equal(mirror.CenterX, flipped.CenterX, 3);
        Assert.NotEqual(mirror.Mirror!.Keep1, flipped.Mirror!.Keep1);
    }

    [Fact]
    public void Rotate_Mirror_TurnsTheAxis()
    {
        var mirror = new MirrorFixture().Mirror;
        var frame = SelectionGeometry.FrameOf([mirror])!;

        var turned = (GroupShape)SelectionTransforms.Rotate([mirror], frame, frame.CenterX, frame.CenterY - 50, frame.CenterX + 50, frame.CenterY, false).Single();

        Assert.Equal(90, turned.Mirror!.Angle, 3);
    }
}
