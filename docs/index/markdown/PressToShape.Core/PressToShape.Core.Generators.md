# PressToShape.Core.Generators

Project: PressToShape.Core

## ColorModeType (enum)

`public enum ColorModeType`

Source: `src/PressToShape.Core/Generators/GeneratorTypes.cs:41-46`

How a copy gets its color from the color list.

**Members**

- `public Random` - _(no documentation)_
- `public InOrder` - _(no documentation)_
- `public Gradient` - _(no documentation)_

## ColorTargetType (enum)

`public enum ColorTargetType`

Source: `src/PressToShape.Core/Generators/GeneratorTypes.cs:33-38`

What the color list of a generator replaces.

**Members**

- `public Fill` - _(no documentation)_
- `public Stroke` - _(no documentation)_
- `public Both` - _(no documentation)_

## GeneratorColors (class)

`internal static class GeneratorColors`

Source: `src/PressToShape.Core/Generators/GeneratorColors.cs:7-41`

Which color of the color list of a generator a copy gets.

**Members**

- `public Color? For(GeneratorSettings settings, int copy, double progress, double random)` - The color of a copy, or null if the list is empty.

## GeneratorCopies (class)

`public static class GeneratorCopies`

Source: `src/PressToShape.Core/Generators/GeneratorCopies.cs:18-359`

The copies of a generator as plain shapes. A generator is immutable, so its copies never change and are remembered for as long as the instance lives. The memo is static state for the same reason as in PressToShape.Core.Shapes.LiveShapeGeometry: hit test and export are static code.

**Members**

- `public Result Of(GroupShape generator)` - The shapes of every copy of the generator, in drawing order. They keep the ids of the source shapes and do not include the opacity of the generator. A live source that is too large and has no result yet gives copies without shapes, and nothing is remembered then.
- `public Result Complete(GroupShape generator, CancellationToken cancellationToken = default(CancellationToken))` - Like PressToShape.Core.Generators.GeneratorCopies.Of, but live sources that are too large to compute on the spot are computed first, which can take a while. For Expand and the export, which must not leave anything out.
- `internal void ComputeLive(Shape shape, CancellationToken cancellationToken)` - _(no documentation)_
- `public bool Contains(GroupShape generator, double x, double y)` - Whether the point lies on a copy.
- `public Shape? ShapeAt(GroupShape generator, double x, double y)` - The topmost shape of a copy at the point, or null.
- `public Bounds? BoundsOf(ImmutableArray<Shape> children, GeneratorSettings settings)` - The box around all copies, from the boxes of the sources, or null without a copy.

### GeneratorCopies.EndCopy (record)

`public readonly record GeneratorCopies.EndCopy : IEquatable<EndCopy>`

Source: `src/PressToShape.Core/Generators/GeneratorCopies.cs:345-358`

The first or the last copy, as it is drawn.

**Members**

- `public EndCopy(int Index, double Progress, bool CanStretch, double CenterX, double CenterY, double SourceWidth, double SourceHeight, double SourceRotation, double Scale, double StretchX, double StretchY, double Rotation, double Opacity)` - The first or the last copy, as it is drawn.
- `public int Index { get; init; }` - Its place in PressToShape.Core.Generators.GeneratorCopies.Result.Copies.
- `public double Progress { get; init; }` - Where it stands between the first (0) and the last value (1).
- `public bool CanStretch { get; init; }` - Whether width and height variation apply to it.
- `public double CenterX { get; init; }` - Document x of its center.
- `public double CenterY { get; init; }` - Document y of its center.
- `public double SourceWidth { get; init; }` - Width of its source.
- `public double SourceHeight { get; init; }` - Height of its source.
- `public double SourceRotation { get; init; }` - Rotation of its source in degrees.
- `public double Scale { get; init; }` - Factor of the size of the source.
- `public double StretchX { get; init; }` - Further factor of the width.
- `public double StretchY { get; init; }` - Further factor of the height.
- `public double Rotation { get; init; }` - Degrees added to the rotation of the source.
- `public double Opacity { get; init; }` - Factor of the opacity of the source, 0 to 1.

