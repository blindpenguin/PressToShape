using System;
using System.Collections.Generic;
using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>Makes one sketch of two.</summary>
public static class SketchComposite
{
    /// <summary>
    /// The upper sketch over the lower one, each faded by its opacity, so that the result at full opacity looks the same. It has the
    /// finer pixels of the two. Nothing is cut off, also outside the artboard.
    /// </summary>
    public static SketchRaster Merge(SketchRaster lower, double lowerOpacity, SketchRaster upper, double upperOpacity)
    {
        ArgumentNullException.ThrowIfNull(lower);
        ArgumentNullException.ThrowIfNull(upper);
        Guard.FiniteInRange(lowerOpacity, 0, 1, nameof(lowerOpacity));
        Guard.FiniteInRange(upperOpacity, 0, 1, nameof(upperOpacity));

        var grid = upper.UnitsPerPixel < lower.UnitsPerPixel
            ? SketchRaster.Create(upper.Left, upper.Top, upper.UnitsPerPixel)
            : SketchRaster.Create(lower.Left, lower.Top, lower.UnitsPerPixel);
        var tiles = new Dictionary<TilePosition, (SKBitmap Bitmap, SKCanvas Canvas)>();
        try
        {
            Draw(tiles, grid, lower, lowerOpacity);
            Draw(tiles, grid, upper, upperOpacity);

            var changes = new List<KeyValuePair<TilePosition, SketchTile?>>(tiles.Count);
            foreach (var (position, tile) in tiles)
            {
                tile.Canvas.Flush();
                changes.Add(new(position, new SketchTile(tile.Bitmap.GetPixelSpan())));
            }

            return grid.With(changes);
        }
        finally
        {
            foreach (var (bitmap, canvas) in tiles.Values)
            {
                canvas.Dispose();
                bitmap.Dispose();
            }
        }
    }

    private static void Draw(Dictionary<TilePosition, (SKBitmap Bitmap, SKCanvas Canvas)> tiles, SketchRaster grid, SketchRaster source, double opacity)
    {
        var alpha = (byte)Math.Round(opacity * 255);
        if (alpha == 0)
        {
            return;
        }

        var scale = (float)(source.UnitsPerPixel / grid.UnitsPerPixel);
        var shiftX = (float)((source.Left - grid.Left) / grid.UnitsPerPixel);
        var shiftY = (float)((source.Top - grid.Top) / grid.UnitsPerPixel);
        var copied = scale == 1 && shiftX == MathF.Round(shiftX) && shiftY == MathF.Round(shiftY);
        var sampling = new SKSamplingOptions(copied ? SKFilterMode.Nearest : SKFilterMode.Linear);
        using var paint = new SKPaint { Color = SKColors.White.WithAlpha(alpha) };

        foreach (var (position, tile) in source.Tiles)
        {
            var box = SKRect.Create(
                shiftX + position.X * SketchTile.Size * scale,
                shiftY + position.Y * SketchTile.Size * scale,
                SketchTile.Size * scale,
                SketchTile.Size * scale);
            using var image = SKImage.FromPixelCopy(new SKImageInfo(SketchTile.Size, SketchTile.Size, SKColorType.Rgba8888, SKAlphaType.Premul), tile.Pixels);
            for (var row = TileOf(box.Top); row <= TileOf(MathF.Ceiling(box.Bottom) - 1); row++)
            {
                for (var column = TileOf(box.Left); column <= TileOf(MathF.Ceiling(box.Right) - 1); column++)
                {
                    var target = new TilePosition(column, row);
                    if (!tiles.TryGetValue(target, out var open))
                    {
                        var bitmap = new SKBitmap(new SKImageInfo(SketchTile.Size, SketchTile.Size, SKColorType.Rgba8888, SKAlphaType.Premul));
                        bitmap.Erase(SKColors.Transparent);
                        var canvas = new SKCanvas(bitmap);
                        canvas.Translate(-column * SketchTile.Size, -row * SketchTile.Size);
                        tiles[target] = open = (bitmap, canvas);
                    }

                    open.Canvas.DrawImage(image, box, sampling, paint);
                }
            }
        }
    }

    private static int TileOf(float pixel) => (int)MathF.Floor(pixel / SketchTile.Size);
}
