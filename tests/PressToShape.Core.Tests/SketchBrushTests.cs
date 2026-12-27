using System.Linq;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.Core.Tests;

public class SketchBrushTests
{
    private static readonly Color Graphite = new(45, 45, 52, 255);

    private static SketchRaster Empty => SketchRaster.ForArtboard(400, 300);

    // One horizontal line from left to right at height y.
    private static SketchRaster Pencil(SketchRaster raster, double? pressure, double y = 50, double from = 20, double to = 200)
    {
        using var session = new SketchSession(raster, 400, 300);
        using var brush = new PencilBrush(session, Graphite, 9);
        brush.Begin(from, y, pressure);
        brush.MoveTo((from + to) / 2, y, pressure);
        brush.MoveTo(to, y, pressure);
        brush.End();
        return session.Commit();
    }

    private static SketchRaster Erase(SketchRaster raster, double y = 50)
    {
        using var session = new SketchSession(raster, 400, 300);
        using var brush = new EraserBrush(session, 40);
        brush.Begin(0, y);
        brush.MoveTo(100, y);
        brush.MoveTo(400, y);
        brush.End();
        return session.Commit();
    }

    // The alpha of all pixels added up.
    private static long Darkness(SketchRaster raster)
    {
        var sum = 0L;
        foreach (var tile in raster.Tiles.Values)
        {
            for (var i = 3; i < SketchTile.ByteCount; i += 4)
            {
                sum += tile.Pixels[i];
            }
        }

        return sum;
    }

    [Fact]
    public void Pencil_RepeatedOrPressedHarder_IsDarker()
    {
        var soft = Pencil(Empty, 0.2);

        Assert.True(Darkness(soft) > 0);
        Assert.True(Darkness(Pencil(soft, 0.2)) > Darkness(soft));
        Assert.True(Darkness(Pencil(Empty, 1)) > Darkness(soft) * 2);
    }

    [Fact]
    public void Pencil_WithoutPressure_PaintsAsWithMediumPressure() =>
        Assert.Equal(Darkness(Pencil(Empty, 0.5)), Darkness(Pencil(Empty, null)));

    [Fact]
    public void Pencil_SameStroke_GivesTheSamePixels()
    {
        var first = Pencil(Empty, 0.7);
        var second = Pencil(Empty, 0.7);

        Assert.All(first.Tiles, pair => Assert.Equal(pair.Value.Pixels.ToArray(), second.Tiles[pair.Key].Pixels.ToArray()));
    }

    [Fact]
    public void Pencil_LeavesTheOpenedRasterAndUntouchedTiles()
    {
        var before = Pencil(Empty, 0.5, y: 250);
        var count = before.Tiles.Count;

        var after = Pencil(before, 0.5, y: 50);

        Assert.Equal(count, before.Tiles.Count);
        Assert.True(after.Tiles.Count > count);
        Assert.All(before.Tiles, pair => Assert.Same(pair.Value, after.Tiles[pair.Key]));
    }

    [Fact]
    public void Pencil_OutsideTheArtboard_PaintsNothingThere()
    {
        var outside = Pencil(Empty, 1, y: -50);
        var across = Pencil(Empty, 1, y: 50, from: -300, to: 30);

        Assert.Same(Empty.Tiles, outside.Tiles);
        Assert.Equal([new TilePosition(0, 0)], across.Tiles.Keys);
    }

    [Fact]
    public void Eraser_OverTheLine_ClearsItAway() => Assert.Empty(Erase(Pencil(Empty, 1)).Tiles);

    [Fact]
    public void Eraser_WhereNothingIs_ReturnsTheSameRaster()
    {
        var raster = Pencil(Empty, 1);

        Assert.Same(raster, Erase(raster, y: 100));
        Assert.Same(raster, Erase(raster, y: 250));
    }

    [Fact]
    public void Session_ReportsTouchedTilesOnce_AndShowsThemBeforeTheCommit()
    {
        using var session = new SketchSession(Empty, 400, 300);
        using var brush = new PencilBrush(session, Graphite, 9);

        brush.Begin(128, 50, 1);

        var touched = session.TakeTouched();
        Assert.Equal([new TilePosition(0, 0), new TilePosition(1, 0)], touched.OrderBy(position => position.X));
        Assert.All(touched, position => Assert.NotNull(session.Tile(position)));
        Assert.Empty(session.TakeTouched());
    }
}
