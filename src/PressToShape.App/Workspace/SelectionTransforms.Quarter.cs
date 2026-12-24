using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Rotate by 90 degrees and flip: the commands of the Object > Transform menu.
internal static partial class SelectionTransforms
{
    /// <summary>
    /// Turns the shapes by 90 degrees around the center of the frame, as one unit: every shape moves around the center and its own
    /// rotation changes by 90 degrees. A single shape turns in place.
    /// </summary>
    /// <param name="shapes">The shapes to turn.</param>
    /// <param name="frame">The frame of <paramref name="shapes"/>.</param>
    /// <param name="clockwise">Whether the turn is clockwise on the screen.</param>
    public static IReadOnlyList<Shape> RotateQuarter(IReadOnlyList<Shape> shapes, SelectionFrame frame, bool clockwise)
    {
        ArgumentNullException.ThrowIfNull(shapes);
        ArgumentNullException.ThrowIfNull(frame);

        return Guarded(shapes, () => TurnAround(shapes, frame, clockwise ? 90 : -90));
    }

    /// <summary>
    /// Mirrors the shapes on the line through the center of the frame, as one unit. Rectangles, ellipses and paths look mirrored: the
    /// shape is mirrored in its own frame and its center and rotation follow the mirror. A text is not mirrored, so it stays readable: its
    /// box takes the mirrored place and its rotation is mirrored, on both axes.
    /// </summary>
    /// <param name="shapes">The shapes to flip. They are not groups.</param>
    /// <param name="frame">The frame of <paramref name="shapes"/>.</param>
    /// <param name="axis">The mirror line.</param>
    public static IReadOnlyList<Shape> Flip(IReadOnlyList<Shape> shapes, SelectionFrame frame, FlipAxis axis)
    {
        ArgumentNullException.ThrowIfNull(shapes);
        ArgumentNullException.ThrowIfNull(frame);

        return Guarded(shapes, () => FlipCore(shapes, frame, axis));
    }

    private static IReadOnlyList<Shape> FlipCore(IReadOnlyList<Shape> shapes, SelectionFrame frame, FlipAxis axis)
    {
        var horizontal = axis == FlipAxis.Horizontal;
        var flipped = shapes.Select(shape =>
        {
            if (shape is GroupShape { Generator: not null } generator)
            {
                // A flip across the horizontal line is the flip across the vertical line followed by a half turn about the same center.
                var mirrored = GeneratorTransforms.Mirrored(generator, frame.CenterX);
                return horizontal ? mirrored : GeneratorTransforms.Turned(mirrored, frame.CenterX, frame.CenterY, 180);
            }

            if (shape is GroupShape { Mirror: not null } mirror)
            {
                var flippedMirror = MirrorTransforms.Flipped(mirror, frame.CenterX);
                return horizontal ? flippedMirror : MirrorTransforms.Turned(flippedMirror, frame.CenterX, frame.CenterY, 180);
            }

            var centerX = horizontal ? 2 * frame.CenterX - shape.CenterX : shape.CenterX;
            var centerY = horizontal ? shape.CenterY : 2 * frame.CenterY - shape.CenterY;
            // A flip across the horizontal line is the flip across the vertical line followed by a half turn about the same center.
            var rotation = horizontal || shape is TextShape ? 0 - shape.Rotation : 180 - shape.Rotation;
            return (Shape)(ShapeMirroring.MirrorX(shape) with
            {
                X = centerX - shape.Width / 2,
                Y = centerY - shape.Height / 2,
                Rotation = rotation,
            });
        }).ToList();
        return Result(shapes, flipped);
    }
}
