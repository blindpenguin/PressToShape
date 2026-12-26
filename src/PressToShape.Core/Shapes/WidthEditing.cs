using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace PressToShape.Core.Shapes;

/// <summary>
/// Changes the width points of one sub-path of a <see cref="PathShape"/>. A point is addressed by the sub-path and its index there.
/// The nodes stay as they are. Every result is a new path, or the same instance when nothing changes.
/// </summary>
public static class WidthEditing
{
    /// <summary>Adds a point, or sets the factor of the point already at that position. Returns the path and the index of the point.</summary>
    /// <param name="factor">Clamped to 0 to <see cref="WidthPoint.MaxFactor"/>.</param>
    /// <exception cref="ArgumentException">The position is off the line, or the sub-path is full.</exception>
    public static (PathShape Path, int Index) Add(PathShape path, int subPath, double position, double factor)
    {
        ArgumentNullException.ThrowIfNull(path);
        var line = path.SubPaths[subPath];
        var at = Normalized(line, position);
        var points = line.Widths.Where(point => point.Position != at).Append(new WidthPoint(at, Clamped(factor))).OrderBy(point => point.Position).ToImmutableArray();
        return (With(path, subPath, points), points.Count(point => point.Position < at));
    }

    /// <summary>Gives a point another factor, clamped to 0 to <see cref="WidthPoint.MaxFactor"/>.</summary>
    public static PathShape SetFactor(PathShape path, int subPath, int index, double factor)
    {
        ArgumentNullException.ThrowIfNull(path);
        var points = path.SubPaths[subPath].Widths;
        var point = new WidthPoint(points[index].Position, Clamped(factor));
        return point == points[index] ? path : With(path, subPath, points.SetItem(index, point));
    }

    /// <summary>
    /// Moves a point along its line. It may pass other points, but it stops short of landing on one. Returns the path and the new index.
    /// </summary>
    public static (PathShape Path, int Index) Move(PathShape path, int subPath, int index, double position)
    {
        ArgumentNullException.ThrowIfNull(path);
        var line = path.SubPaths[subPath];
        var points = line.Widths;
        var at = Normalized(line, position);
        if (at == points[index].Position || points.Where((_, i) => i != index).Any(point => point.Position == at))
        {
            return (path, index);
        }

        var moved = new WidthPoint(at, points[index].Factor);
        var result = points.RemoveAt(index).Add(moved).Sort((a, b) => a.Position.CompareTo(b.Position));
        return (With(path, subPath, result), result.IndexOf(moved));
    }

    /// <summary>Removes a point.</summary>
    public static PathShape Delete(PathShape path, int subPath, int index)
    {
        ArgumentNullException.ThrowIfNull(path);
        return With(path, subPath, path.SubPaths[subPath].Widths.RemoveAt(index));
    }

    /// <summary>Removes every point, which gives an even stroke.</summary>
    public static PathShape Clear(PathShape path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return path.SubPaths.All(line => line.Widths.IsEmpty)
            ? path
            : path with { SubPaths = [.. path.SubPaths.Select(line => line with { Widths = [] })] };
    }

    /// <summary>The path with the given points on each sub-path, in the order of the sub-paths.</summary>
    internal static PathShape Replaced(PathShape path, IReadOnlyList<ImmutableArray<WidthPoint>> widths) =>
        path with { SubPaths = [.. path.SubPaths.Select((line, i) => line with { Widths = widths[i] })] };

    private static PathShape With(PathShape path, int subPath, ImmutableArray<WidthPoint> points) =>
        path with { SubPaths = path.SubPaths.SetItem(subPath, path.SubPaths[subPath] with { Widths = points }) };

    // On the line; the end of a closed line is its start.
    private static double Normalized(SubPath line, double position)
    {
        var clamped = Math.Clamp(Guard.Finite(position, nameof(position)), 0, line.SegmentCount);
        return line.IsClosed && clamped >= line.SegmentCount ? 0 : clamped;
    }

    private static double Clamped(double factor) => Math.Clamp(Guard.Finite(factor, nameof(factor)), 0, WidthPoint.MaxFactor);
}
