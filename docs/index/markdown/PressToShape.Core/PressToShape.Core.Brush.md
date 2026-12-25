# PressToShape.Core.Brush

Project: PressToShape.Core

## BrushOptions (record)

`public readonly record BrushOptions : IEquatable<BrushOptions>`

Source: `src/PressToShape.Core/Brush/BrushOptions.cs:7-7`

How a filled brush stroke is built.

**Members**

- `public BrushOptions(double Width, bool TaperEnds, bool UsePressure)` - How a filled brush stroke is built.
- `public bool TaperEnds { get; init; }` - Whether the stroke narrows towards both ends.
- `public bool UsePressure { get; init; }` - Whether reported stylus pressure changes the width.
- `public double Width { get; init; }` - The brush width in document units.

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

Source: `src/PressToShape.Core/Brush/BrushStrokes.Filled.cs:10-200`

Turns the recorded positions of a brush stroke into path data. pixelSize is the size of one screen pixel in document units, so smoothing and accuracy look the same at any zoom. No movement makes these methods throw.

**Members**

- `public DocumentSubPath? Line(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize, double closeDistance)` - The line along the movement, or null when there is no movement. It is closed when it ends within closeDistance of its start and was more than twice that far away from it in between.
- `public IReadOnlyList<DocumentSubPath> Filled(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize)` - The outline of everything the brush covered, as closed sub-paths that are filled with the non-zero rule, so loops stay open and crossings are filled. A movement that goes nowhere gives a round dot. Empty when there is no position.
- `public DocumentSubPath? LinePreview(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize, double closeDistance)` - The smoothed movement as straight pieces, or null when there is no movement: what PressToShape.Core.Brush.BrushStrokes.Line is fitted to, for showing a stroke that is still being drawn. Curves fitted anew after every move would shift parts that are already drawn.
- `public IReadOnlyList<IReadOnlyList<(double X, double Y)>> Pieces(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize)` - The convex pieces that together cover the stroke, all wound the same way, without the merging and fitting of PressToShape.Core.Brush.BrushStrokes.Filled. Drawn with the non-zero rule they show the stroke while it is being made.

## CubicFitter (class)

`internal static class CubicFitter`

Source: `src/PressToShape.Core/Brush/CubicFitter.cs:13-254`

Fits cubic beziers to a polyline: least squares, and a split at the worst point while the error is too large (P. J. Schneider, "An Algorithm for Automatically Fitting Digitized Curves", Graphics Gems, 1990).

**Members**

- `public DocumentSubPath Fit(IReadOnlyList<(double X, double Y)> points, IReadOnlyList<int> corners, bool closed, double tolerance)` - The path through the points, at most about tolerance away from them. Corner points become corner nodes, every other joint a smooth node. Needs at least two points, and three for a closed path.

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
