using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;

namespace PressToShape.App.Workspace;

/// <summary>A new drawing that starts from pictures.</summary>
internal static class PictureDrawing
{
    /// <summary>A drawing with the artboard in the size of the first picture, holding all of them as images.</summary>
    /// <param name="layerName">The name of its layer.</param>
    /// <param name="pictures">The pictures, bottom first. At least one.</param>
    public static Document Create(string layerName, IReadOnlyList<PictureData> pictures)
    {
        ArgumentNullException.ThrowIfNull(pictures);
        ArgumentOutOfRangeException.ThrowIfZero(pictures.Count);

        var document = Document.Create(layerName).WithArtboardSize(pictures[0].Width, pictures[0].Height);
        var images = pictures.Select((picture, i) => ImageImport.Placed(picture, document, center: null, i * ImageImport.Offset)).ToList();
        return document.AddShapes(document.Layers[0].Id, images);
    }
}
