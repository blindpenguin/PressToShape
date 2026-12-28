# PressToShape.Core.Geometry

Project: PressToShape.Core

## ArcLengths (class)

`public sealed class ArcLengths`

Source: `src/PressToShape.Core/Geometry/ArcLengths.cs:10-109`

Converts between a length along the segments of a sub-path and a position on them: the segment index plus the share of that segment's length.

**Members**

- `public ArcLengths(IReadOnlyList<Cubic> segments)` - _(no documentation)_
- `public int SegmentCount { get; }` - _(no documentation)_
- `public double Total { get; }` - _(no documentation)_
- `public double LengthAt(double position)` - The length from the start to the position. Positions beyond an end count as that end.
- `public double PositionAt(double length)` - The position at the length. The inverse of PressToShape.Core.Geometry.ArcLengths.LengthAt.
- `public double ParameterAt(int segment, double share)` - The curve parameter of the point that lies the given share of the segment's length along it.
- `public double ShareAt(int segment, double t)` - The share of the segment's length that lies before the curve parameter. The inverse of PressToShape.Core.Geometry.ArcLengths.ParameterAt.

## Bezier (class)

`public static class Bezier`

Source: `src/PressToShape.Core/Geometry/Bezier.cs:7-192`

The curve math for cubic bezier segments. Bounds, hit tests, display, export and point insertion all use it.

**Members**

- `public (double X, double Y) Point(Cubic curve, double t)` - The point of the curve at t, from 0 (start) to 1 (end).
- `public (Cubic Left, Cubic Right) Split(Cubic curve, double t)` - Splits the curve at t into two curves that together draw the same shape (de Casteljau).
- `public Bounds ExtremaBounds(Cubic curve)` - The tightest box around the curve itself. Handle points that lie off the curve do not count, but the extremes between the end points do.
- `public IReadOnlyList<(double X, double Y)> Flatten(Cubic curve, double tolerance)` - Approximates the curve with a polyline whose points are at most about tolerance away from the curve. The result starts with the start point and ends with the end point.
- `public double NearestParameter(Cubic curve, double x, double y)` - The parameter of the point of the curve that is closest to the given point.

## Bounds (record)

`public readonly record Bounds : IEquatable<Bounds>`

Source: `src/PressToShape.Core/Geometry/Bounds.cs:8-8`

An axis-aligned rectangle in document units. Origin is the artboard's top-left corner, y grows downward.

**Members**

- `public Bounds(double X, double Y, double Width, double Height)` - An axis-aligned rectangle in document units. Origin is the artboard's top-left corner, y grows downward.
- `public double Height { get; init; }` - Height, not negative.
- `public double Width { get; init; }` - Width, not negative.
- `public double X { get; init; }` - Left edge.
- `public double Y { get; init; }` - Top edge.

**Relationships**

- Injected into `PressToShape.App.Workspace.PathPointTargets.NearSegment`
- Injected into `PressToShape.App.Workspace.SmartBox`
- Injected into `PressToShape.App.Workspace.SmartSize`
- Injected into `PressToShape.Core.IO.Svg.SvgImportResult`

## Cubic (record)

`public readonly record Cubic : IEquatable<Cubic>`

Source: `src/PressToShape.Core/Geometry/Cubic.cs:8-8`

A cubic bezier segment in document units: from P0 to P3, shaped by two handle points. A line is a cubic whose handle points lie on its end points.

**Members**

- `public Cubic((double X, double Y) P0, (double X, double Y) P1, (double X, double Y) P2, (double X, double Y) P3)` - A cubic bezier segment in document units: from P0 to P3, shaped by two handle points. A line is a cubic whose handle points lie on its end points.
- `public (double X, double Y) P0 { get; init; }` - Start point.
- `public (double X, double Y) P1 { get; init; }` - Handle point of the start.
- `public (double X, double Y) P2 { get; init; }` - Handle point of the end.
- `public (double X, double Y) P3 { get; init; }` - End point.

**Relationships**

- Injected into `PressToShape.App.Workspace.PathPointTargets.NearSegment`

## FlatPoint (record)

`public readonly record FlatPoint : IEquatable<FlatPoint>`

Source: `src/PressToShape.Core/Geometry/FlatPoint.cs:12-12`

A point of a flattened outline together with where it came from: the curve point at T of a segment. The tags let a later step (the boolean operations) find out which pieces of the result are unchanged pieces of an original curve.

**Members**

- `public FlatPoint(double X, double Y, int Operand, int Segment, double T)` - A point of a flattened outline together with where it came from: the curve point at T of a segment. The tags let a later step (the boolean operations) find out which pieces of the result are unchanged pieces of an original curve.
- `public int Operand { get; init; }` - The index of the operand (the shape) the point comes from.
- `public int Segment { get; init; }` - The index of the segment, counted across all sub-paths of the operand.
- `public double T { get; init; }` - The position on the segment, from 0 (its start) to 1 (its end).
- `public double X { get; init; }` - The x position in document units.
- `public double Y { get; init; }` - The y position in document units.

## Flattening (class)

`public static class Flattening`

Source: `src/PressToShape.Core/Geometry/Flattening.cs:7-77`

Turns the cubic segments of a sub-path into a polyline whose points know where on which segment they lie. Deterministic.

**Members**

- `public IReadOnlyList<FlatPoint> Flatten(IReadOnlyList<Cubic> segments, bool isClosed, int operand, int firstSegment, double tolerance)` - The points of one sub-path as a polyline. A straight segment (a cubic whose handle points lie on its end points) gives only its start point. A curve is cut into equal steps of t, as many as keep the curve within tolerance of the polyline. Every segment gives its points from t = 0 up to, but not including, the end, because the end is the start of the next segment. Only the last segment of an open sub-path also gives its end point, so a closed sub-path does not repeat its first point.

## PointMath (class)

`public static class PointMath`

Source: `src/PressToShape.Core/Geometry/PointMath.cs:6-38`

Rotation and distance of points, in one place. Angles are in degrees and turn clockwise on the screen (y points down).

**Members**

- `public (double Sin, double Cos) SinCos(double degrees)` - The sine and cosine of the angle. Exact at multiples of 90 degrees, so quarter turns leave no rounding noise.
- `public (double X, double Y) Rotate(double x, double y, double degrees)` - The point turned around the origin by the angle.
- `public (double X, double Y) Rotate(double x, double y, (double Sin, double Cos) turn)` - The point turned around the origin, with the result of PressToShape.Core.Geometry.PointMath.SinCos, for turning many points by one angle.
- `public double Length(double x, double y)` - The length of the vector.
- `public double Distance(double x1, double y1, double x2, double y2)` - The distance between two points.

## StraightLine (class)

`public static class StraightLine`

Source: `src/PressToShape.Core/Geometry/StraightLine.cs:7-51`

The straight line that a stroke becomes while Shift is on.

**Members**

- `public (double X, double Y) End((double X, double Y) start, (double X, double Y) pen)` - Where the line from the start ends: at the pen, or, within 3 degrees of a multiple of 45 degrees, turned to it with its length kept.
- `public IReadOnlyList<(double X, double Y)> Points((double X, double Y) start, (double X, double Y) end, double spacing)` - Points evenly spaced from the start to the end, both included, no further apart than spacing, so that a tapered end has points to shape.
