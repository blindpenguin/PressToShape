# PressToShape.Core.IO.Svg

Project: PressToShape.Core

## SvgArc (class)

`internal static class SvgArc`

Source: `src/PressToShape.Core/IO/Svg/SvgArc.cs:7-65`

An elliptical arc of path data as cubic curves, after the conversion in the SVG specification.

**Members**

- `public List<((double X, double Y) First, (double X, double Y) Second, (double X, double Y) End)> ToCubics((double X, double Y) from, double radiusX, double radiusY, double degrees, bool large, bool sweep, (double X, double Y) to)` - The curves from from to to, or none if the arc is a straight line.

## SvgColor (class)

`internal static class SvgColor`

Source: `src/PressToShape.Core/IO/Svg/SvgColor.cs:9-142`

The colors of CSS: hexadecimal, rgb(), hsl() and names.

**Members**

- `public Color? Parse(string? text)` - _(no documentation)_

## SvgImport (class)

`public static class SvgImport`

Source: `src/PressToShape.Core/IO/Svg/SvgImport.cs:15-137`

Reads SVG files and texts into layers of shapes. Nothing but the given bytes is read: no other file, no network, and no script runs. What cannot be read is left out and noted.

**Members**

- `public int MaxBytes` - The most XML that is read, after unpacking.
- `public int MaxObjects` - _(no documentation)_
- `public int MaxNodes` - _(no documentation)_
- `public int MaxDepth` - _(no documentation)_
- `public Task<SvgImportResult> ReadAsync(byte[] file, SvgImportOptions options, CancellationToken cancellation = default(CancellationToken))` - Reads an SVG file, plain or compressed.
- `public bool IsSvg(byte[] file)` - Whether the bytes are an SVG file, plain or compressed. Only the start is looked at.

## SvgImportError (enum)

`public enum SvgImportError`

Source: `src/PressToShape.Core/IO/Svg/SvgImportResult.cs:39-47`

Why nothing was read.

**Members**

- `public NotSvg` - _(no documentation)_
- `public TooLarge` - _(no documentation)_
- `public TooManyObjects` - _(no documentation)_
- `public TooManyNodes` - _(no documentation)_
- `public TooDeep` - _(no documentation)_
- `public PageTooLarge` - _(no documentation)_

## SvgImportOptions (record)

`public sealed record SvgImportOptions : IEquatable<SvgImportOptions>`

Source: `src/PressToShape.Core/IO/Svg/SvgImportResult.cs:53-57`

_(no documentation)_

**Members**

- `public SvgImportOptions(ITextMeasurer Measurer, Func<byte[], CancellationToken, Task<PictureData?>> Pictures, double MaxPageSide, string LayerName)` - _(no documentation)_
- `public ITextMeasurer Measurer { get; init; }` - Places texts.
- `public Func<byte[], CancellationToken, Task<PictureData?>> Pictures { get; init; }` - Makes a picture of the bytes of an embedded one, or null if it cannot.
- `public double MaxPageSide { get; init; }` - The longest side a page may have, in pixels.
- `public string LayerName { get; init; }` - The name of the layer for what is in no layer of the file.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Injected into `PressToShape.Core.IO.Svg.SvgReading`

## SvgImportResult (record)

`public sealed record SvgImportResult : IEquatable<SvgImportResult>`

Source: `src/PressToShape.Core/IO/Svg/SvgImportResult.cs:62-78`

What was read from an SVG file.

**Members**

- `public SvgImportResult(Bounds Page, ImmutableArray<Layer> Layers, ImmutableArray<SvgNote> Notes, SvgImportError? Error)` - What was read from an SVG file.
- `public SvgImportError? Error { get; init; }` - _(no documentation)_
- `public ImmutableArray<Layer> Layers { get; init; }` - From the bottom to the top. Empty on an error.
- `public ImmutableArray<SvgNote> Notes { get; init; }` - _(no documentation)_
- `public Bounds Page { get; init; }` - The page of the file, or the box around its content if the file gives no page size.
- `public Document ToDocument(string layerName)` - A drawing with the page as its artboard.
- `internal SvgImportResult Failure(SvgImportError error)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Geometry.Bounds`

## SvgLength (class)

`internal static class SvgLength`

