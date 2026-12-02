using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>
/// The commands on live shapes (see <see cref="GroupShape.IsLive"/>): making one from shapes, adding shapes to it, taking a child out,
/// turning it into a plain path or back into its children, and changing the operation of a child. Every method checks the shapes first and
/// returns a failure without changing anything if they cannot be used. The result is a new document, the input is never changed.
/// </summary>
public static class LiveShapeOperations
{
    /// <summary>
    /// Whether the children of a live shape are ones a document and a file accept: only rectangles, ellipses and closed paths, at most
    /// <see cref="GroupShape.MaxLiveChildren"/> of them with at most <see cref="GroupShape.MaxLiveNodes"/> nodes in all.
    /// </summary>
    /// <param name="live">A live group.</param>
    public static bool HasAcceptableChildren(GroupShape live)
    {
        ArgumentNullException.ThrowIfNull(live);
        return DocumentValidation.LiveChildrenProblem(live) is null;
    }

    /// <summary>
    /// Replaces the shapes with one live shape. The shapes are rectangles, ellipses and closed paths that are visible and not locked, and not
    /// children of a live shape (a group, text, an open path, a live shape, or a hidden or locked shape makes the command
    /// <see cref="PathOperationFailure.Invalid"/>), at least two. They become the children from the lowest in the document upward: the lowest one
    /// with the operation Union (it is where the result starts), the others with <paramref name="operation"/>. They keep their own
    /// appearance. The live shape takes the place of the lowest one (same layer and group, same place in the stack) and starts with its fill,
    /// stroke and opacity. It has no name of its own.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="ids">The ids of the shapes.</param>
    /// <param name="operation">The operation of every child except the lowest.</param>
    /// <param name="newId">The id of the live shape.</param>
    /// <exception cref="ArgumentOutOfRangeException">The operation is not defined.</exception>
    /// <exception cref="ArgumentException"><paramref name="newId"/> is used already.</exception>
    public static PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, PathOperationType operation, Guid newId)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        CheckOperation(operation);

        if (PathShapeOperations.Operands(document, ids, allowOpen: false) is not { } operands || operands.Any(InsideLiveShape))
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        var children = operands
            .Select((operand, index) => operand.Found.Shape with { LiveOperation = index == 0 ? PathOperationType.Union : operation })
            .ToImmutableArray();
        var live = new GroupShape { Id = newId, IsLive = true, Children = children, Appearance = operands[0].Found.Shape.Appearance };
        if (DocumentValidation.LiveChildrenProblem(live) is not null)
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        // The other operands go first, because their ids must not appear twice. The bottom one is found again, since its place may have moved.
        var others = operands.Skip(1).Select(operand => operand.Found.Shape.Id).ToHashSet();
        var without = document.RemoveShapes(others);
        var bottom = ShapeTree.Find(without.Layers, operands[0].Found.Shape.Id)!.Value;
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(without, bottom, [live]), [newId]);
    }

    /// <summary>
    /// Moves shapes into a live shape as its top children, in their stacking order, each with <paramref name="operation"/>. The shapes follow
    /// the rules of <see cref="Make"/> (at least one), and the live shape must be visible and not locked, also through its layer and groups.
    /// A shape that is a child of a live shape already, or the live shape itself, makes the command <see cref="PathOperationFailure.Invalid"/>.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="liveId">The id of the live shape.</param>
    /// <param name="ids">The ids of the shapes to add.</param>
    /// <param name="operation">The operation of the added children.</param>
    /// <exception cref="ArgumentOutOfRangeException">The operation is not defined.</exception>
    public static PathOperationResult Add(Document document, Guid liveId, IReadOnlyList<Guid> ids, PathOperationType operation)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        CheckOperation(operation);

        if (ShapeTree.Find(document.Layers, liveId) is not { Shape: GroupShape { IsLive: true } live } liveFound || !IsUsableLive(document, liveFound))
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        if (PathShapeOperations.Operands(document, ids, allowOpen: false, minimum: 1) is not { } operands
            || operands.Any(operand => operand.Found.Shape.Id == liveId || InsideLiveShape(operand)))
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        var added = operands.Select(operand => operand.Found.Shape with { LiveOperation = operation });
        var grown = live with { Children = [.. live.Children, .. added] };
        if (DocumentValidation.LiveChildrenProblem(grown) is not null)
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        var without = document.RemoveShapes(operands.Select(operand => operand.Found.Shape.Id).ToHashSet());
        return PathOperationResult.Success(without.UpdateShapes(new Dictionary<Guid, Shape> { [liveId] = grown }), [liveId]);
    }

    /// <summary>
    /// Takes a child out of its live shape. It goes to the same parent as the live shape, directly above it, with its own appearance and
    /// position unchanged and the operation Union. If it was the last child the live shape goes. A child that is locked (also through its
    /// layer or groups), or a live shape that is locked or hidden, or a shape that is not the child of a live shape, makes the command
    /// <see cref="PathOperationFailure.Invalid"/>.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="childId">The id of the child.</param>
    public static PathOperationResult Remove(Document document, Guid childId)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (ShapeTree.Find(document.Layers, childId) is not { Parent: { IsLive: true } live } childFound
            || ShapeTree.EffectiveState(childFound).IsLocked
            || ShapeTree.Find(document.Layers, live.Id) is not { } liveFound
            || !IsUsableLive(document, liveFound))
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        var moved = childFound.Shape with { LiveOperation = PathOperationType.Union };
        var remaining = live.Children.Where(child => child.Id != childId).ToImmutableArray();
        Shape[] replacements = remaining.IsEmpty ? [moved] : [live with { Children = remaining }, moved];
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, liveFound, replacements), [childId]);
    }

    /// <summary>
    /// Replaces a live shape with the path of its result, in the same place, with the id, name, flags, fill, stroke and opacity of the live
    /// shape (see <see cref="LiveShapeGeometry.ToPath"/>). The result is computed here whatever its size, which can take a while for a large
    /// shape. If it is empty the failure is <see cref="PathOperationFailure.Empty"/>. A shape that is not live, or a live shape that is locked or
    /// hidden, or not computable, is <see cref="PathOperationFailure.Invalid"/>.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="liveId">The id of the live shape.</param>
    /// <param name="cancellationToken">Checked while the result is computed.</param>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    public static PathOperationResult Expand(Document document, Guid liveId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (FindUsableLive(document, liveId) is not { } found)
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        var result = LiveShapeGeometry.ComputeNow((GroupShape)found.Shape, cancellationToken);
        return result switch
        {
            { Path: { } path } => PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, [path]), [path.Id]),
            { Failure: { } failure } => PathOperationResult.Fail(failure),
            _ => PathOperationResult.Fail(PathOperationFailure.Invalid),
        };
    }

    /// <summary>
    /// Replaces a live shape with its children as ordinary shapes, in their stacking order at the same place. Each keeps its own appearance
    /// and gets the operation Union. A shape that is not live, or a live shape that is locked or hidden, is <see cref="PathOperationFailure.Invalid"/>.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="liveId">The id of the live shape.</param>
    public static PathOperationResult Release(Document document, Guid liveId)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (FindUsableLive(document, liveId) is not { } found)
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        var children = ((GroupShape)found.Shape).Children.Select(child => child with { LiveOperation = PathOperationType.Union }).ToList();
        return PathOperationResult.Success(PathShapeOperations.ReplaceInPlace(document, found, children), [.. children.Select(child => child.Id)]);
    }

    /// <summary>
    /// Changes the operation of a child of a live shape. The bottom child accepts it too, but it has no effect there. A shape that is not the
    /// child of a live shape, or a live shape that is locked or hidden, is <see cref="PathOperationFailure.Invalid"/>. Setting the operation
    /// that the child has gives the same document.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="childId">The id of the child.</param>
    /// <param name="operation">The new operation.</param>
    /// <exception cref="ArgumentOutOfRangeException">The operation is not defined.</exception>
    public static PathOperationResult SetOperation(Document document, Guid childId, PathOperationType operation)
    {
        ArgumentNullException.ThrowIfNull(document);
        CheckOperation(operation);

        if (ShapeTree.Find(document.Layers, childId) is not { Parent: { IsLive: true } live } childFound
            || ShapeTree.Find(document.Layers, live.Id) is not { } liveFound
            || !IsUsableLive(document, liveFound))
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }

        if (childFound.Shape.LiveOperation == operation)
        {
            return PathOperationResult.Success(document, [childId]);
        }

        var changed = document.UpdateShapes(new Dictionary<Guid, Shape> { [childId] = childFound.Shape with { LiveOperation = operation } });
        return PathOperationResult.Success(changed, [childId]);
    }

    // The live shape with this id, if it is one and is shown and not locked.
    private static ShapeTree.Found? FindUsableLive(Document document, Guid liveId) =>
        ShapeTree.Find(document.Layers, liveId) is { Shape: GroupShape { IsLive: true } } found && IsUsableLive(document, found) ? found : null;

    private static void CheckOperation(PathOperationType operation)
    {
        if (!Enum.IsDefined(operation))
        {
            throw new ArgumentOutOfRangeException(nameof(operation), operation, "The operation is not defined.");
        }
    }

    // A child of a live shape cannot be made into another live shape, or be moved into one, with these commands.
    private static bool InsideLiveShape(PathShapeOperations.Operand operand) => operand.Found.Parents.Any(parent => parent.IsLive);

    // Shown and not locked, counting the layer and the groups around it.
    private static bool IsUsableLive(Document document, ShapeTree.Found found)
    {
        var (visible, locked) = ShapeTree.EffectiveState(found);
        var layer = document.Layers[found.LayerIndex];
        return visible && !locked && layer.IsVisible && !layer.IsLocked;
    }
}
