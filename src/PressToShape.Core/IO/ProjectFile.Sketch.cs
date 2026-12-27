using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.Core.IO;

// Sketch layers. Each tile is an entry of its own that holds the deflated pixels. The deflated bytes stay with the tile, so saving
// again packs only the tiles that are new.
public static partial class ProjectFile
{
    /// <summary>The most bytes of sketch tiles a container may unpack to.</summary>
    public const long MaxSketchBytes = 512L * 1024 * 1024;

    private const string SketchFolder = "sketch/";

    // Far more than any drawing needs, and small enough that positions in pixels stay whole numbers that fit.
    private const int MaxTileIndex = 1_000_000;

    private static string TileEntry(string layerId, int x, int y) =>
        string.Create(CultureInfo.InvariantCulture, $"{SketchFolder}{layerId}/{x}_{y}");

    private static SketchDto? ToSketchDto(SketchContent? sketch) => sketch is null ? null : new SketchDto
    {
        Left = sketch.Raster.Left,
        Top = sketch.Raster.Top,
        Scale = sketch.Raster.UnitsPerPixel,
        // In a fixed order, so that the same drawing gives the same bytes.
        Tiles = [.. Ordered(sketch.Raster).Select(tile => (int[]?)[tile.Key.X, tile.Key.Y])],
        Reference = sketch.Reference is { } reference ? ToDto(reference, inLiveShape: false) : null,
    };

    private static IOrderedEnumerable<KeyValuePair<TilePosition, SketchTile>> Ordered(SketchRaster raster) =>
        raster.Tiles.OrderBy(tile => tile.Key.Y).ThenBy(tile => tile.Key.X);

    private static IEnumerable<(string Name, byte[] Content)> TileEntries(Document document) =>
        document.Layers
            .Where(layer => layer.Sketch is not null)
            .SelectMany(layer => Ordered(layer.Sketch!.Raster)
                .Select(tile => (TileEntry(layer.Id.ToString("D", CultureInfo.InvariantCulture), tile.Key.X, tile.Key.Y), Packed(tile.Value))));

    private static byte[] Packed(SketchTile tile)
    {
        if (tile.Packed is { } packed)
        {
            return packed;
        }

        using var stream = new MemoryStream();
        using (var deflate = new DeflateStream(stream, CompressionLevel.Optimal, leaveOpen: true))
        {
            deflate.Write(tile.Pixels);
        }

        return tile.Packed = stream.ToArray();
    }

    // Null if the bytes are not the pixels of exactly one tile.
    private static SketchTile? Unpacked(byte[] packed)
    {
        var pixels = new byte[SketchTile.ByteCount];
        try
        {
            using var deflate = new DeflateStream(new MemoryStream(packed, writable: false), CompressionMode.Decompress);
            if (deflate.ReadAtLeast(pixels, pixels.Length, throwOnEndOfStream: false) != pixels.Length || deflate.ReadByte() >= 0)
            {
                return null;
            }
        }
        catch (InvalidDataException)
        {
            return null;
        }

        return new SketchTile(pixels) { Packed = packed };
    }

    // The tiles of the sketch layers. A lost or damaged one is empty and noted, which is no reason to refuse the drawing. Null if the
    // sketches are over their limit.
    private static SketchTiles? ReadTiles(ZipArchive archive, FileDto file)
    {
        var read = new SketchTiles();
        var remaining = MaxSketchBytes;
        foreach (var layer in file.Layers ?? [])
        {
            if (layer?.Sketch?.Tiles is not { } positions || layer.Id is not { } layerId)
            {
                continue;
            }

            var tiles = new Dictionary<TilePosition, SketchTile?>();
            foreach (var position in positions)
            {
                if (position is not [var x, var y] || Math.Abs((long)x) > MaxTileIndex || Math.Abs((long)y) > MaxTileIndex)
                {
                    read.Damaged = true;
                    continue;
                }

                if (tiles.ContainsKey(new TilePosition(x, y)))
                {
                    continue;
                }

                if ((remaining -= SketchTile.ByteCount) < 0)
                {
                    return null;
                }

                var tile = archive.GetEntry(TileEntry(layerId, x, y)) is { } entry ? ReadTile(entry) : null;
                read.Damaged |= tile is null;
                tiles[new TilePosition(x, y)] = tile;
            }

            read.ByLayer[layer] = tiles;
        }

        return read;
    }

    private static SketchTile? ReadTile(ZipArchiveEntry entry)
    {
        // Deflated pixels are hardly larger than the pixels, even if nothing could be saved.
        var limit = 2L * SketchTile.ByteCount;
        try
        {
            return Unpack(entry, ref limit) is { } packed ? Unpacked(packed) : null;
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }

    private static SketchContent? BuildSketch(LayerDto layer, SketchTiles? tiles, Dictionary<string, PictureData> pictures, out ProjectFileResult? failure)
    {
        failure = null;
        if (layer.Sketch is not { } dto)
        {
            return null;
        }

        // A pixel is never smaller than a document unit, which also bounds the number of pixels of the artboard.
        if (dto is not { Left: { } left, Top: { } top, Scale: { } scale and >= 1 })
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A sketch misses its place or scale.");
            return null;
        }

        ImageShape? reference = null;
        if (dto.Reference is not null)
        {
            reference = BuildShape(dto.Reference, 0, inLiveShape: false, pictures, out failure) as ImageShape;
            if (reference is null)
            {
                failure ??= ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A reference is not an image.");
                return null;
            }
        }

        var raster = SketchRaster.Create(left, top, scale);
        if (tiles?.ByLayer.GetValueOrDefault(layer) is { } found)
        {
            raster = raster.With(found);
        }

        return new SketchContent { Raster = raster, Reference = reference };
    }

    private sealed class SketchTiles
    {
        public Dictionary<LayerDto, Dictionary<TilePosition, SketchTile?>> ByLayer { get; } = new(ReferenceEqualityComparer.Instance);

        public bool Damaged { get; set; }
    }
}