### GeneratorCopies.Result (record)

`public sealed record GeneratorCopies.Result : IEquatable<Result>`

Source: `src/PressToShape.Core/Generators/GeneratorCopies.cs:322-329`

The copies of a generator.

**Members**

- `public Result(ImmutableArray<ImmutableArray<Shape>> Copies, bool IsLimited)` - The copies of a generator.
- `public ImmutableArray<ImmutableArray<Shape>> Copies { get; init; }` - The shapes of each copy, in drawing order.
- `public bool IsLimited { get; init; }` - Whether copies were left out because of a limit.
- `public EndCopy? First { get; init; }` - The copy with the first value, or null without a copy.
- `public EndCopy? Last { get; init; }` - The copy with the last value, or null with fewer than two copies.

## GeneratorLayout (class)

`internal static class GeneratorLayout`

Source: `src/PressToShape.Core/Generators/GeneratorLayout.cs:12-173`

Turns the settings of a generator into its copies. A pure function. Positions are first computed in the frame of the layout (around the origin, not turned, not mirrored) and then mirrored, turned and moved to the origin.

**Members**

- `public PlacementResult Place(GeneratorSettings settings, IReadOnlyList<int> sourceShapes)` - The copies for the settings.

## GeneratorLayoutType (enum)

`public enum GeneratorLayoutType`

Source: `src/PressToShape.Core/Generators/GeneratorTypes.cs:4-9`

How a generator places its copies.

**Members**

- `public Grid` - _(no documentation)_
- `public Circle` - _(no documentation)_
- `public Scatter` - _(no documentation)_

## GeneratorLookType (enum)

`public enum GeneratorLookType`

Source: `src/PressToShape.Core/Generators/GeneratorLookType.cs:4-10`

A ready-made variation that one click puts on a generator.

**Members**

- `public FadeOut` - _(no documentation)_
- `public Shrink` - _(no documentation)_
- `public Twist` - _(no documentation)_
- `public Jumble` - _(no documentation)_

## GeneratorLooks (class)

`public static class GeneratorLooks`

Source: `src/PressToShape.Core/Generators/GeneratorLooks.cs:8-111`

The looks of a generator. A look only sets its own values, so several of them combine. Pure functions on the settings.

**Members**

- `public GeneratorSettings Apply(GeneratorSettings settings, GeneratorLookType look)` - The settings with the look on them. Fade out, Shrink and Twist keep the randomness of their property.
- `public bool IsActive(GeneratorSettings settings, GeneratorLookType look)` - Whether the values of the look are unchanged. The position jitter of Jumble only has to be there: it was derived from the spacing at the time, which may have changed since.
- `public GeneratorSettings Remove(GeneratorSettings settings, GeneratorLookType look)` - The settings with the values of the look back at their defaults.
- `public GeneratorSettings Reset(GeneratorSettings settings)` - The settings without any variation, randomness, jitter or flip. Layout and colors stay.

## GeneratorRandom (class)

`internal static class GeneratorRandom`

Source: `src/PressToShape.Core/Generators/GeneratorRandom.cs:8-35`

The random numbers of generators. Not System.Random: a document must look the same on every platform and runtime version. Each number depends only on the seed, the copy and the channel (one per property), so a change of one setting leaves the random values of the other properties as they were.

**Members**

- `public double Value(int seed, int copy, int channel)` - A number from 0 (included) to 1 (excluded).
- `public double Signed(int seed, int copy, int channel)` - A number from -1 (included) to 1 (excluded).

## GeneratorSettings (record)

`public sealed record GeneratorSettings : IEquatable<GeneratorSettings>`

Source: `src/PressToShape.Core/Generators/GeneratorSettings.cs:12-327`

The settings of a generator (see PressToShape.Core.Shapes.GroupShape): where the copies go and how they differ. Lengths are document units, angles degrees, sizes and opacities percent. Every layout keeps its own settings, so switching the layout loses nothing. Immutable and validated: change it with with.

**Members**

