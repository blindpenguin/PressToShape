using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>
/// Common line shapes, made once as ordinary width points that replace the ones there were. On a closed line the start node counts
/// as both ends.
/// </summary>
public static class WidthPresets
{
    // The nib is at least this wide, along its angle.
    private const double NibThinnest = 0.2;

    private const int SamplesPerSegment = 32;

    public static PathShape Apply(PathShape path, WidthPresetType preset, double nibAngle = 45)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (!Enum.IsDefined(preset))
        {
            throw new ArgumentOutOfRangeException(nameof(preset), preset, "The preset is not defined.");
        }

        Guard.Finite(nibAngle, nameof(nibAngle));
        if (preset == WidthPresetType.Even)
        {
            return WidthEditing.Clear(path);
        }

        // The nib looks at the direction on screen, so the rotation counts.
        var lines = (preset == WidthPresetType.Nib ? path.WithRotationApplied() : path).ToDocumentSubPaths();
        return WidthEditing.Replaced(path, [.. lines.Select(line => Points(line, preset, nibAngle))]);
    }

    private static ImmutableArray<WidthPoint> Points(DocumentSubPath line, WidthPresetType preset, double nibAngle)
    {
        var segments = PathShape.BuildSegments(line.Nodes, line.IsClosed);
        var lengths = new ArcLengths(segments);
        if (lengths.Total <= 0)
        {
            return [];
        }

        if (preset == WidthPresetType.Nib)
        {
            return [.. WidthReduction.Reduce(Nib(segments, lengths, nibAngle), lengths, line.IsClosed)];
        }

        (double Share, double Factor)[] shape = preset switch
        {
            WidthPresetType.TaperBoth => [(0, 0), (0.25, 1), (0.75, 1), (1, 0)],
            WidthPresetType.TaperStart => [(0, 0), (0.25, 1), (1, 1)],
            WidthPresetType.TaperEnd => [(0, 1), (0.75, 1), (1, 0)],
            _ => [(0, 1), (0.5, 2), (1, 1)],
        };
        var result = ImmutableArray.CreateBuilder<WidthPoint>(shape.Length);
        foreach (var (share, factor) in shape)
        {
            // The end of a closed line is its start, which the first entry already gave. A taper there is pointed from both sides.
            if (line.IsClosed && share == 1)
            {
                if (factor == 0 && result[0].Factor != 0)
                {
                    result[0] = new WidthPoint(0, 0);
                }

                continue;
            }

            result.Add(new WidthPoint(lengths.PositionAt(share * lengths.Total), factor));
        }

        return result.ToImmutable();
    }

    // A slanted pen nib: widest across its angle, thinnest along it.
    private static List<(double Length, double Factor)> Nib(IReadOnlyList<Cubic> segments, ArcLengths lengths, double angle)
    {
        var nib = angle * Math.PI / 180;
        var samples = new List<(double Length, double Factor)>();
        for (var i = 0; i < segments.Count; i++)
        {
            for (var k = i == 0 ? 0 : 1; k <= SamplesPerSegment; k++)
            {
                var share = (double)k / SamplesPerSegment;
                var t = lengths.ParameterAt(i, share);
                var before = Bezier.Point(segments[i], Math.Max(0, t - 1e-3));
                var after = Bezier.Point(segments[i], Math.Min(1, t + 1e-3));
                var direction = Math.Atan2(after.Y - before.Y, after.X - before.X);

                // Y points down on screen, so the angle of the nib is taken the other way round.
                var factor = NibThinnest + ((1 - NibThinnest) * Math.Abs(Math.Sin(direction + nib)));
                samples.Add((lengths.LengthAt(i + share), factor));
            }
        }

        return samples;
    }
}
