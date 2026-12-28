using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

// Rectangles, ellipses and everything that becomes a path.
internal sealed partial class SvgReading
{
    // The handle length of a quarter circle as one cubic curve, in radii.
    private const double QuarterHandle = 0.5522847498307936;

    private Shape? Rectangle(XElement element, SvgScope scope)
    {
        var x = Length(element, "x", scope.ViewWidth);
        var y = Length(element, "y", scope.ViewHeight);
        var width = Length(element, "width", scope.ViewWidth);
        var height = Length(element, "height", scope.ViewHeight);
        if (width <= 0 || height <= 0)
        {
            return null;
        }

        var (rx, ry) = Radii(element, scope);
        rx = Math.Min(rx, width / 2);
        ry = Math.Min(ry, height / 2);
        var local = new Bounds(x, y, width, height);
        var matrix = scope.Matrix;
        var cornerX = rx * matrix.ScaleX;
        var cornerY = ry * matrix.ScaleY;

        // Our corners are round. Others are kept exactly, as a path.
        if (rx > 0 && ry > 0 && Math.Abs(cornerX - cornerY) > 1e-3)
        {
            return Outlined([RoundedOutline(local, rx, ry)], local, element, scope);
        }

        NoteSlant(matrix);
        var box = Placed(local, matrix);
        var shape = new RectangleShape
        {
            X = box.X,
            Y = box.Y,
            Width = box.Width,
            Height = box.Height,
            Rotation = matrix.Angle,
            Radii = rx > 0 && ry > 0 ? CornerRadii.Uniform(cornerX) : CornerRadii.Zero,
        };
        return Count(shape with { Appearance = Appearance(scope, local, shape) });
    }

    private static (double X, double Y) Radii(XElement element, SvgScope scope)
    {
        var rx = SvgLength.Parse(Value(element, "rx"), scope.ViewWidth);
        var ry = SvgLength.Parse(Value(element, "ry"), scope.ViewHeight);
        return (Math.Max(0, rx ?? ry ?? 0), Math.Max(0, ry ?? rx ?? 0));
    }

    private EllipseShape? Ellipse(XElement element, SvgScope scope)
    {
        var circle = element.Name.LocalName == "circle";
        var cx = Length(element, "cx", scope.ViewWidth);
        var cy = Length(element, "cy", scope.ViewHeight);
        var diagonal = Diagonal(scope);
        var (rx, ry) = circle ? (Length(element, "r", diagonal), Length(element, "r", diagonal)) : Radii(element, scope);
        if (rx <= 0 || ry <= 0)
        {
            return null;
        }

        var local = new Bounds(cx - rx, cy - ry, 2 * rx, 2 * ry);
        NoteSlant(scope.Matrix);
        var box = Placed(local, scope.Matrix);
        var shape = new EllipseShape { X = box.X, Y = box.Y, Width = box.Width, Height = box.Height, Rotation = scope.Matrix.Angle };
        return Count(shape with { Appearance = Appearance(scope, local, shape) });
    }

    // Where a box ends up, without its turn: the center moves with the transform, the sides keep their lengths after it.
    private static Bounds Placed(Bounds local, SvgMatrix matrix)
    {
        var (x, y) = matrix.Apply((local.X + local.Width / 2, local.Y + local.Height / 2));
        var width = local.Width * matrix.ScaleX;
        var height = local.Height * matrix.ScaleY;
        return new Bounds(x - width / 2, y - height / 2, width, height);
    }

    private void NoteSlant(SvgMatrix matrix)
    {
        if (matrix.IsSlanted)
        {
            Note(SvgNoteType.Slant);
        }
    }

    private static double Diagonal(SvgScope scope) =>
        Math.Sqrt((scope.ViewWidth * scope.ViewWidth + scope.ViewHeight * scope.ViewHeight) / 2);

    private PathShape? Path(XElement element, SvgScope scope)
    {
        var outlines = Outlines(element, scope);
        if (outlines.Count == 0)
        {
            return null;
        }

        return Outlined(outlines, LocalBox(outlines), element, scope);
    }

