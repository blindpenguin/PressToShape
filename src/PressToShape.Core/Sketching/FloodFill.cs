using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Sketching;

/// <summary>
/// The color fill of a sketch. It fills the connected area that looks like the tapped pixel, bounded by the lines of the raster and the
/// artboard. Pencil lines have holes from the grain, so while searching a line counts one pixel wider; the found area is then grown
/// under the lines, so that no pale seam shows. Real gaps are not closed.
/// </summary>
public static class FloodFill
{
    // How far a channel may differ from the tapped pixel and still belong to the area.
    private const int Tolerance = 24;

    // The area ends one pixel before a line. So this reaches two pixels under it.
    private const int Growth = 3;

    // Recoloring: a pixel that differs this much from the tapped color keeps its own.
    private const int RecolorRange = 128;

    // How many columns are spread together.
    private const int Band = 256;

    // An artboard that was made far larger after its sketch was started has more pixels than a fill can hold.
    private const long MaxPixels = 4L * SketchRaster.MaxSide * SketchRaster.MaxSide;

    /// <summary>Fills from the position in document units. Returns false if it lies outside the artboard.</summary>
    /// <exception cref="OutOfMemoryException">The page has too many pixels to fill.</exception>
    public static bool Fill(SketchSession session, double x, double y, Color color)
    {
        ArgumentNullException.ThrowIfNull(session);

        var page = session.PageArea;
        var at = session.ToPixel(x, y);
        var seedX = (int)MathF.Floor(at.X) - page.Left;
        var seedY = (int)MathF.Floor(at.Y) - page.Top;
        var width = page.Width;
        var height = page.Height;
        if (seedX < 0 || seedY < 0 || seedX >= width || seedY >= height)
        {
            return false;
        }

        if ((long)width * height > MaxPixels)
        {
            throw new InsufficientMemoryException();
        }

        var pixels = ReadPage(session, page.Left, page.Top, width, height);
        var tapped = pixels[seedY * width + seedX];
        var matches = new bool[pixels.Length];
        Parallel.For(0, height, row =>
        {
            for (var i = row * width; i < (row + 1) * width; i++)
            {
                // Most pixels of an area are exactly the tapped one, which is quicker to see.
                matches[i] = pixels[i] == tapped || Distance(pixels[i], tapped) <= Tolerance;
            }
        });

        // Narrowed by one pixel, unless the tap is in a place too narrow for that.
        var open = Spread(matches, width, height, 1, value: false);
        if (NearestOpen(open, width, height, seedX, seedY) is not { } seed)
        {
            open = matches;
            seed = seedY * width + seedX;
        }

        var area = Spread(Connected(open, width, height, seed), width, height, Growth, value: true);
        Paint(session, page.Left, page.Top, width, height, area, tapped, color);
        return true;
    }

    private static uint[] ReadPage(SketchSession session, int left, int top, int width, int height)
    {
        var pixels = new uint[width * height];
        foreach (var (position, tileX, tileY) in Tiles(left, top, width, height))
        {
            var bytes = session.Read(position);
            if (bytes.IsEmpty)
            {
                continue;
            }

            var tile = MemoryMarshal.Cast<byte, uint>(bytes);
            var (fromX, fromY, toX, toY) = Overlap(tileX, tileY, width, height);
            for (var y = fromY; y < toY; y++)
            {
                tile.Slice((y - tileY) * SketchTile.Size + fromX - tileX, toX - fromX).CopyTo(pixels.AsSpan(y * width + fromX));
            }
        }

        return pixels;
    }

    private static void Paint(SketchSession session, int left, int top, int width, int height, bool[] area, uint tapped, Color color)
    {
        var fill = Premultiplied(color);
        var onEmpty = Alpha(tapped) <= Tolerance;
        var touched = Tiles(left, top, width, height)
            .Where(tile =>
            {
                var (fromX, fromY, toX, toY) = Overlap(tile.X, tile.Y, width, height);
                return Any(area, width, fromX, fromY, toX, toY);
            })
            .ToList();

        // Opening a tile changes the session, so that is done before painting in parallel.
        foreach (var (position, _, _) in touched)
        {
            session.Write(position);
        }

        Parallel.ForEach(touched, entry =>
        {
            var (position, tileX, tileY) = entry;
            var (fromX, fromY, toX, toY) = Overlap(tileX, tileY, width, height);
            var tile = MemoryMarshal.Cast<byte, uint>(session.Opened(position));
            for (var y = fromY; y < toY; y++)
            {
                for (var x = fromX; x < toX; x++)
                {
                    if (area[y * width + x])
                    {
                        ref var pixel = ref tile[(y - tileY) * SketchTile.Size + x - tileX];
                        pixel = onEmpty ? Under(pixel, fill) : Recolored(pixel, tapped, fill);
                    }
                }
            }
        });
    }

    // The tiles the page reaches, each with the position of its first pixel on the page.
    private static IEnumerable<(TilePosition Position, int X, int Y)> Tiles(int left, int top, int width, int height)
    {
        static int TileOf(int pixel) => (int)Math.Floor(pixel / (double)SketchTile.Size);

        for (var row = TileOf(top); row <= TileOf(top + height - 1); row++)
        {
            for (var column = TileOf(left); column <= TileOf(left + width - 1); column++)
            {
                yield return (new TilePosition(column, row), column * SketchTile.Size - left, row * SketchTile.Size - top);
            }
        }
    }

    private static (int FromX, int FromY, int ToX, int ToY) Overlap(int tileX, int tileY, int width, int height) =>
        (Math.Max(0, tileX), Math.Max(0, tileY), Math.Min(width, tileX + SketchTile.Size), Math.Min(height, tileY + SketchTile.Size));

