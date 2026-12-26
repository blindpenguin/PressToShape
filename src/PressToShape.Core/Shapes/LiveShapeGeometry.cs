using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;

namespace PressToShape.Core.Shapes;

/// <summary>
/// The shape of a live shape (see <see cref="GroupShape.IsLive"/>): its visible children are combined from the bottom up, each with its
/// <see cref="Shape.LiveOperation"/> (the bottom one is where the result starts), using <see cref="BooleanEngine"/>. A live group is
/// immutable, so its result never changes, and it is remembered for as long as the group instance lives. The memo is static state on
/// purpose: <see cref="Document.HitTest(double, double, Guid?)"/>, the project file and the SVG export are static code that must reach the result of a shape
/// instance, and the memo only caches a pure function of an immutable value, which the garbage collector clears with the instance.
/// A live shape with more nodes than <see cref="BooleanEngine.BackgroundNodeLimit"/> is not computed by <see cref="Compute"/> and the
/// other readers: they find the result only after <see cref="ComputeNow"/> or <see cref="Prime"/> put it in, so a caller can compute it off the UI thread.
/// </summary>
public static class LiveShapeGeometry
{
    private static readonly ConditionalWeakTable<GroupShape, LiveResult> Results = new();

    /// <summary>
    /// The result of the live shape, or <c>null</c> if the shape is too large to compute here and no result was put in yet
    /// (see <see cref="IsLarge"/>). A small shape is computed on the first call and remembered. The same instance always gives the same object.
    /// </summary>
    /// <param name="live">A live group.</param>
    /// <exception cref="ArgumentException">The group is not live.</exception>
    public static LiveResult? Compute(GroupShape live)
    {
        ArgumentNullException.ThrowIfNull(live);
        RequireLive(live);

        if (Results.TryGetValue(live, out var cached))
        {
            return cached;
        }

        return IsLarge(live) ? null : ComputeNow(live);
    }

    /// <summary>
    /// Computes the result whatever the size, remembers it and returns it. Meant for a background thread. If another thread was faster,
    /// its result is returned, so the memo never changes.
    /// </summary>
    /// <param name="live">A live group.</param>
    /// <param name="cancellationToken">Checked between the children. A cancelled computation remembers nothing.</param>
    /// <exception cref="ArgumentException">The group is not live.</exception>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    public static LiveResult ComputeNow(GroupShape live, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(live);
        RequireLive(live);

        if (Results.TryGetValue(live, out var cached))
        {
            return cached;
        }

        return Results.GetValue(live, _ => Fold(live, cancellationToken));
    }

    /// <summary>Gives the remembered result of the live shape, if there is one.</summary>
    /// <param name="live">A live group.</param>
    /// <param name="result">The result.</param>
    public static bool TryGetCached(GroupShape live, out LiveResult result)
    {
        ArgumentNullException.ThrowIfNull(live);

        return Results.TryGetValue(live, out result!);
    }

    /// <summary>Remembers a result that was computed elsewhere, for example by <see cref="ComputeNow"/> on a background thread. Does nothing if the shape already has one.</summary>
    /// <param name="live">A live group.</param>
    /// <param name="result">Its result.</param>
    public static void Prime(GroupShape live, LiveResult result)
    {
        ArgumentNullException.ThrowIfNull(live);
        ArgumentNullException.ThrowIfNull(result);

        Results.TryAdd(live, result);
    }

    /// <summary>
    /// The result as one path (see <see cref="LiveResult.Path"/>), or <c>null</c> if the result is empty, could not be computed, or is
    /// not there yet for a large shape (see <see cref="Compute"/>).
    /// </summary>
    /// <param name="live">A live group.</param>
    public static PathShape? ToPath(GroupShape live) => Compute(live)?.Path;

    /// <summary>
    /// Whether the point lies on the live shape: inside its result. For a large shape without a result yet it is whether a visible child
    /// lies there. A hole in the result, or a point where only a cut-out child lies, is not on it.
    /// </summary>
    /// <param name="live">A live group.</param>
    /// <param name="x">Document x.</param>
    /// <param name="y">Document y.</param>
    public static bool Contains(GroupShape live, double x, double y)
    {
        return Compute(live) is { } result
            ? result.Path is { } path && path.Contains(x, y)
            : live.Children.Any(child => child.IsVisible && child.Contains(x, y));
    }

    /// <summary>Whether the visible children have more nodes than <see cref="BooleanEngine.BackgroundNodeLimit"/>, so the result should be computed off the UI thread.</summary>
    /// <param name="live">A live group.</param>
    public static bool IsLarge(GroupShape live)
    {
        ArgumentNullException.ThrowIfNull(live);

        return NodeCount(live) > BooleanEngine.BackgroundNodeLimit;
    }

    /// <summary>The nodes of the visible children (a rectangle counts as 8 and an ellipse as 4, the most they have as paths).</summary>
    /// <param name="live">A live group.</param>
    public static int NodeCount(GroupShape live)
    {
        ArgumentNullException.ThrowIfNull(live);

        return live.Children.Where(child => child.IsVisible).Sum(child => child switch
        {
            RectangleShape => 8,
            EllipseShape => 4,
            PathShape path => path.NodeCount,
            _ => 0,
        });
    }

    private static void RequireLive(GroupShape live)
    {
        if (!live.IsLive)
        {
            throw new ArgumentException("The group is not a live shape.", nameof(live));
        }
    }

    private static LiveResult Fold(GroupShape live, CancellationToken cancellationToken)
    {
        try
        {
            var operands = new List<(PathOperationType Operation, Outline Outline)>();
            foreach (var child in live.Children)
            {
                if (child.IsVisible && OutlineOf(child) is { } outline)
                {
                    operands.Add((child.LiveOperation, outline));
                }
            }

            // One visible child is the result as it is. The engine needs two operands.
            var subPaths = operands.Count switch
            {
                0 => [],
                1 => operands[0].Outline.SubPaths,
                _ => WidthTransfer.Apply(
                    [.. operands.SelectMany(operand => operand.Outline.SubPaths)],
                    BooleanEngine.Compute(operands, cancellationToken),
                    reach: 0.5,
                    fade: live.Appearance.StrokeWidth),
            };
            if (subPaths.Count == 0)
            {
                return LiveResult.Failed(PathOperationFailure.Empty);
            }

            var path = PathShape.Create(subPaths, FillRule.EvenOdd) with
            {
                Id = live.Id,
                Appearance = live.Appearance,
                Name = live.Name,
                IsVisible = live.IsVisible,
                IsLocked = live.IsLocked,
            };
            return LiveResult.Success(subPaths, path);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // A number that is not finite, too many sub-paths or a failure inside the engine: the shape has no result, and the caller is told so
            // by the failure of the result and keeps showing the last good one.
            return LiveResult.Failed(PathOperationFailure.Invalid);
        }
    }

    private static Outline? OutlineOf(Shape child)
    {
        var path = child as PathShape ?? ShapeConversion.ToPath(child);
        if (path is null)
        {
            return null;
        }

        var onScreen = path.WithRotationApplied();
        return new Outline(onScreen.ToDocumentSubPaths(), onScreen.FillRule);
    }
}
