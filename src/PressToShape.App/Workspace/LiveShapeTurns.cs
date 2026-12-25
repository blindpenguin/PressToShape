using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Turns the gradients of the live shapes whose children were all rotated or flipped.</summary>
internal static class LiveShapeTurns
{
    /// <summary>Gives <paramref name="after"/> with the gradients of those live shapes turned too.</summary>
    /// <param name="before">The document before the change.</param>
    /// <param name="after">The document with the changed leaves.</param>
    /// <param name="oldLeaves">The shapes that were transformed, as they were.</param>
    /// <param name="newLeaves">The same shapes after the change, in the same order.</param>
    /// <param name="flip">The mirror line of a flip, or <c>null</c> for a rotation.</param>
    public static Document Apply(Document before, Document after, IReadOnlyList<Shape> oldLeaves, IReadOnlyList<Shape> newLeaves, FlipAxis? flip = null)
    {
        var indexes = new Dictionary<Guid, int>(oldLeaves.Count);
        for (var i = 0; i < oldLeaves.Count; i++)
        {
            indexes[oldLeaves[i].Id] = i;
        }

        var replacements = new Dictionary<Guid, Shape>();
        foreach (var live in before.Layers.SelectMany(layer => layer.Shapes).SelectMany(LiveShapes))
        {
            var children = live.Children.SelectMany(child => child.Leaves()).ToList();
            if (!children.All(child => indexes.ContainsKey(child.Id)))
            {
                continue;
            }

            // Any plain child tells where the whole shape went.
            if (children.FirstOrDefault(child => child is not GroupShape) is not { } old || after.FindShape(live.Id)?.Shape is not GroupShape changed)
            {
                continue;
            }

            var turned = LiveShapeGradients.Turned(live, changed, Map(old, newLeaves[indexes[old.Id]], flip));
            if (!ReferenceEquals(turned, changed))
            {
                replacements[live.Id] = turned;
            }
        }

        return after.UpdateShapes(replacements);
    }

    private static IEnumerable<GroupShape> LiveShapes(Shape shape) => shape switch
    {
        GroupShape { IsLive: true } live => live.Appearance.Fill is GradientPaint || live.Appearance.Stroke is GradientPaint ? [live] : [],
        GroupShape group => group.Children.SelectMany(LiveShapes),
        _ => [],
    };

    private static Func<double, double, (double X, double Y)> Map(Shape old, Shape changed, FlipAxis? flip)
    {
        var (fromX, fromY, toX, toY) = (old.CenterX, old.CenterY, changed.CenterX, changed.CenterY);
        if (flip is { } axis)
        {
            var signX = axis == FlipAxis.Horizontal ? -1 : 1;
            return (x, y) => (toX + signX * (x - fromX), toY - signX * (y - fromY));
        }

        var turn = PointMath.SinCos(changed.Rotation - old.Rotation);
        return (x, y) =>
        {
            var (turnedX, turnedY) = PointMath.Rotate(x - fromX, y - fromY, turn);
            return (toX + turnedX, toY + turnedY);
        };
    }
}
