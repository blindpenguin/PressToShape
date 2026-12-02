using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.App.Workspace;

/// <summary>
/// The distances that align or distribute objects. Pure functions on the bounds of the objects (a group is one object): they return one
/// offset per object, in the order of the input, and never change anything themselves. An offset of less than <see cref="Tolerance"/> is 0,
/// so objects that already are in place stay unchanged.
/// </summary>
internal static class SelectionAlignment
{
    /// <summary>Offsets smaller than this, in document units, are treated as 0. It only hides rounding noise.</summary>
    public const double Tolerance = 1e-9;

    /// <summary>The box around all the bounds, or an empty box at the origin when there are none.</summary>
    public static Bounds SelectionBounds(IReadOnlyList<Bounds> units)
    {
        ArgumentNullException.ThrowIfNull(units);

        if (units.Count == 0)
        {
            return new Bounds(0, 0, 0, 0);
        }

        var left = units.Min(unit => unit.X);
        var top = units.Min(unit => unit.Y);
        var right = units.Max(unit => unit.X + unit.Width);
        var bottom = units.Max(unit => unit.Y + unit.Height);
        return new Bounds(left, top, right - left, bottom - top);
    }

    /// <summary>The offset of each object that puts the chosen edge or center of it on the same edge or center of the target. Only one axis moves.</summary>
    public static IReadOnlyList<(double Dx, double Dy)> Align(IReadOnlyList<Bounds> units, Bounds target, AlignType type)
    {
        ArgumentNullException.ThrowIfNull(units);

        return units.Select(unit => Offset(unit, target, type)).ToList();
    }

    /// <summary>
    /// The offset of each object that makes the gaps between neighbors equal. The objects are ordered by their center along the axis (equal
    /// centers keep their input order). The first and the last stay where they are. The gap can be negative when the objects overlap.
    /// Fewer than three objects give no offsets.
    /// </summary>
    public static IReadOnlyList<(double Dx, double Dy)> Distribute(IReadOnlyList<Bounds> units, DistributeAxis axis)
    {
        ArgumentNullException.ThrowIfNull(units);

        var offsets = new (double Dx, double Dy)[units.Count];
        if (units.Count < 3)
        {
            return offsets;
        }

        var horizontal = axis == DistributeAxis.Horizontal;
        double Start(Bounds bounds) => horizontal ? bounds.X : bounds.Y;
        double Size(Bounds bounds) => horizontal ? bounds.Width : bounds.Height;

        var order = Enumerable.Range(0, units.Count).OrderBy(i => Start(units[i]) + Size(units[i]) / 2).ToList();
        var first = units[order[0]];
        var last = units[order[^1]];
        var span = Start(last) + Size(last) - Start(first);
        var gap = (span - units.Sum(Size)) / (units.Count - 1);

        var position = Start(first);
        foreach (var index in order)
        {
            var move = Clean(position - Start(units[index]));
            offsets[index] = horizontal ? (move, 0) : (0, move);
            position += Size(units[index]) + gap;
        }

        return offsets;
    }

    private static (double Dx, double Dy) Offset(Bounds unit, Bounds target, AlignType type) => type switch
    {
        AlignType.Left => (Clean(target.X - unit.X), 0),
        AlignType.Center => (Clean(target.X + target.Width / 2 - (unit.X + unit.Width / 2)), 0),
        AlignType.Right => (Clean(target.X + target.Width - (unit.X + unit.Width)), 0),
        AlignType.Top => (0, Clean(target.Y - unit.Y)),
        AlignType.Middle => (0, Clean(target.Y + target.Height / 2 - (unit.Y + unit.Height / 2))),
        AlignType.Bottom => (0, Clean(target.Y + target.Height - (unit.Y + unit.Height))),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    private static double Clean(double offset) => Math.Abs(offset) < Tolerance ? 0 : offset;
}
