using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>
/// Gives rebuilt outlines the widths of the lines they were made from: every place of a result takes the width of the nearest place
/// of a source, and the points are then reduced (see <see cref="WidthReduction"/>).
/// </summary>
public static class WidthTransfer
{
    // The result is looked at in steps of this length, but at no more places than this per sub-path.
    private const double Step = 1;
    private const int MaxSamples = 2000;

    private const double FlattenTolerance = 0.05;

    /// <summary>The results with width points. Without width points on any source they come back as they are.</summary>
    /// <param name="sources">The lines the results were made from, in the same coordinates.</param>
    /// <param name="results">The rebuilt lines.</param>
    /// <param name="reach">How far from a source a place may be to count as part of it. A new stretch farther away has the plain width.</param>
    /// <param name="fade">The length over which the width of a surviving part fades to the plain one along a new stretch.</param>
    /// <param name="fold">Turns a place of a result into the place to look up, for a result that holds reflections of its sources.</param>
    public static IReadOnlyList<DocumentSubPath> Apply(
        IReadOnlyList<DocumentSubPath> sources,
        IReadOnlyList<DocumentSubPath> results,
        double reach,
        double fade,
        Func<(double X, double Y), (double X, double Y)>? fold = null)
    {
        ArgumentNullException.ThrowIfNull(sources);
        ArgumentNullException.ThrowIfNull(results);
        if (sources.All(source => source.Widths.IsEmpty))
        {
            return results;
        }

        var edges = sources.SelectMany(Edges).ToList();
        return [.. results.Select(result => Widened(result, edges, reach, fade, fold))];
    }

    // The flattened source with the factor at both ends of every edge.
    private static IEnumerable<(double Ax, double Ay, double Bx, double By, double FactorA, double FactorB)> Edges(DocumentSubPath source)
    {
        var segments = PathShape.BuildSegments(source.Nodes, source.IsClosed);
        var profile = WidthProfile.Of(source.Widths, new ArcLengths(segments), source.IsClosed);
        var points = Flattening.Flatten(segments, source.IsClosed, 0, 0, FlattenTolerance).Select(point => (point.X, point.Y)).ToList();
        if (source.IsClosed)
        {
            points.Add(points[0]);
        }

        double travelled = 0;
        for (var i = 1; i < points.Count; i++)
        {
            var (a, b) = (points[i - 1], points[i]);
            var length = PointMath.Distance(a.X, a.Y, b.X, b.Y);

            // A long straight edge is cut, so the profile is followed along it.
            var parts = Math.Max(1, (int)Math.Ceiling(length / (4 * Step)));
            for (var k = 0; k < parts; k++)
            {
                double from = (double)k / parts, to = (double)(k + 1) / parts;
                yield return (
                    a.X + ((b.X - a.X) * from), a.Y + ((b.Y - a.Y) * from),
                    a.X + ((b.X - a.X) * to), a.Y + ((b.Y - a.Y) * to),
                    profile.FactorAt(travelled + (length * from)), profile.FactorAt(travelled + (length * to)));
            }

            travelled += length;
        }
    }

    private static DocumentSubPath Widened(
        DocumentSubPath result,
        List<(double Ax, double Ay, double Bx, double By, double FactorA, double FactorB)> edges,
        double reach,
        double fade,
        Func<(double X, double Y), (double X, double Y)>? fold)
    {
        var segments = PathShape.BuildSegments(result.Nodes, result.IsClosed);
        var lengths = new ArcLengths(segments);
        if (lengths.Total <= 0)
        {
            return result;
        }

        var count = Math.Clamp((int)Math.Ceiling(lengths.Total / Step), 1, MaxSamples);
        var step = lengths.Total / count;

        // A closed line ends where it starts, so its end is not looked at again.
        var samples = result.IsClosed ? count : count + 1;
        var found = new double?[samples];
        for (var i = 0; i < samples; i++)
        {
            var position = lengths.PositionAt(i * step);
            var segment = Math.Min((int)position, segments.Count - 1);
            var point = Bezier.Point(segments[segment], lengths.ParameterAt(segment, position - segment));
            found[i] = Factor(edges, fold?.Invoke(point) ?? point, reach);
        }

        var factors = Faded(found, step, fade, result.IsClosed);
        if (factors.All(factor => Math.Abs(factor - 1) <= WidthReduction.Tolerance))
        {
            return result;
        }

        var points = WidthReduction.Reduce([.. factors.Select((factor, i) => (i * step, factor))], lengths, result.IsClosed);
        return result with { Widths = [.. points] };
    }

    // The factor of the nearest place of a source, or null when none is within reach.
    private static double? Factor(
        List<(double Ax, double Ay, double Bx, double By, double FactorA, double FactorB)> edges,
        (double X, double Y) point,
        double reach)
    {
        var best = double.PositiveInfinity;
        double factor = 1;
        foreach (var edge in edges)
        {
            double dx = edge.Bx - edge.Ax, dy = edge.By - edge.Ay;
            var size = (dx * dx) + (dy * dy);
            var t = size == 0 ? 0 : Math.Clamp((((point.X - edge.Ax) * dx) + ((point.Y - edge.Ay) * dy)) / size, 0, 1);
            double nearX = edge.Ax + (t * dx) - point.X, nearY = edge.Ay + (t * dy) - point.Y;
            var distance = (nearX * nearX) + (nearY * nearY);
            if (distance < best)
            {
                best = distance;
                factor = edge.FactorA + ((edge.FactorB - edge.FactorA) * t);
            }
        }

        return Math.Sqrt(best) <= reach ? factor : null;
    }

    // New stretches go from the width of the surviving part next to them to the plain width.
    private static double[] Faded(double?[] found, double step, double fade, bool isClosed)
    {
        var count = found.Length;
        var result = new double[count];
        for (var i = 0; i < count; i++)
        {
            if (found[i] is { } known)
            {
                result[i] = known;
                continue;
            }

            result[i] = 1;
            for (var away = 1; away < count && away * step < fade; away++)
            {
                var near = At(i - away) ?? At(i + away);
                if (near is { } factor)
                {
                    result[i] = factor + ((1 - factor) * away * step / fade);
                    break;
                }
            }
        }

        return result;

        double? At(int i) => isClosed ? found[((i % count) + count) % count] : i >= 0 && i < count ? found[i] : null;
    }
}
