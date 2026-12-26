using System;
using System.Collections.Generic;

namespace PressToShape.Core.Geometry;

/// <summary>
/// Converts between a length along the segments of a sub-path and a position on them: the segment index plus the share of that
/// segment's length.
/// </summary>
public sealed class ArcLengths
{
    private const int Steps = 64;

    // The length from the start to the end of every step, Steps entries for each segment.
    private readonly double[] _lengths;

    public ArcLengths(IReadOnlyList<Cubic> segments)
    {
        ArgumentNullException.ThrowIfNull(segments);
        SegmentCount = segments.Count;
        _lengths = new double[(segments.Count * Steps) + 1];
        for (var i = 0; i < segments.Count; i++)
        {
            var from = segments[i].P0;
            for (var k = 1; k <= Steps; k++)
            {
                var to = Bezier.Point(segments[i], (double)k / Steps);
                var at = (i * Steps) + k;
                _lengths[at] = _lengths[at - 1] + PointMath.Distance(from.X, from.Y, to.X, to.Y);
                from = to;
            }
        }
    }

    public int SegmentCount { get; }

    public double Total => _lengths[^1];

    /// <summary>The length from the start to the position. Positions beyond an end count as that end.</summary>
    public double LengthAt(double position)
    {
        var clamped = Math.Clamp(position, 0, SegmentCount);
        var segment = Math.Min((int)clamped, SegmentCount - 1);
        if (segment < 0)
        {
            return 0;
        }

        var start = StartOf(segment);
        return start + ((clamped - segment) * (StartOf(segment + 1) - start));
    }

    /// <summary>The position at the length. The inverse of <see cref="LengthAt"/>.</summary>
    public double PositionAt(double length)
    {
        if (SegmentCount == 0 || length <= 0)
        {
            return 0;
        }

        if (length >= Total)
        {
            return SegmentCount;
        }

        var segment = 0;
        while (segment < SegmentCount - 1 && StartOf(segment + 1) < length)
        {
            segment++;
        }

        var start = StartOf(segment);
        var size = StartOf(segment + 1) - start;
        return segment + (size > 0 ? (length - start) / size : 0);
    }

    /// <summary>The curve parameter of the point that lies the given share of the segment's length along it.</summary>
    public double ParameterAt(int segment, double share)
    {
        var first = segment * Steps;
        var target = _lengths[first] + (Math.Clamp(share, 0, 1) * (_lengths[first + Steps] - _lengths[first]));
        var k = 1;
        while (k < Steps && _lengths[first + k] < target)
        {
            k++;
        }

        var step = _lengths[first + k] - _lengths[first + k - 1];
        return (k - 1 + (step > 0 ? Math.Clamp((target - _lengths[first + k - 1]) / step, 0, 1) : 0)) / Steps;
    }

    /// <summary>The share of the segment's length that lies before the curve parameter. The inverse of <see cref="ParameterAt"/>.</summary>
    public double ShareAt(int segment, double t)
    {
        var first = segment * Steps;
        var size = _lengths[first + Steps] - _lengths[first];
        if (size <= 0)
        {
            return 0;
        }

        var scaled = Math.Clamp(t, 0, 1) * Steps;
        var k = Math.Min((int)scaled, Steps - 1);
        var at = _lengths[first + k] + ((scaled - k) * (_lengths[first + k + 1] - _lengths[first + k]));
        return (at - _lengths[first]) / size;
    }

    private double StartOf(int segment) => _lengths[segment * Steps];
}
