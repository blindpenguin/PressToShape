# PressToShape.Core.Shapes

Project: PressToShape.Core

## Appearance (record)

`public sealed record Appearance : IEquatable<Appearance>`

Source: `src/PressToShape.Core/Shapes/Appearance.cs:6-59`

How a shape looks: fill, stroke (flat color or gradient) and opacity. Values are validated on creation and on with.

**Members**

- `public double MiterLimit` - A sharp corner is cut off when it would reach further than this many half stroke widths.
- `public Appearance Default { get; }` - The appearance of a new shape: a blue fill, a dark gray stroke of width 1 and full opacity.
- `public Paint? Fill { get; init; }` - What fills the shape, or null for no fill.
- `public Paint? Stroke { get; init; }` - What strokes the shape, or null for no stroke.
- `public double StrokeWidth { get; init; }` - Stroke width in document units. Finite and not negative. Zero is allowed.
- `public StrokeCapType StrokeCap { get; init; }` - How open ends of the stroke look. Flat by default.
- `public StrokeJoinType StrokeJoin { get; init; }` - How corners of the stroke look. Sharp by default.
- `public StrokeDash Dash { get; init; }` - How the stroke is broken into dashes. Solid by default.
- `public double Opacity { get; init; }` - Opacity from 0 (invisible) to 1 (opaque).

**Relationships**

- Injected into `PressToShape.App.Workspace.BrushStrokeState`

## BoxPoint (record)

`public readonly record BoxPoint : IEquatable<BoxPoint>`

Source: `src/PressToShape.Core/Shapes/GradientPaint.cs:16-16`

A point or a vector in fractions of the box of a shape: (0, 0) is the top left corner and (1, 1) the bottom right one.

**Members**

- `public BoxPoint(double X, double Y)` - A point or a vector in fractions of the box of a shape: (0, 0) is the top left corner and (1, 1) the bottom right one.
- `public double X { get; init; }` - Fraction of the width.
- `public double Y { get; init; }` - Fraction of the height.

## Color (record)

`public readonly record Color : IEquatable<Color>`

Source: `src/PressToShape.Core/Shapes/Color.cs:8-12`

An sRGB color with 8 bits per channel. Alpha 255 is fully opaque.

**Members**

- `public Color(byte R, byte G, byte B, byte A)` - An sRGB color with 8 bits per channel. Alpha 255 is fully opaque.
- `public byte A { get; init; }` - Alpha channel, 0 (transparent) to 255 (opaque).
- `public byte B { get; init; }` - Blue channel, 0 to 255.
- `public byte G { get; init; }` - Green channel, 0 to 255.
- `public byte R { get; init; }` - Red channel, 0 to 255.
- `public Color FromRgb(byte r, byte g, byte b)` - Creates a fully opaque color from red, green and blue.

**Relationships**

- Injected into `PressToShape.Core.Shapes.GradientStop`
- Injected into `PressToShape.Core.Shapes.SolidPaint`
- Injected into `PressToShape.Core.Sketching.PencilBrush`

## Corner (enum)

`public enum Corner`

Source: `src/PressToShape.Core/Shapes/Corner.cs:4-17`

The four corners of a rectangle, clockwise from the top left.

**Members**

- `public TopLeft` - The corner at the left end of the top edge.
- `public TopRight` - The corner at the right end of the top edge.
- `public BottomRight` - The corner at the right end of the bottom edge.
- `public BottomLeft` - The corner at the left end of the bottom edge.

## CornerRadii (record)

`public readonly record CornerRadii : IEquatable<CornerRadii>`

Source: `src/PressToShape.Core/Shapes/CornerRadii.cs:13-60`

The radius of each corner of a rectangle, in document units. The struct only holds the values: PressToShape.Core.Shapes.RectangleShape checks that they are finite and not negative. PressToShape.Core.Shapes.CornerRadii.Limited gives the radii that are really used for a box of a given size.

**Members**

- `public CornerRadii(double TopLeft, double TopRight, double BottomRight, double BottomLeft)` - The radius of each corner of a rectangle, in document units. The struct only holds the values: PressToShape.Core.Shapes.RectangleShape checks that they are finite and not negative. PressToShape.Core.Shapes.CornerRadii.Limited gives the radii that are really used for a box of a given size.
- `public double BottomLeft { get; init; }` - Radius of the bottom left corner.
- `public double BottomRight { get; init; }` - Radius of the bottom right corner.
- `public double TopLeft { get; init; }` - Radius of the top left corner.
- `public double TopRight { get; init; }` - Radius of the top right corner.
- `public CornerRadii Zero { get; }` - All four radii are 0: a rectangle with square corners.
- `public CornerRadii Uniform(double radius)` - All four corners have the same radius.
- `public bool IsZero { get; }` - Whether all four radii are 0.
- `public bool IsUniform { get; }` - Whether all four radii are equal.
- `public double this[Corner corner] { get; }` - The radius of one corner.
- `public CornerRadii With(Corner corner, double radius)` - A copy with the radius of one corner replaced.
- `public CornerRadii Limited(double width, double height)` - Each radius limited to at least 0 and at most half of the shorter side of a box of this size. A radius that is not a number becomes 0.

**Relationships**

- Injected into `PressToShape.App.Tests.PropertiesViewModelCornersTests.Fixture`

## DocumentNode (record)

`public readonly record DocumentNode : IEquatable<DocumentNode>`

Source: `src/PressToShape.Core/Shapes/DocumentNode.cs:7-55`

A point of a path in document units, in the frame of the path before its rotation. Used to build and edit a PressToShape.Core.Shapes.PathShape, which stores its nodes as fractions of its box (PressToShape.Core.Shapes.PathNode).

**Members**

- `public DocumentNode(double x, double y, double? inX = null, double? inY = null, double? outX = null, double? outY = null, NodeType type = Corner)` - Creates a node. Every number is finite, and a handle point is given with both numbers or with none.
- `public double X { get; }` - Anchor x in document units.
- `public double Y { get; }` - Anchor y in document units.
- `public double? InX { get; }` - In handle point x, or null together with PressToShape.Core.Shapes.DocumentNode.InY when there is no in handle.
- `public double? InY { get; }` - In handle point y.
- `public double? OutX { get; }` - Out handle point x, or null together with PressToShape.Core.Shapes.DocumentNode.OutY when there is no out handle.
- `public double? OutY { get; }` - Out handle point y.
- `public NodeType Type { get; }` - Whether the node has an in handle.
- `public bool HasIn { get; }` - _(no documentation)_
- `public bool HasOut { get; }` - Whether the node has an out handle.

**Relationships**

- Injected into `PressToShape.Core.Mirroring.AxisSplit.Piece`

## DocumentSubPath (record)

`public sealed record DocumentSubPath : IEquatable<DocumentSubPath>`

Source: `src/PressToShape.Core/Shapes/DocumentSubPath.cs:11-48`

One run of connected nodes in document units, in the frame of the path before its rotation. Used to build and edit a PressToShape.Core.Shapes.PathShape, which stores its sub-paths as fractions of its box (PressToShape.Core.Shapes.SubPath). Immutable by convention: the list is not changed.

**Members**

- `public DocumentSubPath(IReadOnlyList<DocumentNode> nodes, bool isClosed = false)` - Creates a sub-path.
- `public DocumentSubPath WithClosed(bool isClosed)` - The same nodes, closed or open. Opening drops the width points on the closing segment.
- `public IReadOnlyList<DocumentNode> Nodes { get; }` - The nodes in drawing order, at least two.
- `public bool IsClosed { get; }` - Whether the last node connects back to the first one.
- `public ImmutableArray<WidthPoint> Widths { get; init; }` - The places where the stroke has its own width, in order. Empty for an even stroke.

## EllipseShape (record)

`public sealed record EllipseShape : Shape, IEquatable<EllipseShape>`

Source: `src/PressToShape.Core/Shapes/EllipseShape.cs:4-28`

An axis-aligned ellipse that fills its bounds.

**Members**

- `protected bool ContainsLocal(double x, double y)` - Whether the point lies inside the shape's geometry before any rotation is applied.

**Relationships**

- Inherits `PressToShape.Core.Shapes.Shape`

## FillRule (enum)

`public enum FillRule`

Source: `src/PressToShape.Core/Shapes/FillRule.cs:4-11`

How the inside of a path is decided where it crosses itself.

**Members**

- `public NonZero` - A point is inside if the path winds around it at all (SVG nonzero).
- `public EvenOdd` - A point is inside if a ray from it crosses the path an odd number of times (SVG evenodd).

## GradientGeometry (class)

`public static class GradientGeometry`

Source: `src/PressToShape.Core/Shapes/GradientGeometry.cs:16-167`

Where a gradient is on a shape, what color it has at a point, and what a new one looks like.

**Members**

