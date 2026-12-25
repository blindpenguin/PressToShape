using System;
using System.Collections.Generic;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Brush;

/// <summary>Cleans up a recorded movement: even spacing, sharp turns found, and the shake between them averaged away.</summary>
internal static class StrokeSmoothing
{
    /// <summary>A change of direction of more than this many degrees is a corner that stays sharp.</summary>
    public const double CornerAngle = 60;

    /// <summary>The most points a resampled stroke has.</summary>
    public const int MaxPoints = 5_000;

    /// <summary>The samples without non-finite positions and without points closer than <paramref name="minimum"/> to the one before. The last position is kept.</summary>
    public static List<BrushSample> Distinct(IReadOnlyList<BrushSample> samples, double minimum)
    {
        var result = new List<BrushSample>(samples.Count);
        BrushSample? last = null;
        foreach (var sample in samples)
        {
            if (!double.IsFinite(sample.X) || !double.IsFinite(sample.Y))
            {
                continue;
            }

            last = sample;
            if (result.Count == 0 || Distance(result[^1], sample) >= minimum)
            {
                result.Add(sample);
            }
        }

        if (last is { } end && result.Count > 1 && end != result[^1])
        {
            // The end moves to where the pointer was released.
            result[^1] = end;
        }

        return result;
    }

    /// <summary>The length of the polyline through the samples.</summary>
    public static double Length(IReadOnlyList<BrushSample> samples)
    {
        double length = 0;
        for (var i = 1; i < samples.Count; i++)
        {
            length += Distance(samples[i - 1], samples[i]);
        }

        return length;
    }

    /// <summary>
    /// Points at equal distances along the polyline, at most about <paramref name="spacing"/> apart, with the pressure interpolated.
    /// The first and the last sample are kept. A closed polyline does not repeat its first point.
    /// </summary>
    public static List<BrushSample> Resample(IReadOnlyList<BrushSample> samples, double spacing, bool closed = false)
    {
        var source = new List<BrushSample>(samples);
        if (closed && source.Count > 1)
        {
            source.Add(source[0]);
        }

        var total = Length(source);
        if (source.Count < 2 || total <= 0)
        {
            return [.. samples];
        }

        var count = (int)Math.Clamp(Math.Ceiling(total / spacing), 1, MaxPoints);
        var step = total / count;
        var result = new List<BrushSample>(count + 1) { source[0] };
        var segment = 1;
        double before = 0;
        for (var i = 1; i < count; i++)
        {
            var at = i * step;
            var length = Distance(source[segment - 1], source[segment]);
            while (before + length < at && segment < source.Count - 1)
            {
                before += length;
                segment++;
                length = Distance(source[segment - 1], source[segment]);
            }

            var t = length > 0 ? Math.Clamp((at - before) / length, 0, 1) : 0;
            result.Add(Mix(source[segment - 1], source[segment], t));
        }

        if (!closed)
        {
            result.Add(source[^1]);
        }

        return result;
    }

    /// <summary>
    /// The indexes, ascending, of the points where the direction turns by more than <see cref="CornerAngle"/>, judged over
    /// <paramref name="reach"/> points to each side. The ends of an open polyline are not reported.
    /// </summary>
    public static List<int> Corners(IReadOnlyList<BrushSample> points, int reach, bool closed)
    {
        var count = points.Count;
        var turns = new double[count];
        for (var i = 0; i < count; i++)
        {
            var span = closed ? Math.Min(reach, count / 3) : Math.Min(reach, Math.Min(i, count - 1 - i));
            if (span < Math.Min(reach, 2) || span == 0)
            {
                continue;
            }

            var before = points[Wrap(i - span, count)];
            var here = points[i];
            var after = points[Wrap(i + span, count)];
            turns[i] = Angle(here.X - before.X, here.Y - before.Y, after.X - here.X, after.Y - here.Y);
        }

        var corners = new List<int>();
        for (var i = 0; i < count; i++)
        {
            if (turns[i] > CornerAngle && IsSharpest(turns, i, reach, closed))
            {
                corners.Add(i);
            }
        }

        return corners;
    }

    /// <summary>
    /// Averages every point with its neighbors up to <paramref name="half"/> points away, weighted less the further they are.
    /// Corners and the ends of an open polyline stay where they are, and the average does not reach across them.
    /// </summary>
    public static List<BrushSample> Smooth(IReadOnlyList<BrushSample> points, IReadOnlyList<int> corners, int half, bool closed)
    {
        var count = points.Count;
        var fixedPoints = new bool[count];
        foreach (var corner in corners)
        {
            fixedPoints[corner] = true;
        }

        if (!closed && count > 0)
        {
            fixedPoints[0] = true;
            fixedPoints[count - 1] = true;
        }

        var result = new List<BrushSample>(count);
        for (var i = 0; i < count; i++)
        {
            // The window is the same to both sides, so a straight run stays straight and its points do not slide along it.
            var reach = 0;
            while (!fixedPoints[i] && reach < half && reach < (count - 1) / 2)
            {
                reach++;
                if (fixedPoints[Wrap(i - reach, count)] || fixedPoints[Wrap(i + reach, count)])
                {
                    break;
                }
            }

            double x = 0, y = 0, weights = 0;
            for (var k = -reach; k <= reach; k++)
            {
                var weight = reach + 1 - Math.Abs(k);
                var point = points[Wrap(i + k, count)];
                x += point.X * weight;
                y += point.Y * weight;
                weights += weight;
            }

            result.Add(points[i] with { X = x / weights, Y = y / weights });
        }

        return result;
    }

    public static double Distance(BrushSample a, BrushSample b) => PointMath.Distance(a.X, a.Y, b.X, b.Y);

    private static int Wrap(int index, int count) => (index % count + count) % count;

    private static BrushSample Mix(BrushSample a, BrushSample b, double t)
    {
        double? pressure = a.Pressure is { } from && b.Pressure is { } to ? from + (to - from) * t : a.Pressure ?? b.Pressure;
        return new BrushSample(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, pressure);
    }

    private static double Angle(double ax, double ay, double bx, double by) =>
        Math.Abs(Math.Atan2(ax * by - ay * bx, ax * bx + ay * by)) * 180 / Math.PI;

    private static bool IsSharpest(double[] turns, int index, int reach, bool closed)
    {
        var count = turns.Length;
        for (var k = 1; k <= reach; k++)
        {
            var before = index - k;
            var after = index + k;
            if ((closed || before >= 0) && turns[Wrap(before, count)] >= turns[index])
            {
                return false;
            }

            if ((closed || after < count) && turns[Wrap(after, count)] > turns[index])
            {
                return false;
            }
        }

        return true;
    }
}
