using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

public static partial class PathExtension
{
    // Where two parts meet, the width of the older one changes over this many stroke widths, the length of a taper.
    private const double JoinWidths = BrushStrokes.TaperWidths;

    /// <summary>
    /// The width factor at which something is joined to the end of the line: the one it has the length of a taper before its end, and
    /// at least half way along.
    /// </summary>
    public static double JoinFactor(DocumentSubPath line, double strokeWidth)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Widths.IsEmpty)
        {
            return 1;
        }

        var lengths = new ArcLengths(PathShape.SegmentsOf(line));
        return FactorAt(line, lengths, JoinStart(lengths, strokeWidth));
    }

    /// <summary>The line with its end ready for more: it keeps its join width up to the end, so a taper is filled.</summary>
    public static DocumentSubPath JoinReady(DocumentSubPath line, double strokeWidth) => RampEnd(line, JoinFactor(line, strokeWidth), strokeWidth);

    /// <summary>The line followed by the new part, which starts at the end of the line.</summary>
    /// <param name="line">A line from <see cref="Trim"/>.</param>
    /// <param name="part">
    /// The new part, starting where the line ends and at its <see cref="JoinFactor"/> (<see cref="BrushOptions.StartFactor"/>).
    /// </param>
    /// <param name="strokeWidth">The stroke width of the line.</param>
    public static DocumentSubPath Combine(DocumentSubPath line, DocumentSubPath part, double strokeWidth)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(part);
        return Append(JoinReady(line, strokeWidth), part);
    }

    /// <summary>The line closed: its last node, which lies at or near the first, becomes the first.</summary>
    public static DocumentSubPath Close(DocumentSubPath line, double strokeWidth)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Nodes.Count < 3)
        {
            return line;
        }

        var factor = JoinFactor(line, strokeWidth);
        var evened = Reversed(RampEnd(Reversed(RampEnd(line, factor, strokeWidth)), factor, strokeWidth));
        var (first, last) = (evened.Nodes[0], evened.Nodes[^1]);
        var (dx, dy) = (first.X - last.X, first.Y - last.Y);
        var nodes = evened.Nodes.Take(evened.Nodes.Count - 1).ToList();
        nodes[0] = new DocumentNode(first.X, first.Y, last.InX + dx, last.InY + dy, first.OutX, first.OutY);
        var count = nodes.Count;
        return new DocumentSubPath(nodes, isClosed: true) { Widths = [.. evened.Widths.Where(point => point.Position < count)] };
    }

    /// <summary>The line followed by another line, which starts or ends near the end of the line.</summary>
    /// <param name="line">The line that is being carried on.</param>
    /// <param name="other">The line that is taken up.</param>
    /// <param name="otherAtStart">Whether the other line is met at its start, not its end.</param>
    /// <param name="widthScale">The stroke width of the other line as a share of that of the line.</param>
    /// <param name="strokeWidth">The stroke width of the line.</param>
    public static DocumentSubPath Join(DocumentSubPath line, DocumentSubPath other, bool otherAtStart, double widthScale, double strokeWidth)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(other);
        var turned = otherAtStart ? other : Reversed(other);
        var scale = double.IsFinite(widthScale) && widthScale > 0 ? widthScale : 1;
        var widths = turned.Widths.Select(point => new WidthPoint(point.Position, Math.Min(point.Factor * scale, WidthPoint.MaxFactor))).ToList();
        if (widths.Count == 0 && Math.Abs(scale - 1) > WidthReduction.Tolerance)
        {
            var whole = Math.Min(scale, WidthPoint.MaxFactor);
            widths = [new WidthPoint(0, whole), new WidthPoint(turned.Nodes.Count - 1, whole)];
        }

        turned = new DocumentSubPath(turned.Nodes) { Widths = [.. widths] };
        var factor = JoinFactor(line, strokeWidth);
        return Append(RampEnd(line, factor, strokeWidth), Reversed(RampEnd(Reversed(turned), factor, strokeWidth)));
    }

    // The nodes of both, with one node where they meet: at the end of the first, with its arriving and the second's leaving handle.
    private static DocumentSubPath Append(DocumentSubPath line, DocumentSubPath part)
    {
        var (end, start) = (line.Nodes[^1], part.Nodes[0]);
        var (dx, dy) = (end.X - start.X, end.Y - start.Y);
        var nodes = line.Nodes.Take(line.Nodes.Count - 1).ToList();
        nodes.Add(new DocumentNode(end.X, end.Y, end.InX, end.InY, start.OutX + dx, start.OutY + dy));
        nodes.AddRange(part.Nodes.Skip(1));

        var offset = line.Nodes.Count - 1;
        var widths = new List<WidthPoint>();
        if (!line.Widths.IsEmpty || !part.Widths.IsEmpty)
        {
            widths.AddRange(line.Widths.IsEmpty ? [new WidthPoint(0, 1), new WidthPoint(offset, 1)] : line.Widths);
            widths.AddRange(part.Widths.IsEmpty
                ? [new WidthPoint(offset, 1), new WidthPoint(nodes.Count - 1, 1)]
                : part.Widths.Select(point => new WidthPoint(point.Position + offset, point.Factor)));
        }

        return Limited(new DocumentSubPath(nodes), Ordered(widths));
    }

    // The end of the line with its width changing to the factor over the length of a taper.
    private static DocumentSubPath RampEnd(DocumentSubPath line, double factor, double strokeWidth)
    {
        if (line.Widths.IsEmpty && Math.Abs(factor - 1) <= WidthReduction.Tolerance)
        {
            return line;
        }

        var lengths = new ArcLengths(PathShape.SegmentsOf(line));
        var from = JoinStart(lengths, strokeWidth);
        var count = line.Nodes.Count - 1;
        var widths = line.Widths.Where(point => point.Position < from).ToList();
        widths.Add(new WidthPoint(from, FactorAt(line, lengths, from)));
        widths.Add(new WidthPoint(count, factor));
        return new DocumentSubPath(line.Nodes) { Widths = [.. Ordered(widths)] };
    }

    private static double JoinStart(ArcLengths lengths, double strokeWidth) =>
        lengths.PositionAt(Math.Max(lengths.Total - (JoinWidths * strokeWidth), lengths.Total / 2));

    // The line with its width points, fewer when there are more than a sub-path may have.
    internal static DocumentSubPath Limited(DocumentSubPath line, List<WidthPoint> widths)
    {
        if (widths.Count > WidthPoint.MaxPerSubPath)
        {
            var lengths = new ArcLengths(PathShape.SegmentsOf(line));
            widths = [.. WidthReduction.Reduce([.. widths.Select(point => (lengths.LengthAt(point.Position), point.Factor))], lengths, isClosed: false)];
        }

        return new DocumentSubPath(line.Nodes) { Widths = [.. widths] };
    }
}
