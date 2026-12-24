using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using PressToShape.Core.Mirroring;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>
/// The commands on mirrors (see <see cref="GroupShape.Mirror"/>). Every method checks the shapes first and returns a failure without
/// changing anything if they cannot be used. The result is a new document, the input is never changed.
/// </summary>
public static class MirrorOperations
{
    /// <summary>
    /// Replaces the shapes with one mirror that has them as its sources, lowest first, at the place of the lowest one. Its axis is vertical
    /// on the right edge of the shapes, and it joins the halves. The shapes must be visible and not locked, none may be a generator or a
    /// mirror or hold one, or be inside a live shape, a generator or a mirror.
    /// </summary>
    public static PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, Guid newId)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (GeneratorOperations.Sources(document, ids) is not { } sources)
        {
            return Invalid();
        }

        var shapes = sources.Select(found => found.Shape with { LiveOperation = PathOperationType.Union }).ToImmutableArray();
        var plain = new GroupShape { Id = newId, Children = shapes };
        if (DocumentValidation.MirrorSourcesProblem(plain) is not null)
        {
            return Invalid();
        }

        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var settings = new MirrorSettings
        {
            X = boxes.Max(box => box.X + box.Width),
            Y = (boxes.Min(box => box.Y) + boxes.Max(box => box.Y + box.Height)) / 2,
        };
        settings = settings with { Keep1 = MirrorGeometry.LargerSide(shapes, MirrorAxis.Of(settings, 0)) };

        var without = document.RemoveShapes(sources.Skip(1).Select(found => found.Shape.Id).ToHashSet());
        var bottom = ShapeTree.Find(without.Layers, sources[0].Shape.Id)!.Value;
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(without, bottom, [plain with { Mirror = settings }]), [newId]);
    }

    /// <summary>Moves shapes into a mirror as its top sources, in their stacking order. The shapes follow the rules of <see cref="Make"/>.</summary>
    public static PathOperationResult Add(Document document, Guid mirrorId, IReadOnlyList<Guid> ids)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (Find(document, mirrorId) is not { Shape: GroupShape mirror }
            || GeneratorOperations.Sources(document, ids) is not { } sources
            || sources.Any(found => found.Shape.Id == mirrorId || found.Parents.Any(parent => parent.Id == mirrorId)))
        {
            return Invalid();
        }

        var grown = mirror with
        {
            Children = [.. mirror.Children, .. sources.Select(found => found.Shape with { LiveOperation = PathOperationType.Union })],
        };
        if (DocumentValidation.MirrorSourcesProblem(grown) is not null)
        {
            return Invalid();
        }

        var without = document.RemoveShapes(sources.Select(found => found.Shape.Id).ToHashSet());
        return PathOperationResult.Success(without.UpdateShapes(new Dictionary<Guid, Shape> { [mirrorId] = grown }), [mirrorId]);
    }

    /// <summary>Takes a source out of its mirror. It goes directly above the mirror. With the last source the mirror goes.</summary>
    public static PathOperationResult Remove(Document document, Guid sourceId)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (ShapeTree.Find(document.Layers, sourceId) is not { Parent: { Mirror: not null } mirror } source
            || ShapeTree.EffectiveState(source).IsLocked
            || Find(document, mirror.Id) is not { } found)
        {
            return Invalid();
        }

        var remaining = mirror.Children.Where(child => child.Id != sourceId).ToImmutableArray();
        Shape[] replacements = remaining.IsEmpty ? [source.Shape] : [mirror with { Children = remaining }, source.Shape];
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, replacements), [sourceId]);
    }

    /// <summary>Gives a mirror new settings. The same settings give the same document.</summary>
    public static PathOperationResult SetSettings(Document document, Guid mirrorId, MirrorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(settings);
        if (Find(document, mirrorId) is not { Shape: GroupShape mirror })
        {
            return Invalid();
        }

        var changed = mirror.Mirror == settings
            ? document
            : document.UpdateShapes(new Dictionary<Guid, Shape> { [mirrorId] = mirror with { Mirror = settings } });
        return PathOperationResult.Success(changed, [mirrorId]);
    }

    /// <summary>
    /// Replaces a mirror with a normal group of ordinary shapes that look like its result. The group keeps the id, name and flags of the
    /// mirror, and the opacity of the mirror is multiplied into each shape. Without a shape the failure is <see cref="PathOperationFailure.Empty"/>.
    /// </summary>
    public static PathOperationResult Expand(Document document, Guid mirrorId, Func<Guid> newId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(newId);
        if (Find(document, mirrorId) is not { Shape: GroupShape mirror } found)
        {
            return Invalid();
        }

        var opacity = mirror.Appearance.Opacity;
        var shapes = MirrorGeometry.Complete(mirror, cancellationToken).Shapes
            .Select(shape => shape with
            {
                Id = newId(),
                LiveOperation = PathOperationType.Union,
                Appearance = shape.Appearance with { Opacity = shape.Appearance.Opacity * opacity },
            })
            .ToImmutableArray();
        if (shapes.IsEmpty)
        {
            return PathOperationResult.Fail(PathOperationFailure.Empty);
        }

        var group = new GroupShape
        {
            Id = mirror.Id,
            Children = shapes,
            Name = mirror.Name,
            IsVisible = mirror.IsVisible,
            IsLocked = mirror.IsLocked,
        };
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, [group]), [group.Id]);
    }

    /// <summary>Replaces a mirror with its sources, unchanged, at the same place.</summary>
    public static PathOperationResult Release(Document document, Guid mirrorId)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (Find(document, mirrorId) is not { Shape: GroupShape mirror } found)
        {
            return Invalid();
        }

        return PathOperationResult.Success(
            PathShapeOperations.ReplaceInPlace(document, found, mirror.Children),
            [.. mirror.Children.Select(child => child.Id)]);
    }

    private static PathOperationResult Invalid() => PathOperationResult.Fail(PathOperationFailure.Invalid);

    // The mirror with this id, if it is one and is shown and not locked.
    private static ShapeTree.Found? Find(Document document, Guid id) =>
        ShapeTree.Find(document.Layers, id) is { Shape: GroupShape { Mirror: not null } } found && GeneratorOperations.IsUsable(document, found) ? found : null;
}
