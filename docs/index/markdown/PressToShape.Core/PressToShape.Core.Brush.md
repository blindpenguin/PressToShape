# PressToShape.Core.Brush

Project: PressToShape.Core

## BrushExtendHit (record)

`public readonly record BrushExtendHit : IEquatable<BrushExtendHit>`

Source: `src/PressToShape.Core/Brush/PathExtension.cs:15-15`

Where a stroke takes up an open line.

**Members**

- `public BrushExtendHit(bool AtStart, double Position, bool IsTail, (double X, double Y) Point, (double X, double Y) Direction)` - Where a stroke takes up an open line.
- `public bool AtStart { get; init; }` - Whether it is the start of the line that is carried on, not its end.
- `public (double X, double Y) Direction { get; init; }` - The unit direction of the line there, towards the end that is carried on.
- `public bool IsTail { get; init; }` - Whether the cut lies before the end, so the part behind it is replaced.
- `public (double X, double Y) Point { get; init; }` - The point of the cut.
- `public double Position { get; init; }` - Where the line is cut: the segment index plus the share of its length, counted from the start of the line.

## BrushOptions (record)

`public readonly record BrushOptions : IEquatable<BrushOptions>`

Source: `src/PressToShape.Core/Brush/BrushOptions.cs:11-11`

How a brush stroke is built.

**Members**

- `public BrushOptions(double Width, bool TaperEnds, bool UsePressure, double? StartFactor = null)` - How a brush stroke is built.
- `public double? StartFactor { get; init; }` - For a stroke that carries on a line: the share of the width it starts with, changing to its own over the length of a taper. Its start does not narrow.
- `public bool TaperEnds { get; init; }` - Whether the stroke narrows towards both ends.
- `public bool UsePressure { get; init; }` - Whether reported stylus pressure changes the width.
- `public double Width { get; init; }` - The brush width in document units.

**Relationships**

- Injected into `PressToShape.Core.Brush.BrushPreview`

## BrushPreview (class)

`public sealed class BrushPreview`

Source: `src/PressToShape.Core/Brush/BrushPreview.cs:17-224`

The line shown while a brush stroke is drawn. Positions are added as they arrive. The part that no later position can change is frozen into pieces, and only the end near the pen is worked out again, so a call costs the same however long the stroke is. The finished path is not made from this but by PressToShape.Core.Brush.BrushStrokes.Line.

**Members**

