using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace PressToShape.Core.Sketching;

/// <summary>
/// The pixels of a sketch layer, as tiles that exist only where something is drawn. Immutable.
/// Pixel (0, 0) of the tile at (0, 0) lies at <see cref="Left"/>, <see cref="Top"/> in the document.
/// </summary>
public sealed record SketchRaster
{
    /// <summary>The most pixels along the longer side of the artboard a new raster has.</summary>
    public const int MaxSide = 4096;

    private readonly double _left;
    private readonly double _top;

    private SketchRaster(double unitsPerPixel) => UnitsPerPixel = unitsPerPixel;

    /// <summary>The x position of the origin in document units.</summary>
    public double Left
    {
        get => _left;
        init => _left = Guard.Finite(value, nameof(Left));
    }

    /// <summary>The y position of the origin in document units.</summary>
    public double Top
    {
        get => _top;
        init => _top = Guard.Finite(value, nameof(Top));
    }

    /// <summary>The width and height of a pixel in document units. It stays when the artboard is resized.</summary>
    public double UnitsPerPixel { get; }

    /// <summary>The tiles with something on them.</summary>
    public ImmutableDictionary<TilePosition, SketchTile> Tiles { get; private init; } = ImmutableDictionary<TilePosition, SketchTile>.Empty;

    /// <summary>
    /// An empty raster for an artboard of this size: one pixel per document unit, or coarser so that the longer side has at most
    /// <see cref="MaxSide"/> pixels.
    /// </summary>
    public static SketchRaster ForArtboard(double width, double height)
    {
        var longer = Math.Max(Guard.FinitePositive(width, nameof(width)), Guard.FinitePositive(height, nameof(height)));
        return new SketchRaster(Math.Max(1, longer / MaxSide));
    }

    /// <summary>An empty raster with pixels of this size and its origin at this position, as a file holds it.</summary>
    public static SketchRaster Create(double left, double top, double unitsPerPixel) =>
        new(Guard.FinitePositive(unitsPerPixel, nameof(unitsPerPixel))) { Left = left, Top = top };

    /// <summary>Returns a raster with these tiles replaced. A null or blank tile removes the one at its position.</summary>
    public SketchRaster With(IEnumerable<KeyValuePair<TilePosition, SketchTile?>> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);

        var tiles = Tiles.ToBuilder();
        foreach (var (position, tile) in changes)
        {
            if (tile is null || tile.IsBlank)
            {
                tiles.Remove(position);
            }
            else
            {
                tiles[position] = tile;
            }
        }

        return this with { Tiles = tiles.ToImmutable() };
    }

    /// <summary>Returns the same pixels, moved by this many document units.</summary>
    public SketchRaster Moved(double dx, double dy) => this with { Left = Left + dx, Top = Top + dy };
}