    // The outlines of a line, polyline, polygon or path, in the units of the element.
    private static List<SvgOutline> Outlines(XElement element, SvgScope scope)
    {
        switch (element.Name.LocalName)
        {
            case "line":
                var line = new SvgOutline();
                line.Nodes.Add(new SvgNode(Length(element, "x1", scope.ViewWidth), Length(element, "y1", scope.ViewHeight)));
                line.Nodes.Add(new SvgNode(Length(element, "x2", scope.ViewWidth), Length(element, "y2", scope.ViewHeight)));
                return [line];
            case "polyline" or "polygon":
                var points = new SvgOutline { IsClosed = element.Name.LocalName == "polygon" };
                var scanner = new SvgScanner(Value(element, "points") ?? string.Empty);
                Span<double> pair = stackalloc double[2];
                while (points.Nodes.Count <= SvgImport.MaxNodes && scanner.TryNumbers(pair))
                {
                    points.Nodes.Add(new SvgNode(pair[0], pair[1]));
                }

                return points.Nodes.Count >= 2 ? [points] : [];
            default:
                return SvgPathData.Parse(Value(element, "d") ?? string.Empty);
        }
    }

    private static Bounds LocalBox(List<SvgOutline> outlines) => PathShape.Create(SubPaths(outlines, SvgMatrix.Identity)).Bounds;

    private static List<DocumentSubPath> SubPaths(IEnumerable<SvgOutline> outlines, SvgMatrix matrix) =>
    [
        .. outlines.Select(outline => new DocumentSubPath(
            [.. outline.Nodes.Select(node => Node(node, matrix))],
            outline.IsClosed)),
    ];

    private static DocumentNode Node(SvgNode node, SvgMatrix matrix)
    {
        var (x, y) = matrix.Apply(node.Point);
        (double X, double Y)? into = node.In is { } i ? matrix.Apply(i) : null;
        (double X, double Y)? outward = node.Out is { } o ? matrix.Apply(o) : null;
        var corner = new DocumentNode(x, y, into?.X, into?.Y, outward?.X, outward?.Y);
        var type = NodeTypes.Derive(corner);
        return type == NodeType.Corner ? corner : new DocumentNode(x, y, into?.X, into?.Y, outward?.X, outward?.Y, type);
    }

    private PathShape? Outlined(List<SvgOutline> outlines, Bounds local, XElement element, SvgScope scope)
    {
        if (outlines.Count > PathShape.MaxSubPaths)
        {
            Note(SvgNoteType.ObjectOverLimit);
            return null;
        }

        CountNodes(outlines.Sum(outline => outline.Nodes.Count));
        var rule = scope.Style["fill-rule"] == "evenodd" ? FillRule.EvenOdd : FillRule.NonZero;
        var shape = PathShape.Create(SubPaths(outlines, scope.Matrix), rule);
        return Count(shape with { Appearance = Appearance(scope, local, shape) });
    }

    private static SvgOutline RoundedOutline(Bounds box, double rx, double ry)
    {
        var (left, top, right, bottom) = (box.X, box.Y, box.X + box.Width, box.Y + box.Height);
        var (hx, hy) = (rx * QuarterHandle, ry * QuarterHandle);
        var outline = new SvgOutline { IsClosed = true };
        void Corner((double X, double Y) from, (double X, double Y) first, (double X, double Y) second, (double X, double Y) to)
        {
            outline.Nodes.Add(new SvgNode(from.X, from.Y) { Out = first });
            outline.Nodes.Add(new SvgNode(to.X, to.Y) { In = second });
        }

        Corner((right - rx, top), (right - rx + hx, top), (right, top + ry - hy), (right, top + ry));
        Corner((right, bottom - ry), (right, bottom - ry + hy), (right - rx + hx, bottom), (right - rx, bottom));
        Corner((left + rx, bottom), (left + rx - hx, bottom), (left, bottom - ry + hy), (left, bottom - ry));
        Corner((left, top + ry), (left, top + ry - hy), (left + rx - hx, top), (left + rx, top));
        return outline;
    }
}
