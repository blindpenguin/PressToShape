# PressToShape.Core.Mirroring

Project: PressToShape.Core

## AxisChain (record)

`public sealed record AxisChain : IEquatable<AxisChain>`

Source: `src/PressToShape.Core/Mirroring/AxisSplit.cs:15-15`

A run of nodes of one sub-path that lies on one side of an axis.

**Members**

- `public AxisChain(IReadOnlyList<DocumentNode> Nodes, int Side, bool IsClosed, bool StartOnAxis, bool EndOnAxis)` - A run of nodes of one sub-path that lies on one side of an axis.
- `public bool EndOnAxis { get; init; }` - Whether the last node lies on the axis.
- `public bool IsClosed { get; init; }` - Whether the chain is a whole closed sub-path that never touches the axis.
- `public IReadOnlyList<DocumentNode> Nodes { get; init; }` - The nodes in drawing order, at least two. A closed chain does not repeat its first node.
- `public int Side { get; init; }` - 1 on the positive side of the axis, -1 on the negative side.
- `public bool StartOnAxis { get; init; }` - Whether the first node lies on the axis.

## AxisJoin (class)

`public static class AxisJoin`

Source: `src/PressToShape.Core/Mirroring/AxisJoin.cs:10-185`

Joins a path with its reflection into seamless outlines.

**Members**

- `public PathShape? Join(PathShape path, MirrorAxis axis, MirrorSide keep)` - The path joined with its reflection, without rotation, with the id, name, flags, appearance and fill rule of the path. If parts of the path lie on both sides of the axis, only the parts on keep are used; a path on one side only is used whole, whatever the side. Returns null if the path neither touches nor crosses the axis, or lies all along it.
- `public (double Positive, double Negative) Measure(PathShape path, MirrorAxis axis)` - How much of the path lies on each side, if it crosses the axis: the area between the path and the axis for closed sub-paths, the length for open ones. Both are 0 for a path that does not cross.

## AxisSplit (class)

`public static class AxisSplit`

Source: `src/PressToShape.Core/Mirroring/AxisSplit.cs:21-278`

Cuts a sub-path where it crosses or touches an axis. The curves are split exactly (de Casteljau), so nothing is flattened or fitted. Pieces that lie along the axis are dropped.

**Members**

- `public double Tolerance` - How close to the axis a point counts as on it, in document units. A numeric tolerance, not a visible gap.
- `public IReadOnlyList<AxisChain> Split(DocumentSubPath subPath, MirrorAxis axis)` - The chains of the sub-path, in drawing order.

## MirrorAxis (record)

`public readonly record MirrorAxis : IEquatable<MirrorAxis>`

Source: `src/PressToShape.Core/Mirroring/MirrorAxis.cs:6-57`

A mirror axis: a line through a point. At angle 0 it is vertical, and a positive angle turns it clockwise on the screen.

**Members**

- `public MirrorAxis(double x, double y, double angle)` - Creates an axis through the point, at the angle in degrees.
- `public double X { get; }` - The x of a point on the axis.
- `public double Y { get; }` - The y of a point on the axis.
- `public double Angle { get; }` - The angle in degrees.
- `public MirrorAxis Of(MirrorSettings settings, int index)` - The first axis (index 0) or the second one (index 1) of the settings.
- `public double Distance(double x, double y)` - The distance of the point from the axis, positive on the side the normal points to.
- `public (double X, double Y) Reflect(double x, double y)` - The reflection of the point.
- `public (double X, double Y) Project(double x, double y)` - The point of the axis nearest to the point.

## MirrorGeometry (class)

`public static class MirrorGeometry`

Source: `src/PressToShape.Core/Mirroring/MirrorGeometry.cs:18-209`

What a mirror (see PressToShape.Core.Shapes.GroupShape.Mirror) draws: its visible sources with their reflections, joined or copied. Never stored in the document. A mirror is immutable, so its result is remembered for as long as the instance lives, as for PressToShape.Core.Shapes.LiveShapeGeometry: static Core code (hit test, box, export) must reach it.

**Members**

