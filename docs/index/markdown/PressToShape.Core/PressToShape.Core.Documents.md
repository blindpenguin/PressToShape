# PressToShape.Core.Documents

Project: PressToShape.Core

## ArrangeOperations (class)

`internal static class ArrangeOperations`

Source: `src/PressToShape.Core/Documents/ArrangeOperations.cs:14-149`

Changes the stacking order of shapes among their siblings (the shapes of one layer or of one group). Nothing changes its parent. The mask of a mask group stays on top.

**Members**

- `public Document Arrange(Document document, IReadOnlySet<Guid> ids, ArrangeType type)` - Moves the shapes. Shapes with different parents are arranged each among their own siblings. The selected siblings keep their order among themselves. Returns the same document if no shape changes its place.
- `public Document MoveAbove(Document document, Guid id, Guid targetId)` - Puts the shape directly above another shape that has the same parent. Returns the same document if it is there already.

## ArrangeType (enum)

`public enum ArrangeType`

Source: `src/PressToShape.Core/Documents/ArrangeType.cs:4-17`

How PressToShape.Core.Documents.Document.Arrange changes the stacking order of shapes among their siblings.

**Members**

- `public ToFront` - Above all siblings.
- `public Forward` - One place up, past the next sibling that is not moved.
- `public Backward` - One place down, past the next sibling that is not moved.
- `public ToBack` - Below all siblings.

## ContainerOperations (class)

`internal static class ContainerOperations`

Source: `src/PressToShape.Core/Documents/ContainerOperations.cs:14-163`

The rules that the commands on container objects (generators and mirrors) have in common. A container is a group that draws something else than its children, which are its sources. A failure changes nothing, and the input is never changed.

**Members**

- `public PathOperationResult Invalid()` - _(no documentation)_
- `public bool IsUsable(Document document, Found found)` - _(no documentation)_
- `public List<Found>? Sources(Document document, IReadOnlyList<Guid> ids)` - _(no documentation)_
- `public Found? Find(Document document, Guid id, ContainerType type)` - _(no documentation)_
- `public ImmutableArray<Shape> AsChildren(IEnumerable<Found> sources)` - _(no documentation)_
- `public PathOperationResult Make(Document document, IReadOnlyList<Found> sources, GroupShape container)` - _(no documentation)_
- `public PathOperationResult Add(Document document, Guid containerId, IReadOnlyList<Guid> ids, ContainerType type)` - _(no documentation)_
- `public PathOperationResult Remove(Document document, Guid sourceId, ContainerType type)` - _(no documentation)_
- `public PathOperationResult Change(Document document, Guid containerId, ContainerType type, Func<GroupShape, GroupShape> change)` - _(no documentation)_
- `public PathOperationResult Expand(Document document, Guid containerId, ContainerType type, Func<Guid> newId, Func<GroupShape, Func<Shape, Shape>, ImmutableArray<Shape>> build)` - Replaces the container with a normal group of the built shapes, which keeps its id, name and flags. The build gets a function that makes an ordinary shape of its own from one that the container draws: a group has no opacity, so that of the container goes into it.
- `public PathOperationResult Release(Document document, Guid containerId, ContainerType type)` - _(no documentation)_

## ContainerType (record)

`internal sealed record ContainerType : IEquatable<ContainerType>`

Source: `src/PressToShape.Core/Documents/ContainerType.cs:9-9`

What tells one type of container object apart for PressToShape.Core.Documents.ContainerOperations.

**Members**

- `public ContainerType(Func<GroupShape, bool> Matches, Func<GroupShape, string?> SourcesProblem)` - What tells one type of container object apart for PressToShape.Core.Documents.ContainerOperations.
- `public Func<GroupShape, bool> Matches { get; init; }` - Whether a group is a container of this type.
- `public Func<GroupShape, string?> SourcesProblem { get; init; }` - Why the children of a group cannot be the sources of such a container, or null.

## DefaultPalette (class)

`public static class DefaultPalette`

Source: `src/PressToShape.Core/Documents/DefaultPalette.cs:7-21`

The built-in palette: greys, and a light and a dark shade of the main hues.

**Members**

- `public ImmutableArray<Color> Colors { get; }` - The colors, light shades before the dark ones of each group.

## Document (record)

`public sealed record Document : IEquatable<Document>`

Source: `src/PressToShape.Core/Documents/Document.cs:14-549`

A drawing: an artboard and a stack of layers. Immutable: every edit method returns a new document and leaves this one unchanged. Unchanged layers are shared between the two. A document always has at least one layer.

**Members**

