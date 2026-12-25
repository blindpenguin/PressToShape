using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

public static partial class PathShapeOperations
{
    /// <summary>
    /// The ids of the shapes that <see cref="StrokeToPath"/> would take: the rectangles, ellipses and paths with a drawn stroke among
    /// the selected shapes and the shapes inside selected groups, each once, that are shown and not locked. Children of live shapes are
    /// left out, because their strokes are not drawn.
    /// </summary>
    public static IReadOnlyList<Guid> StrokedShapeIds(Document document, IEnumerable<Guid> selectedIds) =>
        [.. AffectedLeaves(document, selectedIds, IsStroked)
            .Where(shape => !ShapeTree.Find(document.Layers, shape.Id)!.Value.Parents.Any(parent => parent.IsLive))
            .Select(shape => shape.Id)];

    /// <summary>
    /// Turns the strokes of the shapes found by <see cref="StrokedShapeIds"/> into filled paths that look the same. A shape without a
    /// fill becomes the outline. A shape with a fill becomes a group of the shape without its stroke and the outline; below full opacity
    /// the outline is cut out of the lower shape, so they do not show through each other. A stroke that covers no area is left as it is.
    /// The result's new shapes are the selection with each replaced shape standing for itself. Without a change the failure is
    /// <see cref="PathOperationFailure.Empty"/>.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="selectedIds">The selected shapes.</param>
    /// <param name="newId">Makes the ids of the new outlines and groups.</param>
    /// <param name="cancellationToken">Checked while the outlines are computed.</param>
    public static PathOperationResult StrokeToPath(Document document, IReadOnlyList<Guid> selectedIds, Func<Guid> newId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(selectedIds);
        ArgumentNullException.ThrowIfNull(newId);

        var result = document;
        var replaced = new Dictionary<Guid, Guid>();
        foreach (var id in StrokedShapeIds(document, selectedIds))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var found = ShapeTree.Find(result.Layers, id)!.Value;
            if (Stroked(found.Shape, newId, cancellationToken) is { } replacement)
            {
                result = ReplaceInPlace(result, found, [replacement]);
                replaced[id] = replacement.Id;
            }
        }

        return replaced.Count == 0
            ? PathOperationResult.Fail(PathOperationFailure.Empty)
            : PathOperationResult.Success(result, [.. selectedIds.Select(id => replaced.GetValueOrDefault(id, id))]);
    }

    private static bool IsStroked(Shape shape) =>
        shape is RectangleShape or EllipseShape or PathShape && shape.Appearance is { Stroke: not null, StrokeWidth: > 0 };

    // What takes the place of the shape, or null if its stroke covers nothing.
    private static Shape? Stroked(Shape shape, Func<Guid> newId, CancellationToken cancellationToken)
    {
        var path = shape as PathShape ?? ShapeConversion.ToPath(shape)!;
        var drawn = path.ToDocumentSubPaths();

        // Dashes start where the canvas starts to draw the shape: an ellipse on its right, a rounded rectangle at the lower end of its
        // left side. Their paths start elsewhere.
        var first = shape switch
        {
            EllipseShape => 1,
            RectangleShape { EffectiveRadii: var radii } when radii != default => drawn[0].Nodes.Count - 1,
            _ => 0,
        };
        if (first > 0)
        {
            drawn = [new DocumentSubPath([.. drawn[0].Nodes.Skip(first), .. drawn[0].Nodes.Take(first)], isClosed: true)];
        }

        var outline = StrokeOutliner.Outline(drawn, shape.Appearance, cancellationToken);
        if (outline.Count == 0)
        {
            return null;
        }

        var look = shape.Appearance with { Fill = shape.Appearance.Stroke, Stroke = null };
        var stroke = Placed(path, outline, look) with { Name = string.Empty };
        var alone = stroke with { Id = shape.Id, Name = shape.Name, IsVisible = shape.IsVisible, IsLocked = shape.IsLocked };
        if (shape.Appearance.Fill is null)
        {
            return alone;
        }

        Shape lower = shape with { Name = string.Empty, Appearance = shape.Appearance with { Stroke = null } };
        if (shape.Appearance.Opacity < 1)
        {
            var rest = BooleanEngine.Compute(
                PathOperationType.Difference,
                [new Outline(path.ToDocumentSubPaths(), path.FillRule), new Outline(outline, FillRule.EvenOdd)],
                cancellationToken);
            if (rest.Count == 0)
            {
                return alone;
            }

            lower = Placed(path, rest, lower.Appearance) with { Name = string.Empty };
        }

        return new GroupShape
        {
            Id = newId(),
            Name = shape.Name,
            IsVisible = shape.IsVisible,
            IsLocked = shape.IsLocked,
            LiveOperation = shape.LiveOperation,
            Children = [lower, stroke with { Id = newId() }],
        };
    }

    // The path of the shape with other sub-paths, given in the unturned frame of the shape. Its box differs from the shape's, so
    // Rebuilt shifts it to keep it in place on screen, and the gradient of the fill is given anew for that box and shift.
    private static PathShape Placed(PathShape frame, IReadOnlyList<DocumentSubPath> subPaths, Appearance appearance)
    {
        var local = PathShape.Create(subPaths, FillRule.EvenOdd);
        var path = frame.Rebuilt(subPaths, FillRule.EvenOdd);
        var fill = Moved(appearance.Fill, frame.Bounds, path.Bounds, path.X - local.X, path.Y - local.Y);
        return path with { Appearance = appearance with { Fill = fill } };
    }

    private static DocumentSubPath Moved(DocumentSubPath subPath, double dx, double dy) =>
        new([.. subPath.Nodes.Select(node => new DocumentNode(node.X + dx, node.Y + dy, node.InX + dx, node.InY + dy, node.OutX + dx, node.OutY + dy, node.Type))], subPath.IsClosed);

    // A gradient is given in fractions of the box. The same gradient for another box, whose frame is shifted against the old one.
    private static Paint? Moved(Paint? paint, Bounds from, Bounds to, double dx, double dy)
    {
        BoxPoint Point(double x, double y) => GradientGeometry.ToFraction(x + dx, y + dy, to);

        switch (paint)
        {
            case LinearGradientPaint linear:
                var line = GradientGeometry.Resolve(linear, from);
                return linear with { Start = Point(line.StartX, line.StartY), End = Point(line.EndX, line.EndY) };
            case RadialGradientPaint radial:
                var ellipse = GradientGeometry.Resolve(radial, from);
                var width = Math.Max(to.Width, 1);
                var height = Math.Max(to.Height, 1);
                return radial with
                {
                    Center = Point(ellipse.CenterX, ellipse.CenterY),
                    AxisX = new BoxPoint(ellipse.XX / width, ellipse.XY / height),
                    AxisY = new BoxPoint(ellipse.YX / width, ellipse.YY / height),
                };
            default:
                return paint;
        }
    }
}
