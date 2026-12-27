# PressToShape.Core.IO

Project: PressToShape.Core

## ArtboardDto (class)

`internal sealed class ArtboardDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:45-54`

_(no documentation)_

**Members**

- `public double? Width { get; set; }` - _(no documentation)_
- `public double? Height { get; set; }` - _(no documentation)_

## FileDto (class)

`internal sealed class FileDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:8-32`

_(no documentation)_

**Members**

- `public string? Format { get; set; }` - _(no documentation)_
- `public int? Version { get; set; }` - _(no documentation)_
- `public ArtboardDto? Artboard { get; set; }` - _(no documentation)_
- `public List<LayerDto?>? Layers { get; set; }` - _(no documentation)_
- `public List<ImageDto?>? Images { get; set; }` - _(no documentation)_
- `public List<string?>? Palette { get; set; }` - _(no documentation)_
- `public List<GuideDto?>? Guides { get; set; }` - _(no documentation)_

## GeneratorDto (class)

`internal sealed class GeneratorDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:352-359`

_(no documentation)_

**Members**

- `public double? OriginX { get; set; }` - _(no documentation)_
- `public double? OriginY { get; set; }` - _(no documentation)_
- `public Dictionary<string, JsonElement>? Values { get; set; }` - _(no documentation)_

## GradientDto (class)

`internal sealed class GradientDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:411-440`

_(no documentation)_

**Members**

- `public string? Type { get; set; }` - _(no documentation)_
- `public List<GradientStopDto?>? Stops { get; set; }` - _(no documentation)_
- `public double[]? Start { get; set; }` - _(no documentation)_
- `public double[]? End { get; set; }` - _(no documentation)_
- `public double[]? Center { get; set; }` - _(no documentation)_
- `public double[]? AxisX { get; set; }` - _(no documentation)_
- `public double[]? AxisY { get; set; }` - _(no documentation)_
- `public double[]? Focal { get; set; }` - _(no documentation)_

## GradientStopDto (class)

`internal sealed class GradientStopDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:442-447`

_(no documentation)_

**Members**

- `public double? Position { get; set; }` - _(no documentation)_
- `public string? Color { get; set; }` - _(no documentation)_

## GuideDto (class)

`internal sealed class GuideDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:34-43`

_(no documentation)_

**Members**

- `public string? Orientation { get; set; }` - _(no documentation)_
- `public double? Position { get; set; }` - _(no documentation)_

## ImageDto (class)

`internal sealed class ImageDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:309-313`

_(no documentation)_

**Members**

- `public string? Id { get; set; }` - _(no documentation)_

## LayerDto (class)

`internal sealed class LayerDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:56-77`

_(no documentation)_

**Members**

- `public string? Id { get; set; }` - _(no documentation)_
- `public string? Name { get; set; }` - _(no documentation)_
- `public bool? Visible { get; set; }` - _(no documentation)_
- `public bool? Locked { get; set; }` - _(no documentation)_
- `public double? Opacity { get; set; }` - _(no documentation)_
- `public SketchDto? Sketch { get; set; }` - _(no documentation)_
- `public List<ShapeDto?>? Shapes { get; set; }` - _(no documentation)_

## MaskDto (class)

`internal sealed class MaskDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:339-349`

_(no documentation)_

**Members**

- `public string? Type { get; set; }` - _(no documentation)_
- `public bool? Invert { get; set; }` - _(no documentation)_
- `public bool? Linked { get; set; }` - _(no documentation)_

## MirrorDto (class)

`internal sealed class MirrorDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:315-337`

_(no documentation)_

**Members**

- `public double? X { get; set; }` - _(no documentation)_
- `public double? Y { get; set; }` - _(no documentation)_
- `public double? Angle { get; set; }` - _(no documentation)_
- `public bool? SecondAxis { get; set; }` - _(no documentation)_
- `public bool? JoinHalves { get; set; }` - _(no documentation)_
- `public string? Keep1 { get; set; }` - _(no documentation)_
- `public string? Keep2 { get; set; }` - _(no documentation)_

