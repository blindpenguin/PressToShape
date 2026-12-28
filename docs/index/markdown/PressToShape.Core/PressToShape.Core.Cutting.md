# PressToShape.Core.Cutting

Project: PressToShape.Core

## AreaCut (class)

`internal partial static class AreaCut`

Source: `src/PressToShape.Core/Cutting/AreaCut.Knife.cs:11-192`

Cuts the area of a filled path. Its sub-paths are grouped into parts, each an outline with its holes and whatever overlaps it. Only the parts the tool reaches are cut, the others keep their nodes.

**Members**

- `public IReadOnlyList<IReadOnlyList<DocumentSubPath>>? Cut(PathShape path, CutTool tool, CancellationToken cancellationToken)` - The objects the path becomes: the first one stays the object, the others are new ones. Each is the sub-paths of one of them. Empty if nothing is left. null if the tool does not reach the path.

## CutOperations (class)

`public partial static class CutOperations`

Source: `src/PressToShape.Core/Cutting/CutOperations.Frames.cs:8-43`

Applies a PressToShape.Core.Cutting.CutTool to the shapes of a document.

**Members**

- `public CutResult Apply(Document document, CutTool tool, IReadOnlyCollection<Guid> selectedIds, Func<Guid> newId, CancellationToken cancellationToken = default(CancellationToken))` - The document after the cut. The eraser and the knife take the selected objects (with the members of a selected group), or, without a selection, everything they reach. The scissors take the topmost outline under their point. Hidden and locked objects stay as they are, and so do text, pictures, live shapes and generators, whose types are reported.

## CutPaths (class)

`internal static class CutPaths`

Source: `src/PressToShape.Core/Cutting/CutPaths.cs:8-28`

Makes lines of curve segments.

**Members**

- `public DocumentSubPath FromSegments(IReadOnlyList<Cubic> segments)` - An open sub-path of the segments, which follow one another. A straight segment gets no handles.

## CutResult (record)

`public sealed record CutResult : IEquatable<CutResult>`

Source: `src/PressToShape.Core/Cutting/CutResult.cs:21-21`

What a cut did.

**Members**

- `public CutResult(Document Document, ImmutableArray<Guid> PieceIds, ImmutableArray<CutSkippedType> Skipped, bool IsFailed = false)` - What a cut did.
- `public Document Document { get; init; }` - The new document, or the given one if nothing was cut.
- `public bool IsFailed { get; init; }` - Whether the cut could not be computed or would pass a limit. Nothing is changed then.
- `public ImmutableArray<Guid> PieceIds { get; init; }` - The objects that were cut and the new ones made from them.
- `public ImmutableArray<CutSkippedType> Skipped { get; init; }` - The types of the objects the tool reached but does not cut, each once.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Documents.Document`

## CutSkippedType (enum)

`public enum CutSkippedType`

Source: `src/PressToShape.Core/Cutting/CutResult.cs:8-14`

A type of object that is not cut.

**Members**

- `public Text` - _(no documentation)_
- `public Picture` - _(no documentation)_
- `public LiveShape` - _(no documentation)_
- `public Generator` - _(no documentation)_

## CutTool (record)

`public sealed record CutTool : IEquatable<CutTool>`

Source: `src/PressToShape.Core/Cutting/CutTool.cs:12-77`

What a cut is made with, in document units. Immutable by convention: the lists are not changed.

**Members**

- `public CutType Type { get; }` - _(no documentation)_
- `public IReadOnlyList<IReadOnlyList<(double X, double Y)>> Lines { get; }` - The trails of the eraser or the lines of the knife. For the scissors each line is one point.
- `public double Radius { get; }` - The radius of the eraser tip, or how far from an outline the scissors still take it. Zero for the knife.
- `public double Gap { get; }` - How wide the strip is that the knife removes. Zero for a cut without a gap and for the other tools.
- `public CutTool Erase(IReadOnlyList<(double X, double Y)> trail, double radius)` - A round eraser dragged along the trail. A trail of one point is a tap.
- `public CutTool Slice(IReadOnlyList<(double X, double Y)> line, double gap = 0)` - A knife drawn along the line.
- `public CutTool SmoothSlice(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize, double gap = 0)` - A knife drawn freehand, smoothed as a brush stroke is.
- `public CutTool Break((double X, double Y) point, double tolerance)` - The scissors at a point.
- `internal CutTool With(IReadOnlyList<IReadOnlyList<(double X, double Y)>> lines)` - The same tool along other lines, as for the sources of a mirror.
- `internal IEnumerable<(double X, double Y)> Points { get; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.Core.Cutting.CutOperations.Run`

## CutType (enum)

`public enum CutType`

Source: `src/PressToShape.Core/Cutting/CutTool.cs:80-90`

The type of a cut.

**Members**

- `public Erase` - Removes what the tip covers.
- `public Slice` - Splits along a line.
- `public Break` - Breaks one outline at a point.

## GradientRebase (class)

`internal static class GradientRebase`

Source: `src/PressToShape.Core/Cutting/GradientRebase.cs:7-54`

Keeps the colors of a gradient where they are when its shape gets another box.

**Members**

- `public Paint? Apply(Paint? paint, Bounds oldBox, double rotation, Bounds newBox)` - The paint for a shape with the new box and no rotation that shows what the paint showed on the old box.

## LineCut (class)

`internal static class LineCut`

Source: `src/PressToShape.Core/Cutting/LineCut.cs:13-276`

Cuts an outline along its center: the eraser removes the stretches under its tip, the knife breaks it where it crosses, leaving out its gap there, and the scissors at the point. A closed line broken once opens there.

**Members**

- `public IReadOnlyList<DocumentSubPath>? Cut(DocumentSubPath subPath, CutTool tool)` - The lines the sub-path becomes, all open. null if the tool does not reach it.
- `public double Distance(DocumentSubPath subPath, (double X, double Y) point)` - The nearest distance from the point to the line of the sub-path.

## MirrorFold (class)

`internal static class MirrorFold`

Source: `src/PressToShape.Core/Cutting/MirrorFold.cs:8-25`

Turns a tool into the one for the sources of a mirror.

**Members**

- `public CutTool Apply(CutTool tool, MirrorSettings settings)` - The tool together with its reflections, so what is dragged over a copy cuts the source at the reflected place. With joined halves the hidden half of a source changes like the shown one, which keeps a knife across the whole shape splitting it.
