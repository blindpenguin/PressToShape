using System;
using System.Collections.Generic;
using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>
/// Painting on a raster. A tile is copied into a bitmap the first time it is touched, and <see cref="Commit"/> returns a new raster;
/// the raster it was opened on stays as it is. Nothing is painted outside the artboard.
/// </summary>
public sealed class SketchSession : IDisposable
{
    private readonly SketchRaster _raster;
    private readonly SKRect _page;
    private readonly Dictionary<TilePosition, (SKBitmap Bitmap, SKCanvas Canvas)> _tiles = [];
    private readonly HashSet<TilePosition> _touched = [];

    public SketchSession(SketchRaster raster, double artboardWidth, double artboardHeight)
    {
        ArgumentNullException.ThrowIfNull(raster);
        Guard.FinitePositive(artboardWidth, nameof(artboardWidth));
        Guard.FinitePositive(artboardHeight, nameof(artboardHeight));

        _raster = raster;
        var topLeft = ToPixel(0, 0);
        var bottomRight = ToPixel(artboardWidth, artboardHeight);
        _page = new SKRect(topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);
    }

    /// <summary>The position in the pixels of the raster of a position in the document.</summary>
    public SKPoint ToPixel(double x, double y) =>
        new((float)((x - _raster.Left) / _raster.UnitsPerPixel), (float)((y - _raster.Top) / _raster.UnitsPerPixel));

    // The size of a pixel of the raster in document units.
    internal double UnitsPerPixel => _raster.UnitsPerPixel;

    // The position in the document of a position in the pixels of the raster.
    internal (double X, double Y) ToDocument(double x, double y) =>
        (_raster.Left + x * _raster.UnitsPerPixel, _raster.Top + y * _raster.UnitsPerPixel);

    /// <summary>The tiles painted on since the last call, to draw again.</summary>
    public IReadOnlyList<TilePosition> TakeTouched()
    {
        TilePosition[] touched = [.. _touched];
        _touched.Clear();
        return touched;
    }

    /// <summary>A copy of the tile as it is now, painted or not, or null if there is nothing at this position.</summary>
    public SketchTile? Tile(TilePosition position)
    {
        if (_tiles.TryGetValue(position, out var painted))
        {
            painted.Canvas.Flush();
            var tile = new SketchTile(painted.Bitmap.GetPixelSpan());
            return tile.IsBlank ? null : tile;
        }

        return _raster.Tiles.GetValueOrDefault(position);
    }

    /// <summary>The raster with what was painted. Returns the opened raster if nothing changed.</summary>
    public SketchRaster Commit()
    {
        var changes = new List<KeyValuePair<TilePosition, SketchTile?>>();
        foreach (var (position, painted) in _tiles)
        {
            painted.Canvas.Flush();
            ReadOnlySpan<byte> pixels = painted.Bitmap.GetPixelSpan();
            var before = _raster.Tiles.GetValueOrDefault(position);
            if (before is null || !before.Pixels.SequenceEqual(pixels))
            {
                var tile = new SketchTile(pixels);
                if (before is not null || !tile.IsBlank)
                {
                    changes.Add(new(position, tile));
                }
            }
        }

        return changes.Count == 0 ? _raster : _raster.With(changes);
    }

    public void Dispose()
    {
        foreach (var (bitmap, canvas) in _tiles.Values)
        {
            canvas.Dispose();
            bitmap.Dispose();
        }

        _tiles.Clear();
    }

    // The whole pixels the artboard covers, in pixel coordinates of the raster.
    internal SKRectI PageArea =>
        new((int)MathF.Floor(_page.Left), (int)MathF.Floor(_page.Top), (int)MathF.Ceiling(_page.Right), (int)MathF.Ceiling(_page.Bottom));

    // The bytes of the tile as it is now, to read only. Empty if there is nothing at this position.
    internal ReadOnlySpan<byte> Read(TilePosition position)
    {
        if (_tiles.TryGetValue(position, out var painted))
        {
            painted.Canvas.Flush();
            return painted.Bitmap.GetPixelSpan();
        }

        return _raster.Tiles.TryGetValue(position, out var tile) ? tile.Pixels : [];
    }

    // The bytes of a tile that Write opened. It changes nothing in the session, so several threads may ask for different tiles.
    internal Span<byte> Opened(TilePosition position) => _tiles[position].Bitmap.GetPixelSpan();

    // The bytes of the tile, to change them.
    internal Span<byte> Write(TilePosition position)
    {
        if (!_tiles.TryGetValue(position, out var tile))
        {
            _tiles[position] = tile = Open(position, _raster.Tiles.GetValueOrDefault(position));
        }

        tile.Canvas.Flush();
        _touched.Add(position);
        return tile.Bitmap.GetPixelSpan();
    }

    // Draws in pixel coordinates of the raster on every tile the bounds reach. Without create, only tiles with something on them.
    internal void Draw(SKRect bounds, bool create, Action<SKCanvas> draw)
    {
        if (!bounds.IntersectsWith(_page))
        {
            return;
        }

        var area = SKRect.Intersect(bounds, _page);
        var right = TileAt(MathF.Ceiling(area.Right) - 1);
        var bottom = TileAt(MathF.Ceiling(area.Bottom) - 1);
        for (var y = TileAt(area.Top); y <= bottom; y++)
        {
            for (var x = TileAt(area.Left); x <= right; x++)
            {
                var position = new TilePosition(x, y);
                if (!_tiles.TryGetValue(position, out var tile))
                {
                    var before = _raster.Tiles.GetValueOrDefault(position);
                    if (before is null && !create)
                    {
                        continue;
                    }

                    _tiles[position] = tile = Open(position, before);
                }

                draw(tile.Canvas);
                _touched.Add(position);
            }
        }
    }

    private static int TileAt(float pixel) => (int)MathF.Floor(pixel / SketchTile.Size);

    private (SKBitmap Bitmap, SKCanvas Canvas) Open(TilePosition position, SketchTile? before)
    {
        var bitmap = new SKBitmap(new SKImageInfo(SketchTile.Size, SketchTile.Size, SKColorType.Rgba8888, SKAlphaType.Premul));
        if (before is null)
        {
            bitmap.Erase(SKColors.Transparent);
        }
        else
        {
            before.Pixels.CopyTo(bitmap.GetPixelSpan());
        }

        // Drawing in the coordinates of the raster keeps the grain in place across tiles.
        var canvas = new SKCanvas(bitmap);
        canvas.Translate(-position.X * SketchTile.Size, -position.Y * SketchTile.Size);
        canvas.ClipRect(_page);
        return (bitmap, canvas);
    }
}
