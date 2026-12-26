using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>
/// The stroke width factor at any length along a sub-path. Between the width points it changes smoothly and never overshoots them.
/// An open end without a point of its own has the plain stroke width. On a closed line the width flows across the start, and a single
/// point fades to the plain width half a lap away.
/// </summary>
public sealed class WidthProfile
{
    // Places closer than this count as the same.
    private const double Same = 1e-6;

    private readonly double[] _at;
    private readonly double[] _factor;
    private readonly double[] _slope;
    private readonly double _length;
    private readonly bool _isClosed;

    /// <param name="points">Length along the line and factor of each point, in order.</param>
    /// <param name="length">The length of the line.</param>
    /// <param name="isClosed">Whether the line is closed.</param>
    public WidthProfile(IReadOnlyList<(double Length, double Factor)> points, double length, bool isClosed)
    {
        ArgumentNullException.ThrowIfNull(points);
        _length = length;
        _isClosed = isClosed && length > Same;
        var knots = points.ToList();
        if (knots.Count == 0)
        {
            knots.Add((0, 1));
        }
        else if (_isClosed)
        {
            if (knots.Count == 1)
            {
                knots.Add(((knots[0].Length + (length / 2)) % length, 1));
                knots.Sort();
            }

            // One lap before and after, so the ends of the table do not show.
            knots = [.. knots.Select(k => (k.Length - length, k.Factor)), .. knots, .. knots.Select(k => (k.Length + length, k.Factor))];
        }
        else
        {
            if (knots[0].Length > Same)
            {
                knots.Insert(0, (0, 1));
            }

            if (knots[^1].Length < length - Same)
            {
                knots.Add((length, 1));
            }
        }

        _at = [.. knots.Select(k => k.Length)];
        _factor = [.. knots.Select(k => k.Factor)];
        _slope = Slopes(_at, _factor);
    }

    /// <summary>The profile of a sub-path that has the given segment lengths.</summary>
    public static WidthProfile Of(IReadOnlyList<WidthPoint> widths, ArcLengths lengths, bool isClosed)
    {
        ArgumentNullException.ThrowIfNull(widths);
        ArgumentNullException.ThrowIfNull(lengths);
        return new WidthProfile([.. widths.Select(point => (lengths.LengthAt(point.Position), point.Factor))], lengths.Total, isClosed);
    }

    /// <summary>The factor at the length from the start of the line.</summary>
    public double FactorAt(double length)
    {
        if (_isClosed)
        {
            length = ((length % _length) + _length) % _length;
        }

        if (length <= _at[0])
        {
            return _factor[0];
        }

        if (length >= _at[^1])
        {
            return _factor[^1];
        }

        var found = Array.BinarySearch(_at, length);
        if (found >= 0)
        {
            return _factor[found];
        }

        var next = ~found;
        var i = next - 1;
        var size = _at[next] - _at[i];
        var t = (length - _at[i]) / size;
        var t2 = t * t;
        var t3 = t2 * t;
        var value = (((2 * t3) - (3 * t2) + 1) * _factor[i])
            + ((t3 - (2 * t2) + t) * size * _slope[i])
            + (((-2 * t3) + (3 * t2)) * _factor[next])
            + ((t3 - t2) * size * _slope[next]);
        return Math.Max(0, value);
    }

    // The slopes of a monotone cubic (Fritsch and Carlson): flat at peaks, dips and ends, so the curve stays between its points.
    private static double[] Slopes(double[] at, double[] factor)
    {
        var slopes = new double[at.Length];
        for (var i = 1; i < at.Length - 1; i++)
        {
            var before = at[i] - at[i - 1];
            var after = at[i + 1] - at[i];
            if (before <= Same || after <= Same)
            {
                continue;
            }

            var left = (factor[i] - factor[i - 1]) / before;
            var right = (factor[i + 1] - factor[i]) / after;
            if (left * right > 0)
            {
                var first = (2 * after) + before;
                var second = after + (2 * before);
                slopes[i] = (first + second) / ((first / left) + (second / right));
            }
        }

        return slopes;
    }
}