- `public double ArtboardWidth { get; init; }` - Artboard width in document units. Finite and greater than zero.
- `public double ArtboardHeight { get; init; }` - Artboard height in document units. Finite and greater than zero.
- `public ImmutableArray<Layer> Layers { get; init; }` - The layers in stacking order, bottom first. At least one layer, and layer and shape ids are unique in the document.
- `public ImmutableArray<Color> Palette { get; init; }` - The swatches saved with the document, in the order the user added them. No colour appears twice.
- `public ImmutableArray<Guide> Guides { get; init; }` - The guides that were dragged out of the rulers, in the order they were made. Positions are finite and ids are unique.
- `public Document Create(string firstLayerName)` - Creates a 1200 x 800 document with one visible, unlocked layer.
- `public Document WithArtboardSize(double width, double height)` - Returns a document with a new artboard size.
- `public Document ResizeArtboard(double width, double height, double anchorX, double anchorY)` - Returns a document with a new artboard size in which the content keeps its distance to the anchor: every shape, hidden and locked ones too, and every guide moves along. Nothing is scaled. Returns this document if the size is the same.
- `public Document AddGuide(Guide guide)` - Returns a document with the guide added at the end.
- `public Document MoveGuide(Guid guideId, double position)` - Returns a document in which the guide is at this position. Returns this document if there is no such guide or it is there already.
- `public Document RemoveGuide(Guid guideId)` - Returns a document without the guide. Returns this document if there is no such guide.
- `public Guide? FindGuide(Guid guideId)` - The guide with this id, or null.
- `public Document AddSwatch(Color color)` - Returns a document with the colour added at the end of the palette. Returns this document if the palette has the colour.
- `public Document AddSwatches(IEnumerable<Color> colors)` - Returns a document with the colours the palette does not have yet added at its end, in order. Returns this document if it has them all.
- `public Document ReplacePalette(IEnumerable<Color> colors)` - Returns a document with these colours as its palette. Returns this document if the palette already is that.
- `public Document RemoveSwatchAt(int index)` - Returns a document without the swatch at this index.
- `public Document AddLayer(Layer layer)` - Returns a document with the layer added above all existing layers.
- `public Document InsertLayer(int index, Layer layer)` - Returns a document with the layer inserted so that it has this index (0 is the bottom, the layer count is the top).
- `public Document MoveLayerToIndex(Guid layerId, int index)` - Returns a document in which the layer has this index (0 is the bottom). Returns this document if it has it already.
- `public Document MoveLayerAbove(Guid layerId, Guid targetId)` - Returns a document in which the layer is directly above targetId. Returns this document if it is there already.
- `public Document DuplicateLayer(Guid layerId, Guid newLayerId, string name, Func<Guid> newShapeId)` - Returns a document with a copy of the layer directly above it: same flags, a copy of every shape and group below it, and new ids for the copy and everything in it.
- `public Document SetLayerOpacity(Guid layerId, double opacity)` - Gives the layer an opacity from 0 to 1. Returns this document if it has it already.
- `public Document MergeLayerDown(Guid layerId, Guid? referenceLayerId = null)` - Returns a document in which the layer's shapes are on top of the layer below and the layer is gone. The lower layer keeps its id, name and flags.
- `public Document MergeVisibleLayers(IReadOnlySet<Guid>? referenceLayerIds = null)` - Merges each run of neighboring layers that are visible, not locked and of one type. Returns this document if there is none. For a run of sketch layers with several reference pictures, referenceLayerIds names the one to keep.
- `public IReadOnlyList<ImmutableArray<Layer>> MergeableLayerRuns()` - The runs of layers that PressToShape.Core.Documents.Document.MergeVisibleLayers would merge.
- `public Document MoveShapesToLayer(IReadOnlySet<Guid> ids, Guid layerId)` - Returns a document in which the shapes, nested ones included, are top-level shapes at the top of the layer, in their old document order. A group that loses its last child goes with it. Returns this document if ids is empty.
- `public Document RemoveLayer(Guid layerId)` - Returns a document without the layer and its shapes.
- `public Document UpdateLayer(Guid layerId, Func<Layer, Layer> change)` - Returns a document in which the layer is replaced by the result of change.
- `public Document AddShape(Guid layerId, Shape shape)` - Returns a document with the shape added above the existing shapes of the layer.
- `public Document UpdateShape(Guid shapeId, Func<Shape, Shape> change)` - Returns a document in which the shape is replaced by the result of change. Its place in the stack stays.
- `public Document AddShapes(Guid containerId, IEnumerable<Shape> shapes)` - Returns a document with the shapes added above the existing shapes of a layer or of a group, in the given order. In a mask group they are added directly below the mask, which stays on top (in a clip group on top, above the content). The box of a group and of its enclosing groups follows. One pass, however many shapes.
- `public Document UpdateShapes(IReadOnlyDictionary<Guid, Shape> replacements)` - Returns a document in which every shape or group whose id is a key of replacements is replaced by its value. Their places in the stack stay, and the boxes of the groups around them follow. One pass over the document, however many shapes change.
- `public Document RemoveShapes(IReadOnlySet<Guid> shapeIds)` - Returns a document without the shapes with these ids, wherever they are. A group that loses its last child goes with it. One pass over the document.
- `public Document RemoveShape(Guid shapeId)` - Returns a document without the shape.
- `public bool IsMaskObject(Guid shapeId)` - Whether the id is that of the mask of a mask group (see PressToShape.Core.Shapes.GroupShape.Mask).
- `public ShapeLocation? FindShape(Guid shapeId)` - Finds a shape or group, wherever it is, with its layer and its closest group. Returns null if no shape has this id.
- `public IReadOnlyList<Shape> HitTest(double x, double y, Guid? enteredGroupId = null)` - Returns the shapes whose geometry contains the point, topmost first. A group is never returned, its shapes are. Shapes of hidden layers, hidden shapes and the shapes of hidden groups are skipped. Locked shapes and the shapes of locked layers and groups are included, tools decide what to do with them. The stroke width is ignored. A live shape is hit only where its result is, so a hole in it lets the click through (see PressToShape.Core.Documents.ShapeTree.HitTest). Its children are returned, so the click maps to the live shape.
- `public Document Group(IReadOnlyList<Guid> ids, Guid groupId)` - Returns a document in which the shapes are replaced by one new group with the id groupId. The group takes the stack position of the topmost shape, and the shapes keep their order.
- `public Document Ungroup(IReadOnlySet<Guid> groupIds)` - Returns a document in which each group is replaced by its children, in place, one level. The group's own name and flags are dropped.
- `public Document Arrange(IReadOnlySet<Guid> ids, ArrangeType type)` - Returns a document in which the shapes are moved in the stacking order of their siblings (the shapes of the same layer or group). Shapes with different parents are arranged each among their own siblings, and the moved shapes keep their order. No shape changes its parent. Returns this document if nothing changes.
- `public Document MoveAbove(Guid id, Guid targetId)` - Returns a document in which the shape is directly above targetId. Returns this document if it is there already.
- `public Document SetHidden(IReadOnlySet<Guid> ids, bool hidden)` - Returns a document in which the shapes are hidden (hidden true) or shown. A group's flag is its own, its children keep theirs. Returns this document if nothing changes.
- `public Document SetLocked(IReadOnlySet<Guid> ids, bool locked)` - Returns a document in which the shapes are locked or unlocked. A group's flag is its own. Returns this document if nothing changes.
- `public Document ShowAll()` - Returns a document in which every shape and group, nested ones included, is shown. Layers are not changed.
- `public Document UnlockAll()` - Returns a document in which every shape and group, nested ones included, is unlocked. Layers are not changed.
- `public Document Rename(Guid id, string name)` - Returns a document in which the shape has this name. An empty or blank name means "no name". Returns this document if the name is the same.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Editor.ExportViewModel`
- Injected into `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.Workspace.RecoveryContent`
- Injected into `PressToShape.Core.Cutting.CutResult`
- Injected into `PressToShape.Core.Documents.PathOperationResult`
- Injected into `PressToShape.Core.History.DocumentHistory`
- Injected into `PressToShape.Core.IO.ProjectFileResult`
- Injected into `PressToShape.Core.Tests.Documents.LayerOperationsTests.Fixture`

## DocumentValidation (class)

`internal static class DocumentValidation`

Source: `src/PressToShape.Core/Documents/DocumentValidation.cs:11-254`

The rules a document's layers must follow. A broken value never becomes a document.

**Members**

- `public int MaxMirrorSources` - The most sources a mirror may have.
- `public int MaxMirrorSourceNodes` - The most nodes the sources of a mirror may have in all, so a hostile file cannot exhaust memory.
- `public ImmutableArray<Layer> Validated(ImmutableArray<Layer> layers)` - Returns the layers if they are valid: at least one layer, no null layer or shape, layer ids unique, shape and group ids unique over the whole tree, groups nested at most PressToShape.Core.Documents.ShapeTree.MaxDepth levels, and every group with the box and the rotation that follow from its children. The children of a live group are rectangles, ellipses and closed paths, at most PressToShape.Core.Shapes.GroupShape.MaxLiveChildren of them with at most PressToShape.Core.Shapes.GroupShape.MaxLiveNodes nodes in all.
- `public ImmutableArray<Guide> ValidatedGuides(ImmutableArray<Guide> guides)` - Returns the guides if they are valid: none null and the ids unique. A default array means no guides.
- `public string? LiveChildrenProblem(GroupShape live)` - Why the children of a live group are not allowed, or null if they are: rectangles, ellipses and closed paths only, at most PressToShape.Core.Shapes.GroupShape.MaxLiveChildren of them with at most PressToShape.Core.Shapes.GroupShape.MaxLiveNodes nodes in all (a rectangle counts as 8, an ellipse as 4). The commands use it to refuse before they build a group that the document would not accept.
- `public string? GeneratorSourcesProblem(GroupShape generator)` - Why the children of a generator are not allowed, or null if they are: no generator at any depth, at most PressToShape.Core.Shapes.GroupShape.MaxLiveChildren of them with at most PressToShape.Core.Shapes.GroupShape.MaxLiveNodes path nodes in all.
- `internal string? MirrorSourcesProblem(GroupShape mirror)` - What is wrong with the group as the sources of a mirror, or null.

## FlagOperations (class)

`internal static class FlagOperations`

Source: `src/PressToShape.Core/Documents/FlagOperations.cs:10-78`

Hide, lock and rename shapes and groups. A group's flags are its own: its children keep theirs. Layers are not touched.

**Members**

- `public Document SetHidden(Document document, IReadOnlySet<Guid> ids, bool hidden)` - Shows or hides the shapes. Returns the same document if nothing changes.
- `public Document SetLocked(Document document, IReadOnlySet<Guid> ids, bool locked)` - Locks or unlocks the shapes. Returns the same document if nothing changes.
- `public Document ShowAll(Document document)` - Shows every shape and group, nested ones included. Returns the same document if everything is shown.
- `public Document UnlockAll(Document document)` - Unlocks every shape and group, nested ones included. Returns the same document if nothing is locked.
- `public Document Rename(Document document, Guid id, string name)` - Gives the shape a name. A name that is empty or only spaces becomes the empty string, which means "no name". Returns the same document if the name is the same.

## GeneratorOperations (class)

`public partial static class GeneratorOperations`

Source: `src/PressToShape.Core/Documents/GeneratorOperations.Expand.cs:10-43`

The commands on generators (see PressToShape.Core.Shapes.GroupShape.Generator). Every method checks the shapes first and returns a failure without changing anything if they cannot be used. The result is a new document, the input is never changed.

**Members**

- `public PathOperationResult Expand(Document document, Guid generatorId, Func<Guid> newId, CancellationToken cancellationToken = default(CancellationToken))` - Replaces a generator with a normal group of ordinary shapes that look like its copies: one shape for each copy, or a group for a copy of several shapes. The group keeps the id, name and flags of the generator. A group has no opacity, so the opacity of the generator is multiplied into each shape. Without a copy the failure is PressToShape.Core.Documents.PathOperationFailure.Empty.
- `public PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, Guid newId, int seed)` - Replaces the shapes with one generator that has them as its sources, lowest first, at the place of the lowest one. It is a 3 by 3 grid without variation around the middle of the shapes. The shapes must be visible and not locked, none may be a generator or hold one, or be inside a live shape or a generator.
- `public PathOperationResult Release(Document document, Guid generatorId)` - Replaces a generator with its sources, unchanged, at the same place.
- `public PathOperationResult Add(Document document, Guid generatorId, IReadOnlyList<Guid> ids)` - Moves shapes into a generator as its top sources, in their stacking order. The shapes follow the rules of PressToShape.Core.Documents.GeneratorOperations.Make.
- `public PathOperationResult Remove(Document document, Guid sourceId)` - Takes a source out of its generator. It goes directly above the generator. With the last source the generator goes.
- `public PathOperationResult SetSettings(Document document, Guid generatorId, GeneratorSettings settings)` - Gives a generator new settings. The same settings give the same document.
- `public PathOperationResult Shuffle(Document document, Guid generatorId, int seed)` - Gives a generator another seed.

## GroupOperations (class)

`internal static class GroupOperations`

Source: `src/PressToShape.Core/Documents/GroupOperations.cs:10-150`

Group and ungroup on a document. Documents are validated when they are made, so their groups are at most PressToShape.Core.Documents.ShapeTree.MaxDepth deep.

**Members**

- `public Document Group(Document document, IReadOnlyList<Guid> ids, Guid groupId)` - Replaces the shapes with one new group. The group takes the stack position of the topmost shape, and the shapes keep their order.
- `public Document Ungroup(Document document, IReadOnlySet<Guid> groupIds)` - Replaces each group by its children, in place and in order. One level for each group: a group inside a group that is not in groupIds stays a group. The groups' own names and flags are dropped.
- `internal Document WithSiblings(Document document, int layerIndex, GroupShape? parent, ImmutableArray<Shape> siblings)` - _(no documentation)_

## Guide (record)

`public sealed record Guide : IEquatable<Guide>`

Source: `src/PressToShape.Core/Documents/Guide.cs:19-42`

A guide line that the user dragged out of a ruler. It is part of the document, but not of any layer: it has no look, cannot be selected as a shape and is not exported. Immutable: change it with with.

**Members**

- `public Guid Id { get; init; }` - Identifier, unique within a document. It is not saved: a guide that is loaded gets a new one.
- `public GuideOrientation Orientation { get; init; }` - Whether the guide is a horizontal or a vertical line.
- `public double Position { get; init; }` - Where the guide is, in document units: the y of a horizontal guide, the x of a vertical one. Finite.

**Relationships**

- Injected into `PressToShape.App.Tests.CanvasInteractionGuideSnapTests.Scene`

## GuideOrientation (enum)

`public enum GuideOrientation`

Source: `src/PressToShape.Core/Documents/Guide.cs:6-13`

The direction of a guide line.

**Members**

- `public Horizontal` - A line across the drawing at a y position.
- `public Vertical` - A line up and down the drawing at an x position.

## ImageOperations (class)

`public static class ImageOperations`

Source: `src/PressToShape.Core/Documents/ImageOperations.cs:9-66`

The commands on images. The result is a new document, the input is never changed.

**Members**

- `public ImageShape Crop(ImageShape image, ImageCrop crop)` - The image showing another part of its picture. Every pixel stays where it is on the screen: the box shrinks or grows around the pixels that are shown before and after, also for a turned or flipped image.
- `public Document SetCrop(Document document, Guid imageId, ImageCrop crop)` - Returns a document in which the image shows this part of its picture, see PressToShape.Core.Documents.ImageOperations.Crop. Returns the same document if it does already.

## Layer (record)

`public sealed record Layer : IEquatable<Layer>`

Source: `src/PressToShape.Core/Documents/Layer.cs:12-59`

A named group of shapes that can be hidden or locked. Immutable: change it with with. Records compare PressToShape.Core.Documents.Layer.Shapes by reference, not by content.

**Members**

- `public Guid Id { get; init; }` - Identifier, unique within a document.
- `public string Name { get; init; }` - The layer's name. Not null, but may be empty. Core holds no default name, the caller provides it.
- `public bool IsVisible { get; init; }` - Whether the layer is shown. Hidden layers are not hit by PressToShape.Core.Documents.Document.HitTest.
- `public bool IsLocked { get; init; }` - Whether the layer is locked. Tools decide what a lock means, the model still reports hits.
- `public double Opacity { get; init; }` - Opacity from 0 (invisible) to 1 (opaque). The layer fades as one picture, so its shapes do not show through each other.
- `public SketchContent? Sketch { get; init; }` - The pixels of a sketch layer, or null for a layer of shapes. A document rejects a sketch layer with shapes.
- `public ImmutableArray<Shape> Shapes { get; init; }` - The shapes in stacking order, bottom first. Never the uninitialized default array.

**Relationships**

- Injected into `PressToShape.Core.Documents.ShapeLocation`
- Injected into `PressToShape.Core.Tests.Documents.LayerOperationsTests.Fixture`

## LayerOperations (class)

`internal static class LayerOperations`

Source: `src/PressToShape.Core/Documents/LayerOperations.cs:11-297`

Changes to the list of layers of a document: insert, reorder and fade. Layers are listed bottom first.

**Members**

- `public Document Insert(Document document, int index, Layer layer)` - Inserts the layer so that it has this index afterwards (0 is the bottom, the layer count is the top).
- `public Document MoveToIndex(Document document, Guid layerId, int index)` - Moves the layer so that it has this index afterwards. Returns the same document if it has it already.
- `public Document MoveAbove(Document document, Guid layerId, Guid targetId)` - Puts the layer directly above the target layer. Returns the same document if it is there already.
- `public Document SetOpacity(Document document, Guid layerId, double opacity)` - Gives the layer this opacity. Returns the same document if it has it already.
- `public Document Duplicate(Document document, Guid layerId, Guid newLayerId, string name, Func<Guid> newShapeId)` - Inserts a copy of the layer directly above it, with the same flags and a copy of every shape below it. The copy, and each shape and group in it, gets a new id.
- `public Document MergeDown(Document document, Guid layerId, Guid? referenceLayerId = null)` - Merges the layer into the layer below and removes it. The lower layer keeps its id, name and flags, and the merged layer is opaque. Shapes go on top of the lower ones and take the opacity of their layer (see PressToShape.Core.Documents.LayerOperations.Faded). The pixels of two sketch layers are drawn over each other, each at its opacity.
- `public IReadOnlyList<ImmutableArray<Layer>> MergeRuns(Document document)` - The layers that PressToShape.Core.Documents.LayerOperations.MergeVisible would join, lowest run first: two or more neighbors that are visible, not locked and all sketch layers or all layers of shapes.
- `public Document MergeVisible(Document document, IReadOnlySet<Guid>? referenceLayerIds = null)` - Merges every run of PressToShape.Core.Documents.LayerOperations.MergeRuns into one layer, as PressToShape.Core.Documents.LayerOperations.MergeDown does. Other layers stay, and the stacking order does not change. Returns the same document if there is no run.
- `public Document MoveShapesToLayer(Document document, IReadOnlySet<Guid> ids, Guid layerId)` - Moves the shapes onto the top of the layer. Shapes inside groups leave their group, and a group that loses its last child goes with it. The shapes keep their order in the document: lower layers first, then stack order. A shape and its own group move together.

## LiveShapeOperations (class)

`public static class LiveShapeOperations`

Source: `src/PressToShape.Core/Documents/LiveShapeOperations.cs:16-233`

The commands on live shapes (see PressToShape.Core.Shapes.GroupShape.IsLive): making one from shapes, adding shapes to it, taking a child out, turning it into a plain path or back into its children, and changing the operation of a child. Every method checks the shapes first and returns a failure without changing anything if they cannot be used. The result is a new document, the input is never changed.

**Members**

- `public bool HasAcceptableChildren(GroupShape live)` - Whether the children of a live shape are ones a document and a file accept: only rectangles, ellipses and closed paths, at most PressToShape.Core.Shapes.GroupShape.MaxLiveChildren of them with at most PressToShape.Core.Shapes.GroupShape.MaxLiveNodes nodes in all.
- `public PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, PathOperationType operation, Guid newId)` - Replaces the shapes with one live shape. The shapes are rectangles, ellipses and closed paths that are visible and not locked, and not children of a live shape (a group, text, an open path, a live shape, or a hidden or locked shape makes the command PressToShape.Core.Documents.PathOperationFailure.Invalid), at least two. They become the children from the lowest in the document upward: the lowest one with the operation Union (it is where the result starts), the others with operation. They keep their own appearance. The live shape takes the place of the lowest one (same layer and group, same place in the stack) and starts with its fill, stroke and opacity. It has no name of its own.
- `public PathOperationResult Add(Document document, Guid liveId, IReadOnlyList<Guid> ids, PathOperationType operation)` - Moves shapes into a live shape as its top children, in their stacking order, each with operation. The shapes follow the rules of PressToShape.Core.Documents.LiveShapeOperations.Make (at least one), and the live shape must be visible and not locked, also through its layer and groups. A shape that is a child of a live shape already, or the live shape itself, makes the command PressToShape.Core.Documents.PathOperationFailure.Invalid.
- `public PathOperationResult Remove(Document document, Guid childId)` - Takes a child out of its live shape. It goes to the same parent as the live shape, directly above it, with its own appearance and position unchanged and the operation Union. If it was the last child the live shape goes. A child that is locked (also through its layer or groups), or a live shape that is locked or hidden, or a shape that is not the child of a live shape, makes the command PressToShape.Core.Documents.PathOperationFailure.Invalid.
- `public PathOperationResult Expand(Document document, Guid liveId, CancellationToken cancellationToken = default(CancellationToken))` - Replaces a live shape with the path of its result, in the same place, with the id, name, flags, fill, stroke and opacity of the live shape (see PressToShape.Core.Shapes.LiveShapeGeometry.ToPath). The result is computed here whatever its size, which can take a while for a large shape. If it is empty the failure is PressToShape.Core.Documents.PathOperationFailure.Empty. A shape that is not live, or a live shape that is locked or hidden, or not computable, is PressToShape.Core.Documents.PathOperationFailure.Invalid.
- `public PathOperationResult Release(Document document, Guid liveId)` - Replaces a live shape with its children as ordinary shapes, in their stacking order at the same place. Each keeps its own appearance and gets the operation Union. A shape that is not live, or a live shape that is locked or hidden, is PressToShape.Core.Documents.PathOperationFailure.Invalid.
- `public PathOperationResult SetOperation(Document document, Guid childId, PathOperationType operation)` - Changes the operation of a child of a live shape. The bottom child accepts it too, but it has no effect there. A shape that is not the child of a live shape, or a live shape that is locked or hidden, is PressToShape.Core.Documents.PathOperationFailure.Invalid. Setting the operation that the child has gives the same document.

## MaskOperations (class)

`public static class MaskOperations`

Source: `src/PressToShape.Core/Documents/MaskOperations.cs:15-133`

The commands on mask groups (see PressToShape.Core.Shapes.GroupShape.Mask). Every method checks the shapes first and returns a failure without changing anything if they cannot be used. The result is a new document, the input is never changed.

**Members**

- `public PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, MaskType type, Guid newId)` - Replaces two or more shapes with one mask group at the place of the topmost one, which becomes the mask. The others become its content in their stacking order. For PressToShape.Core.Masking.MaskType.Base the bottommost one is the base of the new clip group instead. The shapes must be visible and not locked, none may be a mask or be inside a live shape, a generator or a mirror, and the result must not be nested deeper than groups may be.
- `public PathOperationResult Add(Document document, Guid maskGroupId, IReadOnlyList<Guid> ids)` - Moves shapes into a mask group as its topmost content (below a mask), in their stacking order. The shapes follow the rules of PressToShape.Core.Documents.MaskOperations.Make.
- `public PathOperationResult Remove(Document document, Guid contentId)` - Takes a content shape out of its mask group. It goes directly above the group. With the last content the group goes: a mask with it, so the shape takes its place, while the base of a clip group stays below the shape. The mask or base itself cannot be removed this way.
- `public PathOperationResult SetSettings(Document document, Guid maskGroupId, MaskSettings settings)` - Gives a mask group new settings. The same settings give the same document. Nothing in the group moves.
- `public PathOperationResult Release(Document document, Guid maskGroupId)` - Replaces a mask group with its shapes, all unchanged and in their order, at the same place.

## MirrorOperations (class)

`public static class MirrorOperations`

Source: `src/PressToShape.Core/Documents/MirrorOperations.cs:14-96`

The commands on mirrors (see PressToShape.Core.Shapes.GroupShape.Mirror). Every method checks the shapes first and returns a failure without changing anything if they cannot be used. The result is a new document, the input is never changed.

**Members**

- `public PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, Guid newId, double? axisX = null)` - Replaces the shapes with one mirror that has them as its sources, lowest first, at the place of the lowest one. Its axis is vertical at axisX, or on the right edge of the shapes without one, and it joins the halves. The shapes must be visible and not locked, none may be a generator or a mirror or hold one, or be inside a live shape, a generator or a mirror.
- `public PathOperationResult Add(Document document, Guid mirrorId, IReadOnlyList<Guid> ids)` - Moves shapes into a mirror as its top sources, in their stacking order. The shapes follow the rules of PressToShape.Core.Documents.MirrorOperations.Make.
- `public PathOperationResult Remove(Document document, Guid sourceId)` - Takes a source out of its mirror. It goes directly above the mirror. With the last source the mirror goes.
- `public PathOperationResult SetSettings(Document document, Guid mirrorId, MirrorSettings settings)` - Gives a mirror new settings. The same settings give the same document.
- `public PathOperationResult Expand(Document document, Guid mirrorId, Func<Guid> newId, CancellationToken cancellationToken = default(CancellationToken))` - Replaces a mirror with a normal group of ordinary shapes that look like its result. The group keeps the id, name and flags of the mirror, and the opacity of the mirror is multiplied into each shape. Without a shape the failure is PressToShape.Core.Documents.PathOperationFailure.Empty.
- `public PathOperationResult Release(Document document, Guid mirrorId)` - Replaces a mirror with its sources, unchanged, at the same place.

## ObjectNumbering (class)

`public static class ObjectNumbering`

Source: `src/PressToShape.Core/Documents/ObjectNumbering.cs:10-123`

Gives every object of a document a number that tells it apart from the others of its type.

**Members**

- `public Document Apply(Document? before, Document after)` - Numbers after, the document that follows before. An object of before keeps its number as long as its type stays. Any other object keeps the number it has, unless another object of its type has it. An object without a number gets the highest of its type plus one, bottom first. Returns after itself if nothing changes.

## ObjectType (enum)

`public enum ObjectType`

Source: `src/PressToShape.Core/Documents/ObjectType.cs:8-22`

What the user sees an object as. Objects are numbered per type.

**Members**

- `public Rectangle` - _(no documentation)_
- `public Ellipse` - _(no documentation)_
- `public Path` - _(no documentation)_
- `public Text` - _(no documentation)_
- `public Group` - _(no documentation)_
- `public LiveShape` - _(no documentation)_
- `public Generator` - _(no documentation)_
- `public Mirror` - _(no documentation)_
- `public ClippingMask` - _(no documentation)_
- `public OpacityMask` - _(no documentation)_
- `public ClipGroup` - _(no documentation)_
- `public Image` - _(no documentation)_

## ObjectTypes (class)

`public static class ObjectTypes`

Source: `src/PressToShape.Core/Documents/ObjectType.cs:25-46`

Tells the PressToShape.Core.Documents.ObjectType of a shape.

**Members**

- `public ObjectType Of(Shape shape)` - _(no documentation)_

## PathOperationFailure (enum)

`public enum PathOperationFailure`

Source: `src/PressToShape.Core/Documents/PathOperationResult.cs:7-14`

Why a path operation did nothing.

**Members**

- `public Invalid` - The shapes cannot be used: fewer than needed, a shape of the wrong type, a group, an open path, a hidden or locked shape, or too many sub-paths.
- `public Empty` - The result covers no area, so nothing would be left.

## PathOperationResult (record)

`public sealed record PathOperationResult : IEquatable<PathOperationResult>`

Source: `src/PressToShape.Core/Documents/PathOperationResult.cs:17-48`

The result of a path operation on a document: the new document and the shapes it made, or the reason it did nothing.

**Members**

- `public Document? Document { get; }` - The new document, or null if the operation failed.
- `public IReadOnlyList<Guid> NewShapeIds { get; }` - The ids of the shapes the operation made, in stacking order. Empty if it failed.
- `public PathOperationFailure? Failure { get; }` - Why the operation did nothing, or null if it worked.
- `public bool Succeeded { get; }` - Whether the operation worked.
- `public PathOperationResult Success(Document document, IReadOnlyList<Guid> newShapeIds)` - A result of an operation that worked.
- `public PathOperationResult Fail(PathOperationFailure failure)` - A result of an operation that did nothing.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Documents.Document`

