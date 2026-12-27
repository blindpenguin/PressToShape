using System;
using System.Linq;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class PathMergeTests
{
    private static PathShape Line(bool isClosed, params (double X, double Y)[] points) =>
        PathShape.Create([.. points.Select(p => new DocumentNode(p.X, p.Y))], isClosed: isClosed);

    private static PathShape Row() => Line(false, (0, 0), (10, 0), (30, 0), (60, 10));

    // The picked nodes in the order of picking.
    private static MergePath Picked(PathShape path, params int[] indices) =>
        new(path, indices.Select((index, rank) => (index, rank)).ToDictionary(p => p.index, p => p.rank));

    // The picked nodes as one frame catches them.
    private static MergePath Framed(PathShape path, params int[] indices) => new(path, indices.ToDictionary(i => i, _ => 1));

    private static (double X, double Y)[] Points(PathShape path) =>
        [.. path.ToDocumentNodes().Select(n => path.FromLocal(n.X, n.Y)).Select(p => (Math.Round(p.X, 6), Math.Round(p.Y, 6)))];

    [Theory]
    [InlineData(MergeTargetType.First, 30)]
    [InlineData(MergeTargetType.Middle, 20)]
    [InlineData(MergeTargetType.Last, 10)]
    public void Merge_PickedOneByOne_UsesThePickOrder(MergeTargetType target, double x)
    {
        var result = PathMerge.Merge([Picked(Row(), 2, 1)], target)!;

        Assert.Equal([(0, 0), (x, 0), (60, 10)], Points(result.Changed[0]));
        Assert.Equal(1, Assert.Single(result.Merged).Index);
    }

    [Theory]
    [InlineData(MergeTargetType.First, 10)]
    [InlineData(MergeTargetType.Last, 30)]
    public void Merge_Framed_UsesTheDirectionOfTheLine(MergeTargetType target, double x)
    {
        var result = PathMerge.Merge([Framed(Row(), 2, 1)], target)!;

        Assert.Equal((x, 0), Points(result.Changed[0])[1]);
    }

    [Fact]
    public void Merge_StretchOverTheStartOfAClosedLine_StartsWhereTheStretchStarts()
    {
        var square = Line(true, (0, 0), (10, 0), (10, 10), (0, 10));

        var result = PathMerge.Merge([Framed(square, 0, 3)], MergeTargetType.First)!;

        Assert.Equal([(10, 0), (10, 10), (0, 10)], Points(result.Changed[0]));
        Assert.True(result.Changed[0].SubPaths[0].IsClosed);
    }

    [Fact]
    public void Merge_TwoStretches_EachBecomesOneNode()
    {
        var path = Line(false, (0, 0), (2, 0), (20, 0), (40, 0), (42, 0));

        var result = PathMerge.Merge([Framed(path, 0, 1, 3, 4)], MergeTargetType.Middle)!;

        Assert.Equal([(1, 0), (20, 0), (41, 0)], Points(result.Changed[0]));
        Assert.Equal([0, 2], result.Merged.Select(m => m.Index));
    }

    [Theory]
    [InlineData(new[] { 0, 1 }, false)]
    [InlineData(new[] { 0, 1, 2 }, true)]
    public void Merge_OneNodeWouldBeLeft_IsUnavailable(int[] picks, bool threeNodes)
    {
        var path = threeNodes ? Line(true, (0, 0), (10, 0), (10, 10)) : Line(false, (0, 0), (10, 0));

        Assert.Null(PathMerge.Merge([Framed(path, picks)], MergeTargetType.Middle));
    }

    [Fact]
    public void Merge_NodesThatAreNoNeighbors_IsUnavailable() =>
        Assert.Null(PathMerge.Merge([Framed(Row(), 0, 2)], MergeTargetType.Middle));

    [Fact]
    public void Merge_Curves_KeepsTheOuterHandlesAndTellsTheType()
    {
        var path = PathShape.Create(
            [
                new DocumentNode(0, 0, outX: 5, outY: 0),
                new DocumentNode(20, 0, inX: 15, inY: 0, outX: 22, outY: 0),
                new DocumentNode(30, 0, inX: 28, inY: 0, outX: 36, outY: 0),
                new DocumentNode(50, 0, inX: 45, inY: 0),
            ]);

        var node = PathMerge.Merge([Framed(path, 1, 2)], MergeTargetType.Middle)!.Changed[0].ToDocumentNodes()[1];

        Assert.Equal((20d, 31d), (Math.Round(node.InX!.Value, 6), Math.Round(node.OutX!.Value, 6)));
        Assert.Equal(NodeType.Smooth, node.Type);
    }

    [Fact]
    public void Merge_StretchAtTheEndOfAnOpenLine_KeepsTheWidthAtTheEnd()
    {
        var line = new DocumentSubPath([new(0, 0), new(10, 0), new(20, 0)]) { Widths = [new WidthPoint(0, 1), new WidthPoint(2, 3)] };
        var path = PathShape.Create([line]);

        var result = PathMerge.Merge([Framed(path, 1, 2)], MergeTargetType.Middle)!;

        Assert.Equal([(0d, 1d), (1d, 3d)], result.Changed[0].SubPaths[0].Widths.Select(w => (Math.Round(w.Position, 6), Math.Round(w.Factor, 6))));
    }
}