Source: `src/PressToShape.Core/IO/Svg/SvgLength.cs:4-39`

Lengths in the units of CSS, as pixels at 96 per inch.

**Members**

- `public double? Parse(string? text, double percentOf = 0, double fontSize = 16)` - _(no documentation)_

## SvgMatrix (record)

`internal readonly record SvgMatrix : IEquatable<SvgMatrix>`

Source: `src/PressToShape.Core/IO/Svg/SvgMatrix.cs:6-89`

A transform as SVG writes it: x' = A x + C y + E and y' = B x + D y + F.

**Members**

- `public SvgMatrix(double A, double B, double C, double D, double E, double F)` - A transform as SVG writes it: x' = A x + C y + E and y' = B x + D y + F.
- `public double A { get; init; }` - _(no documentation)_
- `public double B { get; init; }` - _(no documentation)_
- `public double C { get; init; }` - _(no documentation)_
- `public double D { get; init; }` - _(no documentation)_
- `public double E { get; init; }` - _(no documentation)_
- `public double F { get; init; }` - _(no documentation)_
- `public SvgMatrix Identity { get; }` - _(no documentation)_
- `public SvgMatrix Translate(double x, double y)` - _(no documentation)_
- `public SvgMatrix Scale(double x, double y)` - _(no documentation)_
- `public SvgMatrix Rotate(double degrees)` - _(no documentation)_
- `public double Determinant { get; }` - _(no documentation)_
- `public bool IsFinite { get; }` - _(no documentation)_
- `public double ScaleX { get; }` - The length of the x side of a unit square after the transform.
- `public double ScaleY { get; }` - The length of the y side of a unit square after the transform.
- `public double Angle { get; }` - The direction of the x axis after the transform, in degrees.
- `public bool IsSlanted { get; }` - Whether a right angle does not stay one.
- `public bool IsMirrored { get; }` - _(no documentation)_
- `public SvgMatrix Times(SvgMatrix inner)` - The transform that applies inner first and then this one.
- `public (double X, double Y) Apply((double X, double Y) point)` - _(no documentation)_
- `public SvgMatrix Parse(string? text)` - Reads a transform attribute. A list with an error counts as far as it could be read.

**Relationships**

- Injected into `PressToShape.Core.IO.Svg.SvgScope`

## SvgNode (class)

`internal sealed class SvgNode`

Source: `src/PressToShape.Core/IO/Svg/SvgPathData.cs:8-15`

A node of an outline that is being read, in the units of the element, before any transform.

**Members**

- `public SvgNode(double x, double y)` - A node of an outline that is being read, in the units of the element, before any transform.
- `public (double X, double Y) Point { get; set; }` - _(no documentation)_
- `public (double X, double Y)? In { get; set; }` - _(no documentation)_
- `public (double X, double Y)? Out { get; set; }` - _(no documentation)_

## SvgNote (record)

`public sealed record SvgNote : IEquatable<SvgNote>`

Source: `src/PressToShape.Core/IO/Svg/SvgImportResult.cs:36-36`

_(no documentation)_

**Members**

- `public SvgNote(SvgNoteType Type, int Count, ImmutableArray<string> Details)` - _(no documentation)_
- `public int Count { get; init; }` - How often it was met.
- `public ImmutableArray<string> Details { get; init; }` - The names that belong to it, such as linked files or element names. Empty for most types.
- `public SvgNoteType Type { get; init; }` - _(no documentation)_

## SvgNoteType (enum)

`public enum SvgNoteType`

Source: `src/PressToShape.Core/IO/Svg/SvgImportResult.cs:14-32`

What an SVG file holds that is left out or changed by reading it.

**Members**

- `public Filter` - _(no documentation)_
- `public Pattern` - _(no documentation)_
- `public Marker` - _(no documentation)_
- `public GradientSpread` - _(no documentation)_
- `public DashPattern` - _(no documentation)_
- `public Slant` - _(no documentation)_
- `public MirroredText` - _(no documentation)_
- `public UnevenScale` - _(no documentation)_
- `public MixedTextStyle` - _(no documentation)_
- `public TextOnPath` - _(no documentation)_
- `public LinkedPicture` - _(no documentation)_
- `public UnreadablePicture` - _(no documentation)_
- `public StyleRule` - _(no documentation)_
- `public UnsupportedElement` - _(no documentation)_
- `public DamagedElement` - _(no documentation)_
- `public ObjectOverLimit` - _(no documentation)_

