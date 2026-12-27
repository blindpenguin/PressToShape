using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.Core.Documents;

/// <summary>Changes to the list of layers of a document: insert, reorder and fade. Layers are listed bottom first.</summary>
internal static class LayerOperations
{
    /// <summary>Inserts the layer so that it has this index afterwards (0 is the bottom, the layer count is the top).</summary>
    /// <exception cref="ArgumentOutOfRangeException">The index is below 0 or above the layer count.</exception>
    /// <exception cref="ArgumentException">A layer or shape in <paramref name="layer"/> has an id that already exists.</exception>
    public static Document Insert(Document document, int index, Layer layer)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, document.Layers.Length);

        return document with { Layers = document.Layers.Insert(index, layer) };
    }

    /// <summary>Moves the layer so that it has this index afterwards. Returns the same document if it has it already.</summary>
    /// <exception cref="KeyNotFoundException">No layer has this id.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The index is not the index of a layer.</exception>
    public static Document MoveToIndex(Document document, Guid layerId, int index)
    {
        ArgumentNullException.ThrowIfNull(document);

        var from = IndexOf(document, layerId);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, document.Layers.Length);
        if (from == index)
        {
            return document;
        }

        var layer = document.Layers[from];
        return document with { Layers = document.Layers.RemoveAt(from).Insert(index, layer) };
    }

    /// <summary>Puts the layer directly above the target layer. Returns the same document if it is there already.</summary>
    /// <exception cref="KeyNotFoundException">An id is not the id of a layer.</exception>
    /// <exception cref="InvalidOperationException">The ids are the same.</exception>
    public static Document MoveAbove(Document document, Guid layerId, Guid targetId)
    {
        ArgumentNullException.ThrowIfNull(document);

        var from = IndexOf(document, layerId);
        var target = IndexOf(document, targetId);
        if (from == target)
        {
            throw new InvalidOperationException("A layer cannot be moved above itself.");
        }

        // Once the layer is taken out, every layer above it moves down by one.
        var to = from < target ? target : target + 1;
        return MoveToIndex(document, layerId, to);
    }

    /// <summary>Gives the layer this opacity. Returns the same document if it has it already.</summary>
    /// <exception cref="KeyNotFoundException">No layer has this id.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The opacity is not between 0 and 1.</exception>
    public static Document SetOpacity(Document document, Guid layerId, double opacity)
    {
        ArgumentNullException.ThrowIfNull(document);

        var index = IndexOf(document, layerId);
        var layer = document.Layers[index];
        var faded = layer with { Opacity = opacity };
        return faded.Opacity == layer.Opacity ? document : document with { Layers = document.Layers.SetItem(index, faded) };
    }

    /// <summary>
    /// Inserts a copy of the layer directly above it, with the same flags and a copy of every shape below it. The copy, and each shape and
    /// group in it, gets a new id.
    /// </summary>
    /// <exception cref="KeyNotFoundException">No layer has this id.</exception>
    /// <exception cref="ArgumentException">An id of the copy exists in the document already.</exception>
    public static Document Duplicate(Document document, Guid layerId, Guid newLayerId, string name, Func<Guid> newShapeId)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(newShapeId);

        var index = IndexOf(document, layerId);
        var original = document.Layers[index];
        var copy = original with
        {
            Id = newLayerId,
            Name = name,
            Shapes = [.. original.Shapes.Select(shape => ShapeTree.Reidentify(shape, newShapeId))],
        };

        return Insert(document, index + 1, copy);
    }

    /// <summary>
    /// Merges the layer into the layer below and removes it. The lower layer keeps its id, name and flags, and the merged layer is opaque.
    /// Shapes go on top of the lower ones and take the opacity of their layer (see <see cref="Faded"/>). The pixels of two sketch layers
    /// are drawn over each other, each at its opacity.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="layerId">The upper of the two layers.</param>
    /// <param name="referenceLayerId">The layer whose reference picture is kept, needed if both sketch layers have one.</param>
    /// <exception cref="KeyNotFoundException">No layer has this id.</exception>
    /// <exception cref="InvalidOperationException">
    /// The layer is the bottom layer, one of the two is a sketch layer and the other is not, or both have a reference and none was chosen.
    /// </exception>
    public static Document MergeDown(Document document, Guid layerId, Guid? referenceLayerId = null)
    {
        ArgumentNullException.ThrowIfNull(document);

        var index = IndexOf(document, layerId);
        if (index == 0)
        {
            throw new InvalidOperationException("The bottom layer has no layer below to merge into.");
        }

        if (!SameType(document.Layers[index - 1], document.Layers[index]))
        {
            throw new InvalidOperationException("A sketch layer merges only with a sketch layer.");
        }

        return Merge(document, index - 1, 2, referenceLayerId is { } id ? new HashSet<Guid> { id } : null);
    }

    /// <summary>
    /// The layers that <see cref="MergeVisible"/> would join, lowest run first: two or more neighbors that are visible, not locked and
    /// all sketch layers or all layers of shapes.
    /// </summary>
    public static IReadOnlyList<ImmutableArray<Layer>> MergeRuns(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var layers = document.Layers;
        var runs = new List<ImmutableArray<Layer>>();
        var start = 0;
        for (var i = 1; i <= layers.Length; i++)
        {
            if (i < layers.Length && CanMergeInto(layers[i - 1], layers[i]))
            {
                continue;
            }

            if (i - start > 1)
            {
                runs.Add(layers.Slice(start, i - start));
            }

            start = i;
        }

        return runs;
    }

    /// <summary>
    /// Merges every run of <see cref="MergeRuns"/> into one layer, as <see cref="MergeDown"/> does. Other layers stay, and the stacking
    /// order does not change. Returns the same document if there is no run.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="referenceLayerIds">For each run with several reference pictures, the layer whose picture is kept.</param>
    /// <exception cref="InvalidOperationException">A run has several references and not exactly one was chosen.</exception>
    public static Document MergeVisible(Document document, IReadOnlySet<Guid>? referenceLayerIds = null)
    {
        ArgumentNullException.ThrowIfNull(document);

        // From the top, so that the indices below a merged run stay right.
        foreach (var run in MergeRuns(document).Reverse())
        {
            document = Merge(document, IndexOf(document, run[0].Id), run.Length, referenceLayerIds);
        }

        return document;
    }

    // Both are visible and not locked, and of one type.
    private static bool CanMergeInto(Layer lower, Layer upper)
    {
        return lower.IsVisible && !lower.IsLocked && upper.IsVisible && !upper.IsLocked && SameType(lower, upper);
    }

    private static bool SameType(Layer a, Layer b) => (a.Sketch is null) == (b.Sketch is null);

    // The layers from the lowest one on become the lowest one.
    private static Document Merge(Document document, int lowest, int count, IReadOnlySet<Guid>? referenceLayerIds)
    {
        var layers = document.Layers;
        var run = layers.Slice(lowest, count);
        var merged = run[0].Sketch is null
            ? run[0] with
            {
                Shapes = [.. run.SelectMany(layer => layer.Shapes.Select(shape => Faded(shape, layer.Opacity)))],
                Opacity = 1,
            }
            : run[0] with { Sketch = Composited(run, referenceLayerIds), Opacity = 1 };
        return document with { Layers = layers.RemoveRange(lowest, count).Insert(lowest, merged) };
    }

    private static SketchContent Composited(ImmutableArray<Layer> run, IReadOnlySet<Guid>? referenceLayerIds)
    {
        var withReference = run.Where(layer => layer.Sketch!.Reference is not null).ToList();
        if (withReference.Count > 1)
        {
            withReference = withReference.Where(layer => referenceLayerIds?.Contains(layer.Id) == true).ToList();
            if (withReference.Count != 1)
            {
                throw new InvalidOperationException("Choose one of the reference pictures to keep.");
            }
        }

        var raster = run[0].Sketch!.Raster;
        var opacity = run[0].Opacity;
        foreach (var layer in run.Skip(1))
        {
            raster = SketchComposite.Merge(raster, opacity, layer.Sketch!.Raster, layer.Opacity);
            opacity = 1;
        }

        return new SketchContent { Raster = raster, Reference = withReference.SingleOrDefault()?.Sketch!.Reference };
    }

    // The shape with its layer's opacity multiplied into it. An ordinary group has no opacity of its own, so the shapes in it take it.
    private static Shape Faded(Shape shape, double opacity)
    {
        if (opacity >= 1)
        {
            return shape;
        }

        return shape is GroupShape { IsLive: false, Generator: null, Mirror: null, Mask: null } group
            ? group with { Children = [.. group.Children.Select(child => Faded(child, opacity))] }
            : shape with { Appearance = shape.Appearance with { Opacity = shape.Appearance.Opacity * opacity } };
    }

    /// <summary>
    /// Moves the shapes onto the top of the layer. Shapes inside groups leave their group, and a group that loses its last child goes with
    /// it. The shapes keep their order in the document: lower layers first, then stack order. A shape and its own group move together.
    /// </summary>
    /// <exception cref="KeyNotFoundException">An id is not the id of a shape, or no layer has the layer id.</exception>
    public static Document MoveShapesToLayer(Document document, IReadOnlySet<Guid> ids, Guid layerId)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);

        IndexOf(document, layerId);
        foreach (var id in ids)
        {
            _ = ShapeTree.Find(document.Layers, id) ?? throw new KeyNotFoundException($"No shape with id {id}.");
        }

        var moved = new List<Shape>();
        foreach (var layer in document.Layers)
        {
            Collect(layer.Shapes, ids, moved);
        }

        if (moved.Count == 0)
        {
            return document;
        }

        return document.RemoveShapes(moved.Select(shape => shape.Id).ToHashSet()).AddShapes(layerId, moved);
    }

    // A shape that is collected is not searched further, so a selected group does not move its selected children a second time.
    private static void Collect(ImmutableArray<Shape> shapes, IReadOnlySet<Guid> ids, List<Shape> moved)
    {
        foreach (var shape in shapes)
        {
            if (ids.Contains(shape.Id))
            {
                moved.Add(shape);
            }
            else if (shape is GroupShape group)
            {
                Collect(group.Children, ids, moved);
            }
        }
    }

    private static int IndexOf(Document document, Guid layerId)
    {
        for (var i = 0; i < document.Layers.Length; i++)
        {
            if (document.Layers[i].Id == layerId)
            {
                return i;
            }
        }

        throw new KeyNotFoundException($"No layer with id {layerId}.");
    }
}
