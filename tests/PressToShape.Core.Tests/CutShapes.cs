using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Tests;

// Shapes and measures shared by the cutting tests.
internal static class CutShapes
{
    public static readonly Color Black = new(0, 0, 0, 255);
    public static readonly Color Red = new(255, 0, 0, 255);

    public static Appearance Filled => Appearance.Default with { Fill = Red, Stroke = Black, StrokeWidth = 2 };

    public static Appearance Outlined => Appearance.Default with { Fill = null, Stroke = Black, StrokeWidth = 2 };

    public static DocumentSubPath Line(bool closed, params (double X, double Y)[] points) =>
        new([.. points.Select(point => new DocumentNode(point.X, point.Y))], closed);

    public static DocumentSubPath Square(double x, double y, double size) =>
        Line(true, (x, y), (x + size, y), (x + size, y + size), (x, y + size));

    public static PathShape Path(Appearance appearance, params DocumentSubPath[] subPaths) =>
        PathShape.Create(subPaths) with { Appearance = appearance };

    public static double Area(IReadOnlyList<DocumentSubPath> subPaths) =>
        BooleanEngine.Area(new Outline(subPaths, FillRule.NonZero));

    public static double Length(DocumentSubPath subPath) => new ArcLengths(PathShape.SegmentsOf(subPath)).Total;
}
