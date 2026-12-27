using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>Takes a part of a sketch out, and puts a floating picture onto one.</summary>
public static class SketchSelection
{
    // How close to a whole pixel, in pixels, a placement counts as not scaled and not between pixels.
    private const float Exact = 0.001f;

    /// <summary>
    /// Takes the pixels inside the outline out of the sketch. The outline is closed by itself; its points are in document units. Returns
    /// null, and changes nothing, if there is nothing drawn inside it. The box of the result fits what was drawn.
    /// </summary>
    public static FloatingSketch? Cut(SketchSession session, IReadOnlyList<(double X, double Y)> outline)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(outline);
        if (outline.Count < 3)
        {
            return null;
        }

        using var path = new SKPath();
        path.AddPoly([.. outline.Select(point => session.ToPixel(point.X, point.Y))], close: true);
        var page = session.PageArea;
        var area = SKRectI.Ceiling(path.Bounds, outwards: true);
        if (!area.IntersectsWith(page))
        {
            return null;
        }

        area = SKRectI.Intersect(area, page);
        using var mask = Mask(path, area);
        var inside = mask.GetPixelSpan();

        // First look for the pixels, so that only tiles with something inside the outline are changed.
        var found = new List<(int X, int Y, uint Pixel)>();
        foreach (var position in TilesOf(area))
        {
            var tile = MemoryMarshal.Cast<byte, uint>(session.Read(position));
            if (tile.IsEmpty)
            {
                continue;
            }

            var left = position.X * SketchTile.Size;
            var top = position.Y * SketchTile.Size;
            for (var y = Math.Max(area.Top, top); y < Math.Min(area.Bottom, top + SketchTile.Size); y++)
            {
                for (var x = Math.Max(area.Left, left); x < Math.Min(area.Right, left + SketchTile.Size); x++)
                {
                    var pixel = tile[(y - top) * SketchTile.Size + x - left];
                    if (pixel != 0 && inside[(y - area.Top) * mask.RowBytes + x - area.Left] != 0)
                    {
                        found.Add((x, y, pixel));
                    }
                }
            }
        }

        if (found.Count == 0)
        {
            return null;
        }

        var bounds = new SKRectI(found.Min(p => p.X), found.Min(p => p.Y), found.Max(p => p.X) + 1, found.Max(p => p.Y) + 1);
        var pixels = new uint[bounds.Width * bounds.Height];
        foreach (var (x, y, pixel) in found)
        {
            pixels[(y - bounds.Top) * bounds.Width + x - bounds.Left] = pixel;
            var position = new TilePosition(TileOf(x), TileOf(y));
            var tile = MemoryMarshal.Cast<byte, uint>(session.Write(position));
            tile[(y - position.Y * SketchTile.Size) * SketchTile.Size + x - position.X * SketchTile.Size] = 0;
        }

        var unit = session.UnitsPerPixel;
        var (originX, originY) = session.ToDocument(bounds.Left, bounds.Top);
        return new FloatingSketch(
            new SketchPicture(bounds.Width, bounds.Height, MemoryMarshal.AsBytes(pixels.AsSpan())),
            originX,
            originY,
            bounds.Width * unit,
            bounds.Height * unit);
    }

    /// <summary>
    /// Draws the floating picture onto the sketch, over what is there. What lies outside the artboard is dropped. A picture that is
    /// neither scaled nor turned is copied pixel by pixel, on the nearest whole pixel, so it does not blur.
    /// </summary>
    public static void Place(SketchSession session, FloatingSketch floating)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(floating);

        var picture = floating.Picture;
        var width = (float)(floating.Width / session.UnitsPerPixel);
        var height = (float)(floating.Height / session.UnitsPerPixel);
        if (!(width > 0) || !(height > 0))
        {
            return;
        }

        var corner = session.ToPixel(floating.X, floating.Y);
        var box = SKRect.Create(corner.X, corner.Y, width, height);
        var copied = floating.Rotation == 0 && MathF.Abs(width - picture.Width) < Exact && MathF.Abs(height - picture.Height) < Exact;
        if (copied)
        {
            box = SKRect.Create(MathF.Round(corner.X), MathF.Round(corner.Y), picture.Width, picture.Height);
        }

        var turn = SKMatrix.CreateRotationDegrees((float)floating.Rotation, box.MidX, box.MidY);
        var sampling = copied ? new SKSamplingOptions(SKFilterMode.Nearest) : new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
        var info = new SKImageInfo(picture.Width, picture.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var image = SKImage.FromPixelCopy(info, picture.Pixels);
        using var paint = new SKPaint { IsAntialias = !copied };
        session.Draw(turn.MapRect(box), create: true, canvas =>
        {
            canvas.Save();
            canvas.Concat(in turn);
            canvas.DrawImage(image, box, sampling, paint);
            canvas.Restore();
        });
    }

    // One byte for each pixel of the area, not zero inside the path.
    private static SKBitmap Mask(SKPath path, SKRectI area)
    {
        var mask = new SKBitmap(new SKImageInfo(area.Width, area.Height, SKColorType.Alpha8, SKAlphaType.Premul));
        mask.Erase(SKColors.Transparent);
        using var canvas = new SKCanvas(mask);
        using var paint = new SKPaint { Color = SKColors.Black };
        canvas.Translate(-area.Left, -area.Top);
        canvas.DrawPath(path, paint);
        canvas.Flush();
        return mask;
    }

    private static int TileOf(int pixel) => (int)Math.Floor(pixel / (double)SketchTile.Size);

    private static IEnumerable<TilePosition> TilesOf(SKRectI area)
    {
        for (var row = TileOf(area.Top); row <= TileOf(area.Bottom - 1); row++)
        {
            for (var column = TileOf(area.Left); column <= TileOf(area.Right - 1); column++)
            {
                yield return new TilePosition(column, row);
            }
        }
    }
}