## NodeDto (class)

`internal sealed class NodeDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:379-409`

_(no documentation)_

**Members**

- `public double? X { get; set; }` - _(no documentation)_
- `public double? Y { get; set; }` - _(no documentation)_
- `public double? InX { get; set; }` - _(no documentation)_
- `public double? InY { get; set; }` - _(no documentation)_
- `public double? OutX { get; set; }` - _(no documentation)_
- `public double? OutY { get; set; }` - _(no documentation)_
- `public string? Type { get; set; }` - _(no documentation)_

## PaletteFile (class)

`public static class PaletteFile`

Source: `src/PressToShape.Core/IO/PaletteFile.cs:48-168`

Reads and writes palette files. The content of a file is untrusted: PressToShape.Core.IO.PaletteFile.Read returns an error for bad content.

**Members**

- `public int MaxBytes` - The largest content PressToShape.Core.IO.PaletteFile.Read accepts, in bytes.
- `public int MaxColors` - The most distinct colors a file may have.
- `public PaletteReadResult Read(ReadOnlySpan<byte> bytes)` - Reads a palette. The format is taken from the content: a first line GIMP Palette means GPL, anything else is HEX. A color that appears twice is kept once.
- `public byte[] Write(IReadOnlyList<Color> colors, PaletteFormat format, string name)` - Writes a palette as UTF-8 with LF line ends. GPL drops alpha; HEX writes it for colors that are not opaque.

## PaletteFormat (enum)

`public enum PaletteFormat`

Source: `src/PressToShape.Core/IO/PaletteFile.cs:12-19`

The formats of a palette file.

**Members**

- `public Gpl` - The GIMP palette text format (.gpl). It has no alpha.
- `public Hex` - One color per line as rrggbb or rrggbbaa (.hex).

## PaletteReadError (enum)

`public enum PaletteReadError`

Source: `src/PressToShape.Core/IO/PaletteFile.cs:22-38`

Why a palette file was refused.

**Members**

- `public None` - The file was read.
- `public TooLarge` - The content is larger than PressToShape.Core.IO.PaletteFile.MaxBytes.
- `public BadLine` - A line is not a color.
- `public NoColors` - The file has no colors.
- `public TooManyColors` - The file has more than PressToShape.Core.IO.PaletteFile.MaxColors distinct colors.

## PaletteReadResult (record)

`public sealed record PaletteReadResult : IEquatable<PaletteReadResult>`

Source: `src/PressToShape.Core/IO/PaletteFile.cs:45-45`

The outcome of PressToShape.Core.IO.PaletteFile.Read.

**Members**

- `public PaletteReadResult(ImmutableArray<Color> Colors, PaletteReadError Error, int Line = 0, string? Name = null)` - The outcome of PressToShape.Core.IO.PaletteFile.Read.
- `public ImmutableArray<Color> Colors { get; init; }` - The distinct colors in file order. Empty if the file was refused.
- `public PaletteReadError Error { get; init; }` - Why the file was refused, or PressToShape.Core.IO.PaletteReadError.None.
- `public int Line { get; init; }` - The line that is not a color, counted from 1. 0 for any other outcome.
- `public string? Name { get; init; }` - The name of a GPL file that has one.

## ProjectFile (class)

`public partial static class ProjectFile`

Source: `src/PressToShape.Core/IO/ProjectFile.Container.cs:13-175`

PressToShape's own project format: UTF-8 JSON with a format name and a version number. Reading treats the content as untrusted: it is size-checked, parsed with a depth limit and validated by the document model itself. PressToShape.Core.IO.ProjectFile.Read never throws for bad content, it returns an error.

**Members**