## PathShapeOperations (class)

`public partial static class PathShapeOperations`

Source: `src/PressToShape.Core/Documents/PathShapeOperations.StrokeToPath.cs:12-154`

The path operations on a document: the boolean operations, Combine, Break Apart, and converting shapes to paths and reversing paths. Every method checks the shapes first and returns a failure without changing anything if they cannot be used. The result is a new document, the input is never changed.

**Members**

- `public IReadOnlyList<Guid> StrokedShapeIds(Document document, IEnumerable<Guid> selectedIds)` - The ids of the shapes that PressToShape.Core.Documents.PathShapeOperations.StrokeToPath would take: the rectangles, ellipses and paths with a drawn stroke among the selected shapes and the shapes inside selected groups, each once, that are shown and not locked. Children of live shapes are left out, because their strokes are not drawn.
- `public PathOperationResult Boolean(Document document, IReadOnlyList<Guid> ids, PathOperationType type, Guid newId, CancellationToken cancellationToken = default(CancellationToken))` - Replaces the shapes with one path that is the result of the operation. The operands are rectangles, ellipses and closed paths that are visible and not locked (a group, an open path or a hidden or locked shape makes the operation PressToShape.Core.Documents.PathOperationFailure.Invalid), at least two. They are combined from the lowest in the document upward (see BooleanEngine.Compute). The result sits where the lowest operand was (same layer and group, same place in the stack) and takes its fill, stroke, opacity, name and flags. It has no rotation and the even-odd fill rule, so holes show. If nothing is left the failure is PressToShape.Core.Documents.PathOperationFailure.Empty.
- `public PathOperationResult StrokeToPath(Document document, IReadOnlyList<Guid> selectedIds, Func<Guid> newId, CancellationToken cancellationToken = default(CancellationToken))` - Turns the strokes of the shapes found by PressToShape.Core.Documents.PathShapeOperations.StrokedShapeIds into filled paths that look the same. A shape without a fill becomes the outline. A shape with a fill becomes a group of the shape without its stroke and the outline; below full opacity the outline is cut out of the lower shape, so they do not show through each other. A stroke that covers no area is left as it is. The result's new shapes are the selection with each replaced shape standing for itself. Without a change the failure is PressToShape.Core.Documents.PathOperationFailure.Empty.
- `public PathOperationResult Combine(Document document, IReadOnlyList<Guid> ids, Guid newId)` - Replaces the shapes with one path that holds all their sub-paths unchanged, in document coordinates. The operands are rectangles, ellipses and paths (open ones too) that are visible and not locked, at least two. The result sits where the lowest operand was, takes its fill, stroke, opacity, name and flags, has no rotation and the even-odd fill rule, so a small circle inside a big one becomes a hole.
- `public PathOperationResult BreakApart(Document document, Guid id, Func<Guid> newId)` - Replaces a path that has several sub-paths with one path for each of them, in the same place, in the original order. Each keeps the appearance, name, flags, rotation and fill rule of the original and stays where it was on the screen. A hole becomes a separate filled path. A path with one sub-path, another type of shape, or a hidden or locked path is PressToShape.Core.Documents.PathOperationFailure.Invalid.
- `public IReadOnlyList<Guid> ConvertibleShapeIds(Document document, IEnumerable<Guid> selectedIds)` - The ids of the shapes that PressToShape.Core.Documents.PathShapeOperations.ConvertToPaths would change: the rectangles and ellipses among the selected shapes and among the shapes inside selected groups (at any depth), each once, that are shown and not locked (the layer and the groups around them count). Ids that are not shapes of the document are ignored.
- `public Document ConvertToPaths(Document document, IEnumerable<Guid> selectedIds)` - Replaces the rectangles and ellipses found by PressToShape.Core.Documents.PathShapeOperations.ConvertibleShapeIds with the paths they would become (PressToShape.Core.Shapes.ShapeConversion.ToPath). They keep id, name, flags, box, rotation, appearance and place in the stack, so they look the same. Returns the same document if there is nothing to convert.
- `public IReadOnlyList<Guid> ReversibleShapeIds(Document document, IEnumerable<Guid> selectedIds)` - The ids of the shapes that PressToShape.Core.Documents.PathShapeOperations.ReverseDirections would change: the paths among the selected shapes and among the shapes inside selected groups (at any depth), each once, that are shown and not locked. Ids that are not shapes of the document are ignored.
- `public Document ReverseDirections(Document document, IEnumerable<Guid> selectedIds)` - Reverses the paths found by PressToShape.Core.Documents.PathShapeOperations.ReversibleShapeIds (see PressToShape.Core.Shapes.PathReversal.Reverse). Returns the same document if there is nothing to reverse.
- `internal List<Operand>? Operands(Document document, IReadOnlyList<Guid> ids, bool allowOpen, int minimum = 2)` - _(no documentation)_
- `internal bool IsUsable(Document document, Found found)` - _(no documentation)_
- `internal Document ReplaceInPlace(Document document, Found found, IReadOnlyList<Shape> replacements)` - _(no documentation)_