- `public BrushPreview(BrushOptions options, double smoothing, double pixelSize, double closeDistance)` - _(no documentation)_
- `public IReadOnlyList<BrushPreviewPiece> Frozen { get; }` - The finished pieces, in order. The list only grows. A piece starts at the last point of the one before.
- `public BrushPreviewPiece End { get; private set; }` - The rest of the line up to the pen. It has no points before there is any movement.
- `public int WorkOfLastAdd { get; private set; }` - How many points the last PressToShape.Core.Brush.BrushPreview.Add worked on.
- `public void Add(IReadOnlyList<BrushSample> samples)` - Adds positions, in the order they were recorded.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Brush.BrushOptions`

## BrushPreviewPiece (record)

`public sealed record BrushPreviewPiece : IEquatable<BrushPreviewPiece>`

Source: `src/PressToShape.Core/Brush/BrushPreview.cs:10-10`

A part of the preview of a stroke: a smoothed line, with a width factor at every point when the width changes.

**Members**

- `public BrushPreviewPiece(IReadOnlyList<(double X, double Y)> Points, IReadOnlyList<double>? Widths)` - A part of the preview of a stroke: a smoothed line, with a width factor at every point when the width changes.
- `public IReadOnlyList<(double X, double Y)> Points { get; init; }` - The points of the line, in document units.
- `public IReadOnlyList<double>? Widths { get; init; }` - The share of the brush width at every point, or null when it is the full width everywhere.

**Relationships**

- Injected into `PressToShape.App.Workspace.BrushStrokeState`

## BrushRibbon (class)

`public static class BrushRibbon`

Source: `src/PressToShape.Core/Brush/BrushRibbon.cs:11-93`

The area of a preview line with a changing width as one polygon: along one side, round the end, back along the other side and round the start. It is far less to draw than the outline of a finished path, and is filled with the non-zero rule.

**Members**

- `public IReadOnlyList<(double X, double Y)> Outline(IReadOnlyList<(double X, double Y)> points, IReadOnlyList<double>? factors, double width)` - _(no documentation)_

## BrushSample (record)

`public readonly record BrushSample : IEquatable<BrushSample>`

Source: `src/PressToShape.Core/Brush/BrushSample.cs:7-7`

One recorded pointer position of a brush stroke, in document units.

**Members**

- `public BrushSample(double X, double Y, double? Pressure = null)` - One recorded pointer position of a brush stroke, in document units.
- `public double? Pressure { get; init; }` - The stylus pressure from 0 to 1, or null when the device reports none.
- `public double X { get; init; }` - The x position.
- `public double Y { get; init; }` - The y position.

## BrushStrokes (class)

`public partial static class BrushStrokes`

Source: `src/PressToShape.Core/Brush/BrushStrokes.cs:13-187`

Turns the recorded positions of a brush stroke into path data. pixelSize is the size of one screen pixel in document units, so smoothing and accuracy look the same at any zoom. No movement makes these methods throw.

**Members**

- `internal double SmoothingWindow` - The smoothing window at 100 % smoothing, in screen pixels.
- `internal double Spacing` - The distance between the points that are fitted, in screen pixels.
- `internal double MinimumStep` - Positions closer than this to the one before do not count, in screen pixels.
- `internal double CornerReach` - A sharp turn is judged at least over this distance to each side, in screen pixels.
- `internal double TaperWidths` - Each tapered end is this many brush widths long, but at most half the stroke.
- `public DocumentSubPath? Line(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize, double closeDistance)` - The line along the movement, or null when there is no movement. It is closed when it ends within closeDistance of its start and was more than twice that far away from it in between, unless its ends are tapered. Pressure and taper become width points.
- `public DocumentSubPath? LinePreview(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize, double closeDistance)` - The smoothed movement as straight pieces, or null when there is no movement: what PressToShape.Core.Brush.BrushStrokes.Line is fitted to, for showing a stroke that is still being drawn. Curves fitted anew after every move would shift parts that are already drawn.
- `public DocumentSubPath Dot(double x, double y, double radius)` - A round dot, for a click.
- `internal double Factor(BrushSample sample, BrushOptions options, double length, double total, double taper)` - _(no documentation)_

## CubicFitter (class)

`internal static class CubicFitter`

Source: `src/PressToShape.Core/Brush/CubicFitter.cs:13-254`

Fits cubic beziers to a polyline: least squares, and a split at the worst point while the error is too large (P. J. Schneider, "An Algorithm for Automatically Fitting Digitized Curves", Graphics Gems, 1990).

**Members**

- `public DocumentSubPath Fit(IReadOnlyList<(double X, double Y)> points, IReadOnlyList<int> corners, bool closed, double tolerance)` - The path through the points, at most about tolerance away from them. Corner points become corner nodes, every other joint a smooth node. Needs at least two points, and three for a closed path.

## PathExtension (class)

`public partial static class PathExtension`

Source: `src/PressToShape.Core/Brush/PathExtension.Combine.cs:9-142`

Carries on an open line with a brush stroke: finds the end a stroke starts at, cuts the line there and puts the pieces together. The lines are sub-paths as they stand on the screen, so a rotated path has its rotation applied first.

**Members**

- `public double JoinFactor(DocumentSubPath line, double strokeWidth)` - The width factor at which something is joined to the end of the line: the one it has the length of a taper before its end, and at least half way along.
- `public bool IsSimpleOpen(PathShape path)` - Whether the path is one open line, which a stroke can carry on.
- `public DocumentSubPath JoinReady(DocumentSubPath line, double strokeWidth)` - The line with its end ready for more: it keeps its join width up to the end, so a taper is filled.
- `public BrushExtendHit? Find(DocumentSubPath line, double x, double y, double endReach, double grab, double backReach)` - The end of the line within endReach of the point, or else the place within grab of the line that is at most backReach of its length before an end. Null when there is neither.
- `public DocumentSubPath Combine(DocumentSubPath line, DocumentSubPath part, double strokeWidth)` - The line followed by the new part, which starts at the end of the line.
- `public DocumentSubPath Close(DocumentSubPath line, double strokeWidth)` - The line closed: its last node, which lies at or near the first, becomes the first.
- `public DocumentSubPath Join(DocumentSubPath line, DocumentSubPath other, bool otherAtStart, double widthScale, double strokeWidth)` - The line followed by another line, which starts or ends near the end of the line.
- `public DocumentSubPath Trim(DocumentSubPath line, BrushExtendHit hit)` - The line turned so that the end being carried on is its last node, and cut at the hit.
- `internal double FactorAt(DocumentSubPath line, ArcLengths lengths, double position)` - _(no documentation)_
- `internal DocumentSubPath Limited(DocumentSubPath line, List<WidthPoint> widths)` - _(no documentation)_
- `internal DocumentSubPath Reversed(DocumentSubPath line)` - _(no documentation)_

## StrokeSmoothing (class)

`internal static class StrokeSmoothing`

Source: `src/PressToShape.Core/Brush/StrokeSmoothing.cs:8-218`

Cleans up a recorded movement: even spacing, sharp turns found, and the shake between them averaged away.

**Members**

- `public double CornerAngle` - A change of direction of more than this many degrees is a corner that stays sharp.
- `public int MaxPoints` - The most points a resampled stroke has.
- `public List<BrushSample> Distinct(IReadOnlyList<BrushSample> samples, double minimum)` - The samples without non-finite positions and without points closer than minimum to the one before. The last position is kept.
- `public double Length(IReadOnlyList<BrushSample> samples)` - The length of the polyline through the samples.
- `public List<BrushSample> Resample(IReadOnlyList<BrushSample> samples, double spacing, bool closed = false)` - Points at equal distances along the polyline, at most about spacing apart, with the pressure interpolated. The first and the last sample are kept. A closed polyline does not repeat its first point.
- `public List<int> Corners(IReadOnlyList<BrushSample> points, int reach, bool closed)` - The indexes, ascending, of the points where the direction turns by more than PressToShape.Core.Brush.StrokeSmoothing.CornerAngle, judged over reach points to each side. The ends of an open polyline are not reported.
- `public List<BrushSample> Smooth(IReadOnlyList<BrushSample> points, IReadOnlyList<int> corners, int half, bool closed)` - Averages every point with its neighbors up to half points away, weighted less the further they are. Corners and the ends of an open polyline stay where they are, and the average does not reach across them.
- `public double Distance(BrushSample a, BrushSample b)` - _(no documentation)_