- `public int MaxCopies` - The most copies a generator has.
- `public int MaxShapes` - The most shapes a generator draws: copies times the shapes of a source.
- `public int MaxColors` - The most colors of a color list.
- `public double MaxLength` - The largest length setting.
- `public double MaxPercent` - The largest size, width, height or stroke width in percent.
- `public double MaxAngle` - The largest angle setting in either direction.
- `public GeneratorLayoutType Layout { get; init; }` - Where the copies go.
- `public double OriginX { get; init; }` - The center of the layout.
- `public double OriginY { get; init; }` - The center of the layout.
- `public double Angle { get; init; }` - The angle of the layout around its center.
- `public bool Mirrored { get; init; }` - Whether the layout is mirrored left to right.
- `public int Columns { get; init; }` - Columns of the grid.
- `public int Rows { get; init; }` - Rows of the grid.
- `public double SpacingX { get; init; }` - The distance between the centers of two columns.
- `public double SpacingY { get; init; }` - The distance between the centers of two rows.
- `public int CircleCount { get; init; }` - Copies on the circle.
- `public double StartRadius { get; init; }` - The radius at the first copy.
- `public double EndRadius { get; init; }` - The radius at the last copy. Another value than the start radius gives a spiral.
- `public double StartAngle { get; init; }` - The angle of the first copy, clockwise from the right.
- `public double SweepAngle { get; init; }` - The angle the copies spread over. 360 is a full circle.
- `public bool TurnToCenter { get; init; }` - Whether each copy turns with its place on the circle.
- `public int ScatterCount { get; init; }` - Copies of the scatter layout.
- `public ScatterAreaType Area { get; init; }` - The form of the scatter area.
- `public double AreaWidth { get; init; }` - The width of the scatter area.
- `public double AreaHeight { get; init; }` - The height of the scatter area.
- `public SourcePickType SourcePick { get; init; }` - How a copy chooses its source.
- `public ProgressType ProgressBy { get; init; }` - What orders the copies from first to last.
- `public Variation Size { get; init; }` - Size in percent of the source.
- `public Variation Width { get; init; }` - Width in percent, on top of the size.
- `public Variation Height { get; init; }` - Height in percent, on top of the size.
- `public Variation Rotation { get; init; }` - Degrees added to the rotation of the source.
- `public Variation Opacity { get; init; }` - Opacity in percent of the source.
- `public Variation StrokeWidth { get; init; }` - Stroke width in percent of the source.
- `public double PositionJitter { get; init; }` - How far a copy of the grid or the circle may stray from its place in each direction.
- `public double FlipShare { get; init; }` - The share of copies that are mirrored, in percent.
- `public int Seed { get; init; }` - The seed of the random values.
- `public ImmutableArray<Color> Colors { get; init; }` - The color list. Empty means the copies keep the colors of their sources.
- `public ColorTargetType ColorTarget { get; init; }` - What the color list replaces.
- `public ColorModeType ColorMode { get; init; }` - How a copy gets its color.

## GeneratorTransforms (class)

`public static class GeneratorTransforms`

Source: `src/PressToShape.Core/Generators/GeneratorTransforms.cs:13-133`

Move, turn, resize and mirror a whole generator: its sources and the frame of its layout change together, so it looks the same apart from the transform. Strokes are not scaled, as in every resize.

**Members**

- `public GroupShape Moved(GroupShape generator, double dx, double dy)` - The generator moved by the distance.
- `public GroupShape Turned(GroupShape generator, double pivotX, double pivotY, double degrees)` - The generator turned around the point by the angle in degrees, clockwise on the screen.
- `public GroupShape Scaled(GroupShape generator, double factor)` - The generator made larger or smaller around the center of its box. All lengths of the layout scale with it.
- `public GroupShape Mirrored(GroupShape generator, double axisX)` - The generator mirrored left to right on the vertical line at axisX.
- `internal Shape Sized(Shape shape, double pivotX, double pivotY, double factor)` - _(no documentation)_

## Placement (record)

`internal readonly record Placement : IEquatable<Placement>`

Source: `src/PressToShape.Core/Generators/Placement.cs:18-29`

One copy of a generator: which source it shows, where, and how it differs from it.

