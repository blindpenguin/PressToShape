using System.Diagnostics;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using Xunit;
using Xunit.Abstractions;

namespace PressToShape.Core.Tests;

public class FloodFillTests(ITestOutputHelper output)
{
    private static readonly Color Graphite = new(45, 45, 52, 255);
    private static readonly Color Red = new(200, 0, 0, 255);
    private static readonly Color Blue = new(0, 0, 200, 255);

    // A square outline from 50 to 150 drawn with the pencil, open on the right between the two ys if a gap is asked for.
    private static SketchRaster Square(double pressure = 0.6, bool gap = false)
    {
        using var session = new SketchSession(SketchRaster.ForArtboard(300, 200), 300, 200);
        void Line(double x1, double y1, double x2, double y2)
        {
            using var brush = new PencilBrush(session, Graphite, 9);
            brush.Begin(x1, y1, pressure);
            brush.MoveTo(x2, y2, pressure);
            brush.End();
        }

        Line(50, 50, 150, 50);
        Line(50, 150, 150, 150);
        Line(50, 50, 50, 150);
        if (gap)
        {
            Line(150, 50, 150, 80);
            Line(150, 120, 150, 150);
        }
        else
        {
            Line(150, 50, 150, 150);
        }

        return session.Commit();
    }

    private static SketchRaster Filled(SketchRaster raster, double x, double y, Color color)
    {
        using var session = new SketchSession(raster, 300, 200);
        FloodFill.Fill(session, x, y, color);
        return session.Commit();
    }

    private static (int R, int G, int B, int A) At(SketchRaster raster, int x, int y)
    {
        if (!raster.Tiles.TryGetValue(new TilePosition(x / SketchTile.Size, y / SketchTile.Size), out var tile))
        {
            return (0, 0, 0, 0);
        }

        var i = ((y % SketchTile.Size) * SketchTile.Size + x % SketchTile.Size) * 4;
        return (tile.Pixels[i], tile.Pixels[i + 1], tile.Pixels[i + 2], tile.Pixels[i + 3]);
    }

    [Theory]
    [InlineData(0.2)]
    [InlineData(0.6)]
    [InlineData(1)]
    public void Fill_InsideAPencilSquare_StaysInsideDespiteTheGrain(double pressure)
    {
        var filled = Filled(Square(pressure), 100, 100, Red);

        Assert.Equal((200, 0, 0, 255), At(filled, 100, 100));
        Assert.Equal((200, 0, 0, 255), At(filled, 140, 140));
        Assert.Equal((0, 0, 0, 0), At(filled, 200, 100));
        Assert.Equal((0, 0, 0, 0), At(filled, 30, 30));
    }

    [Fact]
    public void Fill_BesideALine_LeavesNoSeamAndKeepsTheLine()
    {
        var square = Square();

        var filled = Filled(square, 100, 100, Red);

        // From the middle to just under the edge of the line everything is covered, and on the line the graphite stays on top.
        for (var x = 100; x <= 145; x++)
        {
            Assert.Equal(255, At(filled, x, 100).A);
        }

        Assert.Equal(At(square, 150, 100).B > 0, At(filled, 150, 100).B > 0);
        Assert.True(At(filled, 150, 100).R < 200);
    }

    [Fact]
    public void Fill_AreaWithAGap_LeaksPastIt()
    {
        var filled = Filled(Square(gap: true), 100, 100, Red);

        Assert.Equal((200, 0, 0, 255), At(filled, 250, 100));
    }

    [Fact]
    public void Fill_AFilledArea_RecolorsIt()
    {
        var filled = Filled(Square(), 100, 100, Red);

        var recolored = Filled(filled, 100, 100, Blue);

        Assert.Equal((0, 0, 200, 255), At(recolored, 100, 100));
        Assert.Equal((0, 0, 200, 255), At(recolored, 143, 100));
        Assert.Equal((0, 0, 0, 0), At(recolored, 200, 100));
    }

    [Fact]
    public void Fill_EmptyRaster_CoversTheArtboardOnly()
    {
        var filled = Filled(SketchRaster.ForArtboard(300, 200), 10, 10, Red);

        Assert.Equal(255, At(filled, 0, 0).A);
        Assert.Equal(255, At(filled, 299, 199).A);
        Assert.Equal(0, At(filled, 300, 100).A);
        Assert.Equal(0, At(filled, 100, 200).A);
    }

    [Fact]
    public void Fill_OutsideTheArtboard_DoesNothing()
    {
        var empty = SketchRaster.ForArtboard(300, 200);
        using var session = new SketchSession(empty, 300, 200);

        Assert.False(FloodFill.Fill(session, -5, 10, Red));
        Assert.Same(empty, session.Commit());
    }

    // Prints how long the largest page takes. No limit is asserted, as machines differ.
    [Fact]
    public void Fill_FullPageOfTheLargestSize_PrintsItsTime()
    {
        using var session = new SketchSession(SketchRaster.ForArtboard(4096, 4096), 4096, 4096);
        var watch = Stopwatch.StartNew();

        FloodFill.Fill(session, 10, 10, Red);
        var raster = session.Commit();

        output.WriteLine($"Filling 4096 x 4096 took {watch.ElapsedMilliseconds} ms.");
        Assert.Equal(32 * 32, raster.Tiles.Count);
    }
}
