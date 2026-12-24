using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>
/// The commands on generators (see <see cref="GroupShape.Generator"/>). Every method checks the shapes first and returns a failure without
/// changing anything if they cannot be used. The result is a new document, the input is never changed.
/// </summary>
public static partial class GeneratorOperations
{
    // The distance between two copies of a new generator, as a factor of the largest source, so that copies do not overlap.
    private const double DefaultSpacing = 1.2;

    /// <summary>
    /// Replaces the shapes with one generator that has them as its sources, lowest first, at the place of the lowest one. It is a 3 by 3 grid
    /// without variation around the middle of the shapes. The shapes must be visible and not locked, none may be a generator or hold one, or
    /// be inside a live shape or a generator.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="ids">The ids of the sources, at least one.</param>
    /// <param name="newId">The id of the generator.</param>
    /// <param name="seed">The seed of its random values.</param>
    public static PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, Guid newId, int seed)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (Sources(document, ids) is not { } sources)
        {
            return Invalid();
        }

        var shapes = sources.Select(found => found.Shape with { LiveOperation = PathOperationType.Union }).ToImmutableArray();
        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var spacingX = Spacing(boxes.Max(box => box.Width));
        var spacingY = Spacing(boxes.Max(box => box.Height));
        var settings = new GeneratorSettings
        {
            OriginX = (boxes.Min(box => box.X) + boxes.Max(box => box.X + box.Width)) / 2,
            OriginY = (boxes.Min(box => box.Y) + boxes.Max(box => box.Y + box.Height)) / 2,
            SpacingX = spacingX,
            SpacingY = spacingY,
            Seed = seed,
        };
        var generator = new GroupShape { Id = newId, Children = shapes, Generator = settings };
        if (DocumentValidation.GeneratorSourcesProblem(generator) is not null)
        {
            return Invalid();
        }

        var without = document.RemoveShapes(sources.Skip(1).Select(found => found.Shape.Id).ToHashSet());
        var bottom = ShapeTree.Find(without.Layers, sources[0].Shape.Id)!.Value;
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(without, bottom, [generator]), [newId]);
    }

    /// <summary>Moves shapes into a generator as its top sources, in their stacking order. The shapes follow the rules of <see cref="Make"/>.</summary>
    public static PathOperationResult Add(Document document, Guid generatorId, IReadOnlyList<Guid> ids)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (Find(document, generatorId) is not { Shape: GroupShape generator }
            || Sources(document, ids) is not { } sources
            || sources.Any(found => found.Shape.Id == generatorId || found.Parents.Any(parent => parent.Id == generatorId)))
        {
            return Invalid();
        }

        var grown = generator with
        {
            Children = [.. generator.Children, .. sources.Select(found => found.Shape with { LiveOperation = PathOperationType.Union })],
        };
        if (DocumentValidation.GeneratorSourcesProblem(grown) is not null)
        {
            return Invalid();
        }

        var without = document.RemoveShapes(sources.Select(found => found.Shape.Id).ToHashSet());
        return PathOperationResult.Success(without.UpdateShapes(new Dictionary<Guid, Shape> { [generatorId] = grown }), [generatorId]);
    }

    /// <summary>Takes a source out of its generator. It goes directly above the generator. With the last source the generator goes.</summary>
    public static PathOperationResult Remove(Document document, Guid sourceId)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (ShapeTree.Find(document.Layers, sourceId) is not { Parent: { Generator: not null } generator } source
            || ShapeTree.EffectiveState(source).IsLocked
            || Find(document, generator.Id) is not { } found)
        {
            return Invalid();
        }

        var remaining = generator.Children.Where(child => child.Id != sourceId).ToImmutableArray();
        Shape[] replacements = remaining.IsEmpty ? [source.Shape] : [generator with { Children = remaining }, source.Shape];
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, replacements), [sourceId]);
    }

    /// <summary>Gives a generator new settings. The same settings give the same document.</summary>
    public static PathOperationResult SetSettings(Document document, Guid generatorId, GeneratorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(settings);
        if (Find(document, generatorId) is not { Shape: GroupShape generator })
        {
            return Invalid();
        }

        var changed = generator.Generator == settings
            ? document
            : document.UpdateShapes(new Dictionary<Guid, Shape> { [generatorId] = generator with { Generator = settings } });
        return PathOperationResult.Success(changed, [generatorId]);
    }

    /// <summary>Gives a generator another seed.</summary>
    public static PathOperationResult Shuffle(Document document, Guid generatorId, int seed)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Find(document, generatorId) is { Shape: GroupShape { Generator: { } settings } }
            ? SetSettings(document, generatorId, settings with { Seed = seed })
            : Invalid();
    }

    private static PathOperationResult Invalid() => PathOperationResult.Fail(PathOperationFailure.Invalid);

    private static double Spacing(double size) => size > 0 ? Math.Min(size * DefaultSpacing, GeneratorSettings.MaxLength) : 100;

    // The generator with this id, if it is one and is shown and not locked.
    private static ShapeTree.Found? Find(Document document, Guid id) =>
        ShapeTree.Find(document.Layers, id) is { Shape: GroupShape { Generator: not null } } found && IsUsable(document, found) ? found : null;

    // Shown and not locked, counting the layer and the groups around it.
    internal static bool IsUsable(Document document, ShapeTree.Found found)
    {
        var (visible, locked) = ShapeTree.EffectiveState(found);
        var layer = document.Layers[found.LayerIndex];
        return visible && !locked && layer.IsVisible && !layer.IsLocked;
    }

    // The shapes that can become sources, from the lowest to the highest, or null if one cannot.
    internal static List<ShapeTree.Found>? Sources(Document document, IReadOnlyList<Guid> ids)
    {
        var wanted = ids.ToHashSet();
        if (ids.Count == 0 || wanted.Count != ids.Count)
        {
            return null;
        }

        var result = new List<ShapeTree.Found>(ids.Count);
        foreach (var id in Stack(document.Layers.SelectMany(layer => layer.Shapes)).Where(wanted.Contains))
        {
            var found = ShapeTree.Find(document.Layers, id)!.Value;
            if (!IsUsable(document, found)
                || ShapeTree.IsMaskObject(found)
                || found.Parents.Any(parent => !(parent.IsPlain || parent.Mask is not null) || wanted.Contains(parent.Id)))
            {
                return null;
            }

            result.Add(found);
        }

        return result.Count == ids.Count ? result : null;
    }

    // The ids of all shapes, lowest first.
    private static IEnumerable<Guid> Stack(IEnumerable<Shape> shapes) =>
        shapes.SelectMany(shape => shape is GroupShape group ? Stack(group.Children).Prepend(shape.Id) : [shape.Id]);
}