### PathShapeOperations.Operand (record)

`internal sealed record PathShapeOperations.Operand : IEquatable<Operand>`

Source: `src/PressToShape.Core/Documents/PathShapeOperations.cs:176-176`

_(no documentation)_

**Members**

- `public Operand(Found Found, Outline Outline)` - _(no documentation)_
- `public Found Found { get; init; }` - _(no documentation)_
- `public Outline Outline { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Documents.ShapeTree.Found`
- Depends on (constructor) `PressToShape.Core.PathOperations.Outline`

## ShapeLocation (record)

`public sealed record ShapeLocation : IEquatable<ShapeLocation>`

Source: `src/PressToShape.Core/Documents/ShapeLocation.cs:11-16`

The result of looking up a shape or group: the shape, the layer that holds it and the group it is in.

**Members**

- `public ShapeLocation(Layer Layer, Shape Shape, GroupShape? Parent = null, bool IsEffectivelyVisible = true, bool IsEffectivelyLocked = false)` - The result of looking up a shape or group: the shape, the layer that holds it and the group it is in.
- `public Layer Layer { get; init; }` - The layer that holds the shape.
- `public Shape Shape { get; init; }` - The shape or group.
- `public GroupShape? Parent { get; init; }` - The closest group around the shape, or null if it is on the top level of the layer.
- `public bool IsEffectivelyVisible { get; init; }` - Whether the shape is shown: it, every group around it and its layer are visible.
- `public bool IsEffectivelyLocked { get; init; }` - Whether the shape is locked: it, a group around it or its layer is locked.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Documents.Layer`
- Depends on (constructor) `PressToShape.Core.Shapes.GroupShape`
- Depends on (constructor) `PressToShape.Core.Shapes.Shape`

## ShapeTree (class)

`internal partial static class ShapeTree`

Source: `src/PressToShape.Core/Documents/ShapeTree.HitTest.cs:12-150`

The one place that walks nested shapes. All results are new values, the input is never changed. A group's box follows its children by itself (see PressToShape.Core.Shapes.GroupShape), so every method that changes children also updates the boxes of all ancestors. Every walk stops with an System.InvalidOperationException when groups are nested deeper than PressToShape.Core.Documents.ShapeTree.MaxDepth.

**Members**

- `public int MaxDepth` - The deepest nesting of groups that the model accepts.
- `public void HitTest(ImmutableArray<Shape> shapes, double x, double y, List<Shape> hits, Guid? enteredGroupId = null)` - Adds the shapes at the point to hits, topmost first. Groups are entered, never returned. Hidden shapes and hidden groups are skipped. A live group (see PressToShape.Core.Shapes.GroupShape.IsLive) is entered only where its result is, so a hole in it lets the click through, unless it is the entered group: then every visible child under the point is returned, also a cut-out one.
- `public IReadOnlyList<Shape> Leaves(Shape shape)` - The shape itself if it is not a group or is a live group, otherwise all non-group shapes below it, bottom first.
- `public ImmutableArray<Shape> MapLeaves(ImmutableArray<Shape> shapes, Func<Shape, Shape> change, Func<GroupShape, GroupShape> mirrored)` - Changes every shape that is not a group, also the ones in groups and live shapes, for a transform of a container. A mirror takes its own transform through mirrored, so that its axes follow.
- `public Found? Find(ImmutableArray<Layer> layers, Guid id)` - Finds a shape (or group) by id in the layers. Returns null if no shape has this id.
- `public ImmutableArray<Shape> Replace(ImmutableArray<Shape> shapes, IReadOnlyDictionary<Guid, Shape> replacements, ref int replaced)` - Replaces every shape whose id is a key of replacements, anywhere in the list. Ancestors are rebuilt, so their boxes are right. Shapes inside a replaced shape are not visited. Counts the replaced shapes in replaced.
- `public ImmutableArray<Shape> Map(ImmutableArray<Shape> shapes, Func<Shape, Shape> change)` - Applies change to every shape and group in the list, children before the group around them. A change that returns its input leaves it alone. Returns the same array if nothing changes.
- `public ImmutableArray<Shape> Remove(ImmutableArray<Shape> shapes, IReadOnlySet<Guid> ids, ref int matched)` - Removes the shapes with these ids, anywhere in the list. A group that loses its last child is removed too, and the boxes of the other ancestors are updated. Counts in matched how many of the ids were found, descendants of a removed group included.
- `public Shape Reidentify(Shape shape, Func<Guid> newId)` - A copy of the shape and everything below it, each with a new id from newId and not numbered.
- `public Shape Translate(Shape shape, double dx, double dy)` - A copy of the shape moved by the distance. A group moves all its leaves.
- `public bool IsMaskObject(Found found)` - Whether the shape is the mask of a mask group or the base of a clip group, which keeps its place and its role.
- `public int Depth(Shape shape)` - The number of group levels below and including this shape: 0 for a plain shape, 1 for a group of plain shapes.
- `public (bool IsVisible, bool IsLocked) EffectiveState(Found found)` - Whether the shape is shown and whether it is locked, counting the enclosing groups: hidden or locked if the shape or any enclosing group is hidden or locked. Layers are not included.

### ShapeTree.Found (record)

`public readonly record ShapeTree.Found : IEquatable<Found>`

Source: `src/PressToShape.Core/Documents/ShapeTree.cs:25-29`

Where a shape was found: the layer, the enclosing groups from the outermost to the innermost, and the shape.

**Members**

- `public Found(int LayerIndex, ImmutableArray<GroupShape> Parents, Shape Shape)` - Where a shape was found: the layer, the enclosing groups from the outermost to the innermost, and the shape.
- `public int LayerIndex { get; init; }` - Index of the layer in the document.
- `public ImmutableArray<GroupShape> Parents { get; init; }` - The enclosing groups, outermost first. Empty for a shape on the top level of the layer.
- `public Shape Shape { get; init; }` - The shape.
- `public GroupShape? Parent { get; }` - The closest enclosing group, or null on the top level.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.Shape`
- Injected into `PressToShape.Core.Documents.PathShapeOperations.Operand`

