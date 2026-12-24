using System;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Mirroring;

/// <summary>Reflects one shape across an axis at any angle.</summary>
public static class ShapeReflection
{
    /// <summary>
    /// The reflection of the shape. The shape is mirrored in its own frame (see <see cref="ShapeMirroring"/>), and its center and rotation
    /// follow the reflection. A text is not mirrored, so it stays readable: its box takes the reflected place and its rotation is reflected
    /// and kept upright. A mask group is reflected as a whole, each shape in it by these rules.
    /// </summary>
    /// <exception cref="ArgumentException">The shape is a group other than a mask group. Reflect the shapes below it.</exception>
    public static Shape Reflect(Shape shape, MirrorAxis axis)
    {
        ArgumentNullException.ThrowIfNull(shape);

        if (shape is GroupShape { Mask: not null } masked)
        {
            return ReflectParts(masked, axis);
        }

        var mirrored = ShapeMirroring.MirrorX(shape);
        var (x, y) = axis.Reflect(shape.CenterX, shape.CenterY);
        var rotation = 2 * axis.Angle - shape.Rotation;
        return mirrored with
        {
            X = x - shape.Width / 2,
            Y = y - shape.Height / 2,
            Rotation = shape is TextShape ? Upright(rotation) : rotation,
        };
    }

    // A group inside a mask group keeps its structure.
    private static GroupShape ReflectParts(GroupShape group, MirrorAxis axis) => group with
    {
        Children = [.. group.Children.Select(child => child is GroupShape inner ? ReflectParts(inner, axis) : Reflect(child, axis))],
    };

    // The same line of text, turned by half a turn if it would stand on its head.
    private static double Upright(double degrees)
    {
        var turned = ((degrees % 360) + 360) % 360;
        return turned is > 90 and <= 270 ? turned - 180 : turned;
    }
}