- `public Result Of(GroupShape mirror)` - The result of the mirror. A live source that is too large to compute on the spot is missing, and then nothing is remembered.
- `public Result Complete(GroupShape mirror, CancellationToken cancellationToken = default(CancellationToken))` - Like PressToShape.Core.Mirroring.MirrorGeometry.Of, but large live sources are computed first. For Expand and the export.
- `public Shape? ShapeAt(GroupShape mirror, double x, double y)` - The topmost shape of the result at the point, or null.
- `public Bounds? BoundsOf(ImmutableArray<Shape> sources, MirrorSettings settings)` - The box around the result, or null if it is empty.
- `public bool IsCrossed(ImmutableArray<Shape> sources, MirrorAxis axis)` - Whether a source has parts on both sides of the axis, so joining would cut it.
- `public MirrorSide LargerSide(ImmutableArray<Shape> sources, MirrorAxis axis)` - The side of the axis with more of the sources that cross it (area, or length for open paths). If none crosses it, the side with more of the sources. Positive if neither side has more.

### MirrorGeometry.Result (record)

`public sealed record MirrorGeometry.Result : IEquatable<Result>`

Source: `src/PressToShape.Core/Mirroring/MirrorGeometry.cs:208-208`

The result of a mirror.

**Members**

- `public Result(ImmutableArray<Shape> Shapes, bool IsReady)` - The result of a mirror.
- `public bool IsReady { get; init; }` - Whether every live source had its result.
- `public ImmutableArray<Shape> Shapes { get; init; }` - The shapes in drawing order. They keep the ids of the sources and do not include the opacity of the mirror.

## MirrorSettings (record)

`public sealed record MirrorSettings : IEquatable<MirrorSettings>`

Source: `src/PressToShape.Core/Mirroring/MirrorSettings.cs:16-72`

The settings of a mirror. Immutable, every value is checked.

**Members**

- `public double X { get; init; }` - The x of the point of the first axis, where the second axis crosses it.
- `public double Y { get; init; }` - The y of that point.
- `public double Angle { get; init; }` - The angle of the first axis in degrees: 0 is vertical, positive turns clockwise. Stored from 0 to below 360.
- `public bool SecondAxis { get; init; }` - Whether there is a second axis, at 90 degrees to the first.
- `public bool JoinHalves { get; init; }` - Whether each shape is joined with its reflection. Without it the reflection is a copy.
- `public MirrorSide Keep1 { get; init; }` - The side of the first axis that stays when a shape crosses it.
- `public MirrorSide Keep2 { get; init; }` - The side of the second axis that stays when a shape crosses it.

**Relationships**

- Injected into `PressToShape.App.Tests.MirrorFixture`

## MirrorSide (enum)

`public enum MirrorSide`

Source: `src/PressToShape.Core/Mirroring/MirrorSettings.cs:6-13`

A side of a mirror axis. The positive side is the one the normal of the axis points to (see PressToShape.Core.Mirroring.MirrorAxis).

**Members**

- `public Positive` - The side the normal points to: right of a vertical axis.
- `public Negative` - The other side.

## MirrorTransforms (class)

`public static class MirrorTransforms`

Source: `src/PressToShape.Core/Mirroring/MirrorTransforms.cs:10-101`

Move, turn, resize and flip a whole mirror: its sources and its axes change together, so it looks the same apart from the transform.

**Members**

- `public GroupShape Moved(GroupShape mirror, double dx, double dy)` - The mirror moved by the distance.
- `public GroupShape Turned(GroupShape mirror, double pivotX, double pivotY, double degrees)` - The mirror turned around the point by the angle in degrees, clockwise on the screen.
- `public GroupShape Scaled(GroupShape mirror, double factor)` - The mirror made larger or smaller around the center of its box.
- `public GroupShape Scaled(GroupShape mirror, double pivotX, double pivotY, double factor)` - The mirror made larger or smaller around the point. Strokes are not scaled, as in every resize.
- `public GroupShape Flipped(GroupShape mirror, double lineX)` - The mirror flipped left to right on the vertical line at lineX.

## ShapeReflection (class)

`public static class ShapeReflection`

Source: `src/PressToShape.Core/Mirroring/ShapeReflection.cs:8-48`

Reflects one shape across an axis at any angle.

**Members**

- `public Shape Reflect(Shape shape, MirrorAxis axis)` - The reflection of the shape. The shape is mirrored in its own frame (see PressToShape.Core.Shapes.ShapeMirroring), and its center and rotation follow the reflection. A text is not mirrored, so it stays readable: its box takes the reflected place and its rotation is reflected and kept upright. A mask group is reflected as a whole, each shape in it by these rules.