- `public LinearGradientLine Resolve(LinearGradientPaint paint, Bounds box)` - The line of a linear gradient on a shape with this box.
- `public RadialGradientEllipse Resolve(RadialGradientPaint paint, Bounds box)` - The ellipse of a radial gradient on a shape with this box.
- `public (double X, double Y) ToPoint(BoxPoint point, Bounds box)` - The document position of a point given in fractions of the box.
- `public BoxPoint ToFraction(double x, double y, Bounds box)` - The fractions of the box for a document position in the frame before the rotation.
- `public (double X, double Y) Unrotate(double x, double y, Bounds box, double rotationDegrees)` - A document position in the frame of a shape before its rotation about the center of its box.
- `public Color ColorAt(Paint paint, Bounds box, double rotationDegrees, double x, double y)` - The color that the paint has at a document position on a shape with this box and rotation.
- `public Color ColorOfStops(GradientPaint paint, double position)` - The color of the gradient at a position. Before the first stop and after the last one their colors continue.
- `public GradientPaint Default(bool isRadial, Color color, Bounds box)` - The gradient a flat color becomes: the color fading to transparent. A linear one goes from top to bottom, or along the line if the box has no height or width. A radial one is centered and reaches the edges of the box.

## GradientPaint (record)

`public abstract record GradientPaint : Paint, IEquatable<GradientPaint>`

Source: `src/PressToShape.Core/Shapes/GradientPaint.cs:22-69`

A gradient. Its geometry is relative to the box of the shape before the rotation, so it follows the shape. Beyond its ends the colors of the first and the last stop continue.

**Members**

- `public int MinStops` - The smallest number of stops.
- `public int MaxStops` - The largest number of stops.
- `public ImmutableArray<GradientStop> Stops { get; init; }` - The stops, PressToShape.Core.Shapes.GradientPaint.MinStops to PressToShape.Core.Shapes.GradientPaint.MaxStops of them, ordered by position. Equal positions keep their order.
- `public Color FlatColor { get; }` - The one color that stands for the paint: the color, or the color of the first stop of a gradient.
- `public bool Equals(GradientPaint? other)` - Indicates whether the current object is equal to another object of the same type.
- `public int GetHashCode()` - _(no documentation)_
- `private protected BoxPoint Checked(BoxPoint point, string name)` - _(no documentation)_

**Relationships**

- Inherited by `PressToShape.Core.Shapes.LinearGradientPaint`
- Inherited by `PressToShape.Core.Shapes.RadialGradientPaint`
- Inherits `PressToShape.Core.Shapes.Paint`

## GradientStop (record)

`public readonly record GradientStop : IEquatable<GradientStop>`

Source: `src/PressToShape.Core/Shapes/GradientPaint.cs:11-11`

A color of a gradient at a position.

**Members**

- `public GradientStop(double Position, Color Color)` - A color of a gradient at a position.
- `public Color Color { get; init; }` - The color, whose alpha is the transparency of the stop.
- `public double Position { get; init; }` - From 0 (the start) to 1 (the end).

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.Color`

## GroupShape (record)

`public sealed record GroupShape : Shape, IEquatable<GroupShape>`

Source: `src/PressToShape.Core/Shapes/GroupShape.cs:17-258`

A group of shapes that is selected, moved and styled as one. Children keep their own document coordinates, so a group has no transform. Its box is the union of the rotated bounds of its children, always upright (PressToShape.Core.Shapes.Shape.Rotation is 0), and follows PressToShape.Core.Shapes.GroupShape.Children by itself. Do not set the box or the rotation of a group: change its children. Do not set the appearance of a normal group either (a live group has its own, see PressToShape.Core.Shapes.GroupShape.IsLive). Immutable: change it with with.

**Members**

- `public int MaxLiveChildren` - The most children a live group may have.
- `public int MaxLiveNodes` - The most nodes the children of a live group may have in all (a rectangle counts as 8 and an ellipse as 4, the most they have as paths), so a hostile file cannot make the result computation exhaust memory.
- `public bool IsLive { get; init; }` - Whether this is a live shape: the visible children are combined from the bottom up, each with its PressToShape.Core.Shapes.Shape.LiveOperation, and the result is what is drawn, hit and exported, with the PressToShape.Core.Shapes.Shape.Appearance of the group itself. The children keep their own appearance, which is ignored. The children of a live group are rectangles, ellipses and closed paths. A live group is one leaf for PressToShape.Core.Shapes.Shape.Leaves.
- `public GeneratorSettings? Generator { get; init; }` - The settings of a generator, or null for any other group. The children of a generator are its sources: what is drawn, hit and exported are the copies the settings make of them, and the box encloses those copies. Only the opacity of the PressToShape.Core.Shapes.Shape.Appearance of a generator is used. A generator is one leaf for PressToShape.Core.Shapes.Shape.Leaves. A group is not both live and a generator.
- `public MirrorSettings? Mirror { get; init; }` - The settings of a mirror, or null for any other group. The children of a mirror are its sources: what is drawn, hit and exported is what PressToShape.Core.Mirroring.MirrorGeometry makes of them, and the box encloses that. Only the opacity of the PressToShape.Core.Shapes.Shape.Appearance of a mirror is used. A mirror is one leaf for PressToShape.Core.Shapes.Shape.Leaves. A group has at most one of the roles live shape, generator and mirror.
- `public MaskSettings? Mask { get; init; }` - The settings of a mask group, or null for any other group. The last child of a mask group is the mask, the others are its content, and there is at least one of each. The box is the visible area. Only the opacity of the PressToShape.Core.Shapes.Shape.Appearance of a mask group is used. A mask group is one leaf for PressToShape.Core.Shapes.Shape.Leaves. A group has at most one of the roles live shape, generator, mirror and mask group.
- `public Shape MaskChild { get; }` - The child of a mask group that limits the others: the bottom one of a clip group (PressToShape.Core.Masking.MaskType.Base), otherwise the top one. Only for groups with a PressToShape.Core.Shapes.GroupShape.Mask.
- `public ImmutableArray<Shape> ContentChildren { get; }` - The other children of a mask group, in stacking order. Only for groups with a PressToShape.Core.Shapes.GroupShape.Mask.
- `public bool IsPlain { get; }` - Whether this is a normal group: not a live shape, a generator, a mirror or a mask group.
- `public ImmutableArray<Shape> Children { get; init; }` - The children in stacking order, bottom first. At least one, none null, nested groups allowed.
- `protected bool ContainsLocal(double x, double y)` - Whether the point lies on a visible child. A hidden child is not hit, and neither is what a mask cuts off.

**Relationships**

- Inherits `PressToShape.Core.Shapes.Shape`
- Injected into `PressToShape.App.Tests.CanvasInteractionContextMenuTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGroupTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionLiveShapeTests.Scene`
- Injected into `PressToShape.App.Tests.LiveShapeLayersTests.Fixture`
- Injected into `PressToShape.App.Tests.PropertiesViewModelLiveShapeTests.Fixture`
- Injected into `PressToShape.App.Workspace.LiveShapeResults.Run`
- Injected into `PressToShape.Core.Documents.ShapeLocation`
- Injected into `PressToShape.Core.Tests.Documents.LayerOperationsTests.Fixture`

## ITextMeasurer (interface)

`public interface ITextMeasurer`

Source: `src/PressToShape.Core/Shapes/ITextMeasurer.cs:21-25`

Measures and wraps a text. The model has no text engine, so the app implements this with its own and tests use a fake. Point text is not wrapped. Area text wraps at the width of its box.

**Members**

- `public TextLayoutResult Layout(TextShape text)` - Lays out the text with its content, font settings, alignment and (for area text) box width.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaTextMeasurer`
- Implemented by `PressToShape.Core.Tests.FakeTextMeasurer`
- Injected into `PressToShape.App.Services.DocumentExporter`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Injected into `PressToShape.App.Workspace.AutosaveController`
- Injected into `PressToShape.App.Workspace.CanvasInteraction`
- Injected into `PressToShape.App.Workspace.DrawingSaver`
- Injected into `PressToShape.App.Workspace.SvgLoader`
- Injected into `PressToShape.Core.IO.Svg.SvgImportOptions`
- Injected into `PressToShape.Core.IO.SvgExport.Writing`

## ITextOutliner (interface)

`public interface ITextOutliner`

Source: `src/PressToShape.Core/Shapes/ITextOutliner.cs:6-13`

Turns a text into the closed contours of its glyphs. The app implements this with its font engine, tests use a fake.

**Members**

