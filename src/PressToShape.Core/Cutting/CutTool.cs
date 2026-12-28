using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

/// <summary>What a cut is made with, in document units. Immutable by convention: the lists are not changed.</summary>
public sealed record CutTool
{
    private CutTool(CutType type, IReadOnlyList<IReadOnlyList<(double X, double Y)>> lines, double radius)
    {
        Type = type;
        Lines = lines;
        Radius = radius;
    }

    public CutType Type { get; }

    /// <summary>The trails of the eraser or the lines of the knife. For the scissors each line is one point.</summary>
    public IReadOnlyList<IReadOnlyList<(double X, double Y)>> Lines { get; }

    /// <summary>The radius of the eraser tip, or how far from an outline the scissors still take it. Zero for the knife.</summary>
    public double Radius { get; }

    /// <summary>A round eraser dragged along the trail. A trail of one point is a tap.</summary>
    public static CutTool Erase(IReadOnlyList<(double X, double Y)> trail, double radius)
    {
        ArgumentNullException.ThrowIfNull(trail);
        ArgumentOutOfRangeException.ThrowIfZero(trail.Count, nameof(trail));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        return new CutTool(CutType.Erase, [trail], radius);
    }

    /// <summary>A knife drawn along the line.</summary>
    public static CutTool Slice(IReadOnlyList<(double X, double Y)> line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new CutTool(CutType.Slice, [line], 0);
    }

    /// <summary>A knife drawn freehand, smoothed as a brush stroke is.</summary>
    /// <param name="samples">The recorded positions, at least one.</param>
    /// <param name="smoothing">From 0 to 100 percent.</param>
    /// <param name="pixelSize">One screen pixel in document units.</param>
    public static CutTool SmoothSlice(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize)
    {
        ArgumentNullException.ThrowIfNull(samples);
        var options = new BrushOptions(1, false, false);
        return BrushStrokes.Line(samples, options, smoothing, pixelSize, closeDistance: -1) is { } line
            ? Slice([.. Flattening.Flatten(PathShape.SegmentsOf(line), false, 0, 0, BooleanEngine.Tolerance).Select(point => (point.X, point.Y))])
            : Slice([.. samples.Select(sample => (sample.X, sample.Y))]);
    }

    /// <summary>The scissors at a point.</summary>
    /// <param name="point">Where they were clicked.</param>
    /// <param name="tolerance">How far from an outline the click still counts.</param>
    public static CutTool Break((double X, double Y) point, double tolerance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);
        return new CutTool(CutType.Break, [[point]], tolerance);
    }

    /// <summary>The same tool along other lines, as for the sources of a mirror.</summary>
    internal CutTool With(IReadOnlyList<IReadOnlyList<(double X, double Y)>> lines) => new(Type, lines, Radius);

    internal IEnumerable<(double X, double Y)> Points => Lines.SelectMany(line => line);
}

/// <summary>The type of a cut.</summary>
public enum CutType
{
    /// <summary>Removes what the tip covers.</summary>
    Erase,

    /// <summary>Splits along a line.</summary>
    Slice,

    /// <summary>Breaks one outline at a point.</summary>
    Break,
}
