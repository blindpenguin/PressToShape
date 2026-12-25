using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Masking;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>
/// The commands on mask groups (see <see cref="GroupShape.Mask"/>). Every method checks the shapes first and returns a failure without
/// changing anything if they cannot be used. The result is a new document, the input is never changed.
/// </summary>
public static class MaskOperations
{
    /// <summary>
    /// Replaces two or more shapes with one mask group at the place of the topmost one, which becomes the mask. The others become its
    /// content in their stacking order. For <see cref="MaskType.Base"/> the bottommost one is the base of the new clip group instead. The shapes must be visible and not locked, none may be a mask or be inside a live shape, a generator
    /// or a mirror, and the result must not be nested deeper than groups may be.
    /// </summary>
    public static PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, MaskType type, Guid newId)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Count < 2 || ContainerOperations.Sources(document, ids) is not { } sources)
        {
            return Invalid();
        }

        var group = new GroupShape
        {
            Id = newId,
            Children = [.. sources.Select(found => AsChild(found.Shape))],
            Mask = new MaskSettings { Type = type },
        };
        var top = sources[^1];
        if (top.Parents.Length + ShapeTree.Depth(group) > ShapeTree.MaxDepth)
        {
            return Invalid();
        }

        var without = document.RemoveShapes(sources.SkipLast(1).Select(found => found.Shape.Id).ToHashSet());
        var topmost = ShapeTree.Find(without.Layers, top.Shape.Id)!.Value;
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(without, topmost, [group]), [newId]);
    }

    /// <summary>Moves shapes into a mask group as its topmost content (below a mask), in their stacking order. The shapes follow the rules of <see cref="Make"/>.</summary>
    public static PathOperationResult Add(Document document, Guid maskGroupId, IReadOnlyList<Guid> ids)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (Find(document, maskGroupId) is not { Shape: GroupShape masked } target
            || ContainerOperations.Sources(document, ids) is not { } sources
            || sources.Any(found => found.Shape.Id == maskGroupId
                || found.Parents.Any(parent => parent.Id == maskGroupId)
                || target.Parents.Any(parent => parent.Id == found.Shape.Id)))
        {
            return Invalid();
        }

        var grown = masked with { Children = masked.Children.InsertRange(masked.Children.Length - (masked.Mask!.Type == MaskType.Base ? 0 : 1), sources.Select(found => AsChild(found.Shape))) };
        if (target.Parents.Length + ShapeTree.Depth(grown) > ShapeTree.MaxDepth)
        {
            return Invalid();
        }

        var without = document.RemoveShapes(sources.Select(found => found.Shape.Id).ToHashSet());
        return PathOperationResult.Success(without.UpdateShapes(new Dictionary<Guid, Shape> { [maskGroupId] = grown }), [maskGroupId]);
    }

    /// <summary>
    /// Takes a content shape out of its mask group. It goes directly above the group. With the last content the group goes: a mask with it,
    /// so the shape takes its place, while the base of a clip group stays below the shape. The mask or base itself cannot be removed this way.
    /// </summary>
    public static PathOperationResult Remove(Document document, Guid contentId)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (ShapeTree.Find(document.Layers, contentId) is not { Parent: { Mask: not null } masked } content
            || ShapeTree.IsMaskObject(content)
            || ShapeTree.EffectiveState(content).IsLocked
            || Find(document, masked.Id) is not { } found)
        {
            return Invalid();
        }

        var remaining = masked.Children.Where(child => child.Id != contentId).ToImmutableArray();
        Shape[] replacements = remaining.Length >= 2 ? [masked with { Children = remaining }, content.Shape]
            : masked.Mask.Type == MaskType.Base ? [masked.MaskChild, content.Shape]
            : [content.Shape];
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, replacements), [contentId]);
    }

    /// <summary>Gives a mask group new settings. The same settings give the same document. Nothing in the group moves.</summary>
    public static PathOperationResult SetSettings(Document document, Guid maskGroupId, MaskSettings settings)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(settings);
        // A clip group has no settings, and no other mask group can become one: their children are in another order.
        if (Find(document, maskGroupId) is not { Shape: GroupShape { Mask: { } before } masked }
            || (before != settings && (before.Type == MaskType.Base || settings.Type == MaskType.Base)))
        {
            return Invalid();
        }

        var changed = masked.Mask == settings
            ? document
            : document.UpdateShapes(new Dictionary<Guid, Shape> { [maskGroupId] = masked with { Mask = settings } });
        return PathOperationResult.Success(changed, [maskGroupId]);
    }

    /// <summary>Replaces a mask group with its shapes, all unchanged and in their order, at the same place.</summary>
    public static PathOperationResult Release(Document document, Guid maskGroupId)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (Find(document, maskGroupId) is not { Shape: GroupShape masked } found)
        {
            return Invalid();
        }

        return PathOperationResult.Success(
            PathShapeOperations.ReplaceInPlace(document, found, masked.Children),
            [.. masked.Children.Select(child => child.Id)]);
    }

    private static Shape AsChild(Shape shape) => shape with { LiveOperation = PathOperationType.Union };

    private static PathOperationResult Invalid() => PathOperationResult.Fail(PathOperationFailure.Invalid);

    // The mask group with this id, if it is one and is shown and not locked.
    private static ShapeTree.Found? Find(Document document, Guid id) =>
        ShapeTree.Find(document.Layers, id) is { Shape: GroupShape { Mask: not null } } found && ContainerOperations.IsUsable(document, found) ? found : null;
}
