using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// The copies of generators.
internal static partial class CanvasScene
{
    /// <summary>Whether a generator, mirror or mask group that is faded is in the document.</summary>
    public static bool HasFadedGenerator(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        static bool Faded(Shape shape) =>
            shape is GroupShape group
            && (group.Generator is not null || group.Mirror is not null
                ? group.Appearance.Opacity < 1
                : (group.Mask is not null && group.Appearance.Opacity < 1) || group.Children.Any(Faded));

        return document.Layers.Any(layer => layer.Shapes.Any(Faded));
    }

    private static void AddCopies(
        GroupShape generator,
        List<ScreenShape> target,
        double zoomPercent,
        double originX,
        double originY,
        bool dimmed,
        ITextMeasurer? measurer,
        LiveShapeResults? liveResults)
    {
        if (liveResults is not null)
        {
            // A large live source is computed in the background. Its copies appear when the result is ready.
            foreach (var source in generator.Children)
            {
                RequestLive(source, liveResults);
            }
        }

        var scale = zoomPercent / 100;
        var layer = generator.Appearance.Opacity < 1 ? new ScreenLayer(generator.Appearance.Opacity) : null;

        // The copies of a path share its nodes, so copies of the same size share their screen geometry too.
        var paths = new Dictionary<(ImmutableArray<SubPath>, FillRule, double, double), ScreenPath>();
        foreach (var copy in GeneratorCopies.Of(generator).Copies)
        {
            foreach (var shape in copy)
            {
                if (shape is PathShape path)
                {
                    var key = (path.SubPaths, path.FillRule, path.Width * scale, path.Height * scale);
                    if (!paths.TryGetValue(key, out var geometry))
                    {
                        geometry = paths[key] = BuildPath(path, scale);
                    }

                    target.Add(BuildShape(path, zoomPercent, originX, originY, measurer, geometry) with { IsDimmed = dimmed, Layer = layer });
                }
                else
                {
                    AddResult(shape, target, zoomPercent, originX, originY, dimmed, layer, measurer, liveResults);
                }
            }
        }
    }

    private static bool Holds(GroupShape group, Guid? id) =>
        id is { } wanted && (group.Id == wanted || group.Children.Any(child => child is GroupShape inner && Holds(inner, wanted)));

    private static void AddMirrored(
        GroupShape mirror,
        List<ScreenShape> target,
        double zoomPercent,
        double originX,
        double originY,
        bool dimmed,
        Guid? hiddenShapeId,
        ITextMeasurer? measurer,
        LiveShapeResults? liveResults)
    {
        if (liveResults is not null)
        {
            foreach (var source in mirror.Children)
            {
                RequestLive(source, liveResults);
            }
        }

        var layer = mirror.Appearance.Opacity < 1 ? new ScreenLayer(mirror.Appearance.Opacity) : null;
        foreach (var shape in MirrorGeometry.Of(mirror).Shapes)
        {
            if (shape.Id != hiddenShapeId)
            {
                AddResult(shape, target, zoomPercent, originX, originY, dimmed, layer, measurer, liveResults);
            }
        }
    }

    // One shape of a mirror or of a generator's copy: a plain shape, or a mask group that stayed whole.
    private static void AddResult(
        Shape shape,
        List<ScreenShape> target,
        double zoomPercent,
        double originX,
        double originY,
        bool dimmed,
        ScreenLayer? layer,
        ITextMeasurer? measurer,
        LiveShapeResults? liveResults)
    {
        if (shape is not GroupShape)
        {
            target.Add(BuildShape(shape, zoomPercent, originX, originY, measurer) with { IsDimmed = dimmed, Layer = layer });
            return;
        }

        var first = target.Count;
        AddShapes([shape], target, zoomPercent, originX, originY, dimmed, enteredGroupId: null, hiddenShapeId: null, measurer, liveResults);
        for (var i = first; i < target.Count; i++)
        {
            target[i] = target[i] with { IsDimmed = dimmed, Layer = layer };
        }
    }

    private static void RequestLive(Shape shape, LiveShapeResults liveResults)
    {
        if (shape is GroupShape { IsLive: true } live)
        {
            liveResults.PathFor(live);
        }
        else if (shape is GroupShape group)
        {
            foreach (var child in group.Children)
            {
                RequestLive(child, liveResults);
            }
        }
    }
}
