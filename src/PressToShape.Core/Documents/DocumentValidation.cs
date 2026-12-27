using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>The rules a document's layers must follow. A broken value never becomes a document.</summary>
[SuppressMessage("Usage", "CA2208:Instantiate argument exceptions correctly", Justification = "The parameter name tells which property of the document is invalid.")]
internal static class DocumentValidation
{
    /// <summary>The most sources a mirror may have.</summary>
    public const int MaxMirrorSources = 1_000;

    /// <summary>The most nodes the sources of a mirror may have in all, so a hostile file cannot exhaust memory.</summary>
    public const int MaxMirrorSourceNodes = 100_000;

    /// <summary>
    /// Returns the layers if they are valid: at least one layer, no null layer or shape, layer ids unique, shape and group ids unique
    /// over the whole tree, groups nested at most <see cref="ShapeTree.MaxDepth"/> levels, and every group with the box and the
    /// rotation that follow from its children. The children of a live group are rectangles, ellipses and closed paths, at most
    /// <see cref="GroupShape.MaxLiveChildren"/> of them with at most <see cref="GroupShape.MaxLiveNodes"/> nodes in all.
    /// </summary>
    /// <exception cref="ArgumentException">A rule is broken.</exception>
    public static ImmutableArray<Layer> Validated(ImmutableArray<Layer> layers)
    {
        if (layers.IsDefaultOrEmpty)
        {
            throw new ArgumentException("A document needs at least one layer.", nameof(Document.Layers));
        }

        var layerIds = new HashSet<Guid>();
        var shapeIds = new HashSet<Guid>();
        foreach (var layer in layers)
        {
            if (layer is null)
            {
                throw new ArgumentException("A layer must not be null.", nameof(Document.Layers));
            }

            if (!layerIds.Add(layer.Id))
            {
                throw new ArgumentException($"Layer id {layer.Id} is used more than once.", nameof(Document.Layers));
            }

            // Layers and shapes share one id space, so a layer must not have the id of a shape of an earlier layer either.
            if (shapeIds.Contains(layer.Id))
            {
                throw new ArgumentException(MixedMessage(layer.Id), nameof(Document.Layers));
            }

            if (layer.Sketch is not null && !layer.Shapes.IsEmpty)
            {
                throw new ArgumentException($"Sketch layer {layer.Id} must not have shapes.", nameof(Document.Layers));
            }

            ValidateShapes(layer.Shapes, shapeIds, layerIds, 0);
        }

        return layers;
    }

    /// <summary>Returns the guides if they are valid: none null and the ids unique. A default array means no guides.</summary>
    /// <exception cref="ArgumentException">A rule is broken.</exception>
    public static ImmutableArray<Guide> ValidatedGuides(ImmutableArray<Guide> guides)
    {
        if (guides.IsDefault)
        {
            return [];
        }

        var ids = new HashSet<Guid>();
        foreach (var guide in guides)
        {
            if (guide is null)
            {
                throw new ArgumentException("A guide must not be null.", nameof(Document.Guides));
            }

            if (!ids.Add(guide.Id))
            {
                throw new ArgumentException($"Guide id {guide.Id} is used more than once.", nameof(Document.Guides));
            }
        }

        return guides;
    }

    private static void ValidateLiveChildren(GroupShape live)
    {
        if (LiveChildrenProblem(live) is { } problem)
        {
            throw new ArgumentException(problem, nameof(Document.Layers));
        }
    }

    /// <summary>
    /// Why the children of a live group are not allowed, or <c>null</c> if they are: rectangles, ellipses and closed paths only, at most
    /// <see cref="GroupShape.MaxLiveChildren"/> of them with at most <see cref="GroupShape.MaxLiveNodes"/> nodes in all (a rectangle counts
    /// as 8, an ellipse as 4). The commands use it to refuse before they build a group that the document would not accept.
    /// </summary>
    public static string? LiveChildrenProblem(GroupShape live)
    {
        if (live.Children.Length > GroupShape.MaxLiveChildren)
        {
            return $"Live shape {live.Id} has more than {GroupShape.MaxLiveChildren} children.";
        }

        var nodes = 0;
        foreach (var child in live.Children)
        {
            switch (child)
            {
                case RectangleShape:
                    nodes += 8;
                    break;
                case EllipseShape:
                    nodes += 4;
                    break;
                case PathShape path when path.SubPaths.All(subPath => subPath.IsClosed):
                    nodes += path.NodeCount;
                    break;
                default:
                    return $"Live shape {live.Id} has a child that is not a rectangle, an ellipse or a closed path.";
            }
        }

        return nodes > GroupShape.MaxLiveNodes ? $"Live shape {live.Id} has more than {GroupShape.MaxLiveNodes} nodes in its children." : null;
    }

