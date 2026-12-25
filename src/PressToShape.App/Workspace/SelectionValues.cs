using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A value that is the same for every selected shape, or marked as mixed when the shapes differ.</summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="Value">The shared value. For a mixed value it is the value of the first shape.</param>
/// <param name="IsMixed">Whether the shapes have different values.</param>
internal readonly record struct Mixed<T>(T Value, bool IsMixed)
{
    /// <summary>Combines the values of all shapes.</summary>
    public static Mixed<T> Of(IEnumerable<T> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        using var enumerator = values.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            return default;
        }

        var first = enumerator.Current;
        var comparer = EqualityComparer<T>.Default;
        while (enumerator.MoveNext())
        {
            if (!comparer.Equals(first, enumerator.Current))
            {
                return new Mixed<T>(first, true);
            }
        }

        return new Mixed<T>(first, false);
    }
}

/// <summary>
/// The values the Properties tab shows for a selection. Position and size are those of the selection frame (one shape: its own box,
/// several or a group: the box around all of them, with rotation 0). Appearance values are those of the shapes below the groups and
/// are mixed when they differ. Images count for the opacity only.
/// </summary>
/// <param name="X">Left edge of the frame.</param>
/// <param name="Y">Top edge of the frame.</param>
/// <param name="Width">Width of the frame.</param>
/// <param name="Height">Height of the frame.</param>
/// <param name="Rotation">Rotation in degrees. 0 for several shapes.</param>
/// <param name="IsSingle">Whether exactly one shape is selected.</param>
/// <param name="Fill">Fill color or gradient, <c>null</c> inside means no fill.</param>
/// <param name="Stroke">Stroke color or gradient, <c>null</c> inside means no stroke.</param>
/// <param name="StrokeWidth">Stroke width.</param>
/// <param name="Opacity">Opacity from 0 to 1.</param>
/// <param name="StrokeCap">How open ends of the stroke look.</param>
/// <param name="StrokeJoin">How corners of the stroke look.</param>
/// <param name="DashType">The dash style of the stroke.</param>
/// <param name="DashLength">The dash of a custom style, 0 for the other styles.</param>
/// <param name="GapLength">The gap of a custom style, 0 for the other styles.</param>
internal sealed record SelectionValues(
    double X,
    double Y,
    double Width,
    double Height,
    double Rotation,
    bool IsSingle,
    Mixed<Paint?> Fill,
    Mixed<Paint?> Stroke,
    Mixed<double> StrokeWidth,
    Mixed<double> Opacity,
    Mixed<StrokeCapType> StrokeCap,
    Mixed<StrokeJoinType> StrokeJoin,
    Mixed<StrokeDashType> DashType,
    Mixed<double> DashLength,
    Mixed<double> GapLength)
{
    /// <summary>The values of the shapes, or <c>null</c> for an empty list.</summary>
    public static SelectionValues? From(IReadOnlyList<Shape> shapes)
    {
        ArgumentNullException.ThrowIfNull(shapes);

        if (SelectionGeometry.FrameOf(shapes) is not { } frame)
        {
            return null;
        }

        // Position and size are those of the frame, which holds groups as a whole. The appearance is that of the shapes below the groups.
        var leaves = shapes.SelectMany(shape => shape.Leaves()).ToList();

        // Images have no fill and no stroke, so they take no part in those values.
        var painted = leaves.Where(leaf => leaf is not ImageShape).ToList();
        return new SelectionValues(
            frame.CenterX - frame.Width / 2,
            frame.CenterY - frame.Height / 2,
            frame.Width,
            frame.Height,
            frame.Rotation,
            frame.IsSingle,
            Mixed<Paint?>.Of(painted.Select(s => s.Appearance.Fill)),
            Mixed<Paint?>.Of(painted.Select(s => s.Appearance.Stroke)),
            Mixed<double>.Of(painted.Select(s => s.Appearance.StrokeWidth)),
            Mixed<double>.Of(leaves.Select(s => s.Appearance.Opacity)),
            Mixed<StrokeCapType>.Of(painted.Select(s => s.Appearance.StrokeCap)),
            Mixed<StrokeJoinType>.Of(painted.Select(s => s.Appearance.StrokeJoin)),
            Mixed<StrokeDashType>.Of(painted.Select(s => s.Appearance.Dash.Type)),
            Mixed<double>.Of(painted.Select(s => s.Appearance.Dash.Dash)),
            Mixed<double>.Of(painted.Select(s => s.Appearance.Dash.Gap)));
    }
}
