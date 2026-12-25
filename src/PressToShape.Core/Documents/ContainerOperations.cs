using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>
/// The rules that the commands on container objects (generators and mirrors) have in common. A container is a group that draws something
/// else than its children, which are its sources. A failure changes nothing, and the input is never changed.
/// </summary>
internal static class ContainerOperations
{
    public static PathOperationResult Invalid() => PathOperationResult.Fail(PathOperationFailure.Invalid);

    // Shown and not locked, counting the layer and the groups around the shape.
    public static bool IsUsable(Document document, ShapeTree.Found found)
    {
        var (visible, locked) = ShapeTree.EffectiveState(found);
        var layer = document.Layers[found.LayerIndex];
        return visible && !locked && layer.IsVisible && !layer.IsLocked;
    }

    // The shapes that can become sources, from the lowest to the highest, or null if one cannot.
    public static List<ShapeTree.Found>? Sources(Document document, IReadOnlyList<Guid> ids)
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

    // The container of this type with this id, if it is one and is shown and not locked.
    public static ShapeTree.Found? Find(Document document, Guid id, ContainerType type) =>
        ShapeTree.Find(document.Layers, id) is { Shape: GroupShape group } found && type.Matches(group) && IsUsable(document, found) ? found : null;

    // The sources, as children of a container, in union mode.
    public static ImmutableArray<Shape> AsChildren(IEnumerable<ShapeTree.Found> sources) =>
        [.. sources.Select(found => found.Shape with { LiveOperation = PathOperationType.Union })];

    // Puts the new container where the lowest of its sources was and takes the other sources out.
    public static PathOperationResult Make(Document document, IReadOnlyList<ShapeTree.Found> sources, GroupShape container)
    {
        var without = document.RemoveShapes(sources.Skip(1).Select(found => found.Shape.Id).ToHashSet());
        var bottom = ShapeTree.Find(without.Layers, sources[0].Shape.Id)!.Value;
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(without, bottom, [container]), [container.Id]);
    }

    // Moves shapes into the container as its top sources.
    public static PathOperationResult Add(Document document, Guid containerId, IReadOnlyList<Guid> ids, ContainerType type)
    {
        if (Find(document, containerId, type) is not { Shape: GroupShape container }
            || Sources(document, ids) is not { } sources
            || sources.Any(found => found.Shape.Id == containerId || found.Parents.Any(parent => parent.Id == containerId)))
        {
            return Invalid();
        }

        var grown = container with { Children = [.. container.Children, .. AsChildren(sources)] };
        if (type.SourcesProblem(grown) is not null)
        {
            return Invalid();
        }

        var without = document.RemoveShapes(sources.Select(found => found.Shape.Id).ToHashSet());
        return PathOperationResult.Success(without.UpdateShapes(new Dictionary<Guid, Shape> { [containerId] = grown }), [containerId]);
    }

    // Takes a source out of its container. It goes directly above the container. With the last source the container goes.
    public static PathOperationResult Remove(Document document, Guid sourceId, ContainerType type)
    {
        if (ShapeTree.Find(document.Layers, sourceId) is not { Parent: { } container } source
            || !type.Matches(container)
            || ShapeTree.EffectiveState(source).IsLocked
            || Find(document, container.Id, type) is not { } found)
        {
            return Invalid();
        }

        var remaining = container.Children.Where(child => child.Id != sourceId).ToImmutableArray();
        Shape[] replacements = remaining.IsEmpty ? [source.Shape] : [container with { Children = remaining }, source.Shape];
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, replacements), [sourceId]);
    }

    // Changes the container. The change gives the group it got for no change, so that the document stays the same.
    public static PathOperationResult Change(Document document, Guid containerId, ContainerType type, Func<GroupShape, GroupShape> change)
    {
        if (Find(document, containerId, type) is not { Shape: GroupShape container })
        {
            return Invalid();
        }

        var changed = change(container);
        return PathOperationResult.Success(
            ReferenceEquals(changed, container) ? document : document.UpdateShapes(new Dictionary<Guid, Shape> { [containerId] = changed }),
            [containerId]);
    }

    /// <summary>
    /// Replaces the container with a normal group of the built shapes, which keeps its id, name and flags. The build gets a function that
    /// makes an ordinary shape of its own from one that the container draws: a group has no opacity, so that of the container goes into it.
    /// </summary>
    public static PathOperationResult Expand(
        Document document, Guid containerId, ContainerType type, Func<Guid> newId, Func<GroupShape, Func<Shape, Shape>, ImmutableArray<Shape>> build)
    {
        if (Find(document, containerId, type) is not { Shape: GroupShape container } found)
        {
            return Invalid();
        }

        var opacity = container.Appearance.Opacity;
        var children = build(container, shape => ShapeTree.Reidentify(shape, newId) with
        {
            LiveOperation = PathOperationType.Union,
            Appearance = shape.Appearance with { Opacity = shape.Appearance.Opacity * opacity },
        });
        if (children.IsEmpty)
        {
            return PathOperationResult.Fail(PathOperationFailure.Empty);
        }

        var group = new GroupShape
        {
            Id = container.Id,
            Children = children,
            Name = container.Name,
            IsVisible = container.IsVisible,
            IsLocked = container.IsLocked,
        };
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, [group]), [group.Id]);
    }

    // Replaces the container with its sources, unchanged, at the same place.
    public static PathOperationResult Release(Document document, Guid containerId, ContainerType type) =>
        Find(document, containerId, type) is { Shape: GroupShape container } found
            ? PathOperationResult.Success(
                PathShapeOperations.ReplaceInPlace(document, found, container.Children),
                [.. container.Children.Select(child => child.Id)])
            : Invalid();

    // The ids of all shapes, lowest first.
    private static IEnumerable<Guid> Stack(IEnumerable<Shape> shapes) =>
        shapes.SelectMany(shape => shape is GroupShape group ? Stack(group.Children).Prepend(shape.Id) : [shape.Id]);
}