## TextOperations (class)

`public partial static class TextOperations`

Source: `src/PressToShape.Core/Documents/TextOperations.Outlines.cs:9-74`

The operations on texts in a document: create, change the content, change the formatting and take over a measured size. The result is a new document, the input is never changed. A result that equals the input is the same instance, so the caller can tell that nothing changed.

**Members**

- `public IReadOnlyList<Guid> ConvertibleTextIds(Document document, IEnumerable<Guid> ids, ITextOutliner outliner)` - The ids of the texts that PressToShape.Core.Documents.TextOperations.ConvertToOutlines would change: the texts among the selected shapes and among the shapes inside selected groups (at any depth), each once, that are shown and not locked and that the outliner gives at least one and at most PressToShape.Core.Shapes.PathShape.MaxSubPaths contours for. Ids that are not shapes of the document are ignored.
- `public Document Create(Document document, Guid containerId, TextShape text)` - Returns a document with the text added above the existing shapes of a layer or of a group.
- `public Document ConvertToOutlines(Document document, IEnumerable<Guid> ids, ITextOutliner outliner)` - Replaces the texts found by PressToShape.Core.Documents.TextOperations.ConvertibleTextIds with one compound path each (even-odd, so the counters of letters are holes). The path keeps id, name, flags, appearance, rotation and place in the stack, and it looks like the text. Returns the same document if there is nothing to convert.
- `public Document SetText(Document document, Guid id, string content)` - Replaces the content of a text. Locks and visibility are not checked here, the tool decides what a lock means. Returns the same document if the content is already this.
- `public Document SetFormat(Document document, IEnumerable<Guid> ids, TextFormatChange change)` - Applies a format change to the texts among the selected shapes and among the shapes inside selected groups (at any depth), each once, that are shown and not locked (the layer and the groups around them count). Other shapes and ids that are not shapes are ignored. Returns the same document if no text changes.
- `public Document ApplyLayout(Document document, Guid id, TextLayoutResult layout)` - Takes over the size of a measured layout for a point text, which has no box of its own. The top left corner of the turned text stays where it is on the screen, so a rotated text does not drift while it grows. An area text keeps its box, the same document is returned, and so it is if the size is already this.
- `public TextShape Fit(TextShape text, TextLayoutResult layout)` - The text with the size of a measured layout, if it is a point text (it has no box of its own). The top left corner of the turned text stays where it is on the screen, so a rotated text does not drift while it grows. An area text keeps its box and is returned as it is, and so is a point text that already has this size.
