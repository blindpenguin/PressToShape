namespace PressToShape.Core.Sketching;

/// <summary>
/// The column and row of a tile, counted in tiles from the origin of its raster. Negative left of and above the origin.
/// </summary>
public readonly record struct TilePosition(int X, int Y);