- `public int MaxPathNodes` - The most nodes one path in a file may have, over all its sub-paths together.
- `public long MaxSketchBytes` - The most bytes of sketch tiles a container may unpack to.
- `public int FormatVersion` - The newest format version this code reads, and the one it writes.
- `public long MaxBytes` - The largest content PressToShape.Core.IO.ProjectFile.Read accepts, in bytes.
- `public long MaxUnpackedBytes` - The largest content of a container once it is unpacked, in bytes.
- `public byte[] Write(Document document)` - Writes the document as a ZIP container: drawing.json and a file for each picture.
- `public bool Fits(Document document)` - Whether the written document would be small enough to be read again.
- `public byte[]? TryWrite(Document document)` - Writes the document as PressToShape.Core.IO.ProjectFile.Write does, or returns null if it is over a limit and could not be read again. Use it wherever a file is saved.
- `public ProjectFileResult Read(ReadOnlyMemory<byte> content)` - Reads a document: a container, or a plain JSON file of an older version. Returns an error result for anything that is not a valid project file.

## ProjectFileError (enum)

`public enum ProjectFileError`

Source: `src/PressToShape.Core/IO/ProjectFileError.cs:4-23`

Why a project file could not be read. The app turns each value into a translated message.

**Members**

- `public NotProjectFile` - The content is not a PressToShape project file: not JSON, wrong format name or a missing entry.
- `public NewerVersion` - The file was written by a newer version of the format than this reader knows.
- `public UnsupportedFormat` - The content is in an old format that is no longer read.
- `public TooLarge` - The content is larger than PressToShape.Core.IO.ProjectFile.MaxBytes.
- `public UnknownShapeType` - A shape has a type this version does not know.
- `public InvalidValue` - A value is not valid for the document model, for example a negative width or a duplicate id.

## ProjectFileResult (record)

`public sealed record ProjectFileResult : IEquatable<ProjectFileResult>`

Source: `src/PressToShape.Core/IO/ProjectFileResult.cs:9-20`

The outcome of reading a project file: either a document or an error.

**Members**

- `public ProjectFileResult(Document? Document, ProjectFileError? Error, string? Detail)` - The outcome of reading a project file: either a document or an error.
- `public string? Detail { get; init; }` - A technical English hint for logs, for example the entry that was wrong. Not meant to be shown as is.
- `public Document? Document { get; init; }` - The document, or null if reading failed.
- `public ProjectFileError? Error { get; init; }` - The reason for the failure, or null if reading succeeded.
- `public bool SketchDataMissing { get; init; }` - Whether a part of a sketch was lost or damaged. That part of the read document is empty.
- `public bool Succeeded { get; }` - Whether a document was read.
- `internal ProjectFileResult Success(Document document)` - _(no documentation)_
- `internal ProjectFileResult Failure(ProjectFileError error, string detail)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Documents.Document`

## ShapeDto (class)

`internal sealed class ShapeDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:96-307`

_(no documentation)_

**Members**

