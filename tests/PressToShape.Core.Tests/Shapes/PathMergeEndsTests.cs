using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class PathMergeEndsTests
{
    private static DocumentSubPath Line(params double[] xs) => new([.. xs.Select(x => new DocumentNode(x, x % 7))]);

    private static PathShape Path(params DocumentSubPath[] lines) => PathShape.Create(lines);

    private static MergePath Picked(PathShape path, params int[] indices) =>
        new(path, indices.Select((index, rank) => (index, rank)).ToDictionary(p => p.index, p => p.rank));

    private static double[] Xs(PathShape path) =>
        [.. path.ToDocumentNodes().Select(n => Math.Round(path.FromLocal(n.X, n.Y).X, 6))];

    [Theory]
    [InlineData(MergeTargetType.First, 30)]
    [InlineData(MergeTargetType.Middle, 15)]
    [InlineData(MergeTargetType.Last, 0)]
    public void Merge_BothEndsOfOneLine_ClosesIt(MergeTargetType target, double x)
    {
        var path = Path(Line(0, 10, 20, 30));

        var result = PathMerge.Merge([Picked(path, 3, 0)], target)!;

        Assert.True(result.Changed[0].SubPaths[0].IsClosed);
        Assert.Equal([x, 10, 20], Xs(result.Changed[0]));
        Assert.Equal(0, Assert.Single(result.Merged).Index);
    }

    // Picks of the line 0-20 (indices 0..2) and the line 30-50 (indices 3..5).
    [Theory]
    [InlineData(2, 3, new double[] { 0, 10, 25, 40, 50 }, 2)]
    [InlineData(2, 5, new double[] { 0, 10, 35, 40, 30 }, 2)]
    [InlineData(0, 3, new double[] { 50, 40, 15, 10, 20 }, 2)]
    [InlineData(0, 5, new double[] { 30, 40, 25, 10, 20 }, 2)]
    public void Merge_EndsOfTwoLines_JoinsThemInTheDirectionOfTheFirst(int a, int b, double[] xs, int meeting)
    {
        var path = Path(Line(0, 10, 20), Line(30, 40, 50));

        var result = PathMerge.Merge([Picked(path, a, b)], MergeTargetType.Middle)!;

        Assert.Single(result.Changed[0].SubPaths);
        Assert.Equal(xs, Xs(result.Changed[0]));
        Assert.Equal(meeting, Assert.Single(result.Merged).Index);
    }

    [Fact]
    public void Merge_TwoObjects_TheUpperOneStaysAndTakesTheOtherLines()
    {
        var upper = Path(Line(0, 10));
        var lower = Path(Line(20, 30), Line(100, 110)) with { Rotation = 30 };
        var (startX, startY) = lower.FromLocal(20, 20 % 7);
        var (farX, _) = lower.FromLocal(110, 110 % 7);

        var result = PathMerge.Merge([Picked(upper, 1), new MergePath(lower, new Dictionary<int, int> { [0] = 1 })], MergeTargetType.Last)!;

        var path = Assert.Single(result.Changed);
        Assert.Equal((upper.Id, (Guid?)lower.Id), (path.Id, result.Removed));
        Assert.Equal(2, path.SubPaths.Length);
        var meeting = path.ToDocumentNodes()[1];
        var (x, y) = path.FromLocal(meeting.X, meeting.Y);
        Assert.Equal((startX, startY), (x, y));
        Assert.Equal(farX, Xs(path)[^1], 6);
    }

    [Theory]
    [InlineData(MergeTargetType.First, 2)]
    [InlineData(MergeTargetType.Middle, 3)]
    [InlineData(MergeTargetType.Last, 4)]
    public void Merge_Widths_StayAndFollowThePositionAtTheMeeting(MergeTargetType target, double factor)
    {
        var path = Path(
            new DocumentSubPath([new(0, 0), new(10, 0)]) { Widths = [new WidthPoint(0, 1), new WidthPoint(1, 2)] },
            new DocumentSubPath([new(20, 0), new(30, 0)]) { Widths = [new WidthPoint(0, 4), new WidthPoint(1, 5)] });

        var result = PathMerge.Merge([Picked(path, 1, 2)], target)!;

        Assert.Equal([(0d, 1d), (1d, factor), (2d, 5d)], result.Changed[0].SubPaths[0].Widths.Select(w => (Math.Round(w.Position, 6), Math.Round(w.Factor, 6))));
    }

    [Fact]
    public void Merge_ThinnerStroke_KeepsItsThickness()
    {
        var upper = Path(Line(0, 10));
        upper = upper with { Appearance = upper.Appearance with { StrokeWidth = 4 } };
        var lower = Path(Line(20, 30)) with { Appearance = upper.Appearance with { StrokeWidth = 2 } };

        var result = PathMerge.Merge([Picked(upper, 1), Picked(lower, 0)], MergeTargetType.First)!;

        Assert.Equal([1, 1, 0.5], result.Changed[0].SubPaths[0].Widths.Select(w => w.Factor));
    }

    [Fact]
    public void Merge_EndAndInnerNode_IsUnavailable() =>
        Assert.Null(PathMerge.Merge([Picked(Path(Line(0, 10, 20), Line(30, 40, 50)), 0, 4)], MergeTargetType.Middle));
}
