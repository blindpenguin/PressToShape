using System;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class WidthEditingTests
{
    private static PathShape Line() => PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 100)]);

    [Fact]
    public void AddSetMoveDelete_ChangeThePoints()
    {
        var (path, first) = WidthEditing.Add(Line(), 0, 1.5, 3);
        (path, var second) = WidthEditing.Add(path, 0, 0.5, 20_000);

        Assert.Equal((0, 0), (first, second));
        Assert.Equal(WidthPoint.MaxFactor, path.SubPaths[0].Widths[0].Factor);

        (path, var moved) = WidthEditing.Move(path, 0, 0, 1.8);
        path = WidthEditing.SetFactor(path, 0, moved, -1);

        Assert.Equal(1, moved);
        Assert.Equal(new WidthPoint(1.8, 0), path.SubPaths[0].Widths[1]);
        Assert.Single(WidthEditing.Delete(path, 0, 0).SubPaths[0].Widths);
        Assert.Empty(WidthEditing.Clear(path).SubPaths[0].Widths);
    }

    [Theory]
    [InlineData(WidthPresetType.TaperBoth, 0, 1, 0)]
    [InlineData(WidthPresetType.TaperStart, 0, 1, 1)]
    [InlineData(WidthPresetType.TaperEnd, 1, 1, 0)]
    [InlineData(WidthPresetType.Swell, 1, 2, 1)]
    public void Apply_Preset_ShapesStartMiddleAndEnd(WidthPresetType preset, double start, double middle, double end)
    {
        var (path, _) = WidthEditing.Add(Line(), 0, 0.2, 7);

        var line = WidthPresets.Apply(path, preset).SubPaths[0];
        var profile = new WidthProfile([.. line.Widths.Select(p => (p.Position * 100, p.Factor))], 200, isClosed: false);

        Assert.Equal(start, profile.FactorAt(0), 6);
        Assert.Equal(middle, profile.FactorAt(100), 6);
        Assert.Equal(end, profile.FactorAt(200), 6);
    }

    [Fact]
    public void Apply_TaperEndOnClosedLine_PointsAtTheStartNode()
    {
        var square = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 100), new DocumentNode(0, 100)], isClosed: true);

        var widths = WidthPresets.Apply(square, WidthPresetType.TaperEnd).SubPaths[0].Widths;

        Assert.Equal(new WidthPoint(0, 0), widths[0]);
    }

    [Fact]
    public void Apply_Nib_IsThickAcrossTheAngle()
    {
        // At 0 degrees the nib lies flat: the horizontal part is thin, the vertical part full.
        var line = WidthPresets.Apply(Line(), WidthPresetType.Nib, 0).SubPaths[0];
        var profile = new WidthProfile([.. line.Widths.Select(p => (p.Position * 100, p.Factor))], 200, isClosed: false);

        Assert.InRange(profile.FactorAt(50), 0.15, 0.25);
        Assert.InRange(profile.FactorAt(150), 0.95, 1.05);
    }

    [Fact]
    public void Reduce_FollowsTheSamplesWithFewPoints()
    {
        var lengths = new ArcLengths(Line().Segments());
        var samples = Enumerable.Range(0, 201).Select(i => ((double)i, 1 + Math.Sin(i / 30.0))).ToList();

        var points = WidthReduction.Reduce(samples, lengths, isClosed: false);
        var profile = WidthProfile.Of(points, lengths, isClosed: false);

        Assert.InRange(points.Count, 2, 20);
        Assert.All(samples, s => Assert.InRange(Math.Abs(profile.FactorAt(s.Item1) - s.Item2), 0, WidthReduction.Tolerance + 1e-6));
    }
}
