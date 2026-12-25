using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Brush;

public sealed class BrushFilledTests
{
    private static readonly BrushOptions Round = new(20, TaperEnds: false, UsePressure: false);

    [Fact]
    public void Filled_StraightStroke_HasTheBrushWidthAndRoundEnds()
    {
        var shape = Shape(BrushLineTests.Segment(0, 0, 300, 0), Round);

        Assert.Equal(-10, shape.X, 1.0);
        Assert.Equal(-10, shape.Y, 1.0);
        Assert.Equal(320, shape.Width, 2.0);
        Assert.Equal(20, shape.Height, 1.5);
        Assert.InRange(shape.SubPaths.Sum(path => path.Nodes.Length), 2, 20);
    }

    [Fact]
    public void Filled_Taper_NarrowsBothEnds()
    {
        var samples = BrushLineTests.Segment(0, 0, 300, 0);

        var shape = Shape(samples, Round with { TaperEnds = true });

        Assert.True(Covers(shape, 150, 8));
        Assert.True(Covers(shape, 40, 3));
        Assert.False(Covers(shape, 8, 4));
        Assert.False(Covers(shape, 292, 4));
    }

    [Theory]
    [InlineData(0.0, 2)]
    [InlineData(1.0, 20)]
    [InlineData(0.5, 11)]
    public void Filled_Pressure_SetsTheWidth(double pressure, double height)
    {
        var samples = BrushLineTests.Segment(0, 0, 200, 0).Select(sample => sample with { Pressure = pressure }).ToList();

        var shape = Shape(samples, Round with { UsePressure = true });

        Assert.Equal(height, shape.Height, 1.5);
    }

    [Fact]
    public void Filled_PressureOffOrNotReported_UsesTheFullWidth()
    {
        var light = BrushLineTests.Segment(0, 0, 200, 0).Select(sample => sample with { Pressure = 0.2 }).ToList();

        Assert.Equal(20, Shape(light, Round).Height, 1.5);
        Assert.Equal(20, Shape(BrushLineTests.Segment(0, 0, 200, 0), Round with { UsePressure = true }).Height, 1.5);
    }

    [Fact]
    public void Filled_Click_GivesADotWithoutTaper()
    {
        var shape = Shape([new(50, 60)], Round with { TaperEnds = true });

        Assert.Equal((40, 50, 20, 20), (shape.X, shape.Y, shape.Width, shape.Height));
        Assert.Equal(4, shape.SubPaths[0].Nodes.Length);
    }

    [Fact]
    public void Filled_CrossingStroke_FillsTheCrossingAndKeepsTheLoopOpen()
    {
        // A loop: along the bottom, up, back to the left and down across the start.
        var samples = BrushLineTests.Segment(0, 100, 200, 100)
            .Concat(BrushLineTests.Segment(200, 100, 200, 0))
            .Concat(BrushLineTests.Segment(200, 0, 50, 0))
            .Concat(BrushLineTests.Segment(50, 0, 50, 150))
            .ToList();

        var shape = Shape(samples, Round);

        Assert.True(Covers(shape, 50, 100));
        Assert.False(Covers(shape, 125, 50));
        Assert.Equal(2, shape.SubPaths.Length);
    }

    [Fact]
    public void Filled_NoPositions_ReturnsNothing() => Assert.Empty(BrushStrokes.Filled([], Round, 50, 1));

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    [InlineData(200)]
    public void Filled_LongStroke_IsQuick(double width)
    {
        // 2,000 positions of a wavy scribble that crosses itself.
        var samples = Enumerable.Range(0, 2000)
            .Select(i => new BrushSample(400 + 300 * Math.Sin(i / 90.0), 300 + 200 * Math.Sin(i / 37.0), 0.7))
            .ToList();
        var watch = Stopwatch.StartNew();

        var paths = BrushStrokes.Filled(samples, new BrushOptions(width, true, true), 50, 1);

        // The requirement is half a second; the test allows for a slow build machine.
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(3), $"{watch.ElapsedMilliseconds} ms");
        Assert.NotEmpty(paths);
        Console.WriteLine($"width {width}: {watch.ElapsedMilliseconds} ms, {paths.Sum(path => path.Nodes.Count)} nodes");
    }

    private static PathShape Shape(IReadOnlyList<BrushSample> samples, BrushOptions options) =>
        PathShape.Create(BrushStrokes.Filled(samples, options, 50, 1));

    private static bool Covers(PathShape shape, double x, double y) =>
        BrushTestGeometry.Winding(shape.ToDocumentSubPaths(), x, y) != 0;
}
