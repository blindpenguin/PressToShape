using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Controls;

/// <summary>
/// The decoded bitmaps of the pictures, decoded once for as long as the picture lives. Static state for the same reason as the memo of the
/// live shapes: the drawing code of canvas and export is static. A bitmap is <c>null</c> for a picture that cannot be decoded.
/// </summary>
internal static class PictureBitmaps
{
    private static readonly ConditionalWeakTable<PictureData, Task<Bitmap?>> Loads = new();

    /// <summary>The bitmap of the picture. It is decoded on a pool thread, so waiting for it never needs the UI thread.</summary>
    public static Task<Bitmap?> LoadAsync(PictureData picture) => Loads.GetValue(picture, data => Task.Run(() => Decode(data)));

    /// <summary>Decodes every picture that the visible layers show.</summary>
    public static Task LoadAllAsync(Document document) =>
        Task.WhenAll(document.Layers.Where(layer => layer.IsVisible).SelectMany(layer => layer.Shapes).SelectMany(Pictures).Select(LoadAsync));

    private static IEnumerable<PictureData> Pictures(Shape shape) => shape switch
    {
        ImageShape image => [image.Picture],
        GroupShape group => group.Children.SelectMany(Pictures),
        _ => [],
    };

    private static Bitmap? Decode(PictureData picture)
    {
        if (picture.IsMissing)
        {
            return null;
        }

        try
        {
            using var stream = new MemoryStream(ImmutableCollectionsMarshal.AsArray(picture.Bytes)!, writable: false);
            return new Bitmap(stream);
        }
        catch (Exception ex)
        {
            // The graphics backends report damaged data with exceptions of several types.
            Trace.TraceWarning("Could not decode a picture of {0} x {1} pixels: {2}", picture.Width, picture.Height, ex.Message);
            return null;
        }
    }
}
