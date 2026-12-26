using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using Xunit;

namespace PressToShape.Core.Tests.Brush;

public class BrushPreviewTests
{
    private static List<BrushSample> Wave(int count, bool pressure = false) =>
        [.. Enumerable.Range(0, count).Select(i => new BrushSample(i * 2.0, 40 * Math.Sin(i / 15.0), pressure ? 0.5 + (0.4 * Math.Sin(i / 9.0)) : null))];

    private static BrushPreview Preview(bool taper = false, double smoothing = 50) => new(new BrushOptions(8, taper, true), smoothing, 1, 8);

    private static List<(double X, double Y)> Line(BrushPreview preview) =>
        [.. preview.Frozen.SelectMany(piece => piece.Points.SkipLast(1)), .. preview.End.Points];

    private static double DistanceTo(List<(double X, double Y)> line, BrushSample sample) => Enumerable.Range(1, line.Count - 1)
        .Min(i =>
        {
            var (x, y) = (line[i].X - line[i - 1].X, line[i].Y - line[i - 1].Y);
            var length = (x * x) + (y * y);
            var at = length > 0 ? Math.Clamp((((sample.X - line[i - 1].X) * x) + ((sample.Y - line[i - 1].Y) * y)) / length, 0, 1) : 0;
            return PointMath.Distance(sample.X, sample.Y, line[i - 1].X + (at * x), line[i - 1].Y + (at * y));
        });

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void Add_LongStroke_WorksOnABoundedNumberOfPoints(bool taper, bool pressure)
    {
        var preview = Preview(taper);
        var most = 0;

        foreach (var batch in Wave(9000, pressure).Chunk(7))
        {
            preview.Add(batch);
            most = Math.Max(most, preview.WorkOfLastAdd);
        }

        Assert.InRange(most, 1, 300);
        Assert.True(preview.Frozen.Count > 50);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Add_More_NeverChangesAFrozenPiece(bool taper)
    {
        var preview = Preview(taper);
        var seen = new List<BrushPreviewPiece>();

        foreach (var batch in Wave(600, pressure: true).Chunk(7))
        {
            preview.Add(batch);
            Assert.Equal(seen, preview.Frozen.Take(seen.Count), ReferenceEqualityComparer.Instance);
            seen = [.. preview.Frozen];
        }
    }

    [Fact]
    public void Add_PiecesJoinAndReachThePen()
    {
        var samples = Wave(600);
        var preview = Preview();

        preview.Add(samples);
        preview.Add([new BrushSample(1300, 0)]);

        var pieces = preview.Frozen.Append(preview.End).ToList();
        Assert.All(Enumerable.Range(1, pieces.Count - 1), i => Assert.Equal(pieces[i - 1].Points[^1], pieces[i].Points[0]));
        Assert.Equal((1300, 0), preview.End.Points[^1]);
        var line = Line(preview);
        Assert.All(samples, sample => Assert.True(DistanceTo(line, sample) < 3));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(1)]
    [InlineData(200)]
    public void Add_InAnyBatches_GivesTheSameLine(int size)
    {
        var whole = Preview(smoothing: 100);
        var batched = Preview(smoothing: 100);
        var samples = Wave(60);

        whole.Add(samples);
        foreach (var batch in samples.Chunk(size))
        {
            batched.Add(batch);
        }

        Assert.Equal(Line(whole), Line(batched));
    }

    [Fact]
    public void Add_WithoutMovement_HasNoLine()
    {
        var preview = Preview();

        preview.Add([new BrushSample(5, 5), new BrushSample(5, 5), new BrushSample(double.NaN, 0)]);

        Assert.Empty(preview.End.Points);
        Assert.Empty(preview.Frozen);
    }

    [Fact]
    public void Add_PenBackAtTheStart_ClosesTheLine()
    {
        var preview = Preview();

        preview.Add([new BrushSample(0, 0), new BrushSample(100, 0), new BrushSample(100, 100), new BrushSample(2, 2)]);

        Assert.Equal((0, 0), preview.End.Points[^1]);
    }

    [Fact]
    public void Add_WithTaper_NarrowsBothEnds()
    {
        var preview = Preview(taper: true);

        preview.Add(Wave(600));

        Assert.Equal(0, preview.Frozen[0].Widths![0]);
        Assert.Equal(0, preview.End.Widths![^1]);
    }

    [Fact]
    public void Line_StrokeOfThirtySeconds_IsBuiltQuickly()
    {
        var samples = Wave(9000, pressure: true);
        var watch = System.Diagnostics.Stopwatch.StartNew();

        var line = BrushStrokes.Line(samples, new BrushOptions(8, true, true), 50, 1, 8);

        Assert.NotNull(line);
        Assert.True(watch.Elapsed.TotalSeconds < 5, $"took {watch.Elapsed.TotalSeconds:0.00} s");
    }
}
