using System;
using System.Collections.Generic;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.Core.Tests;

public class SketchSelectionTests
{
    // A raster with opaque red squares, each with its top left corner and size in pixels.
    private static SketchRaster With(SketchRaster raster, params (int X, int Y, int Size)[] squares)
    {
        using var session = new SketchSession(raster, 400, 300);
        foreach (var (x, y, size) in squares)
        {
            var red = new byte[size * size * 4];
            for (var i = 0; i < red.Length; i += 4)
            {
                (red[i], red[i + 3]) = (255, 255);
            }

            SketchSelection.Place(session, new FloatingSketch(new SketchPicture(size, size, red), x, y, size, size));
        }

        return session.Commit();
    }

    private static SketchRaster Empty => SketchRaster.ForArtboard(400, 300);

    private static int Alpha(SketchRaster raster, int x, int y) =>
        raster.Tiles.TryGetValue(new TilePosition((int)Math.Floor(x / 128.0), (int)Math.Floor(y / 128.0)), out var tile)
            ? tile.Pixels[(((y % 128) + 128) % 128 * 128 + ((x % 128) + 128) % 128) * 4 + 3]
            : 0;

    private static List<(double, double)> Box(double left, double top, double right, double bottom) =>
        [(left, top), (right, top), (right, bottom), (left, bottom)];

    private static (FloatingSketch? Cut, SketchRaster Remaining) Cut(SketchRaster raster, List<(double, double)> outline)
    {
        using var session = new SketchSession(raster, 400, 300);
        var cut = SketchSelection.Cut(session, outline);
        return (cut, session.Commit());
    }

    private static SketchRaster Place(SketchRaster raster, FloatingSketch floating)
    {
        using var session = new SketchSession(raster, 400, 300);
        SketchSelection.Place(session, floating);
        return session.Commit();
    }

    [Fact]
    public void Cut_PartInside_IsTakenOutAndTheBoxFitsIt()
    {
        var raster = With(Empty, (120, 20, 20), (300, 200, 10));

        var (cut, left) = Cut(raster, Box(100, 0, 200, 100));

        Assert.Equal((120, 20, 20, 20), (cut!.X, cut.Y, cut.Width, cut.Height));
        Assert.Equal(0, Alpha(left, 130, 30));
        Assert.Equal(255, Alpha(left, 305, 205));
    }

    [Fact]
    public void Cut_PutBack_GivesTheSamePixels()
    {
        var raster = With(Empty, (120, 20, 20));
        var (cut, left) = Cut(raster, Box(100, 0, 135, 100));

        var back = Place(left, cut!);

        Assert.Equal(raster.Tiles.Keys, back.Tiles.Keys);
        Assert.All(raster.Tiles, pair => Assert.Equal(pair.Value.Pixels.ToArray(), back.Tiles[pair.Key].Pixels.ToArray()));
    }

    [Fact]
    public void Cut_NothingInside_ReturnsNullAndChangesNothing()
    {
        var raster = With(Empty, (10, 10, 10));

        var (cut, left) = Cut(raster, Box(200, 100, 300, 200));

        Assert.Null(cut);
        Assert.Same(raster, left);
    }

    [Fact]
    public void Place_MovedBetweenPixels_StaysSharp()
    {
        var (cut, left) = Cut(With(Empty, (10, 10, 10)), Box(0, 0, 50, 50));

        var moved = Place(left, cut! with { X = 100.4, Y = 50 });

        Assert.Equal(0, Alpha(moved, 15, 15));
        Assert.Equal(0, Alpha(moved, 99, 55));
        Assert.Equal(255, Alpha(moved, 100, 55));
        Assert.Equal(255, Alpha(moved, 109, 55));
        Assert.Equal(0, Alpha(moved, 110, 55));
    }

    [Fact]
    public void Place_ScaledAndTurned_CoversTheTurnedBox()
    {
        var (cut, left) = Cut(With(Empty, (10, 10, 10)), Box(0, 0, 50, 50));

        // 80 wide and 20 high around (200, 150), turned a quarter.
        var placed = Place(left, cut! with { X = 160, Y = 140, Width = 80, Height = 20, Rotation = 90 });

        Assert.Equal(255, Alpha(placed, 200, 150));
        Assert.Equal(255, Alpha(placed, 200, 115));
        Assert.Equal(0, Alpha(placed, 165, 150));
    }

    [Fact]
    public void Place_PartOutsideTheArtboard_IsDropped()
    {
        var (cut, left) = Cut(With(Empty, (10, 10, 20)), Box(0, 0, 50, 50));

        var placed = Place(left, cut! with { X = -10, Y = 0 });

        Assert.Equal(255, Alpha(placed, 0, 5));
        Assert.Equal(0, Alpha(placed, -1, 5));
    }

    [Fact]
    public void Merge_FadedLayers_KeepTheirLook()
    {
        var lower = With(Empty, (0, 0, 10));
        var upper = With(Empty, (20, 0, 10));

        var merged = SketchComposite.Merge(lower, 1, upper, 0.5);

        Assert.Equal(255, Alpha(merged, 5, 5));
        Assert.Equal(128, Alpha(merged, 25, 5));
    }

    [Fact]
    public void Merge_OtherOriginAndFinerPixels_KeepsThePositions()
    {
        var lower = With(Empty, (0, 0, 10)).Moved(-200, 0);
        var coarse = With(SketchRaster.Create(0, 0, 2), (100, 100, 10));

        var merged = SketchComposite.Merge(coarse, 1, lower, 1);

        Assert.Equal(1, merged.UnitsPerPixel);
        Assert.Equal((-200, 0), (merged.Left, merged.Top));
        // The pixel at x = -200 in the document is the first one, and x = 100 of the coarse raster is 300 pixels right of it.
        Assert.Equal(255, Alpha(merged, 5, 5));
        Assert.Equal(255, Alpha(merged, 305, 105));
    }
}