- `public string? Type { get; set; }` - _(no documentation)_
- `public string? Id { get; set; }` - _(no documentation)_
- `public int? Number { get; set; }` - _(no documentation)_
- `public double? X { get; set; }` - _(no documentation)_
- `public double? Y { get; set; }` - _(no documentation)_
- `public double? Width { get; set; }` - _(no documentation)_
- `public double? Height { get; set; }` - _(no documentation)_
- `public string? Fill { get; set; }` - _(no documentation)_
- `public string? Stroke { get; set; }` - _(no documentation)_
- `public GradientDto? FillGradient { get; set; }` - _(no documentation)_
- `public GradientDto? StrokeGradient { get; set; }` - _(no documentation)_
- `public double? StrokeWidth { get; set; }` - _(no documentation)_
- `public string? StrokeCap { get; set; }` - _(no documentation)_
- `public string? StrokeJoin { get; set; }` - _(no documentation)_
- `public string? StrokeDash { get; set; }` - _(no documentation)_
- `public double? DashLength { get; set; }` - _(no documentation)_
- `public double? GapLength { get; set; }` - _(no documentation)_
- `public double? Opacity { get; set; }` - _(no documentation)_
- `public double? Rotation { get; set; }` - _(no documentation)_
- `public string? Name { get; set; }` - _(no documentation)_
- `public bool? Visible { get; set; }` - _(no documentation)_
- `public bool? Locked { get; set; }` - _(no documentation)_
- `public List<double?>? Radii { get; set; }` - _(no documentation)_
- `public List<NodeDto?>? Nodes { get; set; }` - _(no documentation)_
- `public List<SubPathDto?>? SubPaths { get; set; }` - _(no documentation)_
- `public bool? Closed { get; set; }` - _(no documentation)_
- `public List<List<double>?>? Widths { get; set; }` - _(no documentation)_
- `public string? FillRule { get; set; }` - _(no documentation)_
- `public bool? Live { get; set; }` - _(no documentation)_
- `public string? Op { get; set; }` - _(no documentation)_
- `public GeneratorDto? Generator { get; set; }` - _(no documentation)_
- `public MirrorDto? Mirror { get; set; }` - _(no documentation)_
- `public MaskDto? Mask { get; set; }` - _(no documentation)_
- `public List<ShapeDto?>? Children { get; set; }` - _(no documentation)_
- `public string? Text { get; set; }` - _(no documentation)_
- `public bool? Area { get; set; }` - _(no documentation)_
- `public string? Font { get; set; }` - _(no documentation)_
- `public double? FontSize { get; set; }` - _(no documentation)_
- `public bool? Bold { get; set; }` - _(no documentation)_
- `public bool? Italic { get; set; }` - _(no documentation)_
- `public string? Align { get; set; }` - _(no documentation)_
- `public double? LineSpacing { get; set; }` - _(no documentation)_
- `public double? LetterSpacing { get; set; }` - _(no documentation)_
- `public string? Image { get; set; }` - _(no documentation)_
- `public double[]? Crop { get; set; }` - _(no documentation)_
- `public bool? Flipped { get; set; }` - _(no documentation)_

## SketchDto (class)

`internal sealed class SketchDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:79-94`

_(no documentation)_

**Members**

- `public double? Left { get; set; }` - _(no documentation)_
- `public double? Top { get; set; }` - _(no documentation)_
- `public double? Scale { get; set; }` - _(no documentation)_
- `public List<int[]?>? Tiles { get; set; }` - _(no documentation)_
- `public ShapeDto? Reference { get; set; }` - _(no documentation)_

## SubPathDto (class)

`internal sealed class SubPathDto`

Source: `src/PressToShape.Core/IO/ProjectFileDtos.cs:362-376`

_(no documentation)_

**Members**

- `public List<NodeDto?>? Nodes { get; set; }` - _(no documentation)_
- `public bool? Closed { get; set; }` - _(no documentation)_
- `public List<List<double>?>? Widths { get; set; }` - _(no documentation)_

## SvgExport (class)

`public partial static class SvgExport`

Source: `src/PressToShape.Core/IO/SvgExport.Gradient.cs:9-72`

Exports a document as SVG 1.1. The artboard becomes the viewport, every visible layer one group (marked as an Inkscape layer), every shape a rect, ellipse or path and every group a g around its children. A live shape is one path with its result. Hidden shapes and the shapes below hidden groups are left out. There is no background unless a white one is asked for, and the output holds no scripts and no external references: each picture is in the file once, as data. Sketch layers are left out unless asked for.

**Members**

- `public byte[] ToUtf8(Document document, ITextMeasurer measurer, bool whiteBackground = false, bool includeSketches = false)` - Writes the document as UTF-8 SVG without a byte order mark. The measurer gives the lines of each text, so the line breaks of an area text are the ones of the editor and not left to the viewer.
