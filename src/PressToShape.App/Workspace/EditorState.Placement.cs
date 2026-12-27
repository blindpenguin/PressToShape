using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

// A floating piece of a sketch. Whatever else happens to the drawing places it first; Undo and Cancel drop it instead.
internal sealed partial class EditorState
{
    /// <summary>The picture that floats over a sketch layer, or null.</summary>
    [ObservableProperty] public partial Placement? Placement { get; private set; }

    partial void OnPlacementChanged(Placement? value) => OnPropertyChanged(nameof(CanUndo));

    /// <summary>The outline that the lasso is drawing, in document units, or null.</summary>
    [ObservableProperty] public partial IReadOnlyList<(double X, double Y)>? LassoOutline { get; set; }

    // Pasted or imported pictures that float after the current one, on the same layer.
    private readonly Queue<FloatingSketch> _waiting = [];

    /// <summary>Lets a picture float. Whatever floats already is placed first.</summary>
    public void BeginPlacement(Placement placement)
    {
        ArgumentNullException.ThrowIfNull(placement);
        ConfirmPlacement();
        Placement = placement;
    }

    /// <summary>Lets pictures float over a sketch layer, one after the other.</summary>
    public void BeginPictures(Guid layerId, IReadOnlyList<FloatingSketch> pictures)
    {
        ArgumentNullException.ThrowIfNull(pictures);
        ConfirmPlacement();
        foreach (var picture in pictures)
        {
            _waiting.Enqueue(picture);
        }

        FloatNext(layerId);
    }

    public void MoveFloating(FloatingSketch floating)
    {
        ArgumentNullException.ThrowIfNull(floating);
        if (Placement is { } placement)
        {
            Placement = placement with { Floating = floating };
        }
    }

    /// <summary>Draws all that floats onto its layer, one step for each picture. Does nothing without one.</summary>
    public void ConfirmPlacement()
    {
        while (Placement is not null)
        {
            PlaceAndContinue();
        }
    }

    /// <summary>Draws the floating picture onto its layer, as one step. The next one that waits floats then.</summary>
    public void PlaceAndContinue()
    {
        if (Placement is not { } placement)
        {
            return;
        }

        // The queue is empty during the edit, which would place the waiting pictures otherwise.
        var waiting = _waiting.ToArray();
        _waiting.Clear();
        Placement = null;
        var document = Placed(Document, placement);
        if (!ReferenceEquals(document, Document))
        {
            Edit(placement.Step, _ => document);
        }

        foreach (var picture in waiting)
        {
            _waiting.Enqueue(picture);
        }

        FloatNext(placement.LayerId);
    }

    /// <summary>Drops the floating picture: a cut piece is where it was, a pasted one is gone.</summary>
    public void CancelPlacement()
    {
        if (Placement is { } placement)
        {
            Placement = null;
            FloatNext(placement.LayerId);
        }
    }

    /// <summary>Drops the floating picture and those that wait.</summary>
    public void DropPlacements()
    {
        _waiting.Clear();
        Placement = null;
    }

    /// <summary>Removes the floating picture. For a cut piece this is one step.</summary>
    public void DeletePlacement()
    {
        if (Placement is not { } placement)
        {
            return;
        }

        if (placement.Reference is not null)
        {
            Placement = null;
            Edit(HistoryStepType.RemoveReference, document => WithReference(document, placement.LayerId, null));
            return;
        }

        if (ReferenceEquals(placement.Original, placement.Rest))
        {
            CancelPlacement();
            return;
        }

        Placement = null;
        Edit(HistoryStepType.DeleteSketchSelection, document => WithRaster(document, placement, placement.Rest));
    }

    private void FloatNext(Guid layerId)
    {
        if (RasterOf(Document, layerId) is { } raster && _waiting.TryDequeue(out var picture))
        {
            Placement = new Placement(layerId, raster, raster, picture, picture, HistoryStepType.ImportImage);
            return;
        }

        _waiting.Clear();
    }

    private static SketchRaster? RasterOf(Document document, Guid layerId) =>
        document.Layers.FirstOrDefault(layer => layer.Id == layerId)?.Sketch?.Raster;

    /// <summary>The document as it would be with all that floats placed. Neither the state nor its history changes.</summary>
    public Document WithPlacement(Document document)
    {
        if (Placement is not { } placement)
        {
            return document;
        }

        document = Placed(document, placement);
        foreach (var picture in _waiting)
        {
            if (RasterOf(document, placement.LayerId) is { } raster)
            {
                document = Placed(document, new Placement(placement.LayerId, raster, raster, picture, picture, HistoryStepType.ImportImage));
            }
        }

        return document;
    }

    private static Document Placed(Document document, Placement placement)
    {
        if (placement.Reference is { } image)
        {
            var box = placement.Floating;
            return WithReference(document, placement.LayerId, image with { X = box.X, Y = box.Y, Width = box.Width, Height = box.Height, Rotation = box.Rotation });
        }

        // A cut piece that was not moved leaves the drawing as it is.
        if (placement.Floating == placement.Start && !ReferenceEquals(placement.Original, placement.Rest))
        {
            return document;
        }

        using var session = new SketchSession(placement.Rest, document.ArtboardWidth, document.ArtboardHeight);
        SketchSelection.Place(session, placement.Floating);
        return WithRaster(document, placement, session.Commit());
    }

    // Unchanged if the layer is gone, or has this reference already.
    private static Document WithReference(Document document, Guid layerId, ImageShape? reference) =>
        document.Layers.FirstOrDefault(layer => layer.Id == layerId)?.Sketch is { } sketch && !Equals(sketch.Reference, reference)
            ? document.UpdateLayer(layerId, layer => layer with { Sketch = sketch with { Reference = reference } })
            : document;

    // Unchanged if the layer is gone, or holds other pixels by now.
    private static Document WithRaster(Document document, Placement placement, SketchRaster raster) =>
        document.Layers.FirstOrDefault(layer => layer.Id == placement.LayerId)?.Sketch is { } sketch
            && ReferenceEquals(sketch.Raster, placement.Original)
            && !ReferenceEquals(raster, placement.Original)
                ? document.UpdateLayer(placement.LayerId, layer => layer with { Sketch = sketch with { Raster = raster } })
                : document;
}