**Members**

- `public Placement(int SourceIndex, double CenterX, double CenterY, double Scale, double StretchX, double StretchY, double Rotation, double Opacity, double StrokeFactor, bool Flipped, Color? Color)` - One copy of a generator: which source it shows, where, and how it differs from it.
- `public int SourceIndex { get; init; }` - Index of the source among the visible sources.
- `public double CenterX { get; init; }` - Document x of the center of the copy.
- `public double CenterY { get; init; }` - Document y of the center of the copy.
- `public double Scale { get; init; }` - Factor of the size of the source.
- `public double StretchX { get; init; }` - Further factor of the width, for sources that can be stretched.
- `public double StretchY { get; init; }` - Further factor of the height, for sources that can be stretched.
- `public double Rotation { get; init; }` - Degrees added to the rotation of the source.
- `public double Opacity { get; init; }` - Factor of the opacity of the source, 0 to 1.
- `public double StrokeFactor { get; init; }` - Factor of the stroke width of the source.
- `public bool Flipped { get; init; }` - Whether the copy is mirrored.
- `public Color? Color { get; init; }` - The color of the color list for this copy, or null to keep the colors of the source.

## PlacementResult (record)

`internal sealed record PlacementResult : IEquatable<PlacementResult>`

Source: `src/PressToShape.Core/Generators/Placement.cs:35-35`

The copies of a generator in drawing order.

**Members**

- `public PlacementResult(ImmutableArray<Placement> Placements, bool IsLimited, ImmutableArray<double> Progress)` - The copies of a generator in drawing order.
- `public bool IsLimited { get; init; }` - Whether copies were left out because of PressToShape.Core.Generators.GeneratorSettings.MaxCopies or PressToShape.Core.Generators.GeneratorSettings.MaxShapes.
- `public ImmutableArray<Placement> Placements { get; init; }` - The copies, the first one drawn first.
- `public ImmutableArray<double> Progress { get; init; }` - Where each copy stands between the first (0) and the last value (1).

## ProgressType (enum)

`public enum ProgressType`

Source: `src/PressToShape.Core/Generators/GeneratorTypes.cs:26-30`

What orders the copies from first to last for the start and end values.

**Members**

- `public CopyNumber` - _(no documentation)_
- `public Distance` - _(no documentation)_

## ScatterAreaType (enum)

`public enum ScatterAreaType`

Source: `src/PressToShape.Core/Generators/GeneratorTypes.cs:12-16`

The form of the area of the scatter layout.

**Members**

- `public Rectangle` - _(no documentation)_
- `public Ellipse` - _(no documentation)_

## SourcePickType (enum)

`public enum SourcePickType`

Source: `src/PressToShape.Core/Generators/GeneratorTypes.cs:19-23`

How a copy chooses its source when there are several.

**Members**

- `public InOrder` - _(no documentation)_
- `public Random` - _(no documentation)_

## Variation (record)

`public readonly record Variation : IEquatable<Variation>`

Source: `src/PressToShape.Core/Generators/Variation.cs:11-15`

How one property differs between the copies: it runs from PressToShape.Core.Generators.Variation.Start on the first copy to PressToShape.Core.Generators.Variation.End on the last one, and each copy strays from that by chance by at most PressToShape.Core.Generators.Variation.Random. The unit and the allowed range depend on the property and are checked by PressToShape.Core.Generators.GeneratorSettings.

**Members**

- `public Variation(double Start, double End, double Random = 0)` - How one property differs between the copies: it runs from PressToShape.Core.Generators.Variation.Start on the first copy to PressToShape.Core.Generators.Variation.End on the last one, and each copy strays from that by chance by at most PressToShape.Core.Generators.Variation.Random. The unit and the allowed range depend on the property and are checked by PressToShape.Core.Generators.GeneratorSettings.
- `public double End { get; init; }` - The value of the last copy.
- `public double Random { get; init; }` - The largest random difference. 0 means no chance.
- `public double Start { get; init; }` - The value of the first copy.
- `public Variation Constant(double value)` - The same value for every copy.
