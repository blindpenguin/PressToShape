using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>Describes a recorded or computed width along a line with few width points.</summary>
public static class WidthReduction
{
    /// <summary>How far the result may be from the samples, as a share of the stroke width.</summary>
    public const double Tolerance = 0.05;

    /// <summary>
    /// Width points that follow the samples within <see cref="Tolerance"/>, starting with the ends and adding the worst sample until
    /// that holds.
    /// </summary>
    /// <param name="samples">Length along the line and factor, in order of length.</param>
    /// <param name="lengths">The lengths of the line's segments.</param>
    /// <param name="isClosed">Whether the line is closed.</param>
    public static IReadOnlyList<WidthPoint> Reduce(IReadOnlyList<(double Length, double Factor)> samples, ArcLengths lengths, bool isClosed)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(lengths);
        if (samples.Count == 0)
        {
            return [];
        }

        var chosen = new SortedSet<int> { 0, samples.Count - 1 };
        while (chosen.Count < Math.Min(samples.Count, WidthPoint.MaxPerSubPath))
        {
            var profile = new WidthProfile([.. chosen.Select(i => samples[i])], lengths.Total, isClosed);
            var worst = -1;
            var error = Tolerance;
            for (var i = 0; i < samples.Count; i++)
            {
                var off = Math.Abs(profile.FactorAt(samples[i].Length) - samples[i].Factor);
                if (off > error && !chosen.Contains(i))
                {
                    (worst, error) = (i, off);
                }
            }

            if (worst < 0)
            {
                break;
            }

            chosen.Add(worst);
        }

        var result = new List<WidthPoint>(chosen.Count);
        foreach (var i in chosen)
        {
            var position = lengths.PositionAt(samples[i].Length);
            var onLine = !isClosed || position < lengths.SegmentCount;
            if (onLine && (result.Count == 0 || position > result[^1].Position))
            {
                result.Add(new WidthPoint(position, Math.Clamp(samples[i].Factor, 0, WidthPoint.MaxFactor)));
            }
        }

        return result;
    }
}
