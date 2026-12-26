using System;
using System.Collections.Immutable;

namespace PressToShape.Core.Shapes;

/// <summary>Mirrors a single shape left to right in its own frame, before its rotation.</summary>
public static class ShapeMirroring
{
    /// <summary>
    /// The shape mirrored on the vertical axis through the middle of its own, unrotated box. The box, the rotation, the id, the appearance but for the geometry of gradients, the
    /// name and the flags stay as they are, so the caller decides where the shape sits and how it is turned.
    /// A rectangle swaps the radii of its left and right corners. A path mirrors every anchor and handle point inside its box (the nodes keep
    /// their order and types, so the path runs the other way round on the screen, which no fill rule or stroke can show). An ellipse looks the
    /// same, an image shows its picture mirrored, and a text is not mirrored, because its glyphs must stay readable.
    /// </summary>
    /// <param name="shape">A shape that is not a group.</param>
    /// <exception cref="ArgumentException">The shape is a group. Mirror the shapes below it.</exception>
    public static Shape MirrorX(Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);

        var mirrored = shape switch
        {
            GroupShape => throw new ArgumentException("A group cannot be mirrored as one shape, mirror the shapes below it.", nameof(shape)),
            RectangleShape rectangle => rectangle with { Radii = Swapped(rectangle.Radii) },
            PathShape path => path with { SubPaths = Mirrored(path.SubPaths) },
            ImageShape image => image with { IsFlipped = !image.IsFlipped },
            _ => shape,
        };

        // Without a gradient the paint looks the same mirrored, and the shape is not copied.
        return mirrored is TextShape || (mirrored.Appearance.Fill is not GradientPaint && mirrored.Appearance.Stroke is not GradientPaint)
            ? mirrored
            : mirrored with { Appearance = mirrored.Appearance with { Fill = Mirrored(mirrored.Appearance.Fill), Stroke = Mirrored(mirrored.Appearance.Stroke) } };
    }

    // The focal point is in the unit circle of the ellipse, which the mirrored axes mirror with it.
    private static Paint? Mirrored(Paint? paint) => paint switch
    {
        LinearGradientPaint linear => linear with { Start = Point(linear.Start), End = Point(linear.End) },
        RadialGradientPaint radial => radial with { Center = Point(radial.Center), AxisX = Vector(radial.AxisX), AxisY = Vector(radial.AxisY) },
        _ => paint,
    };

    private static BoxPoint Point(BoxPoint point) => point with { X = 1 - point.X };

    private static BoxPoint Vector(BoxPoint vector) => vector with { X = -vector.X };

    private static CornerRadii Swapped(CornerRadii radii) => new(radii.TopRight, radii.TopLeft, radii.BottomLeft, radii.BottomRight);

    private static ImmutableArray<SubPath> Mirrored(ImmutableArray<SubPath> subPaths)
    {
        var result = ImmutableArray.CreateBuilder<SubPath>(subPaths.Length);
        foreach (var subPath in subPaths)
        {
            var nodes = ImmutableArray.CreateBuilder<PathNode>(subPath.Nodes.Length);
            foreach (var node in subPath.Nodes)
            {
                nodes.Add(new PathNode(1 - node.X, node.Y, node.InX is { } inX ? 1 - inX : null, node.InY, node.OutX is { } outX ? 1 - outX : null, node.OutY, node.Type));
            }

            result.Add(new SubPath(nodes.MoveToImmutable(), subPath.IsClosed) { Widths = subPath.Widths });
        }

        return result.MoveToImmutable();
    }
}
