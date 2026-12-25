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
    private static readonly ContainerType Type = new(group => group.Mirror is not null, DocumentValidation.MirrorSourcesProblem);

    /// <summary>
    /// Replaces the shapes with one mirror that has them as its sources, lowest first, at the place of the lowest one. Its axis is vertical
    /// at <paramref name="axisX"/>, or on the right edge of the shapes without one, and it joins the halves. The shapes must be visible and not locked, none may be a generator or a
    /// mirror or hold one, or be inside a live shape, a generator or a mirror.
    /// </summary>
    public static PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, Guid newId, double? axisX = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (ContainerOperations.Sources(document, ids) is not { } sources)
        {
            return ContainerOperations.Invalid();
        }

        var shapes = ContainerOperations.AsChildren(sources);
        var plain = new GroupShape { Id = newId, Children = shapes };
        if (DocumentValidation.MirrorSourcesProblem(plain) is not null)
        {
            return ContainerOperations.Invalid();
        }

        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var settings = new MirrorSettings
        {
            X = axisX ?? boxes.Max(box => box.X + box.Width),
            Y = (boxes.Min(box => box.Y) + boxes.Max(box => box.Y + box.Height)) / 2,
        };
        settings = settings with { Keep1 = MirrorGeometry.LargerSide(shapes, MirrorAxis.Of(settings, 0)) };

        return ContainerOperations.Make(document, sources, plain with { Mirror = settings });
    }

    /// <summary>Moves shapes into a mirror as its top sources, in their stacking order. The shapes follow the rules of <see cref="Make"/>.</summary>
    public static PathOperationResult Add(Document document, Guid mirrorId, IReadOnlyList<Guid> ids)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        return ContainerOperations.Add(document, mirrorId, ids, Type);
    }

    /// <summary>Takes a source out of its mirror. It goes directly above the mirror. With the last source the mirror goes.</summary>
    public static PathOperationResult Remove(Document document, Guid sourceId)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ContainerOperations.Remove(document, sourceId, Type);
    }

    /// <summary>Gives a mirror new settings. The same settings give the same document.</summary>
    public static PathOperationResult SetSettings(Document document, Guid mirrorId, MirrorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(settings);
        return ContainerOperations.Change(
            document, mirrorId, Type, mirror => mirror.Mirror == settings ? mirror : mirror with { Mirror = settings });
    }

    /// <summary>
    /// Replaces a mirror with a normal group of ordinary shapes that look like its result. The group keeps the id, name and flags of the
    /// mirror, and the opacity of the mirror is multiplied into each shape. Without a shape the failure is <see cref="PathOperationFailure.Empty"/>.
    /// </summary>
    public static PathOperationResult Expand(Document document, Guid mirrorId, Func<Guid> newId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(newId);
        return ContainerOperations.Expand(
            document,
            mirrorId,
            Type,
            newId,
            (mirror, ordinary) => [.. MirrorGeometry.Complete(mirror, cancellationToken).Shapes.Select(ordinary)]);
    }

    /// <summary>Replaces a mirror with its sources, unchanged, at the same place.</summary>
    public static PathOperationResult Release(Document document, Guid mirrorId)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ContainerOperations.Release(document, mirrorId, Type);
    }
}
