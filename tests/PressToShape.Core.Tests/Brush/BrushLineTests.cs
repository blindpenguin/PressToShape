using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Brush;

public sealed class BrushLineTests
{
    private const double Close = 8;

    private static readonly BrushOptions Plain = new(8, TaperEnds: false, UsePressure: false);

    [Theory]
    [InlineData(50)]
    [InlineData(100)]
    public void Line_ArcWithShake_FollowsItWithFewNodes(double smoothing)
    {
        var samples = Arc(300, jitter: 0.6);

        var line = BrushStrokes.Line(samples, Plain, smoothing, 1, Close)!;

        Assert.False(line.IsClosed);
        Assert.InRange(line.Nodes.Count, 2, 20);
        Assert.All(samples, sample => Assert.InRange(DistanceTo(line, sample.X, sample.Y), 0, 6));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void LinePreview_WhileDrawing_KeepsWhatIsAlreadyDrawn(double smoothing)
    {
        // A wave, as a mouse reports it: whole pixels, a few apart.
        var samples = Enumerable.Range(0, 160).Select(i => new BrushSample(i * 4, Math.Round(60 * Math.Sin(i / 14.0)))).ToList();
        DocumentSubPath? before = null;
        var drawn = 0;
        for (var count = 20; count <= samples.Count; count += 7)
        {
            var preview = BrushStrokes.LinePreview(samples.Take(count).ToList(), Plain, smoothing, 1, Close)!;
            if (before is not null)
            {
                // Only the newest end may still settle: the smoothing and corner window behind the pointer.
                var settled = samples.Take(drawn).SkipLast(40).Where((_, i) => i % 4 == 0);
                Assert.All(settled, sample => Assert.InRange(Math.Abs(DistanceTo(preview, sample.X, sample.Y) - DistanceTo(before, sample.X, sample.Y)), 0, 0.3));
            }

            (before, drawn) = (preview, count);
        }
    }

    [Fact]
    public void Line_WholePixelPositionsWithoutSmoothing_StillHasFewNodes()
    {
        // A mouse reports whole pixels, so even a clean arc arrives as small stairs.
        var samples = Arc(300, jitter: 0).Select(sample => new BrushSample(Math.Round(sample.X), Math.Round(sample.Y))).ToList();

        var line = BrushStrokes.Line(samples, Plain, 0, 1, Close)!;

        Assert.InRange(line.Nodes.Count, 2, 30);
        Assert.All(samples, sample => Assert.InRange(DistanceTo(line, sample.X, sample.Y), 0, 1.5));
    }

    [Fact]
    public void Line_SharpTurn_KeepsACornerNode()
    {
        var samples = Segment(0, 0, 200, 0).Concat(Segment(200, 0, 200, 200)).ToList();

        var line = BrushStrokes.Line(samples, Plain, 50, 1, Close)!;

        var corner = Assert.Single(line.Nodes, node => Math.Abs(node.X - 200) < 4 && Math.Abs(node.Y) < 4);
        Assert.Equal(NodeType.Corner, corner.Type);
        Assert.InRange(DistanceTo(line, 100, 0), 0, 1);
        Assert.InRange(DistanceTo(line, 200, 100), 0, 1);
    }

    [Fact]
    public void Line_EndingAtItsStart_Closes()
    {
        var samples = Enumerable.Range(0, 200)
            .Select(i => new BrushSample(100 * Math.Cos(i * Math.PI / 100), 100 * Math.Sin(i * Math.PI / 100)))
            .ToList();

        var line = BrushStrokes.Line(samples, Plain, 50, 1, Close)!;

        Assert.True(line.IsClosed);
        Assert.InRange(DistanceTo(line, 100, 0), 0, 3);
    }

    [Fact]
    public void Line_SmallWiggleAroundItsStart_StaysOpen()
    {
        var samples = Segment(0, 0, 10, 0).Concat(Segment(10, 0, 2, 3)).ToList();

        var line = BrushStrokes.Line(samples, Plain, 0, 1, Close)!;

        Assert.False(line.IsClosed);
    }

    [Fact]
    public void Line_Zoomed_UsesScreenPixelsForTheAccuracy()
    {
        var samples = Arc(30, jitter: 0);

        var line = BrushStrokes.Line(samples, Plain, 50, 0.1, 0.8)!;

        Assert.All(samples, sample => Assert.InRange(DistanceTo(line, sample.X, sample.Y), 0, 0.6));
    }

    [Fact]
    public void Line_NoMovement_ReturnsNull()
    {
        Assert.Null(BrushStrokes.Line([], Plain, 50, 1, Close));
        Assert.Null(BrushStrokes.Line([new(5, 5)], Plain, 50, 1, Close));
        Assert.Null(BrushStrokes.Line([new(5, 5), new(5, 5), new(double.NaN, 1)], Plain, 50, 1, Close));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void Line_DegenerateMovements_GiveAPath(double smoothing)
    {
        List<List<BrushSample>> movements =
        [
            Segment(0, 0, 50, 0),
            [.. Segment(0, 0, 50, 0), .. Segment(50, 0, 0, 0)],
            [new(0, 0), new(1, 0)],
            [.. Enumerable.Range(0, 100).Select(i => new BrushSample(i % 2, 0))],
            [new(0, 0), new(1e6, 1e6)],
        ];

        foreach (var samples in movements)
        {
            var line = BrushStrokes.Line(samples, Plain, smoothing, 1, Close);

            Assert.NotNull(line);
            var shape = PathShape.Create([line]);
            Assert.True(double.IsFinite(shape.Width + shape.Height));
        }
    }

    internal static List<BrushSample> Segment(double x1, double y1, double x2, double y2)
    {
        var count = Math.Max(1, (int)(PointMath.Distance(x1, y1, x2, y2) / 4));
        return [.. Enumerable.Range(0, count + 1).Select(i => new BrushSample(x1 + (x2 - x1) * i / count, y1 + (y2 - y1) * i / count))];
    }

    // A half circle of the radius, shaken sideways in a fixed pattern.
    private static List<BrushSample> Arc(double radius, double jitter) =>
        [.. Enumerable.Range(0, 121).Select(i =>
        {
            var angle = i * Math.PI / 120;
            var r = radius + (i % 2 == 0 ? jitter : -jitter);
            return new BrushSample(r * Math.Cos(angle), r * Math.Sin(angle));
        })];

    internal static double DistanceTo(DocumentSubPath path, double x, double y)
    {
        var segments = PathShape.BuildSegments(path.Nodes, path.IsClosed);
        return segments.Min(segment =>
        {
            var on = Bezier.Point(segment, Bezier.NearestParameter(segment, x, y));
            return PointMath.Distance(on.X, on.Y, x, y);
        });
    }
}
