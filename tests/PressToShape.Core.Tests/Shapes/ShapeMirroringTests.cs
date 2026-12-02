using System;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class ShapeMirroringTests
{
    private static PathShape SamplePath() =>
        PathShape.Create(
            [
                new DocumentNode(0, 0, outX: 30, outY: -10),
                new DocumentNode(100, 0, inX: 70, inY: 10, outX: 120, outY: 20, type: NodeType.Smooth),
                new DocumentNode(100, 100),
            ]) with
        { Rotation = 30 };

    [Fact]
    public void MirrorX_Rectangle_SwapsTheRadiiOfLeftAndRightCorners()
    {
        var rectangle = new RectangleShape { Width = 100, Height = 50, Radii = new CornerRadii(1, 2, 3, 4), Rotation = 20 };

        var result = Assert.IsType<RectangleShape>(ShapeMirroring.MirrorX(rectangle));

        Assert.Equal(new CornerRadii(2, 1, 4, 3), result.Radii);
        Assert.Equal(rectangle.Id, result.Id);
        Assert.Equal(rectangle.Bounds, result.Bounds);
        Assert.Equal(20, result.Rotation);
    }

    [Fact]
    public void MirrorX_Ellipse_ReturnsTheSameShape()
    {
        var ellipse = new EllipseShape { Width = 40, Height = 20 };

        Assert.Same(ellipse, ShapeMirroring.MirrorX(ellipse));
    }

    [Fact]
    public void MirrorX_Text_IsNotMirrored()
    {
        var text = new TextShape { Width = 40, Height = 20 };

        Assert.Same(text, ShapeMirroring.MirrorX(text));
    }

    [Fact]
    public void MirrorX_Path_MirrorsAnchorsAndHandlesInsideTheUnchangedBox()
    {
        var path = SamplePath();

        var result = Assert.IsType<PathShape>(ShapeMirroring.MirrorX(path));

        Assert.Equal(path.Bounds, result.Bounds);
        Assert.Equal(path.Rotation, result.Rotation);
        var before = path.SubPaths[0].Nodes;
        var after = result.SubPaths[0].Nodes;
        Assert.Equal(before.Length, after.Length);
        for (var i = 0; i < before.Length; i++)
        {
            Assert.Equal(1 - before[i].X, after[i].X, 9);
            Assert.Equal(before[i].Y, after[i].Y, 9);
            Assert.Equal(before[i].Type, after[i].Type);
            Assert.Equal(before[i].HasIn, after[i].HasIn);
            Assert.Equal(before[i].HasOut, after[i].HasOut);
        }

        Assert.Equal(1 - before[1].InX!.Value, after[1].InX!.Value, 9);
        Assert.Equal(before[1].OutY!.Value, after[1].OutY!.Value, 9);
        Assert.Equal(1 - before[0].OutX!.Value, after[0].OutX!.Value, 9);
    }

    [Fact]
    public void MirrorX_CompoundClosedPath_KeepsTheSubPathStructure()
    {
        var path = PathShape.Create(
            [
                new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(10, 10)], true),
                new DocumentSubPath([new DocumentNode(20, 0), new DocumentNode(30, 5)], false),
            ],
            FillRule.EvenOdd);

        var result = Assert.IsType<PathShape>(ShapeMirroring.MirrorX(path));

        Assert.Equal(2, result.SubPaths.Length);
        Assert.True(result.SubPaths[0].IsClosed);
        Assert.False(result.SubPaths[1].IsClosed);
        Assert.Equal(FillRule.EvenOdd, result.FillRule);
    }

    [Fact]
    public void MirrorX_TwiceOnPath_GivesTheOriginalNodes()
    {
        var path = SamplePath();

        var result = Assert.IsType<PathShape>(ShapeMirroring.MirrorX(ShapeMirroring.MirrorX(path)));

        Assert.Equal(path.SubPaths[0].Nodes.Length, result.SubPaths[0].Nodes.Length);
        for (var i = 0; i < path.SubPaths[0].Nodes.Length; i++)
        {
            Assert.Equal(path.SubPaths[0].Nodes[i].X, result.SubPaths[0].Nodes[i].X, 9);
            Assert.Equal(path.SubPaths[0].Nodes[i].InX ?? 0, result.SubPaths[0].Nodes[i].InX ?? 0, 9);
            Assert.Equal(path.SubPaths[0].Nodes[i].OutX ?? 0, result.SubPaths[0].Nodes[i].OutX ?? 0, 9);
        }
    }

    [Fact]
    public void MirrorX_Group_Throws()
    {
        var group = new GroupShape { Children = [new RectangleShape { Width = 10, Height = 10 }] };

        Assert.Throws<ArgumentException>(() => ShapeMirroring.MirrorX(group));
    }

    [Fact]
    public void MirrorX_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ShapeMirroring.MirrorX(null!));
    }
}
