using System;
using System.Collections.Immutable;

namespace PressToShape.Core.Shapes;

/// <summary>
/// A place on a sub-path with its own stroke width. <see cref="Position"/> is the index of the segment plus the share of that segment's
/// length, so a point keeps its place when other segments change. <see cref="Factor"/> is a share of the stroke width.
/// </summary>
public readonly record struct WidthPoint
{
    /// <summary>A safety bound against absurd values, for example from a damaged file. It is not meant to limit drawing.</summary>
    public const double MaxFactor = 10_000;

    /// <summary>The most width points one sub-path may have.</summary>
    public const int MaxPerSubPath = 1_000;

    /// <param name="position">Segment index plus share of the segment's length, not negative.</param>
    /// <param name="factor">Share of the stroke width, from 0 to <see cref="MaxFactor"/>.</param>
    public WidthPoint(double position, double factor)
    {
        Position = Guard.FiniteNonNegative(position, nameof(position));
        Factor = Guard.FiniteInRange(factor, 0, MaxFactor, nameof(factor));
    }

    public double Position { get; }

    public double Factor { get; }

    // The points of a sub-path: ordered, at most one per place, and on the line. On a closed line the end is the start.
    internal static ImmutableArray<WidthPoint> Checked(ImmutableArray<WidthPoint> points, int segmentCount, bool isClosed)
    {
        if (points.IsDefaultOrEmpty)
        {
            return [];
        }

        if (points.Length > MaxPerSubPath)
        {
            throw new ArgumentException($"A sub-path may have at most {MaxPerSubPath} width points.", nameof(points));
        }

        for (var i = 0; i < points.Length; i++)
        {
            var position = points[i].Position;
            if (position > segmentCount || (isClosed && position >= segmentCount) || (i > 0 && position <= points[i - 1].Position))
            {
                throw new ArgumentException("Width points must lie on the sub-path, in order and at different places.", nameof(points));
            }
        }

        return points;
    }
}