    private static bool Any(bool[] mask, int width, int fromX, int fromY, int toX, int toY)
    {
        for (var y = fromY; y < toY; y++)
        {
            if (mask.AsSpan(y * width + fromX, toX - fromX).Contains(true))
            {
                return true;
            }
        }

        return false;
    }

    // Every pixel within this many pixels of one with the value gets it too: first along the rows, then along the columns.
    private static bool[] Spread(bool[] mask, int width, int height, int by, bool value)
    {
        var rows = (bool[])mask.Clone();
        Parallel.For(0, height, row => SpreadRow(mask.AsSpan(row * width, width), rows.AsSpan(row * width, width), by, value));

        var result = (bool[])rows.Clone();
        var bands = (width + Band - 1) / Band;
        Parallel.For(0, bands, band => SpreadColumns(rows, result, width, height, band * Band, Math.Min(width, (band + 1) * Band), by, value));
        return result;
    }

    // Once forward and once backward, remembering how far the last source is.
    private static void SpreadRow(ReadOnlySpan<bool> from, Span<bool> to, int by, bool value)
    {
        var since = by + 1;
        for (var i = 0; i < from.Length; i++)
        {
            since = from[i] == value ? 0 : since + 1;
            if (since <= by)
            {
                to[i] = value;
            }
        }

        since = by + 1;
        for (var i = from.Length - 1; i >= 0; i--)
        {
            since = from[i] == value ? 0 : since + 1;
            if (since <= by)
            {
                to[i] = value;
            }
        }
    }

    // The same for some neighboring columns, walked row by row because that is how the pixels lie in memory.
    private static void SpreadColumns(bool[] from, bool[] to, int width, int height, int first, int end, int by, bool value)
    {
        Span<int> since = stackalloc int[Band];
        for (var direction = 1; direction >= -1; direction -= 2)
        {
            since.Fill(by + 1);
            for (var step = 0; step < height; step++)
            {
                var row = (direction > 0 ? step : height - 1 - step) * width;
                for (var x = first; x < end; x++)
                {
                    ref var distance = ref since[x - first];
                    distance = from[row + x] == value ? 0 : distance + 1;
                    if (distance <= by)
                    {
                        to[row + x] = value;
                    }
                }
            }
        }
    }

    // The tapped pixel, or one right next to it, as a tap beside a line falls into its widened part.
    private static int? NearestOpen(bool[] open, int width, int height, int x, int y)
    {
        for (var distance = 0; distance <= 1; distance++)
        {
            for (var row = Math.Max(0, y - distance); row <= Math.Min(height - 1, y + distance); row++)
            {
                for (var column = Math.Max(0, x - distance); column <= Math.Min(width - 1, x + distance); column++)
                {
                    if (open[row * width + column])
                    {
                        return row * width + column;
                    }
                }
            }
        }

        return null;
    }

    // The open pixels connected to the seed, found row by row.
    private static bool[] Connected(bool[] open, int width, int height, int seed)
    {
        var found = new bool[open.Length];
        var seeds = new Stack<int>();
        seeds.Push(seed);
        while (seeds.TryPop(out var index))
        {
            if (found[index])
            {
                continue;
            }

            var row = index / width;
            var first = row * width;
            var left = index;
            while (left > first && open[left - 1])
            {
                left--;
            }

            var right = index;
            while (right < first + width - 1 && open[right + 1])
            {
                right++;
            }

            found.AsSpan(left, right - left + 1).Fill(true);
            if (row > 0)
            {
                Seed(left - width, right - width);
            }

            if (row < height - 1)
            {
                Seed(left + width, right + width);
            }
        }

        return found;

        // One seed for each open run of the neighboring row.
        void Seed(int from, int to)
        {
            for (var i = from; i <= to; i++)
            {
                if (open[i] && !found[i] && (i == from || !open[i - 1]))
                {
                    seeds.Push(i);
                }
            }
        }
    }

    // A pixel holds red, green, blue and alpha from its lowest byte up, the colors multiplied by the alpha.
    private static int Channel(uint pixel, int index) => (int)(pixel >> (index * 8)) & 0xFF;

    private static int Alpha(uint pixel) => Channel(pixel, 3);

    private static uint Pixel(int red, int green, int blue, int alpha) => (uint)(red | (green << 8) | (blue << 16) | (alpha << 24));

    private static uint Premultiplied(Color color) =>
        Pixel((color.R * color.A + 127) / 255, (color.G * color.A + 127) / 255, (color.B * color.A + 127) / 255, color.A);

    private static int Distance(uint a, uint b)
    {
        var distance = 0;
        for (var i = 0; i < 4; i++)
        {
            distance = Math.Max(distance, Math.Abs(Channel(a, i) - Channel(b, i)));
        }

        return distance;
    }

    // The fill shows through as far as the pixel is transparent.
    private static uint Under(uint pixel, uint fill)
    {
        var through = 255 - Alpha(pixel);
        int Mixed(int i) => Channel(pixel, i) + (Channel(fill, i) * through + 127) / 255;
        return Pixel(Mixed(0), Mixed(1), Mixed(2), Mixed(3));
    }

    // The tapped color is exchanged for the fill. A pixel that is partly a line takes the change only partly.
    private static uint Recolored(uint pixel, uint tapped, uint fill)
    {
        var share = Math.Max(0, RecolorRange - Distance(pixel, tapped));
        int Changed(int i, int most) => Math.Clamp(Channel(pixel, i) + (Channel(fill, i) - Channel(tapped, i)) * share / RecolorRange, 0, most);
        var alpha = Changed(3, 255);
        return Pixel(Changed(0, alpha), Changed(1, alpha), Changed(2, alpha), alpha);
    }
}
