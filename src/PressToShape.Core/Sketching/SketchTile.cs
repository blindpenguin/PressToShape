using System;

namespace PressToShape.Core.Sketching;

/// <summary>
/// A square of <see cref="Size"/> x <see cref="Size"/> pixels of a sketch, row by row, four bytes per pixel in the order red, green,
/// blue and alpha, the colors multiplied by the alpha. Immutable, so rasters and undo steps share the tiles that did not change.
/// </summary>
public sealed class SketchTile
{
    /// <summary>The width and height of a tile in pixels.</summary>
    public const int Size = 128;

    /// <summary>The number of bytes of a tile.</summary>
    public const int ByteCount = Size * Size * 4;

    private readonly byte[] _pixels;

    /// <summary>Creates a tile with a copy of these pixels.</summary>
    /// <exception cref="ArgumentException">There are not <see cref="ByteCount"/> bytes.</exception>
    public SketchTile(ReadOnlySpan<byte> pixels)
    {
        if (pixels.Length != ByteCount)
        {
            throw new ArgumentException($"A tile has {ByteCount} bytes.", nameof(pixels));
        }

        _pixels = pixels.ToArray();
        IsBlank = !pixels.ContainsAnyExcept((byte)0);
    }

    // The deflated pixels as a file holds them, once they are known, so that saving again does not pack the tile again.
    internal byte[]? Packed { get; set; }

    /// <summary>The bytes of the tile.</summary>
    public ReadOnlySpan<byte> Pixels => _pixels;

    /// <summary>Whether every pixel is transparent. A raster does not keep such a tile.</summary>
    public bool IsBlank { get; }
}
