# PressToShape.Core.History

Project: PressToShape.Core

## DocumentHistory (class)

`public sealed class DocumentHistory`

Source: `src/PressToShape.Core/History/DocumentHistory.cs:14-181`

The undo and redo history of a document, kept as snapshots. Documents are immutable and share unchanged layers, so a snapshot costs little. At most PressToShape.Core.History.DocumentHistory.MaxSteps + 1 documents are kept. The pixels of sketches are the exception, so old steps are also dropped when the tiles of all kept documents take more than a budget.

**Members**

- `public int DefaultMaxSteps` - The number of steps that can be undone when nothing else is given.
- `public long DefaultSketchBudget` - The most bytes the sketch tiles of all kept documents take when nothing else is given.
- `public DocumentHistory(Document start, int maxSteps = 100, long sketchBudget = 268435456)` - Creates a history that starts at the given document.
- `public int MaxSteps { get; }` - The most steps that are kept.
- `public Document Current { get; }` - The document at the current position.
- `public int CurrentIndex { get; private set; }` - The current position: 0 is the start state, k is the state after the k-th kept step.
- `public IReadOnlyList<HistoryStepType> Steps { get; }` - The kept steps, oldest first. Step i led from state i to state i + 1. A live view, not a copy.
- `public bool CanUndo { get; }` - Whether there is a step before the current position.
- `public bool CanRedo { get; }` - Whether there is a step after the current position.
- `public bool Record(HistoryStepType type, Document after)` - Adds a step that leads to after and makes it current. Steps that could have been redone are dropped. The oldest steps are dropped if there are more than PressToShape.Core.History.DocumentHistory.MaxSteps.
- `public bool RecordOrExtend(HistoryStepType type, Document after)` - Like PressToShape.Core.History.DocumentHistory.Record, but if the last step has the same type and nothing can be redone, that step is extended: its result becomes after and no new step is added. For changes that repeat, such as a held arrow key.
- `public Document? Undo()` - Goes one step back.
- `public Document? Redo()` - Goes one step forward.
- `public Document? JumpTo(int index)` - Goes to the state at the given position (see PressToShape.Core.History.DocumentHistory.CurrentIndex).
- `public void Reset(Document start)` - Forgets all steps and starts again at the given document.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Documents.Document`

## HistoryStepType (enum)

`public enum HistoryStepType`

Source: `src/PressToShape.Core/History/HistoryStepType.cs:4-402`

What a step of the history did. The app turns each value into a translated name.

**Members**

- `public DrawRectangle` - A rectangle was drawn.
- `public DrawEllipse` - An ellipse was drawn.
- `public MoveShape` - A shape was moved.
- `public DeleteShape` - A shape was deleted.
- `public HideLayer` - A layer was hidden.
- `public ShowLayer` - A layer was shown.
- `public LockLayer` - A layer was locked.
- `public UnlockLayer` - A layer was unlocked.
- `public ResizeShapes` - Shapes were resized.
- `public RotateShapes` - Shapes were rotated.
- `public NudgeShapes` - Shapes were moved with the arrow keys.
- `public PasteShapes` - Shapes were pasted.
- `public CutShapes` - Shapes were cut.
- `public DuplicateShapes` - Shapes were duplicated.
- `public ResetTransform` - The rotation of shapes was reset.
- `public ChangePosition` - The position of shapes was typed in.
- `public ChangeSize` - The size of shapes was typed in.
- `public ChangeRotation` - The rotation of shapes was typed in.
- `public ChangeFill` - The fill of shapes was changed.
- `public ChangeStroke` - The stroke of shapes was changed.
- `public ChangeStrokeWidth` - The stroke width of shapes was changed.
- `public PasteAppearance` - A copied appearance was given to shapes.
- `public ChangeStrokeCap` - The stroke cap of shapes was changed.
- `public ChangeStrokeJoin` - The stroke join of shapes was changed.
- `public ChangeOpacity` - The opacity of shapes was changed.
- `public ChangeLayerOpacity` - The opacity of a layer was changed.
- `public AddSwatch` - A colour was added to the palette.
- `public RemoveSwatch` - A colour was removed from the palette.
- `public GroupShapes` - Shapes were grouped.
- `public UngroupShapes` - Groups were ungrouped.
- `public BringToFront` - Shapes were brought to the front.
- `public BringForward` - Shapes were brought forward.
- `public SendBackward` - Shapes were sent backward.
- `public SendToBack` - Shapes were sent to the back.
- `public ReorderShape` - A shape was moved to another place in the stacking order, for example by dragging it in the object list.
- `public LockShapes` - Shapes were locked.
- `public UnlockShapes` - Shapes were unlocked.
- `public HideShapes` - Shapes were hidden.
- `public ShowShapes` - Shapes were shown.
- `public UnlockAll` - Every shape was unlocked.
- `public ShowAll` - Every shape was shown.
- `public RenameShape` - A shape was renamed.
- `public DrawPath` - A path was drawn with the Pen.
- `public AddPathNode` - A point was added to a path.
- `public DeletePathNode` - A point was deleted from a path.
- `public ChangePath` - A path was opened or closed, or its fill rule was changed.
- `public MovePathPoints` - Points of a path were moved, with a drag, the arrow keys or typed numbers.
- `public MovePathHandle` - A handle of a path point was moved.
- `public ChangeNodeType` - The type of path points was changed (corner, smooth, symmetric).
- `public BendSegment` - A segment of a path was bent by dragging it.
- `public ChangeSegment` - A segment of a path was made straight or curved.
- `public MergeNodes` - Points of a path were merged, or the ends of lines were closed or joined.
- `public DeletePathPoints` - Points were deleted from a path.
- `public ChangeCornerRadius` - The corner radius of a rectangle was changed, by a field or by dragging a radius handle.
- `public AddLayer` - A layer was added.
- `public DeleteLayer` - A layer was deleted.
- `public RenameLayer` - A layer was renamed.
- `public ReorderLayer` - A layer was moved to another place in the stacking order of the layers.
- `public DuplicateLayer` - A layer was duplicated.
- `public MergeLayers` - A layer was merged into the layer below it.
- `public MoveToLayer` - Shapes were moved to another layer.
- `public Union` - Shapes were combined with the union operation into one path.
- `public Difference` - Shapes were combined with the difference operation into one path.
- `public Intersection` - Shapes were combined with the intersection operation into one path.
- `public Exclusion` - Shapes were combined with the exclusion operation into one path.
- `public Combine` - Paths were joined into one compound path.
- `public BreakApart` - A compound path was split into one path for each sub-path.
- `public ConvertToPath` - Rectangles and ellipses were converted to paths.
- `public ReverseDirection` - The direction of paths was reversed.
- `public CreateGuide` - A guide was dragged out of a ruler.
- `public MoveGuide` - A guide was moved.
- `public DeleteGuide` - A guide was deleted.
- `public CreateText` - A text was created with its content.
- `public EditText` - The content of a text was edited.
- `public FormatText` - The font, size, style, alignment or spacing of texts was changed.
- `public ConvertTextToPath` - Texts were converted to paths.
- `public MakeLiveShape` - Shapes were made into a live shape.
- `public AddToLiveShape` - Shapes were added to a live shape.
- `public RemoveFromLiveShape` - A child was taken out of a live shape.
- `public ExpandLiveShape` - A live shape was turned into a plain path.
- `public ReleaseLiveShape` - A live shape was released into its children.
- `public ChangeLiveOperation` - The operation of a child of a live shape was changed.
- `public RotateQuarter` - Shapes were turned by 90 degrees.
- `public Flip` - Shapes were mirrored.
- `public AlignShapes` - Shapes were aligned to each other or to the artboard.
- `public DistributeShapes` - Shapes were spaced evenly.
- `public MakeGenerator` - Shapes were made into a generator.
- `public AddToGenerator` - Sources were added to a generator.
- `public RemoveFromGenerator` - A source was taken out of a generator.
- `public ChangeGenerator` - A setting of a generator was changed.
- `public ShuffleGenerator` - A generator got new random values.
- `public ExpandGenerator` - A generator was turned into a group of its copies.
- `public ReleaseGenerator` - A generator was released into its sources.
- `public MakeMirror` - A mirror was made from shapes.
- `public AddToMirror` - Shapes were moved into a mirror.
- `public RemoveFromMirror` - A source was taken out of a mirror.
- `public ChangeMirror` - The axes or settings of a mirror were changed.
- `public ExpandMirror` - A mirror was expanded into shapes.
- `public ReleaseMirror` - A mirror was released into its sources.
- `public MakeMask` - A mask group was made from shapes.
- `public AddToMask` - Shapes were moved into a mask group.
- `public RemoveFromMask` - A content shape was taken out of a mask group.
- `public ChangeMask` - The settings of a mask were changed.
- `public ReleaseMask` - A mask group was released into its shapes.
- `public MakeClipGroup` - A clip group was made from shapes.
- `public ChangeGradient` - The stops or the direction of a gradient were changed.
- `public DrawBrush` - A stroke was drawn with the brush.
- `public DrawSketch` - A line was drawn with the pencil on a sketch layer.
- `public EraseSketch` - Pixels of a sketch layer were erased.
- `public FillSketch` - An area of a sketch layer was filled with color.
- `public MoveSketchSelection` - A part of a sketch was moved, resized or turned.
- `public DeleteSketchSelection` - A part of a sketch was deleted.
- `public SetReference` - A reference picture of a sketch layer was loaded or placed again.
- `public RemoveReference` - A reference picture of a sketch layer was removed.
- `public FadeReference` - A reference picture of a sketch layer was faded.
- `public ChangeArtboardSize` - The size of the artboard was changed.
- `public ChangeStrokeDash` - The dashes of strokes were changed.
- `public StrokeToPath` - _(no documentation)_
- `public SimplifyPath` - _(no documentation)_
- `public ImportImage` - Pictures were imported as images.
- `public ImportSvg` - The layers of an SVG file were added.
- `public CropImage` - The visible part of an image was changed.
- `public AddWidthPoint` - A width point was added to a line.
- `public ChangeWidth` - The width at a width point was changed.
- `public MoveWidthPoint` - A width point was moved along its line.
- `public DeleteWidthPoint` - A width point was deleted.
- `public ApplyWidthPreset` - A width preset was applied to lines.
- `public SwapColors` - Fill and stroke of shapes were exchanged.
- `public ResetColors` - Fill and stroke of shapes were set back to the start colors.
- `public ImportPalette` - A palette file was imported into the swatches.
- `public LoadPalette` - A stored palette was loaded into the swatches.
- `public Erase` - Shapes were cut with the eraser.
- `public Cut` - Shapes were split with the knife.
- `public BreakPath` - An outline was broken with the scissors.
