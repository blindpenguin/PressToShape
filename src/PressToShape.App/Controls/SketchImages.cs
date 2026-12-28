using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using PressToShape.Core.Sketching;
using SkiaSharp;

namespace PressToShape.App.Controls;

/// <summary>
/// The images of the sketch tiles a canvas shows, so that a tile is copied and uploaded once. Only the tiles of the drawing as it is
/// keep an image. Undo holds many more tiles, and an image and a texture for each of them would take several times their memory.
/// </summary>
internal sealed class SketchImages
{
    // The canvas is painted on the render thread, while the rasters are told on the UI thread.
    private readonly Lock _gate = new();
    private readonly Dictionary<SketchTile, SKImage> _images = new(ReferenceEqualityComparer.Instance);
    private SketchRaster[] _rasters = [];

    /// <summary>The number of images held.</summary>
    public int Count
    {
        get
        {
            lock (_gate)
            {
                return _images.Count;
            }
        }
    }

    /// <summary>Says which rasters are shown now, and lets go of the images of all other tiles.</summary>
    public void Keep(IEnumerable<SketchRaster> rasters)
    {
        var shown = rasters.ToArray();
        lock (_gate)
        {
            if (shown.SequenceEqual(_rasters, ReferenceEqualityComparer.Instance))
            {
                return;
            }

            _rasters = shown;
            var tiles = new HashSet<SketchTile>(shown.SelectMany(raster => raster.Tiles.Values), ReferenceEqualityComparer.Instance);
            foreach (var (tile, image) in _images)
            {
                if (!tiles.Contains(tile))
                {
                    image.Dispose();
                    _images.Remove(tile);
                }
            }
        }
    }

    /// <summary>Draws a tile into the box, making its image if there is none.</summary>
    public void Draw(SKCanvas canvas, SketchTile tile, SKRect box, SKSamplingOptions sampling, SKPaint paint)
    {
        lock (_gate)
        {
            if (!_images.TryGetValue(tile, out var image))
            {
                image = SketchRenderer.ImageOf(tile);
                _images.Add(tile, image);
            }

            canvas.DrawImage(image, box, sampling, paint);
        }
    }
}