    /// <summary>
    /// Why the children of a generator are not allowed, or <c>null</c> if they are: no generator at any depth, at most
    /// <see cref="GroupShape.MaxLiveChildren"/> of them with at most <see cref="GroupShape.MaxLiveNodes"/> path nodes in all.
    /// </summary>
    public static string? GeneratorSourcesProblem(GroupShape generator)
    {
        if (generator.Children.Length > GroupShape.MaxLiveChildren)
        {
            return $"Generator {generator.Id} has more than {GroupShape.MaxLiveChildren} sources.";
        }

        if (generator.Children.Any(HoldsGenerator))
        {
            return $"Generator {generator.Id} holds a generator.";
        }

        return generator.Children.Sum(CountNodes) > GroupShape.MaxLiveNodes
            ? $"Generator {generator.Id} has more than {GroupShape.MaxLiveNodes} nodes in its sources."
            : null;
    }

    private static long CountNodes(Shape shape) => shape switch
    {
        GroupShape group => group.Children.Sum(CountNodes),
        PathShape path => path.NodeCount,
        RectangleShape => 8,
        _ => 4,
    };

    private static string MixedMessage(Guid id) => $"Id {id} is used by a layer and by a shape.";

    private static void ValidateShapes(ImmutableArray<Shape> shapes, HashSet<Guid> shapeIds, HashSet<Guid> layerIds, int depth)
    {
        foreach (var shape in shapes)
        {
            if (shape is null)
            {
                throw new ArgumentException("A shape must not be null.", nameof(Document.Layers));
            }

            if (!shapeIds.Add(shape.Id))
            {
                throw new ArgumentException($"Shape id {shape.Id} is used more than once.", nameof(Document.Layers));
            }

            if (layerIds.Contains(shape.Id))
            {
                throw new ArgumentException(MixedMessage(shape.Id), nameof(Document.Layers));
            }

            if (shape is not GroupShape group)
            {
                continue;
            }

            if (depth + 1 > ShapeTree.MaxDepth)
            {
                throw new ArgumentException($"Groups are nested deeper than {ShapeTree.MaxDepth} levels.", nameof(Document.Layers));
            }

            // Setting the children again gives the box that follows from them. A group made with another box or rotation differs.
            var derived = group with { Children = group.Children };
            if (derived.Bounds != group.Bounds || group.Rotation != 0)
            {
                throw new ArgumentException($"The box of group {group.Id} does not follow from its children.", nameof(Document.Layers));
            }

            if (group.Mask is not null && group.Children.Length < 2)
            {
                throw new ArgumentException($"Mask group {group.Id} needs a mask and content.", nameof(Document.Layers));
            }

            if (group.IsLive)
            {
                ValidateLiveChildren(group);
            }

            if (group.Generator is not null && GeneratorSourcesProblem(group) is { } problem)
            {
                throw new ArgumentException(problem, nameof(Document.Layers));
            }

            if (group.Mirror is not null && MirrorSourcesProblem(group) is { } mirrorProblem)
            {
                throw new ArgumentException(mirrorProblem, nameof(Document.Layers));
            }

            ValidateShapes(group.Children, shapeIds, layerIds, depth + 1);
        }
    }

    /// <summary>What is wrong with the group as the sources of a mirror, or <c>null</c>.</summary>
    internal static string? MirrorSourcesProblem(GroupShape mirror)
    {
        if (mirror.Children.Length > MaxMirrorSources)
        {
            return $"A mirror has more than {MaxMirrorSources} sources.";
        }

        if (mirror.Children.Any(child => HoldsGenerator(child) || HoldsMirror(child)))
        {
            return "A source of a mirror cannot be or hold a generator or a mirror.";
        }

        return mirror.Children.Sum(SourceNodes) > MaxMirrorSourceNodes ? $"The sources of a mirror have more than {MaxMirrorSourceNodes} nodes." : null;
    }

    private static long SourceNodes(Shape shape) => shape switch
    {
        GroupShape group => group.Children.Sum(SourceNodes),
        RectangleShape => 8,
        EllipseShape => 4,
        PathShape path => path.NodeCount,
        _ => 0,
    };

    private static bool HoldsMirror(Shape shape) =>
        shape is GroupShape group && (group.Mirror is not null || group.Children.Any(HoldsMirror));

    private static bool HoldsGenerator(Shape shape) =>
        shape is GroupShape group && (group.Generator is not null || group.Children.Any(HoldsGenerator));
}