- `public IReadOnlyList<DocumentSubPath>? Outline(TextShape text)` - The closed glyph contours of the text in document coordinates (the position of the text's box is included, the rotation is not). Returns null when the text has no outlines: it is empty or blank, or the font cannot give them.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaTextOutliner`
- Implemented by `PressToShape.Core.Tests.Documents.TextOutlineTests.CountingOutliner`
- Implemented by `PressToShape.Core.Tests.FakeTextOutliner`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.Workspace.PathEditor`

## ImageCrop (record)

`public sealed record ImageCrop : IEquatable<ImageCrop>`

Source: `src/PressToShape.Core/Shapes/ImageCrop.cs:9-39`

The part of a picture that an image shows, as fractions of the picture: the left and the top edge of the picture are 0, the right and the bottom edge are 1. The fractions are of the stored picture, so a flipped image shows the same part mirrored.

**Members**

- `public ImageCrop(double left, double top, double right, double bottom)` - _(no documentation)_
- `public ImageCrop Full { get; }` - The whole picture.
- `public double Left { get; }` - _(no documentation)_
- `public double Top { get; }` - _(no documentation)_
- `public double Right { get; }` - _(no documentation)_
- `public double Bottom { get; }` - _(no documentation)_
- `public double Width { get; }` - The visible width as a fraction of the picture's width.
- `public double Height { get; }` - The visible height as a fraction of the picture's height.

**Relationships**

- Injected into `PressToShape.App.Workspace.CropSession`
- Injected into `PressToShape.App.Workspace.ScreenImage`

## ImageShape (record)

`public sealed record ImageShape : Shape, IEquatable<ImageShape>`

Source: `src/PressToShape.Core/Shapes/ImageShape.cs:10-42`

A picture placed in the drawing. The box holds the visible part of the picture (see PressToShape.Core.Shapes.ImageShape.Crop), stretched to the box. An image has no fill and no stroke: of its appearance only the opacity is used, and a fill or stroke that is set is dropped.

**Members**

- `public ImageShape()` - _(no documentation)_
- `public PictureData Picture { get; init; }` - _(no documentation)_
- `public ImageCrop Crop { get; init; }` - The part of the picture that is shown. The default is the whole picture.
- `public bool IsFlipped { get; init; }` - Whether the picture is shown mirrored left to right, before the rotation.
- `public Appearance Appearance { get; init; }` - Fill, stroke and opacity.
- `protected bool ContainsLocal(double x, double y)` - Whether the point lies inside the shape's geometry before any rotation is applied.

**Relationships**

- Inherits `PressToShape.Core.Shapes.Shape`

## LaidOutLine (record)

`public readonly record LaidOutLine : IEquatable<LaidOutLine>`

Source: `src/PressToShape.Core/Shapes/ITextMeasurer.cs:9-9`

One laid-out line of a text.

**Members**

- `public LaidOutLine(string Text, double X, double Baseline)` - One laid-out line of a text.
- `public double Baseline { get; init; }` - Baseline of the line, relative to the top edge of the text's box, in document units.
- `public string Text { get; init; }` - The characters of the line, without the line break.
- `public double X { get; init; }` - Start of the line, relative to the left edge of the text's box, in document units. It follows the alignment.

## LinearGradientLine (record)

`public readonly record LinearGradientLine : IEquatable<LinearGradientLine>`

Source: `src/PressToShape.Core/Shapes/GradientGeometry.cs:7-7`

A linear gradient in document units, in the frame of the shape before its rotation.

**Members**

- `public LinearGradientLine(double StartX, double StartY, double EndX, double EndY)` - A linear gradient in document units, in the frame of the shape before its rotation.
- `public double EndX { get; init; }` - _(no documentation)_
- `public double EndY { get; init; }` - _(no documentation)_
- `public double StartX { get; init; }` - _(no documentation)_
- `public double StartY { get; init; }` - _(no documentation)_

## LinearGradientPaint (record)

`public sealed record LinearGradientPaint : GradientPaint, IEquatable<LinearGradientPaint>`

Source: `src/PressToShape.Core/Shapes/GradientPaint.cs:72-90`

A gradient along a line. The bands are square to the line.

**Members**

- `public BoxPoint Start { get; init; }` - Where the first stop position is.
- `public BoxPoint End { get; init; }` - Where the last stop position is.

**Relationships**

- Inherits `PressToShape.Core.Shapes.GradientPaint`

## LiveResult (class)

`public sealed class LiveResult`

Source: `src/PressToShape.Core/Shapes/LiveResult.cs:10-37`

What a live shape (see PressToShape.Core.Shapes.GroupShape.IsLive) looks like: the outline made from its visible children, or the reason there is none. Made by PressToShape.Core.Shapes.LiveShapeGeometry. Immutable.

**Members**

- `public IReadOnlyList<DocumentSubPath> SubPaths { get; }` - The closed sub-paths of the result in document coordinates. Empty if there is no result.
- `public PathShape? Path { get; }` - The result as one path with the even-odd fill rule, no rotation, and the id, name, flags and appearance of the live shape, or null if there is no result.
- `public PathOperationFailure? Failure { get; }` - PressToShape.Core.Documents.PathOperationFailure.Empty if the children cover no area, PressToShape.Core.Documents.PathOperationFailure.Invalid if the result could not be computed (a number is not finite or the engine failed), or null if there is a result.
- `internal LiveResult Success(IReadOnlyList<DocumentSubPath> subPaths, PathShape path)` - _(no documentation)_
- `internal LiveResult Failed(PathOperationFailure failure)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.PathShape`

## LiveShapeGeometry (class)

`public static class LiveShapeGeometry`

Source: `src/PressToShape.Core/Shapes/LiveShapeGeometry.cs:20-196`

The shape of a live shape (see PressToShape.Core.Shapes.GroupShape.IsLive): its visible children are combined from the bottom up, each with its PressToShape.Core.Shapes.Shape.LiveOperation (the bottom one is where the result starts), using PressToShape.Core.PathOperations.BooleanEngine. A live group is immutable, so its result never changes, and it is remembered for as long as the group instance lives. The memo is static state on purpose: PressToShape.Core.Documents.Document.HitTest, the project file and the SVG export are static code that must reach the result of a shape instance, and the memo only caches a pure function of an immutable value, which the garbage collector clears with the instance. A live shape with more nodes than PressToShape.Core.PathOperations.BooleanEngine.BackgroundNodeLimit is not computed by PressToShape.Core.Shapes.LiveShapeGeometry.Compute and the other readers: they find the result only after PressToShape.Core.Shapes.LiveShapeGeometry.ComputeNow or PressToShape.Core.Shapes.LiveShapeGeometry.Prime put it in, so a caller can compute it off the UI thread.

**Members**

- `public LiveResult? Compute(GroupShape live)` - The result of the live shape, or null if the shape is too large to compute here and no result was put in yet (see PressToShape.Core.Shapes.LiveShapeGeometry.IsLarge). A small shape is computed on the first call and remembered. The same instance always gives the same object.
- `public LiveResult ComputeNow(GroupShape live, CancellationToken cancellationToken = default(CancellationToken))` - Computes the result whatever the size, remembers it and returns it. Meant for a background thread. If another thread was faster, its result is returned, so the memo never changes.
- `public bool TryGetCached(GroupShape live, out LiveResult result)` - Gives the remembered result of the live shape, if there is one.
- `public void Prime(GroupShape live, LiveResult result)` - Remembers a result that was computed elsewhere, for example by PressToShape.Core.Shapes.LiveShapeGeometry.ComputeNow on a background thread. Does nothing if the shape already has one.
- `public PathShape? ToPath(GroupShape live)` - The result as one path (see PressToShape.Core.Shapes.LiveResult.Path), or null if the result is empty, could not be computed, or is not there yet for a large shape (see PressToShape.Core.Shapes.LiveShapeGeometry.Compute).
- `public bool Contains(GroupShape live, double x, double y)` - Whether the point lies on the live shape: inside its result. For a large shape without a result yet it is whether a visible child lies there. A hole in the result, or a point where only a cut-out child lies, is not on it.
- `public bool IsLarge(GroupShape live)` - Whether the visible children have more nodes than PressToShape.Core.PathOperations.BooleanEngine.BackgroundNodeLimit, so the result should be computed off the UI thread.
- `public int NodeCount(GroupShape live)` - The nodes of the visible children (a rectangle counts as 8 and an ellipse as 4, the most they have as paths).

## LiveShapeGradients (class)

`public static class LiveShapeGradients`

Source: `src/PressToShape.Core/Shapes/LiveShapeGradients.cs:10-67`

Keeps the gradient of a live shape turned with it. A live shape has no rotation: its gradient is relative to the box of its result, so a rotation or a flip of its children has to be written into the gradient itself.

**Members**

- `public GroupShape Turned(GroupShape before, GroupShape after, Func<double, double, (double X, double Y)> map)` - Gives after the gradients of before, moved by the same rigid change as the children. The results of both are computed at once, however large they are.

## MergePath (record)

`public sealed record MergePath : IEquatable<MergePath>`

Source: `src/PressToShape.Core/Shapes/PathMerge.cs:8-8`

A path with picked nodes: the flat index of each (see PressToShape.Core.Shapes.PathShape.Locate) and its rank in the order of picking.

**Members**

- `public MergePath(PathShape Path, IReadOnlyDictionary<int, int> Picks)` - A path with picked nodes: the flat index of each (see PressToShape.Core.Shapes.PathShape.Locate) and its rank in the order of picking.
- `public PathShape Path { get; init; }` - _(no documentation)_
- `public IReadOnlyDictionary<int, int> Picks { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.PathShape`

## MergeResult (record)

`public sealed record MergeResult : IEquatable<MergeResult>`

Source: `src/PressToShape.Core/Shapes/PathMerge.cs:14-14`

What a merge changed. PressToShape.Core.Shapes.MergeResult.Removed is the path that was taken up by another one, if any.

**Members**

- `public MergeResult(IReadOnlyList<PathShape> Changed, Guid? Removed, IReadOnlyList<MergedNode> Merged)` - What a merge changed. PressToShape.Core.Shapes.MergeResult.Removed is the path that was taken up by another one, if any.
- `public IReadOnlyList<PathShape> Changed { get; init; }` - _(no documentation)_
- `public IReadOnlyList<MergedNode> Merged { get; init; }` - _(no documentation)_
- `public Guid? Removed { get; init; }` - _(no documentation)_

## MergeTargetType (enum)

`public enum MergeTargetType`

Source: `src/PressToShape.Core/Shapes/MergeTargetType.cs:4-14`

Where the node that PressToShape.Core.Shapes.PathMerge makes sits.

**Members**

- `public First` - Where the node picked first is.
- `public Middle` - At the average of the merged nodes.
- `public Last` - Where the node picked last is.

## MergedNode (record)

`public readonly record MergedNode : IEquatable<MergedNode>`

Source: `src/PressToShape.Core/Shapes/PathMerge.cs:11-11`

A node that a merge made.

**Members**

- `public MergedNode(Guid ShapeId, int Index)` - A node that a merge made.
- `public int Index { get; init; }` - _(no documentation)_
- `public Guid ShapeId { get; init; }` - _(no documentation)_

## NodeHandleSide (enum)

`public enum NodeHandleSide`

Source: `src/PressToShape.Core/Shapes/NodeHandleSide.cs:4-11`

Which of the two handles of a node: the one toward the previous node or the one toward the next node.

**Members**

- `public In` - The handle on the side of the previous node.
- `public Out` - The handle on the side of the next node.

## NodeType (enum)

`public enum NodeType`

Source: `src/PressToShape.Core/Shapes/NodeType.cs:7-17`

How the two handles of a node relate when one of them is edited. The type is a rule for editing: a model value that does not match its type (for example after a non-uniform resize) is not an error, the next handle edit enforces the type again.

**Members**

- `public Corner` - The handles move independently, and the node may have none, one or two handles.
- `public Smooth` - The two handles lie on one straight line through the anchor on opposite sides, each with its own length.
- `public Symmetric` - The two handles lie on one straight line through the anchor on opposite sides and have the same length.

## NodeTypes (class)

`public static class NodeTypes`

Source: `src/PressToShape.Core/Shapes/NodeTypes.cs:10-96`

The rules that connect a PressToShape.Core.Shapes.NodeType with the handles of a node. A node counts as having its handles on one line when the sine of the angle between them is below 1e-6, and as equally long when the lengths differ by less than 1e-6 of the longer one.

**Members**

- `public NodeType Derive(PathNode node)` - The type that matches the handles of the node, whatever type it stores: fewer than two handles give a corner, two handles on one line on opposite sides give symmetric if they are equally long and smooth otherwise, every other case gives a corner.
- `public NodeType Derive(DocumentNode node)` - The type that matches the handles of the node, whatever type it stores: fewer than two handles give a corner, two handles on one line on opposite sides give symmetric if they are equally long and smooth otherwise, every other case gives a corner.
- `public bool Satisfies(PathNode node)` - Whether the handles of the node match the type it stores. A corner always does, so does a node with at most one handle. A smooth node needs its handles on one line on opposite sides, a symmetric node also needs them equally long.
- `public bool Satisfies(DocumentNode node)` - Whether the handles of the node match the type it stores. A corner always does, so does a node with at most one handle. A smooth node needs its handles on one line on opposite sides, a symmetric node also needs them equally long.

## NodeValidation (class)

`internal static class NodeValidation`

Source: `src/PressToShape.Core/Shapes/NodeValidation.cs:6-34`

The checks shared by PressToShape.Core.Shapes.PathNode and PressToShape.Core.Shapes.DocumentNode, so both refuse the same values.

**Members**

- `public void Check(double x, double y, double? inX, double? inY, double? outX, double? outY, NodeType type = Corner)` - Checks the anchor, the two optional handle points (each given with both numbers or with none) and the node type.

## Paint (record)

`public abstract record Paint : IEquatable<Paint>`

Source: `src/PressToShape.Core/Shapes/Paint.cs:9-20`

What fills or strokes a shape: a flat color (PressToShape.Core.Shapes.SolidPaint) or a gradient (PressToShape.Core.Shapes.GradientPaint). No paint is null. Paints are immutable and compare by content.

**Members**

- `public Color FlatColor { get; }` - The one color that stands for the paint: the color, or the color of the first stop of a gradient.
- `public implicit operator Paint(Color color)` - A flat color as a paint.
- `public implicit operator Paint?(Color? color)` - A flat color as a paint, or no paint.

**Relationships**

- Inherited by `PressToShape.Core.Shapes.GradientPaint`
- Inherited by `PressToShape.Core.Shapes.SolidPaint`
- Injected into `PressToShape.App.Workspace.ScreenShape`

## PathBuffer (class)

`internal sealed class PathBuffer`

Source: `src/PressToShape.Core/Shapes/PathBuffer.cs:12-80`

The nodes of a PressToShape.Core.Shapes.PathShape in document coordinates as lists that an edit can change, one list per sub-path. A node is addressed by its flat index (see PressToShape.Core.Shapes.PathShape.Locate). PressToShape.Core.Shapes.PathBuffer.Build makes the edited path.

**Members**

- `public int SubPathCount { get; }` - The number of sub-paths.
- `public PathBuffer From(PathShape path)` - A buffer with the nodes of the path.
- `public List<DocumentNode> Nodes(int subPath)` - The nodes of a sub-path. The list can be changed.
- `public bool IsClosed(int subPath)` - Whether a sub-path is closed.
- `public void SetWidths(int subPath, ImmutableArray<WidthPoint> widths)` - Gives a sub-path other width points, for an edit that changed its segments.
- `public DocumentNode this[int flatIndex] { get; set; }` - The node with the flat index.
- `public PathShape? Build()` - The edited path, built from the current nodes with PressToShape.Core.Shapes.PathShape.Rebuilt. A sub-path with fewer than two nodes is dropped. Returns null if no sub-path is left.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.PathShape`

## PathEditing (class)

`public static class PathEditing`

Source: `src/PressToShape.Core/Shapes/PathEditing.cs:10-180`

Operations that change the nodes of a PressToShape.Core.Shapes.PathShape: add a point, delete a point, continue an open sub-path. Nodes and segments are addressed by their flat index across the sub-paths. Every result is a new path, the input is never changed.

**Members**

- `public PathShape InsertNode(PathShape path, int segmentIndex, double t)` - Adds a node on a segment without changing the curve. A segment is the stretch from node segmentIndex to the next node of its sub-path (the first node again for the last segment of a closed sub-path).
- `public PathShape? RemoveNode(PathShape path, int index)` - Removes a node. The neighbors connect, each keeping its own handle, so the curve changes a little. A sub-path that is left with fewer than two nodes is removed. Returns null if no sub-path is left, in which case the caller should delete the shape.
- `public IReadOnlyList<DocumentNode> Continue(PathShape path, int endIndex)` - The nodes of the open sub-path that has the node as one of its ends, in document coordinates, ordered so that the end to continue from is the last one: as they are for the last node of the sub-path, reversed for its first node. Reversing swaps the in and out handle of every node. Write the continued nodes back with PressToShape.Core.Shapes.PathEditing.ReplaceSubPath.
- `public PathShape ReplaceSubPath(PathShape path, int subPathIndex, IReadOnlyList<DocumentNode> nodes, bool isClosed)` - The path with one sub-path replaced by the nodes, for example the result of continuing it. The other sub-paths keep their place on the screen (see PressToShape.Core.Shapes.PathShape.Rebuilt).

## PathMerge (class)

`public partial static class PathMerge`

Source: `src/PressToShape.Core/Shapes/PathMerge.Ends.cs:10-185`

Merges picked nodes. Two ends of open lines close one line or join two. Otherwise each stretch of picked neighbors becomes one node. Of nodes with the same rank, the one that comes earlier along the line, or lies on the earlier path, counts as picked first.

**Members**

- `public MergeResult? Merge(IReadOnlyList<MergePath> paths, MergeTargetType target)` - The merge of the picked nodes, or null when there is nothing to merge or a line would be left with a single node.

## PathNode (record)

`public readonly record PathNode : IEquatable<PathNode>`

Source: `src/PressToShape.Core/Shapes/PathNode.cs:9-57`

A point of a PressToShape.Core.Shapes.PathShape as it is stored: the anchor and the optional handle points are fractions of the path's box, so 0 is the left or top edge and 1 the right or bottom edge. Handle points may lie outside 0..1. Resizing the box scales the path without touching the nodes. A segment is a curve if the node it starts at has an out handle or the node it ends at has an in handle, otherwise it is a line.

**Members**

- `public PathNode(double x, double y, double? inX = null, double? inY = null, double? outX = null, double? outY = null, NodeType type = Corner)` - Creates a node. Every number is finite, and a handle point is given with both numbers or with none.
- `public double X { get; }` - Anchor, fraction of the box width.
- `public double Y { get; }` - Anchor, fraction of the box height.
- `public double? InX { get; }` - In handle point, fraction of the box width. Null together with PressToShape.Core.Shapes.PathNode.InY when there is no in handle.
- `public double? InY { get; }` - In handle point, fraction of the box height.
- `public double? OutX { get; }` - Out handle point, fraction of the box width. Null together with PressToShape.Core.Shapes.PathNode.OutY when there is no out handle.
- `public double? OutY { get; }` - Out handle point, fraction of the box height.
- `public NodeType Type { get; }` - Whether the node has an in handle.
- `public bool HasIn { get; }` - _(no documentation)_
- `public bool HasOut { get; }` - Whether the node has an out handle.

## PathNodeEditing (class)

`public partial static class PathNodeEditing`

Source: `src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:7-128`

The rules for editing the nodes and handles of a PressToShape.Core.Shapes.PathShape. A node is addressed by its flat index across the sub-paths (see PressToShape.Core.Shapes.PathShape.Locate) and an edit changes only the sub-path that holds it. Every method takes the path and positions in the frame of the path before its rotation (see PressToShape.Core.Shapes.PathShape.ToLocal), changes nothing in place and returns a new path built with PressToShape.Core.Shapes.PathShape.Rebuilt, so every node that was not moved keeps its place on the screen, also for a rotated path.

**Members**

- `public PathShape SetNodeType(PathShape path, IReadOnlyCollection<int> indices, NodeType type)` - Gives the nodes the type. A corner loses its handles, so the point is sharp. A smooth or symmetric node first needs its handles on one line on opposite sides: if it has an out handle, the direction of that handle wins and the in handle turns to the opposite side (with its own length for smooth, with the length of the out handle for symmetric), and if it only has an in handle the out handle follows it in the same way. A node without handles gets handles on the line from its previous to its next neighbor, a third of the distance to the neighbor on each side (for symmetric both as long as the shorter one). An end node of an open path only gets the handle toward its one neighbor. No handle is created toward a neighbor on the same spot.
- `public PathShape MoveNodes(PathShape path, IReadOnlyCollection<int> indices, double dx, double dy)` - Moves the nodes by the distance. Their handles move with them, so their types stay valid.
- `public PathShape BendSegment(PathShape path, int segmentIndex, double t, double dx, double dy)` - Bends a segment so that its point at t moves by the distance, by changing only the two handle points of the segment. A straight segment becomes a curve this way. Afterwards a node whose handles no longer match its type becomes a corner. For t from 0.15 to 0.85 the point moves exactly by the distance, nearer to an end only approximately.
- `public PathShape MoveHandle(PathShape path, int index, NodeHandleSide side, double x, double y, bool breakLink)` - Moves one handle to the position. The other handle follows the type of the node: a corner leaves it alone, a smooth node keeps it on the line through the anchor on the opposite side with its own length, a symmetric node mirrors it. With breakLink only this handle moves and the node becomes a corner. A handle moved onto its anchor is removed and the node becomes a corner.
- `public PathShape StraightenSegment(PathShape path, int segmentIndex)` - Makes a segment straight: the handles that belong to it are removed. A node that lost a handle becomes a corner. A segment that is already straight leaves the path as it is.
- `public PathShape CurveSegment(PathShape path, int segmentIndex)` - Makes a straight segment a curve with handles one third of its length from each end, on the line itself, so the picture does not change. A segment that is already curved (it has a handle) leaves the path as it is, and so does a segment of no length. A node whose handles no longer match its type becomes a corner.
- `public PathShape? RemoveNodes(PathShape path, IReadOnlyCollection<int> indices)` - Removes the nodes. The neighbors connect, each keeping its own handle, so the curve changes a little. A sub-path that would be left with fewer than two nodes is removed with them. Returns null if no sub-path would remain, in which case the caller deletes the shape.
- `public (double X, double Y) NodePosition(PathShape path, int index)` - The position of the anchor of a node on the screen, with the rotation of the path applied.

## PathReversal (class)

`public static class PathReversal`

Source: `src/PressToShape.Core/Shapes/PathReversal.cs:7-56`

Reverses the direction of a PressToShape.Core.Shapes.PathShape without changing how it looks.

**Members**

- `public PathShape Reverse(PathShape path)` - The path with every sub-path running the other way. An open sub-path gets its node order reversed. A closed sub-path keeps its first node first and the other nodes run backwards, so the start point does not move. In both cases the in and out handle of every node are swapped. Each sub-path stays at its place in the list. The shape is the same, every node stays at the same place on the screen (also for a rotated path), and id, appearance, name, flags, rotation and fill rule are kept. Reversing twice gives the same nodes. The input is not changed.

## PathShape (record)

`public partial sealed record PathShape : Shape, IEquatable<PathShape>`

Source: `src/PressToShape.Core/Shapes/PathShape.Geometry.cs:9-207`

A path of line and cubic bezier segments made of one or more sub-paths, each open or closed. The box (PressToShape.Core.Shapes.Shape.X, PressToShape.Core.Shapes.Shape.Y, PressToShape.Core.Shapes.Shape.Width, PressToShape.Core.Shapes.Shape.Height) is the tight bounds of all the curves, and the nodes are stored as fractions of that box (see PressToShape.Core.Shapes.PathNode), so changing the box with with moves, resizes and (with the rotation) turns the whole path, like any other shape. Build one from document coordinates with PressToShape.Core.Shapes.PathShape.Create. A node or a segment is addressed by one flat index that counts across the sub-paths, the first sub-path first (see PressToShape.Core.Shapes.PathShape.Locate). Immutable: change it with with.

**Members**

- `public int MaxSubPaths` - The most sub-paths one path may have.
- `public PathShape Rebuilt(IReadOnlyList<DocumentNode> nodes, bool isClosed, FillRule fillRule)` - A path with one sub-path of the given nodes (document coordinates, in the frame of this path before the rotation) that keeps the id, the appearance, the name, the flags and the rotation. See PressToShape.Core.Shapes.PathShape.Rebuilt.
- `public ImmutableArray<SubPath> SubPaths { get; init; }` - The sub-paths in drawing order, from 1 to PressToShape.Core.Shapes.PathShape.MaxSubPaths.
- `public PathShape Rebuilt(IReadOnlyList<DocumentSubPath> subPaths, FillRule fillRule)` - A path with the given sub-paths (document coordinates, in the frame of this path before the rotation) that keeps the id, the appearance, the name, the flags and the rotation. The box is recomputed from the nodes. Because the rotation turns the shape around the center of its box and the center moves when the box changes, the path is shifted so that every node stays at the same place on the screen as if the old box had been kept.
- `public FillRule FillRule { get; init; }` - How the inside is decided where the path crosses itself and across the sub-paths. The default is PressToShape.Core.Shapes.FillRule.NonZero.
- `public int NodeCount { get; }` - The number of nodes in all sub-paths together.
- `public int SegmentCount { get; }` - The number of segments in all sub-paths together.
- `public PathShape Create(IReadOnlyList<DocumentNode> nodes, bool isClosed = false, FillRule fillRule = NonZero)` - Creates a path from one sub-path of nodes in document coordinates, in the frame before any rotation. See PressToShape.Core.Shapes.PathShape.Create.
- `public (double X, double Y) ToLocal(double x, double y)` - Turns a position on the screen into the frame of the path before its rotation (the frame Create and ToDocumentNodes use): the inverse of the turn around the center of the box.
- `public PathShape Create(IReadOnlyList<DocumentSubPath> subPaths, FillRule fillRule = NonZero)` - Creates a path from sub-paths in document coordinates, in the frame before any rotation. The box becomes the tight bounds of the curves (the end points and the extremes of the curved segments, not the handle points). A handle point that no segment uses, such as the in handle of the first node of an open sub-path, does not count. If one side of the box has size 0, every node stores 0 on that side.
- `public (double X, double Y) FromLocal(double x, double y)` - Turns a position in the frame of the path before its rotation into the position on the screen: the turn around the center of the box.
- `public (double Dx, double Dy) ToLocalDelta(double dx, double dy)` - Turns a distance on the screen into a distance in the frame of the path before its rotation.
- `protected bool ContainsLocal(double x, double y)` - Whether the point (before any rotation) hits the path. The inside counts for the closed sub-paths, and for all sub-paths if the path has a fill (an open sub-path with a fill is filled as if it were closed). The sub-paths are counted together with the fill rule, so a sub-path inside another one is a hole. An open sub-path, or any sub-path of a path with a stroke, is also hit near its outline: within half the stroke width, but at least a few document units. The closing line of an open sub-path is not part of the outline. With width points the drawn width counts instead of the stroke width.
- `public IReadOnlyList<DocumentSubPath> ToDocumentSubPaths()` - The sub-paths in document coordinates, in the frame before the rotation. The inverse of PressToShape.Core.Shapes.PathShape.Create for the current box.
- `public IReadOnlyList<DocumentNode> ToDocumentNodes()` - The nodes of all sub-paths in document coordinates, in the frame before the rotation, as one list in flat index order (see PressToShape.Core.Shapes.PathShape.Locate).
- `public IReadOnlyList<Cubic> Segments()` - The segments of all sub-paths in document coordinates, in the frame before the rotation, in flat segment index order. A line is a cubic with its handles on its end points.
- `public (int SubPath, int Node) Locate(int flatIndex)` - Turns a flat node index into the sub-path that holds the node and the index of the node inside it.
- `public PathNode NodeAt(int flatIndex)` - The node with the flat index, as stored (fractions of the box).
- `public int FirstNodeIndex(int subPathIndex)` - The flat index of the first node of a sub-path.
- `public (int SubPath, int Segment) LocateSegment(int flatIndex)` - Turns a flat segment index into the sub-path that holds the segment and the index of the segment inside it (the segment starts at the node with that index).
- `public int FirstSegmentIndex(int subPathIndex)` - The flat index of the first segment of a sub-path.
- `public PathShape WithRotationApplied()` - The same shape (same id, appearance, name and flags) with its rotation applied to every node and handle point, so it has no rotation itself and its positions are the ones on the screen. For hit tests, drawing and the boolean operations, not for storing as the edited shape.
- `public IReadOnlyList<Cubic> SegmentsOf(DocumentSubPath line)` - The segments of one line, one for each pair of neighbouring nodes.
- `internal List<Cubic> BuildSegments(IReadOnlyList<DocumentNode> nodes, bool isClosed)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.Core.Shapes.Shape`
- Injected into `PressToShape.App.Tests.CanvasAreaViewModelNodeTests.Fixture`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.Workspace.NodeTarget`
- Injected into `PressToShape.Core.Shapes.LiveResult`
- Injected into `PressToShape.Core.Shapes.MergePath`
- Injected into `PressToShape.Core.Shapes.PathBuffer`

## RadialGradientEllipse (record)

`public readonly record RadialGradientEllipse : IEquatable<RadialGradientEllipse>`

Source: `src/PressToShape.Core/Shapes/GradientGeometry.cs:13-13`

A radial gradient in document units, in the frame of the shape before its rotation: the unit circle is mapped to the ellipse by x = CenterX + u * XX + v * YX and y = CenterY + u * XY + v * YY. The focal point is in the unit circle.

**Members**

- `public RadialGradientEllipse(double CenterX, double CenterY, double XX, double XY, double YX, double YY, double FocalX, double FocalY)` - A radial gradient in document units, in the frame of the shape before its rotation: the unit circle is mapped to the ellipse by x = CenterX + u * XX + v * YX and y = CenterY + u * XY + v * YY. The focal point is in the unit circle.
- `public double CenterX { get; init; }` - _(no documentation)_
- `public double CenterY { get; init; }` - _(no documentation)_
- `public double FocalX { get; init; }` - _(no documentation)_
- `public double FocalY { get; init; }` - _(no documentation)_
- `public double XX { get; init; }` - _(no documentation)_
- `public double XY { get; init; }` - _(no documentation)_
- `public double YX { get; init; }` - _(no documentation)_
- `public double YY { get; init; }` - _(no documentation)_

## RadialGradientPaint (record)

`public sealed record RadialGradientPaint : GradientPaint, IEquatable<RadialGradientPaint>`

Source: `src/PressToShape.Core/Shapes/GradientPaint.cs:95-144`

A gradient from a focal point to an ellipse. The ellipse is the unit circle mapped by the center and the two axes.

**Members**

- `public double MaxFocal` - The farthest the focal point is from the center, in radii, so that all renderers draw it the same way.
- `public BoxPoint Center { get; init; }` - The center of the ellipse.
- `public BoxPoint AxisX { get; init; }` - From the center to the point of the ellipse where the unit circle has (1, 0).
- `public BoxPoint AxisY { get; init; }` - From the center to the point of the ellipse where the unit circle has (0, 1).
- `public BoxPoint Focal { get; init; }` - The focal point in the unit circle, not in the box: (0, 0) is the center. At most PressToShape.Core.Shapes.RadialGradientPaint.MaxFocal away from it, see PressToShape.Core.Shapes.RadialGradientPaint.ClampFocal.
- `public BoxPoint ClampFocal(BoxPoint point)` - The nearest point that can be a focal point.

**Relationships**

- Inherits `PressToShape.Core.Shapes.GradientPaint`

## RectangleShape (record)

`public sealed record RectangleShape : Shape, IEquatable<RectangleShape>`

Source: `src/PressToShape.Core/Shapes/RectangleShape.cs:4-64`

An axis-aligned rectangle, with square or rounded corners.

**Members**

- `public CornerRadii Radii { get; init; }` - The corner radii as they were set: each one finite and not negative, 0 for square corners (the default). They are not trimmed when the rectangle is resized, so a corner that was limited gets its radius back when the rectangle grows. Drawing, hit tests, export and the editing fields use PressToShape.Core.Shapes.RectangleShape.EffectiveRadii.
- `public CornerRadii EffectiveRadii { get; }` - The radii that are used: each stored radius limited to half of the shorter side of the box.
- `protected bool ContainsLocal(double x, double y)` - Whether the point lies inside the shape's geometry before any rotation is applied.

**Relationships**

- Inherits `PressToShape.Core.Shapes.Shape`
- Injected into `PressToShape.App.Tests.CanvasInteractionContextMenuTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGroupTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGuideSnapTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionLiveShapeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartLabelTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartSizeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartSpacingTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSnapMoveTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSnapResizeTests.Scene`
- Injected into `PressToShape.App.Tests.LayerEditorTests.Fixture`
- Injected into `PressToShape.App.Tests.LayersViewModelLayerTests.Fixture`
- Injected into `PressToShape.App.Tests.LiveShapeLayersTests.Fixture`

## RoundedCorner (record)

`internal readonly record RoundedCorner : IEquatable<RoundedCorner>`

Source: `src/PressToShape.Core/Shapes/RoundedRectangleGeometry.cs:13-13`

One corner of a rounded rectangle: its radius, the corner point of the box, and where the arc starts and ends when the outline is followed clockwise. For a radius of 0 the arc is empty and PressToShape.Core.Shapes.RoundedCorner.Start and PressToShape.Core.Shapes.RoundedCorner.End are the corner point.

**Members**

- `public RoundedCorner(double Radius, (double X, double Y) Point, (double X, double Y) Start, (double X, double Y) End)` - One corner of a rounded rectangle: its radius, the corner point of the box, and where the arc starts and ends when the outline is followed clockwise. For a radius of 0 the arc is empty and PressToShape.Core.Shapes.RoundedCorner.Start and PressToShape.Core.Shapes.RoundedCorner.End are the corner point.
- `public (double X, double Y) End { get; init; }` - Where the arc ends, going on along the next edge.
- `public (double X, double Y) Point { get; init; }` - The corner point of the box.
- `public double Radius { get; init; }` - The radius used, at least 0.
- `public (double X, double Y) Start { get; init; }` - Where the arc starts, coming along the previous edge.

## RoundedRectangleGeometry (class)

`internal static class RoundedRectangleGeometry`

Source: `src/PressToShape.Core/Shapes/RoundedRectangleGeometry.cs:19-34`

The outline of a rectangle with rounded corners, in the frame before any rotation. The conversion to a path and the SVG export both start from these points, so the two outlines are the same shape.

**Members**

- `public IReadOnlyList<RoundedCorner> Corners(double x, double y, double width, double height, CornerRadii effective)` - The four corners clockwise from the top left. Pass the effective radii (see PressToShape.Core.Shapes.CornerRadii.Limited).

## Shape (record)

`public abstract record Shape : IEquatable<Shape>`

Source: `src/PressToShape.Core/Shapes/Shape.cs:13-192`

A drawable shape with a position, a size and an appearance. Immutable: change it with with. Values are validated on creation and on with.

**Members**

- `private protected Shape()` - _(no documentation)_
- `public Guid Id { get; init; }` - Identifier, unique within a document. Stays the same when the shape is edited.
- `public double X { get; init; }` - Left edge in document units.
- `public double Y { get; init; }` - Top edge in document units.
- `public double Width { get; init; }` - Width, finite and not negative. Zero is allowed.
- `public double Height { get; init; }` - Height, finite and not negative. Zero is allowed.
- `public double Rotation { get; init; }` - Rotation in degrees around the center of the box. Positive angles turn clockwise on the screen (y grows downward). Finite. Stored normalized to at least 0 and less than 360. The default is 0.
- `public Appearance Appearance { get; init; }` - Fill, stroke and opacity.
- `public string Name { get; init; }` - The name the user gave the object. Not null. Empty means the object has no name of its own, and the app shows a default text.
- `public int Number { get; init; }` - Tells objects of one type apart, as in "Path 3". Never negative. 0 means not numbered yet, see PressToShape.Core.Documents.ObjectNumbering.
- `public bool IsVisible { get; init; }` - Whether the object is shown. A hidden object is not drawn, not hit and not exported, and neither are the objects inside a hidden group.
- `public bool IsLocked { get; init; }` - Whether the object is locked. Tools decide what a lock means, the model still reports hits.
- `public PathOperationType LiveOperation { get; init; }` - How this shape is combined with the shapes below it when it is a child of a live group (see PressToShape.Core.Shapes.GroupShape.IsLive): Union adds it, Difference cuts it out, Intersection keeps only the overlap and Exclusion removes the overlap. It has no effect on the bottom child, nor outside a live group. The default is Union.
- `public IReadOnlyList<Shape> Leaves()` - The shape itself if it is not a group or is a live group (see PressToShape.Core.Shapes.GroupShape.IsLive), otherwise all shapes below the group that are not groups, bottom first.
- `public Shape MovedCopy(Func<Guid> newId, double dx, double dy)` - A copy of the shape, and of everything below it if it is a group, each with a new id from newId and moved by the distance. For a group the children get their ids first, then the group.
- `public Bounds Bounds { get; }` - The unturned box of the shape. The stroke width and the rotation are not included.
- `public double CenterX { get; }` - Horizontal center of the box. The shape turns around it.
- `public double CenterY { get; }` - Vertical center of the box. The shape turns around it.
- `public Bounds RotatedBounds { get; }` - The axis-aligned bounds of the turned box. Equal to PressToShape.Core.Shapes.Shape.Bounds without a rotation.
- `public bool Contains(double x, double y)` - Whether the point lies inside the turned shape's geometry or on its edge. The stroke is ignored.
- `protected bool ContainsLocal(double x, double y)` - Whether the point lies inside the shape's geometry before any rotation is applied.

**Relationships**

- Inherited by `PressToShape.Core.Shapes.EllipseShape`
- Inherited by `PressToShape.Core.Shapes.GroupShape`
- Inherited by `PressToShape.Core.Shapes.ImageShape`
- Inherited by `PressToShape.Core.Shapes.PathShape`
- Inherited by `PressToShape.Core.Shapes.RectangleShape`
- Inherited by `PressToShape.Core.Shapes.TextShape`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.Workspace.SelectionQueries.Node`
- Injected into `PressToShape.Core.Documents.ShapeLocation`
- Injected into `PressToShape.Core.Documents.ShapeTree.Found`
- Injected into `PressToShape.Core.Tests.Documents.LayerOperationsTests.Fixture`

## ShapeConversion (class)

`public static class ShapeConversion`

Source: `src/PressToShape.Core/Shapes/ShapeConversion.cs:6-87`

Turns shapes into paths without changing how they look, so they can be edited node by node.

**Members**

- `public PathShape? ToPath(Shape shape)` - A path that looks like the shape and keeps its id, name, flags, box, rotation and appearance. A rectangle becomes four corner nodes (closed), plus one more node for each rounded corner, which is two nodes joined by a curve. An ellipse becomes four symmetric nodes at the top, right, bottom and left with handles of 0.2761 of the width or the height, the usual circle approximation. Returns null for a path, a group and every other type, which need no conversion.

## ShapeMirroring (class)

`public static class ShapeMirroring`

Source: `src/PressToShape.Core/Shapes/ShapeMirroring.cs:7-67`

Mirrors a single shape left to right in its own frame, before its rotation.

**Members**

- `public Shape MirrorX(Shape shape)` - The shape mirrored on the vertical axis through the middle of its own, unrotated box. The box, the rotation, the id, the appearance but for the geometry of gradients, the name and the flags stay as they are, so the caller decides where the shape sits and how it is turned. A rectangle swaps the radii of its left and right corners. A path mirrors every anchor and handle point inside its box (the nodes keep their order and types, so the path runs the other way round on the screen, which no fill rule or stroke can show). An ellipse looks the same, an image shows its picture mirrored, and a text is not mirrored, because its glyphs must stay readable.

## SolidPaint (record)

`public sealed record SolidPaint : Paint, IEquatable<SolidPaint>`

Source: `src/PressToShape.Core/Shapes/Paint.cs:24-28`

A flat color.

**Members**

- `public SolidPaint(Color Color)` - A flat color.
- `public Color Color { get; init; }` - The color.
- `public Color FlatColor { get; }` - The one color that stands for the paint: the color, or the color of the first stop of a gradient.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.Color`
- Inherits `PressToShape.Core.Shapes.Paint`

## StrokeCapType (enum)

`public enum StrokeCapType`

Source: `src/PressToShape.Core/Shapes/StrokeCapType.cs:4-14`

How the ends of an open line look.

**Members**

- `public Flat` - The line stops at its end point.
- `public Round` - A half circle past the end point.
- `public Square` - Half the stroke width past the end point, with square corners.

## StrokeDash (record)

`public readonly record StrokeDash : IEquatable<StrokeDash>`

Source: `src/PressToShape.Core/Shapes/StrokeDash.cs:10-71`

How a stroke is broken into dashes. All lengths are multiples of the stroke width, so a pattern grows with the line. Immutable and compared by value; the default is a solid line.

**Members**

- `public double MinLength` - The shortest dash or gap of a custom pattern.
- `public double MaxLength` - The longest dash or gap of a custom pattern.
- `public StrokeDash Solid { get; }` - _(no documentation)_
- `public StrokeDash Dashed { get; }` - _(no documentation)_
- `public StrokeDash Dotted { get; }` - _(no documentation)_
- `public StrokeDash DashDot { get; }` - _(no documentation)_
- `public StrokeDashType Type { get; }` - _(no documentation)_
- `public double Dash { get; }` - The dash of a custom pattern, 0 for the other types.
- `public double Gap { get; }` - The gap of a custom pattern, 0 for the other types.
- `public StrokeDash Custom(double dash, double gap)` - A pattern of one dash and one gap.
- `public StrokeDash ToCustom()` - This style as a custom one with about the same look: where a user starts to change the lengths.
- `public StrokeCapType CapFor(StrokeCapType cap)` - The cap to draw with when the stroke's own cap is cap: dots are always round.
- `public IReadOnlyList<double> Pattern(StrokeCapType cap)` - The lengths of the dashes and gaps in turn, in stroke widths; empty for a solid line. A dot of length 0 is as large as its cap, so with a flat cap a dot needs a length of its own.

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenShape`

## StrokeDashType (enum)

`public enum StrokeDashType`

Source: `src/PressToShape.Core/Shapes/StrokeDashType.cs:4-20`

The style of the dashes of a stroke, see PressToShape.Core.Shapes.StrokeDash.

**Members**

- `public Solid` - An unbroken line.
- `public Dashed` - Dashes of one length.
- `public Dotted` - Round dots.
- `public DashDot` - A dash and a dot in turn.
- `public Custom` - A dash and a gap of the user's own.

## StrokeJoinType (enum)

`public enum StrokeJoinType`

Source: `src/PressToShape.Core/Shapes/StrokeJoinType.cs:4-14`

How the corners of a stroke look.

**Members**

- `public Sharp` - The outer edges run on until they meet, up to the miter limit.
- `public Round` - A rounded corner.
- `public Bevel` - A cut-off corner.

## SubPath (record)

`public sealed record SubPath : IEquatable<SubPath>`

Source: `src/PressToShape.Core/Shapes/SubPath.cs:10-45`

One run of connected nodes of a PressToShape.Core.Shapes.PathShape, open or closed. The nodes are stored the way the path stores them, as fractions of the box of the whole path (see PressToShape.Core.Shapes.PathNode). Immutable.

**Members**

- `public SubPath(ImmutableArray<PathNode> nodes, bool isClosed = false)` - Creates a sub-path.
- `public ImmutableArray<PathNode> Nodes { get; }` - The nodes in drawing order, at least two.
- `public bool IsClosed { get; }` - Whether the last node connects back to the first one.
- `public int SegmentCount { get; }` - The number of segments: the nodes minus 1 when open, the nodes when closed.
- `public ImmutableArray<WidthPoint> Widths { get; init; }` - The places where the stroke has its own width, in order. Empty for an even stroke.

## TextAlignType (enum)

`public enum TextAlignType`

Source: `src/PressToShape.Core/Shapes/TextAlignType.cs:4-14`

How the lines of a text are aligned. For point text the lines align to each other, for area text to the box.

**Members**

- `public Left` - Lines start at the left edge. The default.
- `public Center` - Lines are centered.
- `public Right` - Lines end at the right edge.

## TextFormatChange (record)

`public sealed record TextFormatChange : IEquatable<TextFormatChange>`

Source: `src/PressToShape.Core/Shapes/TextFormatChange.cs:13-38`

A change of the formatting of texts. Each value that is set replaces the one of the text, a value that is null leaves it as it is.

**Members**

- `public TextFormatChange(string? FontFamily = null, double? FontSize = null, bool? IsBold = null, bool? IsItalic = null, TextAlignType? Alignment = null, double? LineSpacing = null, double? LetterSpacing = null)` - A change of the formatting of texts. Each value that is set replaces the one of the text, a value that is null leaves it as it is.
- `public string? FontFamily { get; init; }` - The font family name, or null.
- `public double? FontSize { get; init; }` - The font size, or null.
- `public bool? IsBold { get; init; }` - Bold on or off, or null.
- `public bool? IsItalic { get; init; }` - Italic on or off, or null.
- `public TextAlignType? Alignment { get; init; }` - The alignment, or null.
- `public double? LineSpacing { get; init; }` - The line spacing multiplier, or null.
- `public double? LetterSpacing { get; init; }` - The letter spacing, or null.
- `public TextShape ApplyTo(TextShape text)` - The text with the values of this change. The same instance if nothing differs. Invalid values throw like on the text itself.

## TextLayoutResult (record)

`public sealed record TextLayoutResult : IEquatable<TextLayoutResult>`

Source: `src/PressToShape.Core/Shapes/ITextMeasurer.cs:15-15`

The result of laying out a text.

**Members**

- `public TextLayoutResult(IReadOnlyList<LaidOutLine> Lines, double Width, double Height)` - The result of laying out a text.
- `public double Height { get; init; }` - Height of all lines together in document units.
- `public IReadOnlyList<LaidOutLine> Lines { get; init; }` - The lines from top to bottom. Empty for an empty text.
- `public double Width { get; init; }` - Width of the widest line in document units.

## TextShape (record)

`public sealed record TextShape : Shape, IEquatable<TextShape>`

Source: `src/PressToShape.Core/Shapes/TextShape.cs:10-116`

A text with one font setting for the whole object. Point text (PressToShape.Core.Shapes.TextShape.IsArea false) grows with its content and its box is the measured extent, which the app writes after each measure. Area text wraps at the width of its box. The model does not measure or wrap, see ITextMeasurer.

**Members**

- `public int MaxTextLength` - The longest text the model accepts, in characters.
- `public int MaxFontFamilyLength` - The longest font family name the model accepts, in characters.
- `public double MinFontSize` - The smallest font size.
- `public double MaxFontSize` - The largest font size.
- `public double MinLineSpacing` - The smallest line spacing multiplier.
- `public double MaxLineSpacing` - The largest line spacing multiplier.
- `public double MinLetterSpacing` - The smallest letter spacing.
- `public double MaxLetterSpacing` - The largest letter spacing.
- `public string DefaultFontFamily` - The font family of a new text.
- `public double DefaultFontSize` - The font size of a new text.
- `public string Text { get; init; }` - The content. Not null, may be empty, may hold \n as a line break. At most PressToShape.Core.Shapes.TextShape.MaxTextLength characters.
- `public bool IsArea { get; init; }` - Whether this is area text (wraps at the box width) and not point text.
- `public string FontFamily { get; init; }` - The font family name as the user chose it, kept even when the font is not installed. Not empty.
- `public double FontSize { get; init; }` - Font size in document units, from PressToShape.Core.Shapes.TextShape.MinFontSize to PressToShape.Core.Shapes.TextShape.MaxFontSize.
- `public bool IsBold { get; init; }` - Whether the font is bold.
- `public bool IsItalic { get; init; }` - Whether the font is italic.
- `public TextAlignType Alignment { get; init; }` - The alignment of the lines.
- `public double LineSpacing { get; init; }` - Line spacing as a multiplier of the font's line height, from PressToShape.Core.Shapes.TextShape.MinLineSpacing to PressToShape.Core.Shapes.TextShape.MaxLineSpacing. 1 is the font's own.
- `public double LetterSpacing { get; init; }` - Extra space after each character in document units, from PressToShape.Core.Shapes.TextShape.MinLetterSpacing to PressToShape.Core.Shapes.TextShape.MaxLetterSpacing. 0 is the font's own.
- `protected bool ContainsLocal(double x, double y)` - Whether the point lies inside the shape's geometry before any rotation is applied.

**Relationships**

- Inherits `PressToShape.Core.Shapes.Shape`
- Injected into `PressToShape.App.Workspace.TextEditSession`

## WidthEditing (class)

`public static class WidthEditing`

Source: `src/PressToShape.Core/Shapes/WidthEditing.cs:12-85`

Changes the width points of one sub-path of a PressToShape.Core.Shapes.PathShape. A point is addressed by the sub-path and its index there. The nodes stay as they are. Every result is a new path, or the same instance when nothing changes.

**Members**

- `public (PathShape Path, int Index) Add(PathShape path, int subPath, double position, double factor)` - Adds a point, or sets the factor of the point already at that position. Returns the path and the index of the point.
- `public PathShape SetFactor(PathShape path, int subPath, int index, double factor)` - Gives a point another factor, clamped to 0 to PressToShape.Core.Shapes.WidthPoint.MaxFactor.
- `public (PathShape Path, int Index) Move(PathShape path, int subPath, int index, double position)` - Moves a point along its line. It may pass other points, but it stops short of landing on one. Returns the path and the new index.
- `public PathShape Delete(PathShape path, int subPath, int index)` - Removes a point.
- `public PathShape Clear(PathShape path)` - Removes every point, which gives an even stroke.
- `internal PathShape Replaced(PathShape path, IReadOnlyList<ImmutableArray<WidthPoint>> widths)` - The path with the given points on each sub-path, in the order of the sub-paths.

## WidthPoint (record)

`public readonly record WidthPoint : IEquatable<WidthPoint>`

Source: `src/PressToShape.Core/Shapes/WidthPoint.cs:10-54`

A place on a sub-path with its own stroke width. PressToShape.Core.Shapes.WidthPoint.Position is the index of the segment plus the share of that segment's length, so a point keeps its place when other segments change. PressToShape.Core.Shapes.WidthPoint.Factor is a share of the stroke width.

**Members**

- `public double MaxFactor` - A safety bound against absurd values, for example from a damaged file. It is not meant to limit drawing.
- `public int MaxPerSubPath` - The most width points one sub-path may have.
- `public WidthPoint(double position, double factor)` - _(no documentation)_
- `public double Position { get; }` - _(no documentation)_
- `public double Factor { get; }` - _(no documentation)_
- `internal ImmutableArray<WidthPoint> Checked(ImmutableArray<WidthPoint> points, int segmentCount, bool isClosed)` - _(no documentation)_

## WidthPresetType (enum)

`public enum WidthPresetType`

Source: `src/PressToShape.Core/Shapes/WidthPresetType.cs:4-12`

The line shapes of PressToShape.Core.Shapes.WidthPresets.

**Members**

- `public Even` - _(no documentation)_
- `public TaperBoth` - _(no documentation)_
- `public TaperStart` - _(no documentation)_
- `public TaperEnd` - _(no documentation)_
- `public Swell` - _(no documentation)_
- `public Nib` - _(no documentation)_

## WidthPresets (class)

`public static class WidthPresets`

Source: `src/PressToShape.Core/Shapes/WidthPresets.cs:13-103`

Common line shapes, made once as ordinary width points that replace the ones there were. On a closed line the start node counts as both ends.

**Members**

- `public PathShape Apply(PathShape path, WidthPresetType preset, double nibAngle = 45)` - _(no documentation)_

## WidthProfile (class)

`public sealed class WidthProfile`

Source: `src/PressToShape.Core/Shapes/WidthProfile.cs:13-136`

The stroke width factor at any length along a sub-path. Between the width points it changes smoothly and never overshoots them. An open end without a point of its own has the plain stroke width. On a closed line the width flows across the start, and a single point fades to the plain width half a lap away.

**Members**

- `public WidthProfile(IReadOnlyList<(double Length, double Factor)> points, double length, bool isClosed)` - _(no documentation)_
- `public WidthProfile Of(IReadOnlyList<WidthPoint> widths, ArcLengths lengths, bool isClosed)` - The profile of a sub-path that has the given segment lengths.
- `public double FactorAt(double length)` - The factor at the length from the start of the line.

## WidthReduction (class)

`public static class WidthReduction`

Source: `src/PressToShape.Core/Shapes/WidthReduction.cs:9-66`

Describes a recorded or computed width along a line with few width points.

**Members**

- `public double Tolerance` - How far the result may be from the samples, as a share of the stroke width.
- `public IReadOnlyList<WidthPoint> Reduce(IReadOnlyList<(double Length, double Factor)> samples, ArcLengths lengths, bool isClosed)` - Width points that follow the samples within PressToShape.Core.Shapes.WidthReduction.Tolerance, starting with the ends and adding the worst sample until that holds.

## WidthRemap (class)

`internal static class WidthRemap`

Source: `src/PressToShape.Core/Shapes/WidthRemap.cs:10-134`

Moves the width points of a sub-path to their new positions when its segments change.

**Members**

- `public ImmutableArray<WidthPoint> Fit(ImmutableArray<WidthPoint> widths, int segmentCount, bool isClosed)` - The points that still lie on a sub-path with this many segments, for example after opening a closed one.
- `public ImmutableArray<WidthPoint> Reversed(ImmutableArray<WidthPoint> widths, int segmentCount, bool isClosed)` - The points of a sub-path that now runs the other way. A closed sub-path keeps its first node.
- `public ImmutableArray<WidthPoint> Inserted(ImmutableArray<WidthPoint> widths, int segment, double share)` - The points after a node was added on a segment, at the given share of the segment's length.
- `public ImmutableArray<WidthPoint> Removed(DocumentSubPath before, IReadOnlyList<int> kept)` - The points after nodes were removed. A segment that joins several old ones gives each point the share of the joined lengths that lies before it. Points on the cut off ends of an open sub-path are dropped.
- `public ImmutableArray<WidthPoint> Slice(ImmutableArray<WidthPoint> widths, ArcLengths before, bool isClosed, double from, double to, ArcLengths after)` - The points of the open line cut out between two lengths, with the width the line had at both ends.

## WidthSharing (class)

`public static class WidthSharing`

Source: `src/PressToShape.Core/Shapes/WidthSharing.cs:12-51`

The width points of one line by their share of its length (0 to 1), so they can be given to lines of another shape and length.

**Members**

- `public ImmutableArray<(double Share, double Factor)> Of(DocumentSubPath line)` - The points of the line, each with its share of the length.
- `public PathShape Apply(PathShape path, IReadOnlyList<(double Share, double Factor)> points)` - The path with the points on each of its lines. No points remove those of the path.

## WidthTransfer (class)

`public static class WidthTransfer`

Source: `src/PressToShape.Core/Shapes/WidthTransfer.cs:12-168`

Gives rebuilt outlines the widths of the lines they were made from: every place of a result takes the width of the nearest place of a source, and the points are then reduced (see PressToShape.Core.Shapes.WidthReduction).

**Members**

- `public IReadOnlyList<DocumentSubPath> Apply(IReadOnlyList<DocumentSubPath> sources, IReadOnlyList<DocumentSubPath> results, double reach, double fade, Func<(double X, double Y), (double X, double Y)>? fold = null)` - The results with width points. Without width points on any source they come back as they are.