## SvgOutline (class)

`internal sealed class SvgOutline`

Source: `src/PressToShape.Core/IO/Svg/SvgPathData.cs:18-23`

One line of an outline that is being read.

**Members**

- `public List<SvgNode> Nodes { get; }` - _(no documentation)_
- `public bool IsClosed { get; set; }` - _(no documentation)_

## SvgPathData (class)

`internal static class SvgPathData`

Source: `src/PressToShape.Core/IO/Svg/SvgPathData.cs:26-215`

Reads the d attribute of a path. As SVG asks, bad data ends the path at the last good command.

**Members**

- `public List<SvgOutline> Parse(string data)` - _(no documentation)_

## SvgReading (class)

`internal partial sealed class SvgReading`

Source: `src/PressToShape.Core/IO/Svg/SvgReading.Images.cs:14-168`

One run of reading a document.

**Members**

- `public string SvgNamespace` - _(no documentation)_
- `public Task LoadPicturesAsync(CancellationToken cancellation)` - _(no documentation)_
- `public SvgReading(SvgImportOptions options, XElement root)` - _(no documentation)_
- `public SvgImportResult Read()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.IO.Svg.SvgImportOptions`

## SvgScanner (struct)

`internal struct SvgScanner`

Source: `src/PressToShape.Core/IO/Svg/SvgPathData.cs:218-330`

Takes numbers, flags and command letters off a list as SVG writes them, where separators are often left out.

**Members**

- `public SvgScanner(string text)` - Takes numbers, flags and command letters off a list as SVG writes them, where separators are often left out.
- `public bool AtEnd { get; }` - _(no documentation)_
- `public bool TryLetter(out char letter)` - _(no documentation)_
- `public bool TryFlag(out bool flag)` - _(no documentation)_
- `public bool TryNumbers(scoped Span<double> numbers)` - _(no documentation)_
- `public bool TryNumber(out double number)` - _(no documentation)_
- `public string Rest()` - The text that is left, without separators in front.

## SvgScope (record)

`internal readonly record SvgScope : IEquatable<SvgScope>`

Source: `src/PressToShape.Core/IO/Svg/SvgReading.cs:13-13`

Where an element is read: the transform into the document, the style above it, and how deep it is.

**Members**

- `public SvgScope(SvgMatrix Matrix, SvgStyle Style, double ViewWidth, double ViewHeight, int Depth)` - Where an element is read: the transform into the document, the style above it, and how deep it is.
- `public int Depth { get; init; }` - _(no documentation)_
- `public SvgMatrix Matrix { get; init; }` - _(no documentation)_
- `public SvgStyle Style { get; init; }` - _(no documentation)_
- `public double ViewHeight { get; init; }` - _(no documentation)_
- `public double ViewWidth { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.IO.Svg.SvgMatrix`
- Depends on (constructor) `PressToShape.Core.IO.Svg.SvgStyle`

## SvgStyle (class)

`internal sealed class SvgStyle`

Source: `src/PressToShape.Core/IO/Svg/SvgStyles.cs:10-46`

The values of the style properties that hold for one element.

**Members**

- `public SvgStyle Empty { get; }` - _(no documentation)_
- `public string? this[string property] { get; }` - _(no documentation)_
- `public SvgStyle Child(IReadOnlyDictionary<string, string> declared)` - The style of an element below this one, from the declarations that apply to it.

**Relationships**

- Injected into `PressToShape.Core.IO.Svg.SvgScope`

## SvgStyleSheet (class)

`internal sealed class SvgStyleSheet`

Source: `src/PressToShape.Core/IO/Svg/SvgStyles.cs:52-244`

The rules of the <style> elements, and what they, the presentation attributes and the style attribute declare for an element. Selectors by type, class and id are understood, also in lists. Other selectors and at-rules are left out and counted.

**Members**

- `public int Ignored { get; private set; }` - How many rules were left out because they are not understood.
- `public void Add(string css)` - _(no documentation)_
- `public Dictionary<string, string> Declared(XElement element)` - What holds for the element: attributes, then rules by weight and order, then style, then what is marked important.
