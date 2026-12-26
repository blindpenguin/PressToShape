using System;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Brush;

public sealed class BrushWidthTests
{
    private static readonly BrushOptions Pressed = new(10, TaperEnds: false, UsePressure: true);

    private static double FactorAt(DocumentSubPath line, double share)
    {
        var lengths = new ArcLengths(PathShape.SegmentsOf(line));
        return WidthProfile.Of(line.Widths, lengths, line.IsClosed).FactorAt(share * lengths.Total);
    }

    [Fact]
    public void Line_Pressure_GivesFewPointsThatFollowItWithinTheTolerance()
    {
        // The pressure rises evenly over a straight stroke of 300.
        var samples = BrushLineTests.Segment(0, 0, 300, 0);
        samples = [.. samples.Select(sample => sample with { Pressure = sample.X / 300 })];

        var line = BrushStrokes.Line(samples, Pressed, 0, 1, 8)!;

        Assert.InRange(line.Widths.Length, 2, 8);
        foreach (var share in new[] { 0.1, 0.35, 0.5, 0.8, 1 })
        {
            Assert.Equal(0.1 + (0.9 * share), FactorAt(line, share), 0.06);
        }
    }

    [Fact]
    public void Line_NoPressureReported_IsEven()
    {
        Assert.Empty(BrushStrokes.Line([.. BrushLineTests.Segment(0, 0, 300, 0)], Pressed, 50, 1, 8)!.Widths);
    }

    [Fact]
    public void Line_Taper_PointsBothEndsOverFourBrushWidths()
    {
        var line = BrushStrokes.Line([.. BrushLineTests.Segment(0, 0, 300, 0)], Pressed with { TaperEnds = true }, 0, 1, 8)!;

        Assert.Equal(0, FactorAt(line, 0), 0.05);
        Assert.Equal(0.5, FactorAt(line, 20.0 / 300), 0.06);
        Assert.Equal(1, FactorAt(line, 0.5), 0.05);
        Assert.Equal(0, FactorAt(line, 1), 0.05);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Line_EndingAtItsStart_ClosesOnlyWithoutTaper(bool taper, bool closed)
    {
        BrushSample[] samples =
        [
            .. BrushLineTests.Segment(0, 0, 100, 0), .. BrushLineTests.Segment(100, 0, 100, 100), .. BrushLineTests.Segment(100, 100, 0, 0),
        ];

        Assert.Equal(closed, BrushStrokes.Line(samples, Pressed with { TaperEnds = taper }, 0, 1, 8)!.IsClosed);
    }

    [Fact]
    public void LinePreview_Taper_HasThePointedEnds()
    {
        var line = BrushStrokes.LinePreview([.. BrushLineTests.Segment(0, 0, 300, 0)], Pressed with { TaperEnds = true }, 0, 1, 8)!;

        Assert.Equal(0, line.Widths[0].Factor);
        Assert.Equal(0, line.Widths[^1].Factor, 3);
    }
}
