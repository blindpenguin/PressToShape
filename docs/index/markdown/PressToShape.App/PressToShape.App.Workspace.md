# PressToShape.App.Workspace

Project: PressToShape.App

## AlignPreferences (class)

`internal sealed class AlignPreferences`

Source: `src/PressToShape.App/Workspace/AlignPreferences.cs:12-81`

What the Align commands align to, kept in the settings file. It is a user setting, not part of the document. The stored value is untrusted: a missing, damaged or unknown value gives PressToShape.App.Workspace.AlignTarget.Selection and leaves the file alone. A real change is saved at once and raises PressToShape.App.Workspace.AlignPreferences.Changed.

**Members**

- `public AlignPreferences(ISettingsStore store, bool persist = true)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after the target changed.
- `public AlignTarget Target { get; set; }` - What the Align commands line the objects up to. A value that is not defined is ignored.
- `public AlignPreferences InMemory()` - Preferences that are kept only in memory, with the default. For a state that has no settings file, such as most tests.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Editor.AlignTargetViewModel`
- Injected into `PressToShape.App.Workspace.EditorState`

## AlignTarget (enum)

`internal enum AlignTarget`

Source: `src/PressToShape.App/Workspace/AlignTarget.cs:4-23`

What the Align commands line the objects up to.

**Members**

- `public Selection` - The box around the selected objects. Needs two or more objects.
- `public Artboard` - The artboard.
- `public FirstSelected` - The object that was selected first. It stays in place. Needs two or more objects.
- `public LastSelected` - The object that was selected last. It stays in place. Needs two or more objects.
- `public Largest` - The object with the largest visible bounds (area), the lowest in the stack on a tie. It stays in place. Needs two or more objects.
- `public Smallest` - The object with the smallest visible bounds (area), the lowest in the stack on a tie. It stays in place. Needs two or more objects.

## AlignType (enum)

`internal enum AlignType`

Source: `src/PressToShape.App/Workspace/AlignType.cs:4-23`

The edge or center that the Align commands line up.

**Members**

- `public Left` - The left edges.
- `public Center` - The horizontal centers.
- `public Right` - The right edges.
- `public Top` - The top edges.
- `public Middle` - The vertical centers.
- `public Bottom` - The bottom edges.

## AppearanceEditor (class)

`internal sealed class AppearanceEditor`

Source: `src/PressToShape.App/Workspace/AppearanceEditor.cs:10-83`

Copy Appearance and Paste Appearance: takes the look of one object and gives it to the selected ones.

**Members**

- `public AppearanceEditor(EditorState state)` - _(no documentation)_
- `public bool CanCopy { get; }` - Whether exactly one object with an appearance of its own is selected: a shape, a text or a live group.
- `public bool CanPaste { get; }` - Whether an appearance was copied and a selected object can take it.
- `public void Copy()` - _(no documentation)_
- `public void Paste()` - Gives every target the copied appearance, as one step. No step if they all have it already.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## AutosaveController (class)

`internal sealed class AutosaveController : IDisposable`

Source: `src/PressToShape.App/Workspace/AutosaveController.cs:18-234`

Keeps the recovery copy of one editor up to date. A tick about once a second looks for changes; a copy is written when PressToShape.App.Workspace.AutosaveSchedule says so and removed when nothing is unsaved. All members are called on the UI context. Serializing and writing run on a pool thread, and an older write never undoes a newer write or delete.

**Members**

- `public AutosaveController(EditorState state, DocumentSession session, IRecoverySlot slot, AutosavePreferences preferences, ITextMeasurer? measurer, TimeProvider time, IMessageDialogs messages, ILocalizer localizer)` - _(no documentation)_
- `public Task TickAsync()` - Looks for changes, and writes or removes the copy as needed. The task ends when a write it started is done.
- `public Task<bool> WriteNowAsync()` - Writes the copy now if there is unsaved work, without waiting for the schedule. The result is whether a copy is on disk now.
- `public void FlushNow()` - Writes what is not yet in the copy before returning. For the moment the system may end the app.
- `public void Stop()` - The drawing is saved or given up and the app ends: the copy is removed and no more are written.
- `public void Dispose()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Services.IRecoverySlot`
- Depends on (constructor) `PressToShape.App.Workspace.AutosavePreferences`
- Depends on (constructor) `PressToShape.App.Workspace.DocumentSession`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`

## AutosavePreferences (class)

`internal sealed class AutosavePreferences`

Source: `src/PressToShape.App/Workspace/AutosavePreferences.cs:11-48`

The autosave switch, kept in the settings file. The stored value is untrusted: a missing or damaged value means on. A real change is saved at once and raises PressToShape.App.Workspace.AutosavePreferences.Changed.

**Members**

- `public bool DefaultEnabled` - Whether autosave is on in a new installation.
- `public AutosavePreferences(ISettingsStore store)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after the switch changed.
- `public bool Enabled { get; set; }` - Whether recovery copies are written.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Injected into `PressToShape.App.Workspace.AutosaveController`

## AutosaveSchedule (class)

`internal sealed class AutosaveSchedule`

Source: `src/PressToShape.App/Workspace/AutosaveSchedule.cs:9-32`

When a recovery copy is due: after a quiet time without changes, or after a longest wait since the oldest change that is not written yet. Pure: it is fed with timestamps and owns no timer.

**Members**

- `public TimeSpan Quiet` - How long no change must come before the copy is written.
- `public TimeSpan Longest` - The longest a change waits while further changes keep coming.
- `public void Changed(TimeSpan now)` - A change was seen at this time.
- `public void Reset()` - Everything seen so far is written, or does not need to be.
- `public bool IsDue(TimeSpan now)` - Whether a copy should be written now.

## BackRequestGuard (class)

`internal sealed class BackRequestGuard`

Source: `src/PressToShape.App/Workspace/BackRequestGuard.cs:9-30`

On Android one press of the Back key arrives twice: as the Escape key, which closes an open menu or flyout by itself, and as the back request. If the Escape half already closed something, the back request must not do more (it would go on to ask about unsaved changes). The layout tells this guard when a menu or flyout closed; a back request right after that (within PressToShape.App.Workspace.BackRequestGuard.WindowMs) is the second half of the same press. The caller passes the time, so tests need no real time.

**Members**

- `public long WindowMs` - How long after a close a back request still counts as the second half of the same key press, in milliseconds.
- `public void NoteClosed(long nowMs)` - A menu or flyout was closed now.
- `public bool ConsumeIfSamePress(long nowMs)` - Whether a back request now is the second half of a press that already closed something. Answers true once for each close.

## BrushPreferences (class)

`internal sealed class BrushPreferences`

Source: `src/PressToShape.App/Workspace/BrushPreferences.cs:12-161`

The settings of the Brush tool, kept in the settings file. The stored values are untrusted: a missing, damaged or invalid value gives the default for that value. A number that is set outside its range is brought into it. Every real change is saved at once and raises PressToShape.App.Workspace.BrushPreferences.Changed.

**Members**

- `public double MinWidth` - _(no documentation)_
- `public double MaxWidth` - _(no documentation)_
- `public double DefaultWidth` - _(no documentation)_
- `public double MaxSmoothing` - _(no documentation)_
- `public double DefaultSmoothing` - _(no documentation)_
- `public BrushPreferences(ISettingsStore store, bool persist = true)` - _(no documentation)_
- `public BrushPreferences InMemory()` - Preferences that are kept only in memory, with the defaults.
- `public EventHandler? Changed` - Raised after a value changed.
- `public double Width { get; set; }` - The stroke width of the next line in document units.
- `public double Smoothing { get; set; }` - From 0 to 100 percent.
- `public bool TaperEnds { get; set; }` - _(no documentation)_
- `public bool UsePressure { get; set; }` - _(no documentation)_
- `public bool ExtendStrokes { get; set; }` - Whether a stroke that starts at the end of a line carries it on.
- `public double Step(double width, bool wider, double maximum)` - The width one key press further: 1 more or less up to a width of 10, 2 up to 30, 5 up to 80 and 10 beyond, kept from 1 to maximum.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.Workspace.EditorState`

## BrushStrokeState (class)

`internal sealed class BrushStrokeState`

Source: `src/PressToShape.App/Workspace/BrushStrokeState.cs:13-22`

The brush stroke being drawn, as it is shown. A new instance stands for every change.

**Members**

- `public BrushStrokeState(IReadOnlyList<BrushPreviewPiece> Frozen, BrushPreviewPiece End, Appearance Appearance, IReadOnlyList<MirrorAxis> Axes)` - The brush stroke being drawn, as it is shown. A new instance stands for every change.
- `public IReadOnlyList<BrushPreviewPiece> Frozen { get; }` - _(no documentation)_
- `public BrushPreviewPiece End { get; }` - _(no documentation)_
- `public Appearance Appearance { get; }` - _(no documentation)_
- `public IReadOnlyList<MirrorAxis> Axes { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Brush.BrushPreviewPiece`
- Depends on (constructor) `PressToShape.Core.Shapes.Appearance`

## CanvasCursorType (enum)

`internal enum CanvasCursorType`

Source: `src/PressToShape.App/Workspace/CanvasCursorType.cs:4-44`

The pointer shape the canvas should show. The view turns it into a real cursor.

**Members**

- `public Arrow` - The normal arrow, for the Select tool and tools that do not use the canvas yet.
- `public Crosshair` - A crosshair, for the shape tools that draw by dragging.
- `public OpenHand` - An open hand, for the Hand tool.
- `public ClosedHand` - A closed hand, while the view is being dragged.
- `public Magnifier` - A magnifier, for the Zoom tool.
- `public MagnifierMinus` - A magnifier with a minus, for the Zoom tool while Alt is held, because a click then zooms out.
- `public ResizeNorthSouth` - A double arrow pointing up and down, for the top and bottom handles.
- `public ResizeWestEast` - A double arrow pointing left and right, for the left and right handles.
- `public ResizeNorthWestSouthEast` - A diagonal double arrow from top left to bottom right.
- `public ResizeNorthEastSouthWest` - A diagonal double arrow from top right to bottom left.
- `public Rotate` - A turning arrow, for the rotate handle.
- `public Eyedropper` - A pipette, while a color is picked from the canvas and for the Eyedropper tool. Its active point is the tip.
- `public Hidden` - No pointer, because the canvas draws the ring of the Brush instead.

## CanvasInteraction (class)

`internal partial sealed class CanvasInteraction`

Source: `src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs:15-236`

The Brush: the drag records positions and pressure and shows the stroke, and the release adds one path. Nothing snaps and the document is not touched before the release, so cancelling or aborting the drag leaves no trace.

**Members**

- `public RingMenuMode SelectForContextMenu(double x, double y, double grabSize = 10)` - Prepares the selection for the ring menu at this document position, with the same hit rules as a click. A selected object, or a handle of the selection, keeps the selection as it is. Another object that can be selected (a group counts as one object, and inside an entered group a member counts) becomes the only selected one. Empty canvas, and objects that are hidden or locked, clear the selection. Returns which slots the ring shows. The selection changes, but no history step is recorded.
- `public bool IsEditingText { get; }` - Whether a text is being edited on the canvas.
- `public bool IsRadiusDragging { get; }` - Whether a radius handle is being dragged.
- `public bool IsMirrorDragging { get; }` - Whether an axis handle is being dragged.
- `public void DoubleClicked(double x, double y, InputPointerType inputType = Mouse)` - A double-click at this document position. With the Node tool on a node it changes the type of the node (see PressToShape.App.Workspace.CanvasInteraction.NodeDoubleClicked). With the Select tool on a group it enters the group and selects what is under the pointer; on a shape of an entered group that is a group itself it enters that group. On a text (one that is not inside a group that is not entered) it starts editing the text. On empty space it leaves the entered group by one level. Ends a drag that is in progress without a result.
- `public bool HasPendingPick { get; }` - Whether a finger is down that picks when it goes up.
- `public bool IsSketchDragging { get; }` - Whether a stroke is being drawn on a sketch layer.
- `public MirrorHandle? DraggedMirrorHandle { get; }` - The axis handle being dragged, or null.
- `public bool IsGeneratorDragging { get; }` - Whether a layout handle of a generator is being dragged.
- `public void PickPendingPaint()` - Takes the whole paint at the point the finger is down on (a long press). Does nothing without a pending pick.
- `public bool IsWidthDragging { get; }` - Whether a width point or handle is being dragged.
- `public GroupShape? CurrentMirror()` - The mirror whose axes are shown, or null.
- `public GeneratorHandleType? DraggedGeneratorHandle { get; }` - The layout handle being dragged, or null.
- `public bool IsPlacementDragging { get; }` - Whether a lasso outline or a floating picture is being dragged.
- `internal NodeEditor Nodes { get; }` - The editor of the selected nodes (type, segments, delete, nudge, position). Shared with the keys of the canvas.
- `public bool IsGradientDragging { get; }` - Whether a gradient handle or line is being dragged.
- `public GeneratorHandleType? HoverGenerator(double x, double y)` - The layout handle under the pointer while nothing is dragged, or null.
- `public MirrorHandle? HoverMirror(double x, double y)` - The axis handle under the pointer while nothing is dragged, or null.
- `public GuideOrientation? GuideDragOrientation { get; }` - The orientation of the guide that is being moved or made, or null without such a drag.
- `public bool IsNodeDragging { get; }` - Whether a node, handle or bend drag is in progress.
- `public bool IsCutDragging { get; }` - Whether the eraser, knife or scissors are pressed.
- `public bool IsGradientHandleDragging { get; }` - Whether a handle of one gradient is being dragged, not a new line.
- `public bool IsGuideDragging { get; }` - Whether a guide is being moved or made.
- `public bool IsPenDrawing { get; }` - Whether the Pen has an unfinished path.
- `public bool IsOverGradientHandle(double x, double y)` - Whether a press by a mouse here would take a gradient handle.
- `public Task LastCut { get; private set; }` - The cut started by the last release, done for all but large drawings when the release returns.
- `public bool FinishPen()` - Finishes the path of the Pen as an open path (the Enter key). A path with fewer than two nodes is dropped. Returns whether there was a path to finish.
- `public Guide? GuideAt(double x, double y, InputPointerType inputType = Mouse)` - The guide that a press at this document position would take: the nearest one within 4 screen pixels (12 for a finger), or null. Also null when guides are hidden.
- `public bool IsBrushDragging { get; }` - Whether a brush stroke is being drawn.
- `public bool IsCopyDragging { get; }` - Whether a handle of the first or last copy is being dragged.
- `public void CutMoved(IReadOnlyList<BrushSample> samples, bool shift = false)` - The pointer of an eraser or knife drag moved through these positions, in document units.
- `public CopyHandleType? DraggedCopyHandle { get; }` - _(no documentation)_
- `public CopyHandle? HoverCopyHandle(double x, double y)` - The handle of the open copy under the pointer while nothing is dragged, or null.
- `public bool DiscardPen()` - Drops the unfinished path of the Pen (the Escape key). Returns whether there was one.
- `public CopyEndType HoverMarker(double x, double y)` - The marker under the pointer while nothing is dragged.
- `public ((double X, double Y) Start, (double X, double Y) End, int Near)? BrushEnds((double X, double Y)? pointer, InputPointerType type)` - The two ends of the line a stroke can carry on, in document units, and which of them a press at the pointer would carry on (0 the first, 1 the last, -1 none). Null without such a line.
- `public void BeginGuideFromRuler(GuideOrientation orientation)` - Starts the making of a guide from a ruler: a new guide follows the pointer. Guides are shown from now on, because a new guide would be invisible otherwise. Moves arrive through PressToShape.App.Workspace.CanvasInteraction.PointerMoved, the end through PressToShape.App.Workspace.CanvasInteraction.EndGuideDrag.
- `internal bool IsSnapSuspended { get; }` - Whether the last pointer event suspended snapping (the Ctrl key was held).
- `public CanvasInteraction(EditorState state, ITextMeasurer? textMeasurer = null)` - _(no documentation)_
- `public void EndGuideDrag(double x, double y, bool overCanvas)` - Ends a guide drag at this document position. overCanvas tells whether the pointer is inside the canvas: a moved guide that is dropped outside is deleted and a new one is not made. Does nothing without a guide drag.
- `internal RectangleShape Box(FloatingSketch floating)` - _(no documentation)_
- `public void BrushMoved(IReadOnlyList<BrushSample> samples, bool shift = false)` - The pointer of a stroke of the Brush, pencil or eraser moved through these positions, in document units. They give one update of the shown line. With shift the line is straight.
- `public NodeRef? NodeAt(double x, double y, InputPointerType inputType)` - The node under the position that a node tool would grab, or null. Always null with the other tools.
- `public void CommitTextEdit()` - Ends the editing of the text, if one is edited, and puts the result into the document as one step: a new text is created (and selected), the content of an existing one is replaced, an emptied text is deleted, an unchanged one stays as it is. A text that stays empty leaves nothing behind. Does nothing when no text is edited.
- `public void ToggleHeldNode(NodeRef node, ImmutableDictionary<NodeRef, int> picksBeforePress)` - A node was held: the pick from before the press comes back, and the node is added to it or removed from it.
- `public void DeleteSelectedGuide()` - Deletes the selected ruler guide as one step. Does nothing when no guide is selected.
- `public bool IsDragging { get; }` - Whether a drag is in progress.
- `public HandleType? DraggedHandle { get; }` - The handle that is being dragged, or null if no resize or rotate drag is in progress.
- `public double TouchGrabSize { get; set; }` - The size of the area that grabs a selection handle for a finger, in screen pixels. A press by mouse or pen uses PressToShape.App.Workspace.SelectionGeometry.GrabSize.
- `public HandleLayout HandleLayout { get; init; }` - The layout the handles are hit in. It must be the one they are drawn with.
- `public void PointerPressed(double x, double y, bool shift = false, InputPointerType inputType = Mouse, bool suspendSnap = false, double? pressure = null, bool isEraser = false)` - The primary button went down at this document position. shift adds to or removes from the selection. suspendSnap (the Ctrl key) turns snapping off for this event. inputType is the device: a finger grabs a handle from a larger area than a mouse or a pen. pressure is the stylus pressure from 0 to 1, or null when the device reports none; only the Brush uses it.
- `public bool IsOverNodeTarget(double x, double y)` - Whether the position is over something the node tools can grab: a node, a shown handle or (Node tool) a segment of a selected shape. Always false during a drag and for the other tools. Used for the cursor.
- `public GroupShape? SelectedGenerator()` - The one selected generator that can be edited, or null.
- `public void ModifiersChanged(double x, double y, bool shift, bool alt, bool suspendSnap, double? pressure)` - Shift or Alt changed while the pointer rests at this position: the drag is shown again with them. A stroke gets no new point.
- `public void PointerMoved(double x, double y, bool shift = false, bool alt = false, bool suspendSnap = false, double? pressure = null)` - The pointer moved to this document position. Does nothing without a drag.
- `public void PointerReleased(double x, double y, bool shift = false, bool alt = false, bool suspendSnap = false)` - The button went up at this document position. Ends the drag in every case.
- `public void Cancel()` - Ends a drag without a result: the draft is dropped and a moved shape keeps the position it has, which then counts as one step if the shape moved.
- `public void Abort()` - Ends a drag and undoes it: the draft and the selection box are dropped, and a move, resize or rotate puts the document back to the one from the press. Nothing is recorded in the history. Used when the drag was a mistake, for example when a second finger arrives. Does nothing without a drag. PressToShape.App.Workspace.CanvasInteraction.Cancel differs: it keeps what the drag reached.
- `public void DeleteSelection()` - Removes all selected shapes from the document as one step. With Direct Select or the Node tool and selected nodes it removes the nodes instead (see PressToShape.App.Workspace.NodeEditor.DeleteSelected). Does nothing without a selection.
- `public HandleType? HoverHandle(double x, double y)` - The handle under this document position, for the cursor. null during a drag, for other tools than Select, without a selection, or away from the handles.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Injected into `PressToShape.App.Tests.CanvasInteractionContextMenuTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGroupTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGuideSnapTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionLiveShapeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartLabelTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartSizeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartSpacingTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSnapMoveTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSnapResizeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionTextTests.Scene`
- Injected into `PressToShape.App.Tests.GeneratorDragTests.Fixture`

## CanvasKey (enum)

`internal enum CanvasKey`

Source: `src/PressToShape.App/Workspace/CanvasKey.cs:4-13`

The keys the canvas reacts to. The view turns real key events into these, so the view model needs no UI types.

**Members**

- `public Left` - _(no documentation)_
- `public Right` - _(no documentation)_
- `public Up` - _(no documentation)_
- `public Down` - _(no documentation)_
- `public Escape` - _(no documentation)_
- `public Enter` - _(no documentation)_
- `public ContextMenu` - _(no documentation)_

## CanvasMapping (class)

`internal static class CanvasMapping`

Source: `src/PressToShape.App/Workspace/CanvasMapping.cs:7-19`

The one mapping between screen pixels and document units. Drawing and picking both use it, so a shape is always hit where it is drawn.

**Members**

- `public double ToDocument(double screen, double origin, double zoomPercent)` - Converts a screen coordinate to a document coordinate.
- `public double ToScreen(double value, double origin, double zoomPercent)` - Converts a document coordinate to a screen coordinate.

## CanvasScene (class)

`internal partial static class CanvasScene`

Source: `src/PressToShape.App/Workspace/CanvasScene.Generator.cs:13-147`

Turns a document into the shapes to draw on the canvas, so the drawing control needs no geometry rules.

**Members**

- `public bool HasFadedGenerator(Document document)` - Whether a generator, mirror or mask group that is faded is in the document.
- `public IReadOnlyList<ScreenWidthPoint> BuildWidthPoints(Document document, ImmutableArray<Guid> selectedShapeIds, WidthPointRef? selected, Tool tool, double zoomPercent, double originX, double originY, HandleLayout layout)` - The width points of the selected lines for the Width tool, where the tool grabs them (see PressToShape.App.Workspace.WidthHandles). Empty for the other tools.
- `public IReadOnlyList<ScreenShape> Build(Document document, double zoomPercent, double originX, double originY, Guid? enteredGroupId = null, Guid? hiddenShapeId = null, ITextMeasurer? measurer = null, LiveShapeResults? liveResults = null, SketchParts sketches = All, SketchPreview? preview = null)` - Builds the shapes in drawing order: layers bottom first, shapes bottom first, so later shapes cover earlier ones. Groups are flattened: only the shapes in them are drawn, in order. Hidden layers, hidden shapes and the shapes of hidden groups are left out. Locked shapes are drawn like any other.
- `public ScreenShape BuildShape(Shape shape, double zoomPercent, double originX, double originY, ITextMeasurer? measurer = null)` - Converts one shape, for example a shape that is still being drawn and is not in a document.

## ColorPickTarget (enum)

`internal enum ColorPickTarget`

Source: `src/PressToShape.App/Workspace/ColorPickTarget.cs:4-17`

Which color a pick from the canvas (the eyedropper) will set.

**Members**

- `public None` - No pick is going on.
- `public Fill` - The fill.
- `public Stroke` - The stroke.
- `public Stop` - The selected gradient stop.

## CommandRunner (class)

`internal sealed class CommandRunner`

Source: `src/PressToShape.App/Workspace/CommandRunner.cs:14-108`

Runs a document command for an editor: a success is applied as one step, anything else is explained to the user and changes nothing. A command can run off the UI thread, and the runner is busy meanwhile.

**Members**

- `public CommandRunner(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null)` - _(no documentation)_
- `public EventHandler? BusyChanged` - Raised when PressToShape.App.Workspace.CommandRunner.IsBusy changes.
- `public bool IsBusy { get; private set; }` - Whether an operation is running off the UI thread. The editor state counts that as a drag in progress, which keeps undo, redo and the keys that edit from running meanwhile.
- `public Task RunAsync(Document start, Func<PathOperationResult> operation, HistoryStepType step, bool background = false, Action? beforeEdit = null)` - Runs the operation, off the UI thread if asked, and applies the result if the document is still the one the work started from. A thrown argument, state or arithmetic error counts as a failed operation.
- `public Task ApplyAsync(PathOperationResult result, HistoryStepType step, Action? beforeEdit = null, Action? afterEdit = null)` - Applies the result of an operation that already ran.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## ContainerSelection (class)

`internal static class ContainerSelection`

Source: `src/PressToShape.App/Workspace/ContainerSelection.cs:11-39`

What the editors of container objects (live shapes, generators, mirrors) do with the selection.

**Members**

- `public PathOperationResult RemoveAll(Document document, IReadOnlyList<Guid> ids, Func<Document, Guid, PathOperationResult> remove)` - Takes the sources out one after the other. A failure of one fails all, so nothing changes.
- `public (Guid Container, IReadOnlyList<Guid> Others)? AddPlan(EditorState state, Func<GroupShape, bool> matches)` - The one selected container that matches and the other selected shapes, or null without both.

## CopyEndType (enum)

`internal enum CopyEndType`

Source: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs:10-15`

Which copy of a generator has its handles open.

**Members**

- `public None` - _(no documentation)_
- `public First` - _(no documentation)_
- `public Last` - _(no documentation)_

## CopyHandle (record)

`internal readonly record CopyHandle : IEquatable<CopyHandle>`

Source: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs:31-31`

A handle of a copy, in document units.

**Members**

- `public CopyHandle(CopyHandleType Type, double X, double Y)` - A handle of a copy, in document units.
- `public CopyHandleType Type { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## CopyHandleType (enum)

`internal enum CopyHandleType`

Source: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs:18-25`

What a handle of the first or last copy changes.

**Members**

- `public Size` - _(no documentation)_
- `public Width` - _(no documentation)_
- `public Height` - _(no documentation)_
- `public Rotation` - _(no documentation)_
- `public Opacity` - _(no documentation)_

## CopyMarker (record)

`internal readonly record CopyMarker : IEquatable<CopyMarker>`

Source: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs:28-28`

The marker on the first or last copy, in document units.

**Members**

- `public CopyMarker(CopyEndType End, double X, double Y)` - The marker on the first or last copy, in document units.
- `public CopyEndType End { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## CountStepper (record)

`internal readonly record CountStepper : IEquatable<CountStepper>`

Source: `src/PressToShape.App/Workspace/CountSteppers.cs:19-19`

A stepper: its number, where its center is in screen pixels, and which of its arrows can act.

**Members**

- `public CountStepper(CountType Type, int Value, double X, double Y, bool CanDecrease, bool CanIncrease)` - A stepper: its number, where its center is in screen pixels, and which of its arrows can act.
- `public bool CanDecrease { get; init; }` - _(no documentation)_
- `public bool CanIncrease { get; init; }` - _(no documentation)_
- `public CountType Type { get; init; }` - _(no documentation)_
- `public int Value { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## CountSteppers (class)

`internal static class CountSteppers`

Source: `src/PressToShape.App/Workspace/CountSteppers.cs:22-104`

The count steppers of a generator. Pure functions.

**Members**

- `public double Margin` - The distance from the box to the center of a stepper, in screen pixels.
- `public double SmallestHalfBox` - _(no documentation)_
- `public IReadOnlyList<CountStepper> Of(GroupShape generator, double zoomPercent, double originX, double originY)` - The steppers of the generator: one below its box, and for a grid a second one at the right. They follow the box on the screen and stay upright however the generator is turned.
- `public int StepSize(bool shift, int repeats)` - How much one press or repeat changes the number.
- `public int ValueOf(GeneratorSettings settings, CountType type)` - _(no documentation)_
- `public GeneratorSettings With(GeneratorSettings settings, CountType type, int value)` - The settings with another number, kept in its limits. A grid keeps its first copy in place.

## CountType (enum)

`internal enum CountType`

Source: `src/PressToShape.App/Workspace/CountSteppers.cs:10-16`

Which number of a generator a stepper changes.

**Members**

- `public Columns` - _(no documentation)_
- `public Rows` - _(no documentation)_
- `public CircleCount` - _(no documentation)_
- `public ScatterCount` - _(no documentation)_

## CropOverlay (record)

`internal sealed record CropOverlay : IEquatable<CropOverlay>`

Source: `src/PressToShape.App/Workspace/CropOverlay.cs:14-41`

What the canvas shows in crop mode, in screen pixels.

**Members**

- `public CropOverlay(ScreenShape Whole, ScreenShape Kept, ScreenPolygon Frame, IReadOnlyList<ScreenHandle> Handles)` - What the canvas shows in crop mode, in screen pixels.
- `public ScreenPolygon Frame { get; init; }` - The outline around the part that stays.
- `public IReadOnlyList<ScreenHandle> Handles { get; init; }` - Its eight handles.
- `public ScreenShape Kept { get; init; }` - The part that stays, drawn over it.
- `public ScreenShape Whole { get; init; }` - The whole picture, drawn faded.
- `public CropOverlay Build(ImageShape image, ImageCrop crop, double zoomPercent, double originX, double originY)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPolygon`
- Depends on (constructor) `PressToShape.App.Workspace.ScreenShape`

## CropSession (record)

`internal sealed record CropSession : IEquatable<CropSession>`

Source: `src/PressToShape.App/Workspace/EditorState.Crop.cs:10-10`

Crop mode: the image that is being cropped and the part of its picture that would be shown.

**Members**

- `public CropSession(Guid ImageId, ImageCrop Frame)` - Crop mode: the image that is being cropped and the part of its picture that would be shown.
- `public ImageCrop Frame { get; init; }` - _(no documentation)_
- `public Guid ImageId { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.ImageCrop`

## CursorImages (class)

`internal static class CursorImages`

Source: `src/PressToShape.App/Workspace/CursorImages.cs:11-92`

The facts about the cursor images of the canvas: which size fits a screen scale, the file name of each image and its active point. Pure logic. The images are made by tools/PressToShape.CursorImages and committed under Assets/Cursors.

**Members**

- `public IReadOnlyList<int> Sizes { get; }` - The image sizes in pixels, ascending. The images are square.
- `public int SizeFor(double scale)` - The image size for a screen scale (1.0 is 100%). A scale that is not a finite positive number counts as 100%, because a wrong size is better than no cursor.
- `public string? FileName(CanvasCursorType type, int size)` - The file name of the image for a cursor type and size, or null for the arrow, which stays the system cursor, and for the hidden pointer.
- `public (int X, int Y) Hotspot(CanvasCursorType type, int size)` - The active point of the image in its own pixels. It is the center of the image, except for the magnifier, where it is the center of the lens. The point at 64 px is exactly double the point at 32 px.

## CutPreferences (class)

`internal sealed class CutPreferences`

Source: `src/PressToShape.App/Workspace/CutPreferences.cs:11-88`

The settings of the eraser and the knife, kept in the settings file. The stored values are untrusted: a missing or invalid value gives the default for that value. Every real change raises PressToShape.App.Workspace.CutPreferences.Changed.

**Members**

- `public double MinWidth` - _(no documentation)_
- `public double MaxWidth` - _(no documentation)_
- `public double DefaultWidth` - _(no documentation)_
- `public double MaxGap` - _(no documentation)_
- `public CutPreferences(ISettingsStore? store = null)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after a value changed.
- `public double EraserWidth { get; set; }` - The width of the eraser tip in document units.
- `public double KnifeGap { get; set; }` - The width of the strip the knife removes, in document units. Zero cuts without a gap.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.Workspace.EditorState`

## CutTrail (record)

`internal sealed record CutTrail : IEquatable<CutTrail>`

Source: `src/PressToShape.App/Workspace/CutTrail.cs:6-6`

The trail of an eraser or knife drag that is shown, in document units. The width of a knife is its gap, and then the trail is a strip.

**Members**

- `public CutTrail(IReadOnlyList<(double X, double Y)> Points, double Width, bool IsStrip = false)` - The trail of an eraser or knife drag that is shown, in document units. The width of a knife is its gap, and then the trail is a strip.
- `public bool IsStrip { get; init; }` - _(no documentation)_
- `public IReadOnlyList<(double X, double Y)> Points { get; init; }` - _(no documentation)_
- `public double Width { get; init; }` - _(no documentation)_

## DistanceLabels (class)

`internal static class DistanceLabels`

Source: `src/PressToShape.App/Workspace/DistanceLabels.cs:11-32`

The distance labels of the smart guides: from the dragged box to the nearest box on each of the four sides (see PressToShape.App.Workspace.SmartNeighbours). The line runs across the gap in the middle of the overlap and carries the gap as its value. Pure function.

**Members**

- `public IReadOnlyList<SmartMarker> Build(Bounds dragged, SmartTargets targets)` - Up to four PressToShape.App.Workspace.SmartMarkerType.Distance markers, one for each side that has a neighbour. Nothing for a box that is not finite.

## DistributeAxis (enum)

`internal enum DistributeAxis`

Source: `src/PressToShape.App/Workspace/DistributeAxis.cs:4-11`

The direction along which Distribute spaces the objects.

**Members**

- `public Horizontal` - From left to right.
- `public Vertical` - From top to bottom.

## DocumentFileService (class)

`internal sealed class DocumentFileService`

Source: `src/PressToShape.App/Workspace/DocumentFileService.cs:21-560`

The file actions of the File menu: New, Open, Open Recent, Save, Save As, Export, and the question what to do with unsaved changes. It works through interfaces for files, dialogs and messages, so it is tested without a UI. Parsing and serializing run off the calling (UI) context, and the file store does its reading and writing without blocking it. State changes happen on the calling context.

**Members**

- `public DocumentFileService(EditorState state, DocumentSession session, RecentFiles recent, IFileStore files, IFileDialogs dialogs, IMessageDialogs messages, ILocalizer localizer, Action fitToWindow, INewDocumentDialogs? newDocumentDialogs = null, Action? finishEditing = null, ExportServices? export = null, IPaletteStore? palettes = null, SvgLoader? svg = null)` - _(no documentation)_
- `public Task<bool> ConfirmDiscardAsync()` - Makes sure unsaved changes may be dropped: returns true without a question if there are none. Otherwise it asks. Save returns true only if the save worked, Don't save returns true, Cancel returns false.
- `public Task NewAsync()` - The New command: asks about unsaved changes, then shows the new document dialog. Without a dialog service it replaces the document by an empty one of the default size. Does nothing while the dialog is already open.
- `public Func<string?>? NameWithoutFile { get; set; }` - Gives the name of a document without a file, for the suggested file names. Without it the name is "Untitled".
- `public Task<(double Width, double Height)?> AskNewSizeAsync()` - Shows the new document dialog for a size only, without "Open file" and the recent files. Returns the chosen size, or null when the dialog was closed or is open already. Nothing changes.
- `public void Show(Document document)` - Shows a document that has no file, as saved and with a fresh history.
- `public Task ShowNewDocumentDialogAsync()` - Shows the new document dialog without asking about unsaved changes (the caller did, or there is nothing to lose, as at start-up). A chosen size replaces the document, an opened file is already loaded, a closed dialog changes nothing. Does nothing without a dialog service or while the dialog is open.
- `public void ReplaceWithNewDocument((double Width, double Height)? size)` - Shows an empty document with a single layer, of the default size when no size is given.
- `public Task<bool> OpenStartFileAsync(string path)` - Opens a file the app was started with. Nothing is asked, as there is nothing to lose yet. A failure is told.
- `public Task OpenAsync()` - Asks for a project file and opens it, after the unsaved-changes question.
- `public Task OpenRecentAsync(string path)` - Opens a file from the recent list, after the unsaved-changes question.
- `public void Restore(Document document, string? path, string? fileHash)` - Shows a recovered drawing: unsaved, with a fresh history, belonging to the given file if there is one.
- `public Task<bool> SaveAsync()` - Saves to the document's file, or asks for one if it has none. Returns whether the document was saved.
- `public Task<bool> SaveAsAsync()` - Asks for a file and saves to it. Returns whether the document was saved (false if cancelled or failed).
- `public Task SaveCopyAsync()` - Asks for a file and writes the document to it. The document does not become connected to that file.
- `public Task ExportAsync()` - Asks what to export, then for a file, and writes the artboard to it. The document's file and unsaved state do not change.
- `internal string SuggestedName(string extension)` - The name a new file of this drawing gets in a save dialog, with the given ending.
- `internal string FileName(string path)` - _(no documentation)_
- `internal bool IsFileFailure(Exception ex)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.ExportServices`
- Depends on (constructor) `PressToShape.App.Services.IFileDialogs`
- Depends on (constructor) `PressToShape.App.Services.IFileStore`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Services.INewDocumentDialogs`
- Depends on (constructor) `PressToShape.App.Settings.IPaletteStore`
- Depends on (constructor) `PressToShape.App.Workspace.DocumentSession`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.RecentFiles`
- Depends on (constructor) `PressToShape.App.Workspace.SvgLoader`

## DocumentPreset (record)

`internal sealed record DocumentPreset : IEquatable<DocumentPreset>`

Source: `src/PressToShape.App/Workspace/DocumentPresets.cs:7-7`

A predefined document size in px. The name is the English text, translated when it is shown.

**Members**

- `public DocumentPreset(string Name, double Width, double Height)` - A predefined document size in px. The name is the English text, translated when it is shown.
- `public double Height { get; init; }` - _(no documentation)_
- `public string Name { get; init; }` - _(no documentation)_
- `public double Width { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel`

## DocumentPresets (class)

`internal static class DocumentPresets`

Source: `src/PressToShape.App/Workspace/DocumentPresets.cs:13-55`

The predefined sizes of the new document dialog, in px at 96 dpi.

**Members**

- `public IReadOnlyList<PresetGroup> Groups { get; }` - _(no documentation)_

## DocumentSession (class)

`internal sealed class DocumentSession : ObservableObject`

Source: `src/PressToShape.App/Workspace/DocumentSession.cs:13-93`

Which file the open document belongs to and whether it has unsaved changes. Documents are immutable, so "unsaved" means: the editor's document is no longer the instance that was last saved or opened. A change that is changed back still counts as unsaved.

**Members**

- `public DocumentSession(EditorState state)` - _(no documentation)_
- `public string? Path { get; }` - The file of the document, or null if it has none yet.
- `public string DisplayName { get; }` - The file name without its folder, or an empty text without a file.
- `public bool IsDirty { get; }` - Whether the document changed since it was last saved or opened.
- `public string? FileHash { get; private set; }` - The SHA-256 of the document's file as it was last read or written, or null if that is not known.
- `public bool ChecksFileBeforeSave { get; private set; }` - Whether the file has to be compared with PressToShape.App.Workspace.DocumentSession.FileHash before it is written, because the drawing was recovered.
- `public bool IsSaved(Document document)` - Whether this is the instance that was last saved or opened.
- `public void Reset(string? path, Document savedDocument, string? fileHash = null)` - Starts a new session state: the given document, which the editor now shows, counts as saved.
- `public void Restore(string? path, string? fileHash)` - A recovered drawing: it belongs to this file, if any, and counts as unsaved.
- `public void MarkSaved(string path, Document savedDocument, string? fileHash = null)` - Records a successful save. Pass the instance that was written: if the document changed while it was written, the session stays dirty.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.Workspace.AutosaveController`
- Injected into `PressToShape.App.Workspace.DocumentFileService`

## DocumentSize (class)

`internal static class DocumentSize`

Source: `src/PressToShape.App/Workspace/DocumentSize.cs:14-45`

Conversion of document sizes between units and the limits of an artboard size. 96 px are one inch, one inch is 25.4 mm.

**Members**

- `public double MinPx` - The smallest width or height of a new document, in px.
- `public double MaxPx` - The largest width or height of a new document, in px.
- `public double ToPx(double value, SizeUnit unit)` - Converts a value in the unit to px.
- `public double FromPx(double px, SizeUnit unit)` - Converts a value in px to the unit.
- `public bool IsValidPx(double px)` - Whether a size in px is finite and between PressToShape.App.Workspace.DocumentSize.MinPx and PressToShape.App.Workspace.DocumentSize.MaxPx.

## DoubleTapDetector (class)

`internal sealed class DoubleTapDetector`

Source: `src/PressToShape.App/Workspace/DoubleTapDetector.cs:9-48`

Recognises a double-tap: two taps close in time and place. It holds no clock: the caller says when a tap happened, so a test can say it with plain numbers. A tap that moved too far, or any other input in between, is not a tap and starts the count again.

**Members**

- `public long MaxIntervalMilliseconds` - The most time between two taps of a double-tap, in milliseconds.
- `public double MaxDistance` - The most distance, in screen pixels, between two taps of a double-tap, and the most a finger may move during one tap.
- `public bool Tap(long timeMilliseconds, double x, double y)` - A tap ended at this place and time. Returns whether it completes a double-tap. A completed double-tap uses up both taps, so a third tap right after does not count as another one.
- `public void Reset()` - The last tap does not count any more: something else happened (a drag, two fingers, another tool).

## DrawingNames (class)

`internal static class DrawingNames`

Source: `src/PressToShape.App/Workspace/DrawingNames.cs:7-24`

The names of the drawings in the gallery. They are unique without regard to case.

**Members**

- `public string Unique(string wanted, IEnumerable<string> taken)` - wanted if no drawing has it, otherwise with the next free number: "Logo 2", "Logo 3".

## DrawingSaver (class)

`internal sealed class DrawingSaver`

Source: `src/PressToShape.App/Workspace/DrawingSaver.cs:18-237`

Keeps the open drawing of the gallery saved. A tick about once a second looks for changes, and PressToShape.App.Workspace.AutosaveSchedule says when they are written. A new drawing gets its place in the library with its first change. All members are called on the UI context; writing runs on a pool thread, and an older write never replaces a newer one.

**Members**

- `public DrawingSaver(EditorState state, IDrawingLibrary library, ITextMeasurer? measurer, TimeProvider time, IMessageDialogs messages, ILocalizer localizer)` - _(no documentation)_
- `public bool IsActive { get; }` - Whether a drawing is open.
- `public Guid? Id { get; }` - The open drawing, or null when none is open or it was not stored yet.
- `public string? Name { get; }` - The name of the open drawing, or null when none is open.
- `public bool HasUnsaved { get; }` - Whether the open drawing has changes that are not written.
- `public void Start(Guid? id, string name)` - The editor now shows this drawing, as it is stored. id is null for a new one.
- `public void Stop()` - No drawing is open any more. What was not saved is dropped.
- `public Task TickAsync()` - Looks for changes and writes them when they are due.
- `public Task<bool> SaveNowAsync()` - Writes what is not saved yet, without waiting for the schedule. The result is whether everything is saved now.
- `public void FlushNow()` - Writes what is not saved yet before returning. For the moment the system may end the app.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IDrawingLibrary`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`

## EditablePath (class)

`internal static class EditablePath`

Source: `src/PressToShape.App/Workspace/EditablePath.cs:9-53`

What the node tools and the Pen edit: a path, or a rectangle or an ellipse seen as the path it would become.

**Members**

- `public PathShape? For(Shape shape)` - The path of a shape: the path itself, the conversion of a rectangle or an ellipse (not stored, the shape is only replaced when it is edited), and null for every other shape.
- `public IReadOnlyList<PathShape> OnScreenOfSelection(Document document, IEnumerable<Guid> selectedShapeIds)` - The editable paths of the selected shapes (the shapes below a selected group too) that are visible and not locked, each with its rotation applied (see PressToShape.App.Workspace.EditablePath.AsOnScreen), in drawing order.
- `public PathShape AsOnScreen(PathShape path)` - The same path (same id) with its rotation applied to every node and handle point, so it has no rotation itself and its positions are the ones on the screen. For hit tests and drawing, not for storing.

## EditorState (class)

`internal partial sealed class EditorState : ObservableObject`

Source: `src/PressToShape.App/Workspace/EditorState.Align.cs:3-7`

Which line the next brush stroke can carry on.

**Members**

- `public AlignPreferences Align { get; }` - What the Align commands align to. It is a user setting: changing it is no edit of the document and no step of the history.
- `public PenOverlay? PenOverlay { get; set; }` - _(no documentation)_
- `public SnapPreferences Snapping { get; }` - The grid and snap settings. They are user settings: changing one is no edit of the document and no step of the history.
- `public GroupShape? EnteredMirror { get; }` - The mirror that is entered, or that holds the entered group, or null.
- `public Guid? PenContinuedId { get; set; }` - _(no documentation)_
- `public TextDefaults TextDefaults { get; set; }` - _(no documentation)_
- `public PenPreferences Pen { get; }` - The switch that keeps fingers from drawing.
- `public Guid? BrushTargetId { get; set; }` - _(no documentation)_
- `public CropSession? Crop { get; private set; }` - _(no documentation)_
- `public Placement? Placement { get; private set; }` - _(no documentation)_
- `public ImmutableHashSet<NodeRef> SelectedNodes { get; private set; }` - _(no documentation)_
- `public SketchPreferences Sketch { get; }` - The color and sizes of the sketch tools. Not the fill or stroke of shapes.
- `public ImmutableArray<SnapGuide> SnapGuides { get; set; }` - _(no documentation)_
- `public Guid? EnteredGroupId { get; private set; }` - _(no documentation)_
- `public PaintSlot GradientSlot { get; set; }` - _(no documentation)_
- `public WidthPointRef? SelectedWidthPoint { get; set; }` - _(no documentation)_
- `public CutTrail? CutTrail { get; set; }` - _(no documentation)_
- `public TextEditSession? TextEdit { get; set; }` - _(no documentation)_
- `public Guid? BrushContinuedId { get; set; }` - _(no documentation)_
- `public bool CanCrop { get; }` - Whether exactly one image is selected, shown and not locked, and nothing else is going on.
- `public CutPreferences Cut { get; }` - The settings of the eraser and the knife.
- `public ImmutableArray<SmartMarker> SmartMarkers { get; set; }` - _(no documentation)_
- `public int SelectedStop { get; set; }` - _(no documentation)_
- `public EventHandler<IReadOnlyList<CutSkippedType>>? CutSkipped` - Raised once for a cut that left some types of objects as they are.
- `public void RememberTextFormat(TextFormatChange change)` - Remembers the values of a format change for the next text. Call it when the user changes the formatting.
- `public IReadOnlyList<(double X, double Y)>? LassoOutline { get; set; }` - _(no documentation)_
- `public ImmutableArray<Guid> ActiveGuideIds { get; set; }` - _(no documentation)_
- `public ImageShape? CroppedImage { get; }` - The image that is being cropped, as the document has it.
- `public ImmutableDictionary<NodeRef, int> NodePicks { get; private set; }` - The selected nodes with their rank in the order of picking, as merging needs it: nodes picked one after the other have rising ranks, nodes picked together (a frame, a segment) share one.
- `public SketchPreview? SketchPreview { get; set; }` - _(no documentation)_
- `public PathShape WithStroke(PathShape path)` - The path as it takes width points: a path without a stroke gets one in the current stroke color (black if there is none), with the stroke width it has stored, or 1.
- `public EventHandler? CutFailed` - Raised when a cut could not be computed. Nothing changed.
- `public bool EnterGroup(Guid groupId)` - Enters the group. Of the selection only the direct children of the group stay selected. Does nothing if the id is not a group that can be selected.
- `public void BeginCrop()` - Starts crop mode for the selected image. Does nothing when PressToShape.App.Workspace.EditorState.CanCrop is false.
- `public PathShape? BrushTarget { get; }` - The line a brush stroke carries on if it starts at one of its ends: the one selected path, or with nothing selected the one of the last stroke. Only a single open line that can be seen and changed counts, and none while extending is switched off.
- `public bool HasSelectedNodes { get; }` - Whether at least one node is selected.
- `public bool IsSketchLayerActive { get; }` - Whether the active layer is a sketch layer, which holds pixels and no shapes.
- `public Guid? SelectedGuideId { get; private set; }` - _(no documentation)_
- `public Guid? StopShapeId { get; set; }` - _(no documentation)_
- `public void BeginPlacement(Placement placement)` - Lets a picture float. Whatever floats already is placed first.
- `internal int CutBackgroundNodeLimit { get; set; }` - The number of nodes above which a cut is computed off the UI thread.
- `public EventHandler? ShapesRefused` - A command wanted to put shapes on a sketch layer and did nothing. The layout says why.
- `public void SelectGuide(Guid guideId)` - Selects a ruler guide and clears the shape selection. A guide that does not exist in the document is not selected.
- `public void SetNodeSelection(IEnumerable<NodeRef> nodes)` - Replaces the selected nodes, all picked together. Repeated nodes count once.
- `public void NotifyTextRestyled()` - Reports that the draft of the edited text got another format or color. Typing is not reported this way.
- `public EditorState(Document? document = null, SnapPreferences? snapping = null, AlignPreferences? align = null, BrushPreferences? brush = null, PenPreferences? pen = null, SketchPreferences? sketch = null, CutPreferences? cut = null, ModifierState? modifiers = null)` - Creates the state. Without a document it starts with an empty one: Core has no default layer name, the shell passes the real start document.
- `internal Func<Func<CutResult>, Task<CutResult>> CutInBackground { get; set; }` - Runs a cut off the UI thread. Tests pass their own to control when it ends.
- `public EventHandler? ReferenceRequested` - A picture file is wanted as the reference of the active sketch layer. The shell picks and reads it.
- `public void RequestReference()` - _(no documentation)_
- `public void BeginPictures(Guid layerId, IReadOnlyList<FloatingSketch> pictures)` - Lets pictures float over a sketch layer, one after the other.
- `public IReadOnlyList<Shape> WidthTargets()` - The selected paths, rectangles and ellipses (those below selected groups too) that are visible and not locked.
- `public bool CanDraw { get; }` - Whether a new shape can be drawn: into the entered mirror or mask group, or else into the active layer if it is shown and not locked. Never while a sketch layer is active.
- `public void AddToNodeSelection(IEnumerable<NodeRef> nodes)` - Adds the nodes that are not selected yet, all picked together after the selected ones.
- `public Task CutAsync(CutTool tool)` - Cuts the document as one step. A large drawing is computed off the UI thread, and the result is dropped if the document changed in the meantime.
- `public void RefuseShapes()` - Raises PressToShape.App.Workspace.EditorState.ShapesRefused.
- `public void SetCropFrame(ImageCrop frame)` - Shows another part while cropping.
- `public EventHandler? FillFailed` - A fill needed more memory than there is and did nothing. The layout says so.
- `public void ClearGuideSelection()` - Clears the guide selection.
- `public bool DrawsIntoEnteredGroup { get; }` - Whether new shapes go into the entered group: it is a mirror or a mask group, or inside one.
- `public void LeaveGroup()` - Leaves the entered group by one level and selects it. If that group is inside another group, the other group is entered. Does nothing when no group is entered.
- `public void ReportFillFailed()` - Raises PressToShape.App.Workspace.EditorState.FillFailed.
- `public void ApplyWidthPreset(WidthPresetType preset, double nibAngle)` - Gives every target the line shape, as one step. A rectangle or an ellipse becomes a path and a shape without a stroke gets one. The even preset only takes points away, so it leaves shapes without points alone.
- `public void ToggleNode(NodeRef node)` - Adds the node to the selected nodes, or removes it if it is selected.
- `public ModifierState Modifiers { get; }` - The on-screen Shift and Alt buttons of the tablet.
- `public void ConfirmCrop()` - Applies the crop as one step and ends crop mode. No step if the frame is the one the image has.
- `public void MoveFloating(FloatingSketch floating)` - _(no documentation)_
- `public BrushPreferences Brush { get; }` - The settings of the Brush tool.
- `public Action<ColorPickTarget, Color>? ColorPicked` - Raised when a pick from the canvas ended on a shape: the target that asked for it and the color that was taken.
- `public void LeaveAllGroups()` - Leaves every entered group at once, so the top level of the drawing is selectable again. The selection stays.
- `public void RestoreNodePicks(ImmutableDictionary<NodeRef, int> picks)` - Selects what PressToShape.App.Workspace.EditorState.NodePicks held before, with its order.
- `public Action<ColorPickTarget, Paint>? PaintPicked` - A whole paint was picked from the canvas for the fill or the stroke.
- `public void ConfirmPlacement()` - Draws all that floats onto its layer, one step for each picture. Does nothing without one.
- `public EventHandler? HistoryChanged` - Raised after the undo history changed: a step was recorded, undone or redone, or the history was reset.
- `public void LeaveEntered(Func<GroupShape, bool> matches)` - Leaves the entered group if it matches, for a command that takes shapes out of it. They land beside it, so its parent group is entered if it has one.
- `public void ClearNodeSelection()` - Clears the selected nodes.
- `internal LiveShapeResults LiveResults { get; }` - The results of the live shapes of the document, for the canvas. Not part of the document.
- `public void CancelCrop()` - Ends crop mode without a change.
- `public Document WithDrawnShape(Document document, Shape shape)` - The document with the new shape on top of the entered group if it takes new shapes (see PressToShape.App.Workspace.EditorState.DrawsIntoEnteredGroup), in a mask group directly below the mask, otherwise on top of the active layer.
- `public DocumentHistory History { get; }` - The undo history of the current document.
- `public void PlaceAndContinue()` - Draws the floating picture onto its layer, as one step. The next one that waits floats then.
- `public bool IsDragInProgress { get; set; }` - _(no documentation)_
- `public double? SelectedWidthFactor { get; }` - The factor at the selected width point, or null without one.
- `public bool CanUndo { get; }` - Whether a step can be undone right now.
- `public void SetSelectedWidthFactor(double factor)` - Gives the selected width point another factor, as one step.
- `public bool CanRedo { get; }` - Whether a step can be redone right now.
- `public Document Document { get; set; }` - _(no documentation)_
- `public Guid ActiveLayerId { get; set; }` - _(no documentation)_
- `public ImmutableArray<Guid> SelectedShapeIds { get; private set; }` - _(no documentation)_
- `public void DeleteSelectedWidthPoint()` - Deletes the selected width point as one step.
- `public Guid? SelectedShapeId { get; }` - The id of the selected shape if exactly one shape is selected, otherwise null.
- `public int SelectedCount { get; }` - How many shapes are selected.
- `public void CancelPlacement()` - Drops the floating picture: a cut piece is where it was, a pasted one is gone.
- `public bool HasSelection { get; }` - Whether at least one shape is selected.
- `public Shape? Draft { get; set; }` - _(no documentation)_
- `public BrushStrokeState? BrushStroke { get; set; }` - _(no documentation)_
- `public void DropPlacements()` - Drops the floating picture and those that wait.
- `public Tool ActiveTool { get; set; }` - _(no documentation)_
- `public ColorPickTarget ColorPick { get; private set; }` - _(no documentation)_
- `public void BeginColorPick(ColorPickTarget target)` - Starts a pick from the canvas for the fill or the stroke. A new pick replaces the one before.
- `public void DeletePlacement()` - Removes the floating picture. For a cut piece this is one step.
- `public void CancelColorPick()` - Ends the pick without a color (Escape, or a click away from every shape).
- `public void CompleteColorPick(Color? color)` - Ends the pick. A color is reported to PressToShape.App.Workspace.EditorState.ColorPicked, null ends the pick without a change.
- `public void CompletePaintPick(Paint? paint)` - Ends the pick with a whole paint, reported to PressToShape.App.Workspace.EditorState.PaintPicked. null ends the pick without a change.
- `public Appearance DefaultAppearance { get; set; }` - _(no documentation)_
- `public bool LinkCornerRadii { get; set; }` - _(no documentation)_
- `public Document WithPlacement(Document document)` - The document as it would be with all that floats placed. Neither the state nor its history changes.
- `public ShapeClipboard Clipboard { get; }` - The shapes that were copied or cut. Kept by the app, nothing goes to the system clipboard.
- `public Appearance? CopiedAppearance { get; set; }` - _(no documentation)_
- `public ImmutableArray<(double Share, double Factor)>? CopiedWidths { get; set; }` - The width points that go with PressToShape.App.Workspace.EditorState.CopiedAppearance: those of the first line of a path (empty for an even one), or null for an object that cannot have any, which leaves those of the targets alone.
- `public Document? PreviewDocument { get; set; }` - _(no documentation)_
- `public SelectionBox? SelectionBox { get; set; }` - _(no documentation)_
- `public double ArtboardWidth { get; }` - Artboard width of the current document.
- `public double ArtboardHeight { get; }` - Artboard height of the current document.
- `public void Edit(HistoryStepType type, Func<Document, Document> change, bool extend = false)` - Changes the document and records the change as one history step. If change returns the same document instance, nothing changed and no step is recorded.
- `public void UpdateLayer(Guid layerId, Func<Layer, Layer> change, HistoryStepType type)` - Replaces one layer of the document by the result of change, as one history step.
- `public void Preview(Document document)` - Sets the document without recording a step, for a change that is still going on such as a drag. End it with PressToShape.App.Workspace.EditorState.Commit.
- `public void Commit(HistoryStepType type)` - Records the current document as one step, if it differs from the last recorded one.
- `public void ReplaceDocument(Document document)` - Shows a different document (New, Open) and starts a fresh history.
- `public void Undo()` - Goes one step back. Does nothing if there is no step or a drag is in progress.
- `public void Redo()` - Goes one step forward. Does nothing if there is no step or a drag is in progress.
- `public void JumpToStep(int index)` - Goes to the state at index (0 is the start state). Does nothing for the current or an invalid index, or while a drag is in progress.
- `public double PanX { get; private set; }` - _(no documentation)_
- `public double PanY { get; private set; }` - _(no documentation)_
- `public double ViewportWidth { get; private set; }` - _(no documentation)_
- `public double ViewportHeight { get; private set; }` - _(no documentation)_
- `public double ZoomPercent { get; set; }` - Zoom in percent. Values outside the allowed range are clamped. Setting it keeps the middle of the canvas area where it is.
- `public void SetViewport(double width, double height, double topShift = 0)` - Tells the state how large the canvas area is. The view offset is limited again for the new size. topShift is how far the top edge of the area moved down with this change: the offset makes up for it, so the artboard stays where it is on the screen, as far as the limit allows.
- `public void SetPan(double x, double y)` - Moves the view to this offset, limited so that the artboard stays visible. A non-finite value leaves that axis unchanged.
- `public void PanBy(double dx, double dy)` - Moves the view by this distance, see PressToShape.App.Workspace.EditorState.SetPan.
- `public void ZoomAround(double percent, double anchorX, double anchorY)` - Changes the zoom so that the point of the drawing under the screen position (anchorX, anchorY) of the canvas area stays under it. The zoom stays in its range, and the view offset stays limited.
- `public void Select(Guid? shapeId)` - Selects a shape, or clears the selection with null.
- `public void SelectOnly(Guid shapeId)` - Makes this shape the only selected shape. Does nothing useful for an id that cannot be selected: the selection is then cleared.
- `public void SetSelection(IEnumerable<Guid> shapeIds)` - Replaces the selection by these shapes or groups, keeping their order. Ids that are unknown, repeated, hidden or locked (also through their layer or a group around them) are left out. A selection holds only shapes with the same parent, the same group or the top level of the layers: of ids with different parents, the ones with the parent of the first valid id stay.
- `public void ToggleSelected(Guid shapeId)` - Adds the shape to the selection, or removes it if it is selected. A shape that cannot be selected is ignored.
- `public void ClearSelection()` - Clears the selection.
- `public CopyEndType EditedCopy { get; set; }` - _(no documentation)_
- `public void SetZoom(double percent)` - _(no documentation)_
- `public void ZoomIn()` - _(no documentation)_
- `public void ZoomOut()` - _(no documentation)_
- `public void ZoomToActualSize()` - _(no documentation)_
- `public void ZoomToFit(double viewportWidth, double viewportHeight)` - Sets the zoom so the artboard fits the viewport and centers the artboard (the view offset becomes zero). The zoom stays unchanged if the viewport has no size yet.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.AlignPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.BrushPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.CutPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.ModifierState`
- Depends on (constructor) `PressToShape.App.Workspace.PenPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.SketchPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.SnapPreferences`
- Depends on (constructor) `PressToShape.Core.Documents.Document`
- Injected into `PressToShape.App.Tests.CanvasAreaViewModelDoubleTapTests.Fixture`
- Injected into `PressToShape.App.Tests.CanvasAreaViewModelNodeTests.Fixture`
- Injected into `PressToShape.App.Tests.CanvasInteractionContextMenuTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGroupTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionGuideSnapTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionLiveShapeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartLabelTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartSizeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSmartSpacingTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSnapMoveTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionSnapResizeTests.Scene`
- Injected into `PressToShape.App.Tests.CanvasInteractionTextTests.Scene`
- Injected into `PressToShape.App.Tests.GeneratorColorsViewModelTests.Fixture`
- Injected into `PressToShape.App.Tests.GeneratorDragTests.Fixture`
- Injected into `PressToShape.App.Tests.GeneratorPanelViewModelTests.Fixture`
- Injected into `PressToShape.App.Tests.LayerEditorTests.Fixture`
- Injected into `PressToShape.App.Tests.LayersViewModelLayerTests.Fixture`
- Injected into `PressToShape.App.Tests.LayersViewModelTests.Fixture`
- Injected into `PressToShape.App.Tests.LiveShapeLayersTests.Fixture`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Desktop.ToolbarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.CountSteppersViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.CropBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GradientViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.HistoryViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.LayersViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.MaskPanelViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.MirrorPanelViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PlacementBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.StatusBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.ToolboxViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.ZoomViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ToolMenuViewModel`
- Injected into `PressToShape.App.Workspace.AppearanceEditor`
- Injected into `PressToShape.App.Workspace.AutosaveController`
- Injected into `PressToShape.App.Workspace.CanvasInteraction`
- Injected into `PressToShape.App.Workspace.CommandRunner`
- Injected into `PressToShape.App.Workspace.DocumentFileService`
- Injected into `PressToShape.App.Workspace.DocumentSession`
- Injected into `PressToShape.App.Workspace.DrawingSaver`
- Injected into `PressToShape.App.Workspace.GeneratorEditor`
- Injected into `PressToShape.App.Workspace.ImageImport`
- Injected into `PressToShape.App.Workspace.LayerEditor`
- Injected into `PressToShape.App.Workspace.LiveShapeEditor`
- Injected into `PressToShape.App.Workspace.MaskEditor`
- Injected into `PressToShape.App.Workspace.MirrorEditor`
- Injected into `PressToShape.App.Workspace.NodeEditor`
- Injected into `PressToShape.App.Workspace.ObjectEditor`
- Injected into `PressToShape.App.Workspace.PaletteFileService`
- Injected into `PressToShape.App.Workspace.PathEditor`
- Injected into `PressToShape.App.Workspace.SelectionEditor`
- Injected into `PressToShape.App.Workspace.SimplifySession`
- Injected into `PressToShape.App.Workspace.SketchInteraction`
- Injected into `PressToShape.App.Workspace.SketchReferenceEditor`
- Injected into `PressToShape.App.Workspace.StoredPaletteActions`

## FlipAxis (enum)

`internal enum FlipAxis`

Source: `src/PressToShape.App/Workspace/FlipAxis.cs:4-11`

The line a flip mirrors on, through the center of the selection.

**Members**

- `public Horizontal` - Left and right swap: the mirror line is vertical.
- `public Vertical` - Top and bottom swap: the mirror line is horizontal.

## GeneratorBarPlacement (class)

`internal static class GeneratorBarPlacement`

Source: `src/PressToShape.App/Workspace/GeneratorBarPlacement.cs:10-75`

Where the floating bar of a generator goes. Pure functions, screen pixels.

**Members**

- `public (double X, double Y) Of(GroupShape generator, double zoomPercent, double originX, double originY, double viewportWidth, double viewportHeight, double width, double height)` - The top left corner of a bar of the given size: below the generator, else above it, else at the bottom edge. It stays inside the canvas and clear of the count steppers.

## GeneratorBarPreferences (class)

`internal sealed class GeneratorBarPreferences`

Source: `src/PressToShape.App/Workspace/GeneratorBarPreferences.cs:11-43`

Whether the floating bar of a generator is shown, kept in the settings file. The stored value is untrusted: a missing or damaged value gives the default. A change is saved at once and raises PressToShape.App.Workspace.GeneratorBarPreferences.Changed.

**Members**

- `public GeneratorBarPreferences(ISettingsStore store)` - _(no documentation)_
- `public EventHandler? Changed` - _(no documentation)_
- `public bool ShowBar { get; set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## GeneratorCopyHandles (class)

`internal static class GeneratorCopyHandles`

Source: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs:38-267`

The markers on the first and last copy of a generator, the handles of one of them, and which settings a drag means. Pure functions, document units. A handle shows the copy as it is drawn and changes only the first or the last value of one property, so that this copy gets what was dragged: randomness stays and applies on top.

**Members**

- `public double RotateDistance` - The distance of the rotate handle above the copy, in screen pixels.
- `public double SliderDistance` - The distance of the opacity slider below the copy, in screen pixels.
- `public double SliderLength` - The length of the opacity slider, in screen pixels.
- `public IReadOnlyList<CopyMarker> Markers(GroupShape generator, double zoomPercent)` - _(no documentation)_
- `public CopyEndType MarkerAt(GroupShape generator, double x, double y, double zoomPercent, double grabSize = 14)` - The marker at the document point, or PressToShape.App.Workspace.CopyEndType.None.
- `public EndCopy? CopyOf(GroupShape generator, CopyEndType end)` - The copy of that end as it is drawn, or null.
- `public IReadOnlyList<(double X, double Y)> Outline(GroupShape generator, CopyEndType end)` - The corners of the copy as it is drawn, for its outline. Empty without such a copy.
- `public IReadOnlyList<CopyHandle> Handles(GroupShape generator, CopyEndType end, double zoomPercent)` - The handles of one copy. Without width and height for a copy that is never stretched.
- `public ((double X, double Y) From, (double X, double Y) To)? OpacitySlider(GroupShape generator, CopyEndType end, double zoomPercent)` - The line of the opacity slider of a copy, upright under it however it is turned.
- `public CopyHandle? Hit(GroupShape generator, CopyEndType end, double x, double y, double zoomPercent, double grabSize = 14)` - _(no documentation)_
- `public GeneratorSettings Drag(GroupShape start, CopyEndType end, CopyHandleType type, double pressX, double pressY, double x, double y, double zoomPercent, double? turned = null)` - The settings for a handle of a copy pressed at one point and dragged to another.
- `public double TurnAround(GroupShape generator, CopyEndType end, double fromX, double fromY, double toX, double toY)` - How far one point lies around the copy from another, in degrees, the short way.

## GeneratorEditor (class)

`internal sealed class GeneratorEditor`

Source: `src/PressToShape.App/Workspace/GeneratorEditor.cs:19-169`

The commands on generators (see PressToShape.Core.Shapes.GroupShape.Generator) for the selection, and the changes of their settings. Each success is one history step. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing. A drag of a setting shows every value with PressToShape.App.Workspace.GeneratorEditor.Preview and records one step with PressToShape.App.Workspace.GeneratorEditor.Commit.

**Members**

- `public GeneratorEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null, Func<int>? seedSource = null)` - _(no documentation)_
- `public bool CanMake { get; }` - Whether the selection can become the sources of a new generator.
- `public bool CanAdd { get; }` - Whether the selection is one generator and one or more shapes that can become its sources.
- `public bool CanRemove { get; }` - Whether every selected shape is a source that can be taken out of its generator.
- `public bool CanChange { get; }` - Whether one generator that is shown and not locked is selected, so it can be shuffled, expanded, released and changed.
- `public GroupShape? Selected { get; }` - The one selected generator that is shown and not locked, or null.
- `public Task MakeAsync()` - Replaces the selected shapes with a generator.
- `public Task AddAsync()` - Moves the selected shapes into the selected generator.
- `public Task RemoveAsync()` - Moves the selected sources out of their generators. They stay selected.
- `public Task ShuffleAsync()` - Gives the selected generator a new seed.
- `public Task ExpandAsync()` - Replaces the selected generator with a group of its copies.
- `public Task ReleaseAsync()` - Replaces the selected generator with its sources.
- `public bool Change(Func<GeneratorSettings, GeneratorSettings> change)` - Changes the settings of the selected generator as one step.
- `public bool Preview(Func<GeneratorSettings, GeneratorSettings> change)` - Shows the changed settings of the selected generator without a history step, during a drag. A value that the settings do not accept changes nothing.
- `public void Commit()` - Records what PressToShape.App.Workspace.GeneratorEditor.Preview showed as one step.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## GeneratorHandle (record)

`internal readonly record GeneratorHandle : IEquatable<GeneratorHandle>`

Source: `src/PressToShape.App/Workspace/GeneratorHandles.cs:23-23`

A handle and where it is, in document units.

**Members**

- `public GeneratorHandle(GeneratorHandleType Type, double X, double Y)` - A handle and where it is, in document units.
- `public GeneratorHandleType Type { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## GeneratorHandleType (enum)

`internal enum GeneratorHandleType`

Source: `src/PressToShape.App/Workspace/GeneratorHandles.cs:10-20`

What a handle of a generator layout changes.

**Members**

- `public SpacingX` - _(no documentation)_
- `public SpacingY` - _(no documentation)_
- `public Ring` - _(no documentation)_
- `public SpiralRadius` - _(no documentation)_
- `public ArcStart` - _(no documentation)_
- `public ArcEnd` - _(no documentation)_
- `public AreaWidth` - _(no documentation)_
- `public AreaHeight` - _(no documentation)_

## GeneratorHandles (class)

`internal static class GeneratorHandles`

Source: `src/PressToShape.App/Workspace/GeneratorHandles.cs:30-609`

Where the layout handles of a generator are and which settings a drag means. Pure functions, document units, like PressToShape.App.Workspace.RadiusHandles. A drag is always computed from the generator at the press and the press point, so a handle that is pressed beside its center does not jump. Sizes in "screen pixels" are turned into document units with the zoom.

**Members**

- `public double KnobMargin` - How far past the edge of the last copy the spiral knob sits, along the ring.
- `public double SpiralSnap` - An end radius this close to the start radius snaps to it, which gives a plain circle again.
- `public double TrackGap` - The space between the copies of a circle and the track inside them that shows the covered range.
- `public double KnobSpread` - The distance between the two knobs of the track when its ends are at the same place.
- `public double TouchSpacing` - The least distance between the centers of the handles of a circle in the touch layout, in screen pixels: the size of a finger's grab area.
- `public IReadOnlyList<GeneratorHandle> Positions(GroupShape generator, double zoomPercent, HandleLayout layout = Desktop)` - The point handles of the generator's layout, in the order in which they win a hit at the same distance.
- `public IReadOnlyList<(double X, double Y)> Outline(GeneratorSettings settings)` - The closed or open line that shows what the layout covers: the ring of a circle or the edge of a scatter area. Empty for a grid.
- `public (double X, double Y)? Home(GroupShape generator, double zoomPercent, HandleLayout layout = Desktop)` - The place on the start radius where the spiral knob makes a plain circle again, or null for a plain circle, other layouts and while the spiral knob is hidden.
- `public IReadOnlyList<(double X, double Y)> Track(GroupShape generator, double zoomPercent)` - The arc just inside the copies of a circle, from its start to its end. Empty for other layouts and while it would be too small on the screen.
- `public GeneratorHandleType? Hit(GroupShape generator, double x, double y, double zoomPercent, double grabSize = 14, HandleLayout layout = Desktop)` - The handle at the document point, or null. A point handle wins over the ring line and over a gap between the copies of a grid. Ring and gap are only hit where no copy is drawn, so the copies still move the generator.
- `public GeneratorSettings Drag(GroupShape start, GeneratorHandleType type, double pressX, double pressY, double x, double y, double zoomPercent, double? turned = null)` - The settings for a handle pressed at one point and dragged to another.
- `public double TurnBetween(GeneratorSettings settings, double fromX, double fromY, double toX, double toY)` - How far one point lies around the layout's center from another, in degrees, the short way.
- `public double ValueOf(GeneratorSettings settings, GeneratorHandleType type)` - The number a handle shows while it is dragged.
- `public double DirectionOf(GeneratorSettings settings, GeneratorHandleType type, double x, double y)` - The direction a handle is dragged in, in degrees. For the handles of a circle it follows from where the point is.
- `public ((double X, double Y) From, (double X, double Y) To)? Measure(GeneratorSettings settings, GeneratorHandleType type)` - The line between two copy centers that shows a spacing of a grid, or null for other handles.
- `internal GeneratorSettings Anchored(GeneratorSettings before, GeneratorSettings after)` - _(no documentation)_

## GradientHandle (record)

`internal readonly record GradientHandle : IEquatable<GradientHandle>`

Source: `src/PressToShape.App/Workspace/GradientHandles.cs:27-27`

A handle of a gradient in document units.

**Members**

- `public GradientHandle(GradientHandleType Type, double X, double Y, int Stop = -1)` - A handle of a gradient in document units.
- `public int Stop { get; init; }` - The stop it stands for, -1 for none.
- `public GradientHandleType Type { get; init; }` - What it changes.
- `public double X { get; init; }` - Where it is.
- `public double Y { get; init; }` - Where it is.

## GradientHandleType (enum)

`internal enum GradientHandleType`

Source: `src/PressToShape.App/Workspace/GradientHandles.cs:11-20`

What a handle of the Gradient tool changes.

**Members**

- `public Start` - _(no documentation)_
- `public End` - _(no documentation)_
- `public Center` - _(no documentation)_
- `public AxisX` - _(no documentation)_
- `public AxisY` - _(no documentation)_
- `public Focal` - _(no documentation)_
- `public Stop` - _(no documentation)_

## GradientHandles (class)

`internal static class GradientHandles`

Source: `src/PressToShape.App/Workspace/GradientHandles.cs:34-171`

Where the gradient handles of a shape are and what a pointer hits. Pure functions, document units. The stops are dots on the line from the start to the end of a linear gradient, and on the first axis of a radial one. The ends of that line stand for the first and the last stop.

**Members**

- `public double GrabSize` - The size of the area that grabs a handle with a mouse or a pen, in screen pixels.
- `public double TouchGrabSize` - The size of the area that grabs a handle with a finger, in screen pixels.
- `public Bounds BoxOf(Shape shape)` - The box the gradient of a shape is relative to: that of the result for a live shape.
- `public Paint? PaintOf(Shape shape, PaintSlot slot)` - _(no documentation)_
- `public IReadOnlyList<Shape> Shapes(Document document, IEnumerable<Guid> selectedIds, PaintSlot slot)` - The selected shapes that show handles: those with a gradient in the slot.
- `public (double X, double Y) ToFrame(Shape shape, Bounds box, double x, double y)` - A point of the document in the frame of the box before the rotation of the shape.
- `public (double X, double Y) ToDocument(Shape shape, Bounds box, double x, double y)` - A point of the frame of the box where the rotation of the shape puts it.
- `public IReadOnlyList<GradientHandle> Positions(Shape shape, GradientPaint paint)` - The handles of the shape: the dots of the stops first, so the handles of the geometry lie on top of them.
- `public GradientHandle? Hit(Shape shape, GradientPaint paint, double x, double y, double zoomPercent, double grabSize = 14)` - The handle at the point, or null. The handles of the geometry win over the stops. The focal point of a radial gradient takes the middle of the area only, so a center under it can still be grabbed around it.
- `public double? LineHit(Shape shape, GradientPaint paint, double x, double y, double tolerance)` - Where on the gradient line the point is, from 0 to 1, or null if it is further from the line than the tolerance.
- `public ((double X, double Y) From, (double X, double Y) To) Line(GradientPaint paint, Bounds box)` - The line the stops are on, in the frame of the box.

## GridLineSet (record)

`internal sealed record GridLineSet : IEquatable<GridLineSet>`

Source: `src/PressToShape.App/Workspace/GridLines.cs:8-12`

The grid lines to draw, as document positions: the x of each vertical line and the y of each horizontal line.

**Members**

- `public GridLineSet(IReadOnlyList<double> Vertical, IReadOnlyList<double> Horizontal)` - The grid lines to draw, as document positions: the x of each vertical line and the y of each horizontal line.
- `public IReadOnlyList<double> Horizontal { get; init; }` - _(no documentation)_
- `public IReadOnlyList<double> Vertical { get; init; }` - _(no documentation)_
- `public GridLineSet Empty { get; }` - No lines.

## GridLines (class)

`internal static class GridLines`

Source: `src/PressToShape.App/Workspace/GridLines.cs:19-113`

Chooses which grid lines to draw. Lines are at multiples of the spacing from the document origin. When they would be closer than PressToShape.App.Workspace.GridLines.MinPixels on screen only every n-th line is drawn (n is 2, 5, 10, 20, 50, 100 and so on, the smallest that is far enough apart), so the grid stays readable and the number of lines stays small at any zoom. Pure logic, independent of drawing.

**Members**

- `public double MinPixels` - The smallest distance between two drawn lines on screen, in pixels.
- `public GridLineSet Build(double spacing, double zoomPercent, double visibleLeft, double visibleTop, double visibleRight, double visibleBottom)` - The lines inside the visible range (document units). Empty for an input that is not finite, a spacing or zoom of 0 or less, or an empty range.
- `public GridLineSet BuildOnScreen(double spacing, double zoomPercent, double originX, double originY, double width, double height)` - The lines to draw for a canvas, in screen pixels: the x of each vertical line and the y of each horizontal one. The canvas shows the artboard origin at (originX, originY) and is width by height pixels.
- `public GridLineSet BuildInScreenRect(double spacing, double zoomPercent, double originX, double originY, double left, double top, double right, double bottom)` - The lines inside a rectangle of the screen, in screen pixels. The artboard origin is at (originX, originY). Used to draw the grid on the artboard only: the rectangle is the part of the artboard that is visible.
- `public double DrawnStep(double spacing, double scale)` - The distance between drawn lines in document units: the spacing times the smallest multiplier that gives at least PressToShape.App.Workspace.GridLines.MinPixels on screen.

## GridMath (class)

`internal static class GridMath`

Source: `src/PressToShape.App/Workspace/GridMath.cs:10-63`

The arithmetic of the grid: the nearest line, the next line in a direction and the distance an arrow-key nudge moves an edge. Pure functions. A line is always computed as index * spacing, never by adding spacings, so repeated use does not drift. An input that is not finite, a spacing of 0 or less, or a direction other than -1 and 1 gives no change (0, or the value itself).

**Members**

- `public double Nearest(double value, double spacing)` - The grid line nearest to the value. Halfway rounds away from zero.
- `public double NextLine(double value, double spacing, int direction)` - The first grid line strictly beyond the value in the direction (1 for increasing, -1 for decreasing). A value that is already on a line gives the line one spacing away.
- `public double NudgeDelta(double edge, double spacing, int direction, int steps)` - How far an edge at edge moves to land on a grid line: the next line in the direction, plus steps - 1 further spacings. Returns 0 for a step count below 1.

## GridNudge (class)

`internal static class GridNudge`

Source: `src/PressToShape.App/Workspace/GridNudge.cs:7-30`

How far an arrow key moves the selection. Without Snap to Grid it is one document unit, ten with Shift. With Snap to Grid the top left corner of the selection moves to the next grid line in the direction of the key, and with Shift ten grid spacings further. Pure function.

**Members**

- `public (double Dx, double Dy) Delta(CanvasKey key, bool shift, bool snapToGrid, double spacing, double left, double top)` - The distance to move for an arrow key. Any other key gives (0, 0).

## HandleLayout (enum)

`internal enum HandleLayout`

Source: `src/PressToShape.App/Workspace/HandleLayout.cs:7-13`

The layout the canvas handles are placed for. It follows the app's layout and not the input type: handles are drawn before anything presses them, and what is drawn is what can be grabbed.

**Members**

- `public Desktop` - _(no documentation)_
- `public Touch` - The tablet layout: handles leave the middle of a shape free and stay apart by the size of a finger.

## HandleType (enum)

`internal enum HandleType`

Source: `src/PressToShape.App/Workspace/HandleType.cs:4-15`

The handles around a selection. The eight resize handles sit on the frame, PressToShape.App.Workspace.HandleType.Rotate outside the top edge.

**Members**

- `public TopLeft` - _(no documentation)_
- `public Top` - _(no documentation)_
- `public TopRight` - _(no documentation)_
- `public Right` - _(no documentation)_
- `public BottomRight` - _(no documentation)_
- `public Bottom` - _(no documentation)_
- `public BottomLeft` - _(no documentation)_
- `public Left` - _(no documentation)_
- `public Rotate` - _(no documentation)_

## HexColor (class)

`internal static class HexColor`

Source: `src/PressToShape.App/Workspace/HexColor.cs:9-33`

A color as the user types it: RRGGBB or RRGGBBAA, with or without '#'.

**Members**

- `public bool TryParse(string? text, out Color color)` - _(no documentation)_
- `public string Format(Color color)` - "#RRGGBB", or "#RRGGBBAA" if the color is not opaque.

## HistoryStepNames (class)

`internal static class HistoryStepNames`

Source: `src/PressToShape.App/Workspace/HistoryStepNames.cs:8-152`

The message ids (English texts) for the rows of the history list. Translate them with ILocalizer.T when shown.

**Members**

- `public string Start { get; }` - The first row of the list: the state before the first kept step.
- `public string MessageId(HistoryStepType type)` - The message id for the name of a step type.

## IScreenNodeHandles (interface)

`internal interface IScreenNodeHandles`

Source: `src/PressToShape.App/Workspace/IScreenNodeHandles.cs:4-21`

A node on the screen with the handles that are shown for it.

**Members**

- `public double X { get; }` - _(no documentation)_
- `public double Y { get; }` - _(no documentation)_
- `public double? InX { get; }` - _(no documentation)_
- `public double? InY { get; }` - _(no documentation)_
- `public double? OutX { get; }` - _(no documentation)_
- `public double? OutY { get; }` - _(no documentation)_
- `public bool HasIn { get; }` - _(no documentation)_
- `public bool HasOut { get; }` - _(no documentation)_

**Relationships**

- Implemented by `PressToShape.App.Workspace.ScreenOverlayNode`
- Implemented by `PressToShape.App.Workspace.ScreenPathNode`

## ImageImport (class)

`internal sealed class ImageImport`

Source: `src/PressToShape.App/Workspace/ImageImport.cs:26-330`

Puts pictures into the drawing, from wherever they come: each becomes an image on the active layer, all of them as one history step, and they are selected. An SVG among them adds its layers above the active one instead, at its own coordinates, in the same step. What cannot be imported is named in one message and leaves the drawing as it was. While it runs, the editor state counts it as a drag in progress, which keeps other edits from running.

**Members**

- `public double Offset` - The distance in document units between pictures that are imported together.
- `public ImageImport(EditorState state, IPictureImporter importer, IMessageDialogs messages, ILocalizer localizer, SvgLoader? svg = null)` - _(no documentation)_
- `public EventHandler? BusyChanged` - Raised when PressToShape.App.Workspace.ImageImport.IsBusy changes.
- `public bool IsBusy { get; private set; }` - _(no documentation)_
- `public bool CanImport { get; }` - Whether pictures can be imported now: the active layer is visible and not locked, and nothing else is going on.
- `public Task<bool> ImportAsync(IReadOnlyList<PictureSource> sources, (double X, double Y)? center = null)` - Imports the pictures. Does nothing when PressToShape.App.Workspace.ImageImport.CanImport is false.
- `public Task<PictureData?> ReadReferenceAsync(PictureSource source)` - Reads the picture for a reference. Null if it cannot be used, which the user is told.
- `public string NameOf(ILocalizer localizer, PictureSource source)` - What to call a picture in a message. A shared file may come without a name.
- `public string ReasonOf(ILocalizer localizer, PictureImportError error)` - Why a picture was not imported, in the user's language.
- `internal ImageShape Placed(PictureData picture, Document document, (double X, double Y)? center, double offset)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Services.IPictureImporter`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.SvgLoader`
- Injected into `PressToShape.App.ViewModels.Editor.StatusBarViewModel`

## InputPointerType (enum)

`internal enum InputPointerType`

Source: `src/PressToShape.App/Workspace/InputPointerType.cs:4-9`

The device that made a pointer event.

**Members**

- `public Mouse` - _(no documentation)_
- `public Pen` - _(no documentation)_
- `public Touch` - _(no documentation)_

## InspectorTab (enum)

`internal enum InspectorTab`

Source: `src/PressToShape.App/Workspace/InspectorTab.cs:4-9`

The tabs of the inspector panel.

**Members**

- `public Properties` - _(no documentation)_
- `public Layers` - _(no documentation)_
- `public History` - _(no documentation)_

## KeyboardInset (class)

`internal static class KeyboardInset`

Source: `src/PressToShape.App/Workspace/KeyboardInset.cs:9-27`

How far the layout has to stop above the bottom of the screen so that the on-screen keyboard does not cover it. On Android the keyboard does not resize the view, it only reports the area it covers, so the layout leaves that gap itself.

**Members**

- `public double Gap(bool isKeyboardOpen, double viewBottom, double coveredTop)` - The gap at the bottom of the view, in the same units as the arguments.

## LayerEditor (class)

`internal sealed class LayerEditor`

Source: `src/PressToShape.App/Workspace/LayerEditor.cs:19-384`

Edits of the layers: add, delete, rename, reorder, fade, duplicate, merge, and moving the selected objects to another layer. Each change of the document is one history step. A command that would change nothing records no step, and its Can... property is false. The commands without a layer id work on the active layer.

**Members**

- `public LayerEditor(EditorState state, ILocalizer localizer, Func<Guid>? idSource = null, IMessageDialogs? messages = null)` - _(no documentation)_
- `public bool CanAdd { get; }` - Always true: a layer can be added to any document.
- `public bool CanDelete { get; }` - Whether the active layer can be deleted: a document keeps at least one layer.
- `public bool CanDuplicate { get; }` - Always true: the active layer can be duplicated.
- `public bool CanMerge { get; }` - Whether the active layer can be merged into the one below: there is one, neither of the two is hidden or locked, and both are sketch layers or both are not.
- `public bool CanMoveUp { get; }` - Whether a layer is above the active layer.
- `public bool CanMoveDown { get; }` - Whether a layer is below the active layer.
- `public bool CanMoveSelectionUp { get; }` - Whether the selection can move to the layer above the one that holds it.
- `public bool CanMoveSelectionDown { get; }` - Whether the selection can move to the layer below the one that holds it.
- `public bool CanMoveSelectionTo(Guid layerId)` - Whether the selection can move to this layer: something is selected and the layer exists and is neither hidden nor locked.
- `public void Add()` - Adds an empty layer above the active layer. It becomes the active layer, and the selection and the entered group are cleared.
- `public void AddSketch()` - Adds an empty sketch layer below all layers, to draw over. It becomes the active layer, and the selection and the entered group are cleared.
- `public void Delete()` - Deletes the active layer with its objects. The layer below it becomes active, or the one above if there is none.
- `public void Duplicate()` - Inserts a copy of the active layer above it. The copy becomes the active layer, and the selection is cleared.
- `public Task MergeDownAsync()` - Merges the active layer into the layer below it, which becomes the active layer. Does nothing if PressToShape.App.Workspace.LayerEditor.CanMerge is false, or if the question which reference picture to keep is cancelled.
- `public bool CanMergeVisible { get; }` - Whether two neighboring layers can be merged.
- `public Task MergeVisibleAsync()` - Merges each run of neighboring layers that are visible, not locked and of one type, as one step. If the active layer is merged away, the layer that took its objects becomes active. Does nothing if PressToShape.App.Workspace.LayerEditor.CanMergeVisible is false.
- `public void MoveUp()` - Moves the active layer one place up. Does nothing if it is the top layer.
- `public void MoveDown()` - Moves the active layer one place down. Does nothing if it is the bottom layer.
- `public void MoveAbove(Guid layerId, Guid targetId)` - Puts a layer directly above another one, as one step. Does nothing for unknown or equal ids.
- `public void Rename(Guid layerId, string name)` - Gives a layer a name, as one step. A layer always has a name, so an empty or blank name, and the name the layer has, change nothing.
- `public void SetOpacity(double opacity)` - Gives the active layer this opacity, 0 to 1, as one step.
- `public void PreviewOpacity(double opacity)` - Shows this opacity on the active layer without recording a step, while a slider moves. End it with PressToShape.App.Workspace.LayerEditor.CommitOpacity.
- `public void CommitOpacity()` - Records what PressToShape.App.Workspace.LayerEditor.PreviewOpacity showed as one step, if it differs.
- `public double ActiveOpacity { get; }` - The opacity of the active layer, 0 to 1.
- `public void MoveSelectionToLayer(Guid layerId)` - Moves the selected objects to the top of a layer, as one step. They stay selected. Does nothing if PressToShape.App.Workspace.LayerEditor.CanMoveSelectionTo is false or the objects are on top of the layer already.
- `public void MoveSelectionUp()` - Moves the selection to the layer above the one that holds it.
- `public void MoveSelectionDown()` - Moves the selection to the layer below the one that holds it.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.Tests.LayerEditorTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.LayerMenuCommands`
- Injected into `PressToShape.App.ViewModels.Editor.LayersViewModel`

## LiveChildOutline (record)

`internal sealed record LiveChildOutline : IEquatable<LiveChildOutline>`

Source: `src/PressToShape.App/Workspace/LiveChildOutlines.cs:27-27`

The outline of one child of a live shape, in screen pixels, with its role. The shape has no fill and no stroke, only its geometry counts.

**Members**

- `public LiveChildOutline(LiveChildRole Role, ScreenShape Shape)` - The outline of one child of a live shape, in screen pixels, with its role. The shape has no fill and no stroke, only its geometry counts.
- `public LiveChildRole Role { get; init; }` - _(no documentation)_
- `public ScreenShape Shape { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenShape`

## LiveChildOutlines (class)

`internal static class LiveChildOutlines`

Source: `src/PressToShape.App/Workspace/LiveChildOutlines.cs:34-167`

The outlines of the children of live shapes, drawn above the result so the user can see and pick what the shape is made of. Only live shapes that are selected, entered, have a selected child or have an empty result get them. The sources of an entered mirror and the mask of an entered or selected mask group are outlined the same way. Nothing of this is part of the document or an export.

**Members**

- `public IReadOnlyList<LiveChildOutline> Build(Document document, IEnumerable<Guid> selectedIds, Guid? enteredGroupId, double zoomPercent, double originX, double originY)` - Lists the outlines of the visible children, bottom first.
- `public LiveChildOutline Outline(LiveChildRole role, Shape shape, double zoomPercent, double originX, double originY)` - The outline of a shape that is not a group, without fill and stroke.

## LiveChildRole (enum)

`internal enum LiveChildRole`

Source: `src/PressToShape.App/Workspace/LiveChildOutlines.cs:14-24`

What a child does in its live shape, which decides how its outline is drawn.

**Members**

- `public Bottom` - The lowest visible child. The others are combined onto it, so its own operation does not count.
- `public Add` - A child that is added (union).
- `public Cut` - A child that cuts: it is subtracted, intersected or excluded.

## LiveShapeEditor (class)

`internal sealed class LiveShapeEditor`

Source: `src/PressToShape.App/Workspace/LiveShapeEditor.cs:19-195`

The commands on live shapes (see PressToShape.Core.Shapes.GroupShape.IsLive) for the selection: make one, add to it, take children out, expand it into a path, release it into its children and change the mode of a child. Each success is one history step and sets the selection. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing.

**Members**

- `public LiveShapeEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null, Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null)` - _(no documentation)_
- `public EventHandler? BusyChanged` - Raised when PressToShape.App.Workspace.LiveShapeEditor.IsBusy changes.
- `public bool IsBusy { get; }` - Whether Expand is computing a large live shape off the UI thread. The editor state counts that as a drag in progress, which keeps undo, redo and the commands that edit from running meanwhile.
- `public bool CanMake { get; }` - Whether the selection is two or more rectangles, ellipses or closed paths that can become the children of a new live shape.
- `public bool CanAdd { get; }` - Whether the selection is one live shape and one or more shapes that can become its children.
- `public bool CanRemove { get; }` - Whether every selected shape is a child of a live shape that can be taken out.
- `public bool CanExpand { get; }` - Whether one live shape that is shown and not locked is selected.
- `public bool CanRelease { get; }` - Whether one live shape that is shown and not locked is selected.
- `public bool CanSetOperation { get; }` - Whether a selected shape is a child of a live shape that is shown and not locked, so its mode can change.
- `public Task MakeAsync(PathOperationType operation)` - Replaces the selected shapes with a live shape. The bottom one is the bottom child, the others get the operation.
- `public Task AddAsync(PathOperationType operation)` - Moves the selected shapes into the selected live shape as its top children with the operation.
- `public Task RemoveAsync()` - Moves the selected children out of their live shapes, directly above them. The shapes stay selected.
- `public Task ExpandAsync()` - Replaces the selected live shape by one path with its result. A large result is computed off the UI thread.
- `public Task ReleaseAsync()` - Replaces the selected live shape by its children as separate shapes, which become the selection.
- `public Task SetOperationAsync(PathOperationType operation)` - Sets the mode of the selected children of live shapes, as one step. The selection stays.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## LiveShapeResults (class)

`internal sealed class LiveShapeResults`

Source: `src/PressToShape.App/Workspace/LiveShapeResults.cs:16-180`

What the canvas draws for live shapes (see PressToShape.Core.Shapes.GroupShape.IsLive). A small live shape is computed on the spot. A large one (see PressToShape.Core.Shapes.LiveShapeGeometry.IsLarge) is computed off the UI thread: until the new result is ready the last good one is still shown, and a newer change cancels the run of an older one. A result that cannot be computed keeps the last good one too, and is reported once. All members must be called on the UI thread. The events are raised on it as well.

**Members**

- `public LiveShapeResults(Func<Func<LiveResult>, Task<LiveResult>>? background = null)` - _(no documentation)_
- `public EventHandler? Changed` - Raised when a background run has finished, so a live shape has a new result and the canvas must be drawn again.
- `public EventHandler? BusyChanged` - Raised when PressToShape.App.Workspace.LiveShapeResults.IsBusy changes.
- `public EventHandler<Guid>? Failed` - Raised once with the id of a live shape whose result cannot be computed (a number is not finite or the computation failed), until the shape works again. The last good result stays on the canvas.
- `public bool IsBusy { get; }` - Whether at least one live shape is being computed off the UI thread.
- `public PathShape? PathFor(GroupShape live)` - The path to draw for the live shape, or null if there is none: the result is empty, or a large shape has no result yet and no earlier one. A large shape without a result starts a background run and gives the last good path of the same shape meanwhile.
- `public void Retain(IReadOnlySet<Guid> liveIds)` - Forgets everything about the live shapes that are not in the set (they are gone from the document) and cancels their runs.

## LiveShapeTurns (class)

`internal static class LiveShapeTurns`

Source: `src/PressToShape.App/Workspace/LiveShapeTurns.cs:11-75`

Turns the gradients of the live shapes whose children were all rotated or flipped.

**Members**

- `public Document Apply(Document before, Document after, IReadOnlyList<Shape> oldLeaves, IReadOnlyList<Shape> newLeaves, FlipAxis? flip = null)` - Gives after with the gradients of those live shapes turned too.

## LongPressTracker (class)

`internal sealed class LongPressTracker`

Source: `src/PressToShape.App/Workspace/LongPressTracker.cs:8-80`

Decides whether a press became a long press. The caller feeds it the pointer events and the time (so there is no clock in here and tests need no real time). It fires once, when the pointer has been down for PressToShape.App.Workspace.LongPressTracker.DelayMs without moving farther than PressToShape.App.Workspace.LongPressTracker.Slop. PressToShape.App.Workspace.LongPressTracker.ConsumeFired tells the caller to ignore the click that follows the release.

**Members**

- `public long DelayMs` - How long the pointer must stay down, in milliseconds.
- `public double Slop` - How far the pointer may move and still count as holding, in the units of the caller (dp).
- `public bool IsWatching { get; }` - Whether a press is being watched, so the caller knows to keep ticking.
- `public void Press(double x, double y, long timestampMs)` - _(no documentation)_
- `public void Move(double x, double y)` - The pointer moved. Moving too far ends the watching.
- `public void Release()` - _(no documentation)_
- `public void Cancel()` - _(no documentation)_
- `public bool Tick(long timestampMs)` - Time passed. Returns true exactly once, at the moment the long press happens.
- `public bool ConsumeFired()` - Whether the last press was a long press. True once, then false until the next long press.

## MaskEditor (class)

`internal sealed class MaskEditor`

Source: `src/PressToShape.App/Workspace/MaskEditor.cs:19-162`

The commands on mask groups (see PressToShape.Core.Shapes.GroupShape.Mask) for the selection, and the changes of their settings. Each success is one history step. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing.

**Members**

- `public MaskEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null)` - _(no documentation)_
- `public bool CanMake { get; }` - Whether the selection can become a new mask group.
- `public bool CanAdd { get; }` - Whether the selection is one mask group and one or more shapes that can become its content.
- `public bool CanRemove { get; }` - Whether every selected shape is content that can be taken out of its mask group.
- `public bool CanChange { get; }` - Whether one mask group that is shown and not locked is selected.
- `public GroupShape? Selected { get; }` - The one selected mask group that is shown and not locked, or null.
- `public Task MakeAsync(MaskType type)` - Replaces the selected shapes with a mask group, whose mask is the topmost one, or with a clip group (PressToShape.Core.Masking.MaskType.Base), whose base is the bottommost one.
- `public Task AddAsync()` - Moves the selected shapes into the selected mask group.
- `public Task RemoveAsync()` - Moves the selected content out of its mask group. It stays selected.
- `public Task ReleaseAsync()` - Replaces the selected mask group with its content and its mask.
- `public bool Change(Func<MaskSettings, MaskSettings> change)` - Changes the settings of the selected mask group as one step.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.MaskPanelViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## MigrationResult (record)

`internal sealed record MigrationResult : IEquatable<MigrationResult>`

Source: `src/PressToShape.App/Workspace/RecoveryMigration.cs:19-19`

_(no documentation)_

**Members**

- `public MigrationResult(IReadOnlyList<UnreadableCopy> Unreadable, bool Failed)` - _(no documentation)_
- `public bool Failed { get; init; }` - Whether a readable copy could not be stored. It is kept and tried again at the next start.
- `public IReadOnlyList<UnreadableCopy> Unreadable { get; init; }` - The copies to show as drawings that can only be deleted.

## MirrorEditor (class)

`internal sealed class MirrorEditor`

Source: `src/PressToShape.App/Workspace/MirrorEditor.cs:18-171`

The commands on mirrors (see PressToShape.Core.Shapes.GroupShape.Mirror) for the selection, and the changes of their settings. Each success is one history step. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing.

**Members**

- `public MirrorEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null)` - _(no documentation)_
- `public bool CanMake { get; }` - Whether the selection can become the sources of a new mirror.
- `public bool CanAdd { get; }` - Whether the selection is one mirror and one or more shapes that can become its sources.
- `public bool CanRemove { get; }` - Whether every selected shape is a source that can be taken out of its mirror.
- `public bool CanChange { get; }` - Whether one mirror that is shown and not locked is selected.
- `public bool CanSwapSecond { get; }` - Whether the selected mirror has a second axis whose side can be swapped.
- `public GroupShape? Selected { get; }` - The one selected mirror that is shown and not locked, or null.
- `public Task MakeAsync()` - Replaces the selected shapes with a mirror.
- `public Task MakeCenteredAsync()` - Replaces the selected shapes with a mirror whose axis is in the middle of the artboard.
- `public Task AddAsync()` - Moves the selected shapes into the selected mirror.
- `public Task RemoveAsync()` - Moves the selected sources out of their mirrors. They stay selected.
- `public Task ExpandAsync()` - Replaces the selected mirror with a group of its result.
- `public Task ReleaseAsync()` - Replaces the selected mirror with its sources.
- `public void SwapSide(int axis)` - Keeps the other side of the first (0) or the second (1) axis.
- `public bool Change(Func<MirrorSettings, MirrorSettings> change)` - Changes the settings of the selected mirror as one step.
- `public MirrorSettings WithSides(GroupShape start, MirrorSettings changed)` - The new settings with the kept sides that follow from them. An axis that moves while nothing crosses it takes the larger side at its new place, so the side is chosen when a shape is first cut. A second axis that is switched on takes the larger side.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.MirrorPanelViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## MirrorHandle (record)

`internal readonly record MirrorHandle : IEquatable<MirrorHandle>`

Source: `src/PressToShape.App/Workspace/MirrorHandles.cs:22-22`

A handle of an axis, in document units.

**Members**

- `public MirrorHandle(int Axis, MirrorHandleType Type, double X, double Y)` - A handle of an axis, in document units.
- `public int Axis { get; init; }` - _(no documentation)_
- `public MirrorHandleType Type { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## MirrorHandleType (enum)

`internal enum MirrorHandleType`

Source: `src/PressToShape.App/Workspace/MirrorHandles.cs:12-19`

What a handle of a mirror axis does.

**Members**

- `public Move` - Moves the axis.
- `public Turn` - Turns the axis.

## MirrorHandles (class)

`internal static class MirrorHandles`

Source: `src/PressToShape.App/Workspace/MirrorHandles.cs:25-150`

The axes of a mirror on the canvas: where they are drawn, their handles and what a drag does. Pure.

**Members**

- `public double Overhang` - How far an axis runs beyond the mirror on the screen, in pixels. Its handles sit at its ends, clear of the resize handles.
- `public double TouchOverhang` - PressToShape.App.Workspace.MirrorHandles.Overhang in the touch layout: the rotate handle is PressToShape.App.Workspace.SelectionGeometry.RotateHandleDistance above the frame, so every axis handle stays a finger's grab area further out than it, at any angle of the axis.
- `public GroupShape? Current(Document document, IEnumerable<Guid> selectedIds, Guid? enteredGroupId)` - The mirror whose axes are shown: the one selected mirror, or the mirror that is entered. null without one.
- `public ((double X, double Y) From, (double X, double Y) To) Line(GroupShape mirror, int axis, double zoomPercent, HandleLayout layout = Desktop)` - The ends of an axis as it is drawn, in document units: it covers the box of the mirror and a margin.
- `public IEnumerable<MirrorHandle> Positions(GroupShape mirror, double zoomPercent, HandleLayout layout = Desktop)` - The handles of all axes.
- `public MirrorHandle? Hit(GroupShape mirror, double x, double y, double zoomPercent, double grabPixels, HandleLayout layout = Desktop)` - The handle within the grab area of the point, or null.
- `public MirrorSettings Move(MirrorSettings settings, int axis, double dx, double dy)` - The settings with the axis moved by the part of the distance that lies across it.
- `public MirrorSettings Turn(MirrorSettings settings, int axis, double x, double y, bool steps)` - The settings with the axis turned so that its turn handle points to the pointer. It snaps to multiples of 45 degrees when close, and with steps (Shift) it only takes multiples of 15.

## MirrorSnapping (class)

`internal static class MirrorSnapping`

Source: `src/PressToShape.App/Workspace/MirrorSnapping.cs:8-55`

Snapping to the axes of a mirror, so halves can be joined: an end only joins if it lies exactly on the axis.

**Members**

- `public (double X, double Y)? Point(MirrorSettings settings, double x, double y, double tolerance)` - The point on the axis (or on the crossing of both) if the point is within the tolerance of it, otherwise null.
- `public (double Dx, double Dy) Offset(MirrorSettings settings, IEnumerable<(double X, double Y)> points, double tolerance)` - The smallest move that puts one of the points on each axis that one of them is near. The axes are at right angles.

## Mixed<T> (record)

`internal readonly record Mixed<T> : IEquatable<Mixed<T>>`

Source: `src/PressToShape.App/Workspace/SelectionValues.cs:12-37`

A value that is the same for every selected shape, or marked as mixed when the shapes differ.

**Members**

- `public Mixed(T Value, bool IsMixed)` - A value that is the same for every selected shape, or marked as mixed when the shapes differ.
- `public bool IsMixed { get; init; }` - Whether the shapes have different values.
- `public T Value { get; init; }` - The shared value. For a mixed value it is the value of the first shape.
- `public Mixed<T> Of(IEnumerable<T> values)` - Combines the values of all shapes.

**Relationships**

- Injected into `PressToShape.App.Workspace.SelectionValues`

## ModifierState (class)

`internal sealed class ModifierState`

Source: `src/PressToShape.App/Workspace/ModifierState.cs:13-113`

What the on-screen Shift and Alt buttons say. A button is on while a finger rests on it. A short tap locks it until the next canvas action ends, or until it is tapped again.

Some tablets report a resting finger as lifted the moment the pen touches down. So a hold that ended just before an action began counts for that action.

**Members**

- `public ModifierState(TimeProvider? time = null)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after PressToShape.App.Workspace.ModifierState.IsShift or PressToShape.App.Workspace.ModifierState.IsAlt changed.
- `public bool IsShift { get; }` - _(no documentation)_
- `public bool IsAlt { get; }` - _(no documentation)_
- `public void Press(ModifierType type)` - A finger went down on the button. A second finger on the same button counts for nothing.
- `public void Release(ModifierType type)` - The finger went up.
- `public void Cancel(ModifierType type)` - The system took the finger away: the hold ends and nothing gets locked.
- `public void ActionStarted()` - An action on the canvas begins: a hold that ended just now is kept for it.
- `public void ActionCancelled()` - The action was dropped without an effect: a kept hold ends, and locks stay for the next one.
- `public void ActionEnded()` - An action on the canvas ended: locks are used up, and a button that is still held was used.
- `public void Clear()` - Turns everything off.

**Relationships**

- Injected into `PressToShape.App.Workspace.EditorState`

## ModifierType (enum)

`internal enum ModifierType`

Source: `src/PressToShape.App/Workspace/ModifierType.cs:4-8`

The keys that the on-screen buttons of the tablet stand in for.

**Members**

- `public Shift` - _(no documentation)_
- `public Alt` - _(no documentation)_

## NodeEditor (class)

`internal sealed class NodeEditor`

Source: `src/PressToShape.App/Workspace/NodeEditor.cs:17-258`

The edits of the selected nodes that need no mouse: change the type, make a segment straight or curved, delete, nudge and set the position. The properties, the keys and the Delete button of the tablet use it, and so does nothing else, so the rules exist once. A rectangle or an ellipse with selected nodes becomes a path in the same history step as the edit. Hidden and locked shapes are left alone. Every call that changes something is one history step.

**Members**

- `public NodeEditor(EditorState state)` - _(no documentation)_
- `public bool HasEditableNodes { get; }` - Whether at least one selected node can be edited.
- `public NodeRef? SingleNode { get; }` - The only selected node, or null when none or several nodes are selected.
- `public bool CanChangeSegment { get; }` - Whether exactly two neighboring nodes of one path are selected, so a segment can be made straight or curved.
- `public NodeType? TypeOfSelection { get; }` - The type of the selected nodes, or null when none are selected or their types differ.
- `public (double X, double Y)? PositionOfSingleNode { get; }` - The position of the only selected node on the screen (the rotation applied), or null without exactly one node.
- `public void SetType(NodeType type)` - Gives the selected nodes the type, and the handles that fit it (see PressToShape.Core.Shapes.PathNodeEditing.SetNodeType).
- `public bool CanMerge { get; }` - Whether the selected nodes can be merged (see PressToShape.Core.Shapes.PathMerge). Two objects are joined only if they share layer and group.
- `public void Merge(MergeTargetType target)` - Merges the selected nodes and selects the merged ones. Does nothing unless PressToShape.App.Workspace.NodeEditor.CanMerge.
- `public void StraightenSelectedSegment()` - Removes the handles of the segment between the two selected nodes. Does nothing unless PressToShape.App.Workspace.NodeEditor.CanChangeSegment.
- `public void CurveSelectedSegment()` - Gives the straight segment between the two selected nodes handles. Does nothing unless PressToShape.App.Workspace.NodeEditor.CanChangeSegment.
- `public void DeleteSelected()` - Removes the selected nodes, the neighbors connect. A path with fewer than two nodes left is deleted. The node selection is cleared afterwards, because the indices no longer fit.
- `public void Nudge(double dx, double dy)` - Moves the selected nodes by the distance on the screen, in document units. Repeated nudges of the same nodes become one history step, as long as nothing else changed the document in between.
- `public void SetPosition(double? x, double? y)` - Moves the only selected node to the position on the screen. A value that is null keeps that coordinate. Does nothing without exactly one node.
- `internal bool IsSame(PathShape a, PathShape b)` - _(no documentation)_
- `internal IReadOnlyList<NodeTarget> Targets()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## NodeHit (record)

`internal readonly record NodeHit : IEquatable<NodeHit>`

Source: `src/PressToShape.App/Workspace/NodeHit.cs:12-12`

What is under the pointer for the node tools. The default value is a miss.

**Members**

- `public NodeHit(NodeHitType Type, Guid ShapeId = default(Guid), int Index = -1, NodeHandleSide Side = In, double T = 0)` - What is under the pointer for the node tools. The default value is a miss.
- `public int Index { get; init; }` - The index of the node or handle, or of the segment (the node it starts at).
- `public Guid ShapeId { get; init; }` - The shape of the node, handle or segment.
- `public NodeHandleSide Side { get; init; }` - For a handle: which one.
- `public double T { get; init; }` - For a segment: the parameter of the point of the curve that is nearest to the pointer, strictly between 0 and 1.
- `public NodeHitType Type { get; init; }` - What was hit.

## NodeHitType (enum)

`internal enum NodeHitType`

Source: `src/PressToShape.App/Workspace/NodeHitType.cs:4-17`

What a PressToShape.App.Workspace.NodeHit found.

**Members**

- `public None` - Nothing.
- `public Node` - The anchor of a node.
- `public Handle` - The handle point of a selected node, or of a neighbor of one.
- `public Segment` - A segment, between its nodes.

## NodeHits (class)

`internal static class NodeHits`

Source: `src/PressToShape.App/Workspace/NodeHits.cs:10-142`

Finds the node, handle or segment under a position, for Direct Select and the Node tool. Pure: it works on the positions on the screen.

**Members**

- `public IReadOnlyCollection<(int Index, NodeHandleSide Side)> VisibleHandles(PathShape path, IReadOnlySet<int> selected)` - The handle points that are shown for the selected nodes of a path: both handles of each selected node, and the handle of each neighbor that belongs to the segment between the neighbor and the selected node (the out handle of the previous node, the in handle of the next one).
- `public NodeHit Find(IReadOnlyList<PathShape> paths, IReadOnlySet<NodeRef> selectedNodes, double x, double y, double tolerance, bool includeSegments, double? nodeTolerance = null)` - What the position hits. Handles that are shown come first, then nodes, then (if includeSegments) segments, so a handle on top of a node can still be grabbed. Within one kind the nearest one wins, on a tie the shape that is drawn later (above).

## NodeOverlayBuilder (class)

`internal static class NodeOverlayBuilder`

Source: `src/PressToShape.App/Workspace/NodeOverlayBuilder.cs:11-63`

Builds what the canvas shows for Direct Select and the Node tool. Pure: no Avalonia types.

**Members**

- `public ScreenNodeOverlay? Build(Document document, ImmutableArray<Guid> selectedShapeIds, IReadOnlySet<NodeRef> selectedNodes, Tool tool, double zoomPercent, double originX, double originY)` - The overlay for the node tools: every node of the selected shapes that can be edited (paths, and rectangles and ellipses with their four nodes), the selected ones marked. A handle is shown for a selected node, and for its neighbors the handle that belongs to the segment toward the selected node (see PressToShape.App.Workspace.NodeHits.VisibleHandles). Returns null for the other tools and when there is nothing to show. Hidden and locked shapes show nothing. A rotated shape is shown where it appears on the screen.

## NodeRef (record)

`internal readonly record NodeRef : IEquatable<NodeRef>`

Source: `src/PressToShape.App/Workspace/NodeRef.cs:8-8`

One node of a shape: the shape and the index of the node in it. Used for the selected nodes of the node tools.

**Members**

- `public NodeRef(Guid ShapeId, int Index)` - One node of a shape: the shape and the index of the node in it. Used for the selected nodes of the node tools.
- `public int Index { get; init; }` - The index of the node. A rectangle and an ellipse have the nodes 0 to 3.
- `public Guid ShapeId { get; init; }` - The id of the path, rectangle or ellipse.

## NodeTarget (record)

`internal sealed record NodeTarget : IEquatable<NodeTarget>`

Source: `src/PressToShape.App/Workspace/NodeTarget.cs:9-9`

A path with selected nodes: the editable path (a rectangle or ellipse already converted, not stored) and the indices of its selected nodes.

**Members**

- `public NodeTarget(PathShape Path, IReadOnlyList<int> Indices)` - A path with selected nodes: the editable path (a rectangle or ellipse already converted, not stored) and the indices of its selected nodes.
- `public IReadOnlyList<int> Indices { get; init; }` - The selected nodes, sorted, each one existing.
- `public PathShape Path { get; init; }` - The path before its rotation is applied, in the frame of PressToShape.Core.Shapes.PathNodeEditing.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.PathShape`

## ObjectEditor (class)

`internal sealed class ObjectEditor`

Source: `src/PressToShape.App/Workspace/ObjectEditor.cs:15-177`

Edits of the structure of the drawing: group and ungroup, arrange, lock and hide single objects, and names. Each change of the document is one history step. A command that would change nothing records no step, and its Can... property is false.

**Members**

- `public ObjectEditor(EditorState state, Func<Guid>? idSource = null)` - _(no documentation)_
- `public bool CanGroup { get; }` - Whether at least two shapes with the same layer and the same group are selected.
- `public bool CanUngroup { get; }` - Whether a group is selected. A live shape is not ungrouped: Release is its command.
- `public bool CanHideSelection { get; }` - Whether the selection has something to hide.
- `public bool CanLockSelection { get; }` - Whether the selection has something to lock.
- `public bool CanShowAll { get; }` - Whether any shape or group of the document, nested ones included, is hidden.
- `public bool CanUnlockAll { get; }` - Whether any shape or group of the document, nested ones included, is locked.
- `public bool CanArrange(ArrangeType type)` - Whether arranging the selection changes the order of anything.
- `public bool CanMoveAbove(Guid id, Guid targetId)` - Whether the shape can be moved directly above the target: both exist, are different and have the same layer and group.
- `public void Group()` - Replaces the selected shapes by a new group, which becomes the selection. Does nothing if PressToShape.App.Workspace.ObjectEditor.CanGroup is false.
- `public void Ungroup()` - Replaces the selected groups by their shapes, which become the selection together with the other selected shapes.
- `public void Arrange(ArrangeType type)` - Moves the selected shapes in the stacking order of their layer or group. The selection stays.
- `public void MoveAbove(Guid id, Guid targetId)` - Puts a shape directly above another one that has the same layer and group, as one step. Does nothing if that is not possible.
- `public void LockSelection()` - Locks the selected shapes. They leave the selection, because locked shapes cannot be selected.
- `public void HideSelection()` - Hides the selected shapes. They leave the selection, because hidden shapes cannot be selected.
- `public void SetLocked(IEnumerable<Guid> ids, bool locked)` - Locks or unlocks the shapes with these ids, as one step. Unknown ids are ignored.
- `public void SetHidden(IEnumerable<Guid> ids, bool hidden)` - Hides or shows the shapes with these ids, as one step. Unknown ids are ignored.
- `public void ShowAll()` - Shows every shape and group of the document, nested ones included, as one step.
- `public void UnlockAll()` - Unlocks every shape and group of the document, nested ones included, as one step.
- `public void Rename(Guid id, string name)` - Gives a shape or group a name, as one step. An empty or blank name removes the name. Does nothing for an unknown id.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.Tests.LayersViewModelTests.Fixture`
- Injected into `PressToShape.App.Tests.LiveShapeLayersTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.LayersViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## PaintSlot (enum)

`internal enum PaintSlot`

Source: `src/PressToShape.App/Workspace/EditorState.Gradient.cs:8-12`

The paint of a shape that the gradient controls and the Gradient tool work on.

**Members**

- `public Fill` - _(no documentation)_
- `public Stroke` - _(no documentation)_

## PaletteEntry (record)

`internal sealed record PaletteEntry : IEquatable<PaletteEntry>`

Source: `src/PressToShape.App/Workspace/PaletteLibrary.cs:13-13`

A palette the library offers. The built-in one cannot be renamed, edited or deleted.

**Members**

- `public PaletteEntry(string Name, ImmutableArray<Color> Colors, bool IsBuiltIn = false)` - A palette the library offers. The built-in one cannot be renamed, edited or deleted.
- `public ImmutableArray<Color> Colors { get; init; }` - _(no documentation)_
- `public bool IsBuiltIn { get; init; }` - _(no documentation)_
- `public string Name { get; init; }` - _(no documentation)_

## PaletteFileService (class)

`internal sealed class PaletteFileService`

Source: `src/PressToShape.App/Workspace/PaletteFileService.cs:12-172`

Imports a palette file into the swatches of the drawing and exports the swatches to a file.

**Members**

- `public PaletteFileService(EditorState state, IFileStore files, IFileDialogs dialogs, IMessageDialogs messages, ILocalizer localizer, Func<string> suggestedName, Action? finishEditing = null)` - _(no documentation)_
- `public Task ImportAsync()` - Lets the user pick a palette file and puts its colors into the swatches, as one undo step.
- `public Task ExportAsync()` - Lets the user choose a file and writes the swatches to it. The drawing does not change.
- `public string ReasonOf(ILocalizer localizer, PaletteReadResult result)` - The translated reason why a palette file was refused.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IFileDialogs`
- Depends on (constructor) `PressToShape.App.Services.IFileStore`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## PaletteLibrary (class)

`internal sealed class PaletteLibrary`

Source: `src/PressToShape.App/Workspace/PaletteLibrary.cs:19-191`

The stored palettes and the rules for changing them. It is read from the store when it is made, and changes reach the store only with PressToShape.App.Workspace.PaletteLibrary.Save. So make one for each use; a copy that is dropped changes nothing. Names are compared without regard to case.

**Members**

- `public PaletteLibrary(IPaletteStore? store, ILocalizer localizer)` - _(no documentation)_
- `public Document ForNewDrawing(Document document, IPaletteStore? store, ILocalizer localizer)` - A new drawing with the default palette in its swatches.
- `public bool HasChanges { get; private set; }` - Whether something was changed since the library was read or saved.
- `public PaletteEntry BuiltIn { get; }` - _(no documentation)_
- `public IReadOnlyList<PaletteEntry> All { get; }` - All palettes, the built-in one first.
- `public PaletteEntry Default { get; }` - The palette of new drawings.
- `public PaletteEntry? Find(string name)` - _(no documentation)_
- `public string CleanName(string? name)` - The name as it would be stored: trimmed and not too long. Empty if nothing is left.
- `public string FreeName(string wanted)` - wanted if no palette has it, otherwise with the next free number.
- `public bool Add(string name, IEnumerable<Color> colors)` - Adds a palette. Returns false if the name is empty or taken.
- `public bool SetColors(string name, IEnumerable<Color> colors)` - Gives a stored palette other colors. Returns false for the built-in one and for an unknown name.
- `public bool Rename(string name, string newName)` - Returns false if the palette cannot be renamed, the new name is empty, or another palette has it.
- `public bool Delete(string name)` - Deletes a stored palette. If it was the default, the built-in one is the default again.
- `public string? Duplicate(string name)` - Adds a copy of a palette and returns its name, or null for an unknown name.
- `public bool SetDefault(string name)` - _(no documentation)_
- `public void Save()` - Writes the changes to the store. Does nothing without changes, so a damaged file stays until the user changes something.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Settings.IPaletteStore`

## PanelPreferences (class)

`internal sealed class PanelPreferences`

Source: `src/PressToShape.App/Workspace/PanelPreferences.cs:12-77`

Whether the Properties panel of the desktop layout is shown and how wide the user wants it, kept in the settings file. The stored values are untrusted: a missing or damaged value gives the default and a width outside the limits gives the nearest limit, without touching the file. Every real change is saved at once and raises PressToShape.App.Workspace.PanelPreferences.Changed.

**Members**

- `public double DefaultWidth` - The width of a new installation.
- `public PanelPreferences(ISettingsStore store)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after a value changed.
- `public bool ShowProperties { get; set; }` - Whether the Properties panel is shown.
- `public double PropertiesWidth { get; set; }` - The width the user wants, within the panel limits. A narrow window may show the panel narrower. A value that is not a number is ignored.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`

## PanelWidths (class)

`internal static class PanelWidths`

Source: `src/PressToShape.App/Workspace/PanelWidths.cs:9-48`

How wide the two side panels of the desktop layout are shown. The canvas keeps at least PressToShape.App.Workspace.PanelWidths.MinimumCanvas: the missing space is taken from both panels equally, but neither goes below PressToShape.App.Workspace.PanelWidths.Minimum. When even that is not enough, the canvas takes what is left.

**Members**

- `public double Minimum` - The narrowest a side panel can be.
- `public double Maximum` - The widest a side panel can be.
- `public double DefaultInspector` - The width of the right panel until the user moves its splitter.
- `public double MinimumCanvas` - The width the canvas keeps while the panels can still give way.
- `public (double Left, double Right) Fit(double available, double leftWanted, double rightWanted, bool showLeft)` - _(no documentation)_

## PathCommand (record)

`internal readonly record PathCommand : IEquatable<PathCommand>`

Source: `src/PressToShape.App/Workspace/PathCommand.cs:11-18`

One step of the outline of a path in screen pixels. PressToShape.App.Workspace.PathCommandType.Move and PressToShape.App.Workspace.PathCommandType.Line use only the end point, PressToShape.App.Workspace.PathCommandType.Close none.

**Members**

- `public PathCommand(PathCommandType Type, double X = 0, double Y = 0, double Control1X = 0, double Control1Y = 0, double Control2X = 0, double Control2Y = 0)` - One step of the outline of a path in screen pixels. PressToShape.App.Workspace.PathCommandType.Move and PressToShape.App.Workspace.PathCommandType.Line use only the end point, PressToShape.App.Workspace.PathCommandType.Close none.
- `public PathCommandType Type { get; init; }` - What the step does.
- `public double X { get; init; }` - End point x.
- `public double Y { get; init; }` - End point y.
- `public double Control1X { get; init; }` - First handle point x, for a curve.
- `public double Control1Y { get; init; }` - First handle point y, for a curve.
- `public double Control2X { get; init; }` - Second handle point x, for a curve.
- `public double Control2Y { get; init; }` - Second handle point y, for a curve.

## PathCommandType (enum)

`internal enum PathCommandType`

Source: `src/PressToShape.App/Workspace/PathCommandType.cs:4-17`

What a PressToShape.App.Workspace.PathCommand does.

**Members**

- `public Move` - Starts the outline at a point.
- `public Line` - A straight line to a point.
- `public Cubic` - A cubic bezier curve to a point, with two handle points.
- `public Close` - Ends a closed outline.

## PathEditor (class)

`internal sealed class PathEditor`

Source: `src/PressToShape.App/Workspace/PathEditor.cs:19-249`

The path operations on the selection: the boolean operations, Combine and Break Apart. Each success is one history step and the new shapes become the selection. A result that is empty or an operation that fails changes nothing and tells the user why. A command that cannot run has its Can... property false.

**Members**

- `public PathEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null, int backgroundNodeLimit = 70000, Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null, ITextOutliner? textOutliner = null)` - _(no documentation)_
- `public EventHandler? BusyChanged` - Raised when PressToShape.App.Workspace.PathEditor.IsBusy changes.
- `public bool IsBusy { get; }` - Whether a boolean operation is running off the UI thread. While it is, the path commands cannot run, and neither can undo, redo and the other edits that wait for a drag to end (the editor state counts it as a drag in progress).
- `public bool CanBoolean { get; }` - Whether at least two rectangles, ellipses or closed paths that are shown and not locked are selected, and nothing else. False while busy or while a drag is going on.
- `public bool CanCombine { get; }` - Whether at least two rectangles, ellipses or paths (open ones too) that are shown and not locked are selected, and nothing else.
- `public bool CanBreakApart { get; }` - Whether a path with several sub-paths that is shown and not locked is selected.
- `public bool CanConvert { get; }` - Whether a rectangle, an ellipse or a text is selected, also inside a selected group, that is shown and not locked. False while busy or while a drag is going on.
- `public bool CanConvertText { get; }` - Whether a text is selected, also inside a selected group, that is shown, not locked and not empty. False while busy or while a drag is going on, and without an outliner. Whether the font gives outlines is only found out when the text is converted, because asking for the outlines of every selected text each time the selection changes would be slow.
- `public bool CanStrokeToPath { get; }` - Whether a rectangle, ellipse or path with a drawn stroke is selected, also inside a selected group, that is shown and not locked. False while busy or while a drag is going on.
- `public Task StrokeToPathAsync()` - Turns the strokes of the selection into filled paths, as one step, and selects the results.
- `public void ConvertTextToPath()` - Converts the selected texts to paths, as one step. The selection stays.
- `public bool CanReverse { get; }` - Whether a path is selected, also inside a selected group, that is shown and not locked. False while busy or while a drag is going on.
- `public void ConvertToPath()` - Converts the selected rectangles, ellipses and texts to paths, as one step. The selection stays.
- `public void ReverseDirection()` - Reverses the direction of the selected paths, as one step. The selection stays.
- `public Task BooleanAsync(PathOperationType type)` - Combines the selected shapes with the operation into one path, as one step.
- `public Task CombineAsync()` - Joins the selected shapes into one compound path, as one step.
- `public Task BreakApartAsync()` - Splits every selected compound path into one path for each sub-path, as one step.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextOutliner`
- Injected into `PressToShape.App.ViewModels.Editor.StatusBarViewModel`

## PathOutline (class)

`internal static class PathOutline`

Source: `src/PressToShape.App/Workspace/PathOutline.cs:7-63`

Turns a PressToShape.App.Workspace.ScreenPath into drawing steps, so the canvas control only replays them and the rules are tested without a UI.

**Members**

- `public IReadOnlyList<PathCommand> Commands(ScreenPath path, double originX, double originY)` - The steps that draw the path, moved by the origin (the top left corner of the shape's box on the screen). Every sub-path starts with a PressToShape.App.Workspace.PathCommandType.Move. A segment without handles is a line. A closed sub-path ends with the segment from the last node back to the first (a line or a curve) and a PressToShape.App.Workspace.PathCommandType.Close. An open sub-path has no close step.

## PathPointTarget (record)

`internal readonly record PathPointTarget : IEquatable<PathPointTarget>`

Source: `src/PressToShape.App/Workspace/PathPointTargets.cs:22-22`

A point on the screen of the drawing that a Pen point or a node can snap to, in document units.

**Members**

- `public PathPointTarget(double X, double Y, PathPointType Type)` - A point on the screen of the drawing that a Pen point or a node can snap to, in document units.
- `public PathPointType Type { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## PathPointTargets (class)

`internal sealed class PathPointTargets`

Source: `src/PressToShape.App/Workspace/PathPointTargets.cs:30-259`

The segment middles and the crossings of segments of the visible paths that are not excluded, for the Pen and the node tools. Only segments near a center (within PressToShape.App.Workspace.PathPointTargets.Radius of it, in document units) are used, so the work stays small on a big drawing: the caller builds the targets again when the pointer has moved far from the center. The rotation of a path is applied. Crossings are found among the near segments, also between segments of the same path; the place where two neighbouring segments meet is a node, not a crossing. Pure code.

**Members**

- `public PathPointTargets Empty { get; }` - No targets.
- `public double CenterX { get; }` - The x of the center the targets were built for.
- `public double CenterY { get; }` - The y of the center the targets were built for.
- `public double Radius { get; }` - How far from the center segments were used.
- `public IReadOnlyList<PathPointTarget> Points { get; }` - The targets.
- `public PathPointTargets Build(Document document, IReadOnlySet<Guid> excludedIds, double centerX, double centerY, double radius)` - Builds the targets of the segments within the radius of the center.
- `public PathPointTarget? Nearest(double x, double y, double tolerance)` - The target that is within the tolerance (inclusive) of the point on both axes and nearest to it, or null. A segment middle wins over a crossing at the same distance. Nothing for a point or tolerance that is not finite.

## PathPointType (enum)

`internal enum PathPointType`

Source: `src/PressToShape.App/Workspace/PathPointTargets.cs:12-19`

What a path point target is.

**Members**

- `public SegmentMiddle` - The middle of a segment (the point of a curve at half of its parameter).
- `public Crossing` - The point where two segments cross.

## PenDrawing (class)

`internal sealed class PenDrawing`

Source: `src/PressToShape.App/Workspace/PenDrawing.cs:14-166`

The state of a path that the Pen is drawing: the nodes so far and the gesture in progress. It knows nothing about the document, the zoom or the pointer device, so it is tested alone. Distances are in document units, the caller converts them from screen pixels. A press adds a corner node, a drag after it pulls out the handles (a symmetric node), a press on the first node closes the path and a press on the last node finishes it.

**Members**

- `public bool IsDrawing { get; }` - Whether the path has at least one node.
- `public bool IsPressing { get; }` - Whether the button is down after a press that added a node.
- `public IReadOnlyList<DocumentNode> Nodes { get; }` - The nodes so far, in document coordinates.
- `public PathShape? PreviewShape { get; }` - The path as it would be if it ended at the pointer: the nodes so far plus a corner node at the last known pointer position, which gives a line, or a curve if the last node has an out handle. While the button is down the pointer is dragging a handle, so only the nodes are shown. null while there are fewer than two nodes to show.
- `public PenOverlay? Overlay { get; }` - What to show over the unfinished path, or null when nothing is drawn.
- `public void Begin(IReadOnlyList<DocumentNode> existing)` - Starts from the nodes of an existing open path, to continue it. The last node is the one the new nodes follow.
- `public PenPressResult Press(double x, double y, double lastNodeDistance, double closeDistance, double? nodeX = null, double? nodeY = null)` - The button went down at this position. A press within lastNodeDistance of the last node means finish (a double click or double tap). A press within closeDistance of the first node of a path with at least three nodes means close. Otherwise a corner node is added, at the pointer or, for a snapped press, at (nodeX, nodeY). Finish and close always use the pointer position, so snapping never prevents them.
- `public void Drag(double x, double y, double threshold)` - The pointer moved with the button down. Once it is farther than threshold from the node that was just added, the node becomes symmetric: the out handle follows the pointer and the in handle is the mirror image on the other side. A shorter drag leaves a corner. Does nothing when no press added a node.
- `public void AbortPress()` - Takes back the node that the press in progress added, for a press that turns out to be a mistake. Does nothing when no press is in progress.
- `public void Release()` - The button went up. The node that was added keeps the handles the drag gave it.
- `public void Hover(double x, double y, double closeDistance)` - The pointer moved without a button. Remembers the position for the preview and checks whether a click would close the path.
- `public PathShape? Finish(bool close)` - Ends the drawing and returns the path with the nodes so far, or null if there are fewer than two. The state is empty afterwards in both cases.
- `public void Discard()` - Drops everything that was drawn.

## PenOverlay (record)

`internal sealed record PenOverlay : IEquatable<PenOverlay>`

Source: `src/PressToShape.App/Workspace/PenOverlay.cs:9-9`

What the canvas shows on top of an unfinished path: its nodes with their handles, in document coordinates.

**Members**

- `public PenOverlay(IReadOnlyList<DocumentNode> Nodes, bool HighlightFirst)` - What the canvas shows on top of an unfinished path: its nodes with their handles, in document coordinates.
- `public bool HighlightFirst { get; init; }` - Whether the first node is highlighted because a click would close the path.
- `public IReadOnlyList<DocumentNode> Nodes { get; init; }` - The nodes drawn so far, in order.

## PenPreferences (class)

`internal sealed class PenPreferences`

Source: `src/PressToShape.App/Workspace/PenPreferences.cs:11-71`

The switch "Draw with the pen only", kept in the settings file. A missing or damaged value means it was never decided: it is off, and the app asks at the first pen touch.

**Members**

- `public PenPreferences(ISettingsStore store)` - _(no documentation)_
- `public PenPreferences InMemory()` - Preferences that are kept only in memory, for a state that has no settings file.
- `public EventHandler? Changed` - Raised after the switch changed.
- `public bool PenOnly { get; set; }` - Whether fingers leave the drawing alone. Setting the value that already shows decides nothing.
- `public bool IsDecided { get; }` - Whether the user ever chose, by the question or by a switch.
- `public void Decide(bool penOnly)` - Stores a choice, also when it is the value that already shows, as the answer "No" is.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Editor.PenQuestion`
- Injected into `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Injected into `PressToShape.App.Workspace.EditorState`

## PenPressResult (enum)

`internal enum PenPressResult`

Source: `src/PressToShape.App/Workspace/PenPressResult.cs:4-14`

What a press with the Pen did to the unfinished path.

**Members**

- `public AddedNode` - A node was added. A drag that follows turns it into a smooth point.
- `public ClosedPath` - The press hit the first node of a path with at least three nodes: the path is to be finished as closed.
- `public FinishedPath` - The press landed on the last node (a double click or double tap): the path is to be finished as open.

## PictureDrawing (class)

`internal static class PictureDrawing`

Source: `src/PressToShape.App/Workspace/PictureDrawing.cs:10-24`

A new drawing that starts from pictures.

**Members**

- `public Document Create(string layerName, IReadOnlyList<PictureData> pictures)` - A drawing with the artboard in the size of the first picture, holding all of them as images.

## PictureSource (record)

`internal sealed record PictureSource : IEquatable<PictureSource>`

Source: `src/PressToShape.App/Workspace/ImageImport.cs:19-19`

A picture that is about to be imported: the name the user knows it by, and how to get its content.

**Members**

- `public PictureSource(string Name, Func<Task<byte[]>> Read)` - A picture that is about to be imported: the name the user knows it by, and how to get its content.
- `public string Name { get; init; }` - _(no documentation)_
- `public Func<Task<byte[]>> Read { get; init; }` - _(no documentation)_

## Placement (record)

`internal sealed record Placement : IEquatable<Placement>`

Source: `src/PressToShape.App/Workspace/Placement.cs:18-22`

A picture that floats over a sketch layer until it is placed. The document is not changed while it floats, so saving keeps every pixel.

**Members**

- `public Placement(Guid LayerId, SketchRaster Original, SketchRaster Rest, FloatingSketch Floating, FloatingSketch Start, HistoryStepType Step)` - A picture that floats over a sketch layer until it is placed. The document is not changed while it floats, so saving keeps every pixel.
- `public FloatingSketch Floating { get; init; }` - Where the picture floats now.
- `public Guid LayerId { get; init; }` - The sketch layer it goes into.
- `public SketchRaster Original { get; init; }` - The pixels of the layer in the document.
- `public SketchRaster Rest { get; init; }` - The pixels without the floating ones.
- `public FloatingSketch Start { get; init; }` - Where it was when it started to float. Placing it there changes nothing, if it was cut from the layer.
- `public HistoryStepType Step { get; init; }` - The history step of placing it.
- `public ImageShape? Reference { get; init; }` - The reference picture that is placed, instead of pixels. The floating picture only carries its box then.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.FloatingSketch`
- Depends on (constructor) `PressToShape.Core.Sketching.SketchRaster`

## PresetGroup (record)

`internal sealed record PresetGroup : IEquatable<PresetGroup>`

Source: `src/PressToShape.App/Workspace/DocumentPresets.cs:10-10`

A titled group of presets. The name is the English text, translated when it is shown.

**Members**

- `public PresetGroup(string Name, IReadOnlyList<DocumentPreset> Presets)` - A titled group of presets. The name is the English text, translated when it is shown.
- `public string Name { get; init; }` - _(no documentation)_
- `public IReadOnlyList<DocumentPreset> Presets { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.ViewModels.Editor.NewDocumentPresetGroupViewModel`

## ProjectFileReasons (class)

`internal static class ProjectFileReasons`

Source: `src/PressToShape.App/Workspace/ProjectFileReasons.cs:7-18`

Why a project file cannot be opened, in the words of the user.

**Members**

- `public string Of(ILocalizer localizer, ProjectFileError? error)` - _(no documentation)_

## PropertiesSection (enum)

`internal enum PropertiesSection`

Source: `src/PressToShape.App/Workspace/PropertiesSection.cs:6-39`

The sections of the Properties tab. Combined as flags to say which ones a tool shows.

**Members**

- `public None` - _(no documentation)_
- `public Transform` - _(no documentation)_
- `public Appearance` - _(no documentation)_
- `public Path` - _(no documentation)_
- `public Align` - _(no documentation)_
- `public QuickActions` - _(no documentation)_
- `public Node` - The nodes of the selected paths: position of a node and, for the Node tool, the type and segment buttons.
- `public Corners` - The corner radii of the one selected rectangle. Shown by the tools that show the radius handles.
- `public PathOperations` - The boolean operations and Combine as icon buttons. Shown by the tools that select several objects, and only while two or more are selected.
- `public Text` - The font, size, style, alignment and spacing of texts. Shown by the Text tool, and by the selection tools while a text is selected.
- `public Brush` - The mode, width, smoothing and switches of the Brush.
- `public Sketch` - The color and size of the sketch tools.
- `public Eraser` - The size of the eraser.
- `public Knife` - The gap of the knife.

## PropertiesSections (class)

`internal static class PropertiesSections`

Source: `src/PressToShape.App/Workspace/PropertiesSections.cs:6-34`

Which sections of the Properties tab are relevant for a tool.

**Members**

- `public PropertiesSection For(Tool tool)` - The sections to show for tool. A rule and not a table. The throwing arm only covers values outside the enum (the compiler asks for it). A test covers every PressToShape.App.Workspace.Tool value, so a new tool fails there until it is placed here.

## Proximity (class)

`internal static class Proximity`

Source: `src/PressToShape.App/Workspace/Proximity.cs:6-15`

Whether a point is close to a rectangle.

**Members**

- `public bool IsWithin(double x, double y, double left, double top, double width, double height, double distance)` - Whether the point is inside the rectangle or at most distance away from its edge.

## RadiusHandles (class)

`internal static class RadiusHandles`

Source: `src/PressToShape.App/Workspace/RadiusHandles.cs:13-166`

Where the four radius handles of a rectangle are and which radius a pointer position means. Pure functions, document units, like PressToShape.App.Workspace.SelectionGeometry. A handle sits inside the rectangle on the diagonal of its corner: it is the same distance (the inset) from both sides of the corner. The inset runs from PressToShape.App.Workspace.RadiusHandles.MinInset screen pixels at radius 0 to half of the shorter side at the largest radius, in a straight line, so a handle never jumps when it is pressed and never lies on the corner resize handle.

**Members**

- `public double MinInset` - The inset of a handle at radius 0, in screen pixels.
- `public double MinSide` - The handles are only shown when the shorter side of the rectangle is at least this long on the screen, in screen pixels.
- `public double TouchMinSide` - PressToShape.App.Workspace.RadiusHandles.MinSide in the touch layout.
- `public double TouchCenterClearance` - How close to the middle a handle is drawn in the touch layout, on each axis, in screen pixels: with PressToShape.App.Workspace.RadiusHandles.TouchGrabSize this leaves the middle free, so the rectangle can be moved by it.
- `public double GrabSize` - The size of the area that grabs a handle with a mouse or a pen, in screen pixels.
- `public double TouchGrabSize` - The size of the area that grabs a handle with a finger, in screen pixels. Smaller than the grab area of a resize handle, so the corner handle stays reachable.
- `public bool IsShown(RectangleShape rectangle, double zoomPercent, HandleLayout layout = Desktop)` - Whether the handles are shown for the rectangle at this zoom: its shorter side is at least PressToShape.App.Workspace.RadiusHandles.MinSide on the screen (PressToShape.App.Workspace.RadiusHandles.TouchMinSide in the touch layout).
- `public (double X, double Y) Position(RectangleShape rectangle, Corner corner, double zoomPercent, HandleLayout layout = Desktop)` - The center of the handle of a corner in document units, with the rotation of the rectangle applied.
- `public Corner? Hit(RectangleShape rectangle, double x, double y, double zoomPercent, double grabSize = 14, HandleLayout layout = Desktop)` - The corner whose handle grab area contains the document point, or null. The closest handle wins, then the order top left, top right, bottom right, bottom left.
- `public double GrabOffset(RectangleShape rectangle, Corner corner, double x, double y, double zoomPercent)` - How far the center of the handle is from the pointer along the diagonal, in document units of inset. The pointer may be a few pixels off the handle's center when it presses: pass this to PressToShape.App.Workspace.RadiusHandles.RadiusAt so the handle does not jump.
- `public double RadiusAt(RectangleShape rectangle, Corner corner, double x, double y, double zoomPercent, double grabOffset)` - The radius a pointer position means for a corner: from 0 to half of the shorter side. Drag with the same grabOffset (from PressToShape.App.Workspace.RadiusHandles.GrabOffset at the press) for the whole drag.

## RecentColors (class)

`internal sealed class RecentColors`

Source: `src/PressToShape.App/Workspace/RecentColors.cs:10-30`

The colors the user picked lately, most recent first. Each color appears once and the list keeps at most PressToShape.App.Workspace.RecentColors.MaxCount colors. It lives as long as the app runs and is not saved.

**Members**

- `public int MaxCount` - The most colors the list keeps.
- `public IReadOnlyList<Color> Items { get; }` - The colors, most recent first.
- `public void Add(Color color)` - Puts the color first. If the list already has it, it moves to the front. The oldest color drops out when the list is full.

## RecentFiles (class)

`internal sealed class RecentFiles`

Source: `src/PressToShape.App/Workspace/RecentFiles.cs:15-99`

The list of recently used files, most recent first, kept in the settings file. It holds each path once and at most PressToShape.App.Workspace.RecentFiles.MaxCount paths. The stored value is untrusted: anything that is not a list of paths is ignored. A list that does not persist lives in memory only: it starts empty and is never written, because the paths of a platform whose file references do not survive a restart are of no use later, but they are of use while the app runs.

**Members**

- `public int MaxCount` - The most paths the list keeps.
- `public RecentFiles(ISettingsStore store, bool persist = true)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after the list changed.
- `public IReadOnlyList<string> Paths { get; }` - The paths, most recent first.
- `public void Add(string path)` - Puts a path at the top. An existing entry for the same path moves up. Blank paths are ignored.
- `public void Remove(string path)` - Removes a path. Does nothing if it is not in the list.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.NewDocumentViewModel`
- Injected into `PressToShape.App.Workspace.DocumentFileService`

## RecoveryContent (record)

`internal sealed record RecoveryContent : IEquatable<RecoveryContent>`

Source: `src/PressToShape.App/Workspace/RecoveryFile.cs:19-19`

A parsed recovery copy. A copy without a document is unreadable; its header may still be there.

**Members**

- `public RecoveryContent(RecoveryHeader? Header, Document? Document)` - A parsed recovery copy. A copy without a document is unreadable; its header may still be there.
- `public Document? Document { get; init; }` - _(no documentation)_
- `public RecoveryHeader? Header { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.RecoveryHeader`
- Depends on (constructor) `PressToShape.Core.Documents.Document`
- Injected into `PressToShape.App.ViewModels.Editor.RecoveryCandidate`

## RecoveryFile (class)

`internal static class RecoveryFile`

Source: `src/PressToShape.App/Workspace/RecoveryFile.cs:24-90`

The format of a recovery copy: one line of JSON with the header, a newline, then the bytes of a project file. The content is untrusted.

**Members**

- `public long MaxBytes` - The largest copy that is read.
- `public byte[] Write(Document document, RecoveryHeader header)` - Writes a copy. A reference to a picked file is left out, because it does not survive a restart; its name is kept.
- `public RecoveryContent Read(byte[] bytes)` - Reads a copy. Never throws for bad content.

## RecoveryHeader (record)

`internal sealed record RecoveryHeader : IEquatable<RecoveryHeader>`

Source: `src/PressToShape.App/Workspace/RecoveryFile.cs:16-16`

What a recovery copy says about its drawing.

**Members**

- `public RecoveryHeader(DateTimeOffset WrittenAt, string? Path = null, string? Name = null, string? FileHash = null)` - What a recovery copy says about its drawing.
- `public string? FileHash { get; init; }` - The SHA-256 of the document's file as it was last read or written, or null.
- `public string? Name { get; init; }` - The name of the document's file, or null for an untitled drawing.
- `public string? Path { get; init; }` - The document's file, or null when it has none that can be used again.
- `public DateTimeOffset WrittenAt { get; init; }` - When the copy was written.

**Relationships**

- Injected into `PressToShape.App.Workspace.RecoveryContent`

## RecoveryMigration (class)

`internal static class RecoveryMigration`

Source: `src/PressToShape.App/Workspace/RecoveryMigration.cs:22-92`

Turns the recovery copies of earlier versions into drawings of the library. A copy is only removed once its drawing is stored.

**Members**

- `public MigrationResult Run(IRecoveryStore store, IDrawingLibrary library, ILocalizer localizer)` - _(no documentation)_

## ResumeHooks (record)

`internal sealed record ResumeHooks : IEquatable<ResumeHooks>`

Source: `src/PressToShape.App/Workspace/ResumeState.cs:34-34`

How the shell and the platform hand the PressToShape.App.Workspace.ResumeState text to each other.

**Members**

- `public ResumeHooks(Func<string?> Take, Action<Func<string?>> OnCapture)` - How the shell and the platform hand the PressToShape.App.Workspace.ResumeState text to each other.
- `public Action<Func<string?>> OnCapture { get; init; }` - Receives the call that gives the text to keep.
- `public Func<string?> Take { get; init; }` - Gives the text the platform kept, once, or null.

## ResumeState (record)

`internal sealed record ResumeState : IEquatable<ResumeState>`

Source: `src/PressToShape.App/Workspace/ResumeState.cs:10-29`

Where the user was when the system may end the app: the open drawing and the view on it. The platform keeps it as a short text and gives it back only when it ended the app itself. The text is untrusted.

**Members**

- `public ResumeState(Guid Id, double Zoom, double PanX, double PanY)` - Where the user was when the system may end the app: the open drawing and the view on it. The platform keeps it as a short text and gives it back only when it ended the app itself. The text is untrusted.
- `public Guid Id { get; init; }` - _(no documentation)_
- `public double PanX { get; init; }` - _(no documentation)_
- `public double PanY { get; init; }` - _(no documentation)_
- `public double Zoom { get; init; }` - _(no documentation)_
- `public string Write()` - _(no documentation)_
- `public ResumeState? Read(string? text)` - Returns null for a missing or damaged text.

## RingGeometry (class)

`internal static class RingGeometry`

Source: `src/PressToShape.App/Workspace/RingGeometry.cs:11-84`

The wedge math of the ring menu, on plain numbers in screen pixels. The ring is cut into count equal wedges. Wedge 0 is centered at the top and the others follow clockwise. Angles are in degrees, measured clockwise from the top. Points are given relative to the center of the ring, with y pointing down. Non-finite input never produces a hit.

**Members**

- `public (double Start, double Sweep) WedgeAngles(int index, int count)` - The start angle and the size of a wedge. The start may be negative (wedge 0 starts left of the top).
- `public RingHit HitTest(double dx, double dy, int count, double innerRadius, double outerRadius)` - What the point hits. Closer than innerRadius is the center, farther than outerRadius is outside, and both radii themselves belong to the wedges. A point exactly on the line between two wedges belongs to the next one clockwise.
- `public (double X, double Y) SlotCenter(int index, int count, double innerRadius, double outerRadius)` - The middle of a wedge, between the two radii, as an offset from the center of the ring. This is where the icon goes.
- `public (double X, double Y) ClampCenter(double x, double y, double outerRadius, double width, double height)` - Moves the center so the whole ring stays inside an area of the given size. An area smaller than the ring gets the ring centered in it, so no side is favored.

## RingHit (record)

`internal readonly record RingHit : IEquatable<RingHit>`

Source: `src/PressToShape.App/Workspace/RingHit.cs:4-19`

What a point of the ring menu hits: one wedge (by index), the center disc, or nothing of the ring.

**Members**

- `public RingHit(int Index)` - What a point of the ring menu hits: one wedge (by index), the center disc, or nothing of the ring.
- `public int Index { get; init; }` - _(no documentation)_
- `public RingHit Center { get; }` - The point is inside the center disc.
- `public RingHit Outside { get; }` - The point is outside the ring, or the ring has no wedge there.
- `public bool IsSlot { get; }` - _(no documentation)_
- `public bool IsCenter { get; }` - _(no documentation)_
- `public bool IsOutside { get; }` - _(no documentation)_
- `public RingHit Slot(int index)` - _(no documentation)_

## RingMenuMode (enum)

`internal enum RingMenuMode`

Source: `src/PressToShape.App/Workspace/RingMenuMode.cs:4-11`

Which slots the ring menu shows, decided by what the pointer opened it on.

**Members**

- `public Selection` - Something is selected: the actions for the selection.
- `public EmptyCanvas` - Nothing is selected: the actions for the empty canvas.

## RingSlotDefinition (record)

`internal sealed record RingSlotDefinition : IEquatable<RingSlotDefinition>`

Source: `src/PressToShape.App/Workspace/RingSlotDefinition.cs:13-65`

One entry of the table that describes a ring menu level: the English name (marked with Localizer.N, translated when shown), the icon, and either a command to run or the entries of a submenu. Exactly one of PressToShape.App.Workspace.RingSlotDefinition.Command and PressToShape.App.Workspace.RingSlotDefinition.Children is set.

**Members**

- `public string Name { get; }` - _(no documentation)_
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public ICommand? Command { get; }` - The command a slot runs, or null for a submenu.
- `public IReadOnlyList<RingSlotDefinition>? Children { get; }` - The entries of a submenu, or null for a slot that runs a command.
- `public RingSlotDefinition WithCommand(string name, MaterialIconKind icon, ICommand command)` - Creates a slot that runs a command.
- `public RingSlotDefinition WithChildren(string name, MaterialIconKind icon, IReadOnlyList<RingSlotDefinition> children)` - Creates a slot that opens a submenu.
- `public IEnumerable<ICommand> Commands()` - Every command below this slot: the slot's own, or those of all entries of its submenu, at any depth.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Editor.RingSlotViewModel`

## RulerTick (record)

`internal readonly record RulerTick : IEquatable<RulerTick>`

Source: `src/PressToShape.App/Workspace/RulerTick.cs:11-11`

One ruler tick: its position along the ruler in screen pixels, an optional label (major ticks only) and its type.

**Members**

- `public RulerTick(double ScreenPosition, string? Label, TickType Type)` - One ruler tick: its position along the ruler in screen pixels, an optional label (major ticks only) and its type.
- `public string? Label { get; init; }` - _(no documentation)_
- `public double ScreenPosition { get; init; }` - _(no documentation)_
- `public TickType Type { get; init; }` - _(no documentation)_

## RulerTicks (class)

`internal static class RulerTicks`

Source: `src/PressToShape.App/Workspace/RulerTicks.cs:8-96`

Computes ruler ticks for a given zoom. Pure logic, independent of drawing.

**Members**

- `public double MinMajorSpacing` - Minimum distance between two major ticks on screen, in pixels.
- `public int MaxTickCount` - Upper limit for the number of ticks returned, to protect against huge lengths.
- `public IReadOnlyList<RulerTick> Compute(double zoomPercent, double originPx, double lengthPx)` - Computes the ticks that are visible on a ruler.

## ScreenArea (record)

`internal sealed record ScreenArea : IEquatable<ScreenArea>`

Source: `src/PressToShape.App/Workspace/WindowPlacement.cs:13-13`

One connected screen.

**Members**

- `public ScreenArea(PixelRect WorkingArea, double Scaling, bool IsPrimary)` - One connected screen.
- `public bool IsPrimary { get; init; }` - Whether this is the main screen.
- `public double Scaling { get; init; }` - Screen pixels per window unit.
- `public PixelRect WorkingArea { get; init; }` - The part of the screen windows can use, in screen pixels.

## ScreenBrushEnds (record)

`internal readonly record ScreenBrushEnds : IEquatable<ScreenBrushEnds>`

Source: `src/PressToShape.App/Workspace/ScreenBrush.cs:10-10`

The marks at the two ends of the line a stroke can carry on, in screen pixels.

**Members**

- `public ScreenBrushEnds((double X, double Y) Start, (double X, double Y) End, int Near)` - The marks at the two ends of the line a stroke can carry on, in screen pixels.
- `public (double X, double Y) End { get; init; }` - The last end.
- `public int Near { get; init; }` - The end a press at the pointer would carry on: 0 the first, 1 the last, -1 none.
- `public (double X, double Y) Start { get; init; }` - The first end.

## ScreenBrushRing (record)

`internal readonly record ScreenBrushRing : IEquatable<ScreenBrushRing>`

Source: `src/PressToShape.App/Workspace/ScreenBrush.cs:4-4`

The ring that shows the width of the Brush, in screen pixels.

**Members**

- `public ScreenBrushRing(double X, double Y, double Diameter)` - The ring that shows the width of the Brush, in screen pixels.
- `public double Diameter { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## ScreenCopyHandle (record)

`internal readonly record ScreenCopyHandle : IEquatable<ScreenCopyHandle>`

Source: `src/PressToShape.App/Workspace/SelectionOverlay.cs:19-19`

A handle of the open copy, in screen pixels.

**Members**

- `public ScreenCopyHandle(CopyHandleType Type, ScreenPoint Center)` - A handle of the open copy, in screen pixels.
- `public ScreenPoint Center { get; init; }` - _(no documentation)_
- `public CopyHandleType Type { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenCopyMarker (record)

`internal readonly record ScreenCopyMarker : IEquatable<ScreenCopyMarker>`

Source: `src/PressToShape.App/Workspace/SelectionOverlay.cs:16-16`

The marker on the first or last copy, in screen pixels.

**Members**

- `public ScreenCopyMarker(CopyEndType End, ScreenPoint Center)` - The marker on the first or last copy, in screen pixels.
- `public ScreenPoint Center { get; init; }` - _(no documentation)_
- `public CopyEndType End { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenFloating (record)

`internal sealed record ScreenFloating : IEquatable<ScreenFloating>`

Source: `src/PressToShape.App/Workspace/ScreenShape.cs:88-88`

A floating picture of a sketch in screen space, turned around the center of its box.

**Members**

- `public ScreenFloating(SketchPicture Picture, double X, double Y, double Width, double Height, double Rotation)` - A floating picture of a sketch in screen space, turned around the center of its box.
- `public double Height { get; init; }` - _(no documentation)_
- `public SketchPicture Picture { get; init; }` - _(no documentation)_
- `public double Rotation { get; init; }` - _(no documentation)_
- `public double Width { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.SketchPicture`

## ScreenGeneratorHandle (record)

`internal readonly record ScreenGeneratorHandle : IEquatable<ScreenGeneratorHandle>`

Source: `src/PressToShape.App/Workspace/SelectionOverlay.cs:13-13`

A layout handle of a generator on the screen.

**Members**

- `public ScreenGeneratorHandle(GeneratorHandleType Type, ScreenPoint Center, double Direction)` - A layout handle of a generator on the screen.
- `public ScreenPoint Center { get; init; }` - Its middle.
- `public double Direction { get; init; }` - The direction it is dragged in, in degrees, clockwise from the right.
- `public GeneratorHandleType Type { get; init; }` - What it changes.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenGradient (record)

`internal sealed record ScreenGradient : IEquatable<ScreenGradient>`

Source: `src/PressToShape.App/Workspace/ScreenGradient.cs:14-14`

The gradient of one shape on the screen: its lines and its handles, in the order they are drawn.

**Members**

- `public ScreenGradient(IReadOnlyList<ScreenLine> Lines, IReadOnlyList<ScreenGradientHandle> Handles)` - The gradient of one shape on the screen: its lines and its handles, in the order they are drawn.
- `public IReadOnlyList<ScreenGradientHandle> Handles { get; init; }` - _(no documentation)_
- `public IReadOnlyList<ScreenLine> Lines { get; init; }` - _(no documentation)_

## ScreenGradientHandle (record)

`internal readonly record ScreenGradientHandle : IEquatable<ScreenGradientHandle>`

Source: `src/PressToShape.App/Workspace/ScreenGradient.cs:11-11`

A handle of the Gradient tool in screen pixels.

**Members**

- `public ScreenGradientHandle(GradientHandleType Type, ScreenPoint Center, Color? Color, bool IsSelected)` - A handle of the Gradient tool in screen pixels.
- `public ScreenPoint Center { get; init; }` - Its middle.
- `public Color? Color { get; init; }` - The color of a stop dot, null for the handles of the geometry.
- `public bool IsSelected { get; init; }` - Whether it stands for the selected stop.
- `public GradientHandleType Type { get; init; }` - What it changes.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenHandle (record)

`internal readonly record ScreenHandle : IEquatable<ScreenHandle>`

Source: `src/PressToShape.App/Workspace/ScreenHandle.cs:4-4`

A handle to draw: its type, its center and its side length, all in screen pixels.

**Members**

- `public ScreenHandle(HandleType Type, ScreenPoint Center, double Size)` - A handle to draw: its type, its center and its side length, all in screen pixels.
- `public ScreenPoint Center { get; init; }` - _(no documentation)_
- `public double Size { get; init; }` - _(no documentation)_
- `public HandleType Type { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenImage (record)

`internal sealed record ScreenImage : IEquatable<ScreenImage>`

Source: `src/PressToShape.App/Workspace/ScreenShape.cs:94-94`

The picture that fills the box of an image.

**Members**

- `public ScreenImage(PictureData Picture, ImageCrop Crop, bool IsFlipped)` - The picture that fills the box of an image.
- `public ImageCrop Crop { get; init; }` - The part of it that is shown.
- `public bool IsFlipped { get; init; }` - Whether it is mirrored left to right.
- `public PictureData Picture { get; init; }` - The picture.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Images.PictureData`
- Depends on (constructor) `PressToShape.Core.Shapes.ImageCrop`
- Injected into `PressToShape.App.Workspace.ScreenShape`

## ScreenLabel (record)

`internal sealed record ScreenLabel : IEquatable<ScreenLabel>`

Source: `src/PressToShape.App/Workspace/SelectionOverlay.cs:25-25`

A short text at a place on the canvas.

**Members**

- `public ScreenLabel(ScreenPoint At, string Text)` - A short text at a place on the canvas.
- `public ScreenPoint At { get; init; }` - _(no documentation)_
- `public string Text { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenLayer (record)

`internal sealed record ScreenLayer : IEquatable<ScreenLayer>`

Source: `src/PressToShape.App/Workspace/ScreenShape.cs:124-124`

Shapes that follow each other with the same layer are drawn together and then faded as a whole, for the copies of a generator and for a faded layer of the document.

**Members**

- `public ScreenLayer(double Opacity)` - Shapes that follow each other with the same layer are drawn together and then faded as a whole, for the copies of a generator and for a faded layer of the document.
- `public double Opacity { get; init; }` - Opacity of the whole layer, 0 to 1.

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenShape`

## ScreenLine (record)

`internal readonly record ScreenLine : IEquatable<ScreenLine>`

Source: `src/PressToShape.App/Workspace/ScreenPolygon.cs:10-10`

A line in screen pixels.

**Members**

- `public ScreenLine(ScreenPoint From, ScreenPoint To)` - A line in screen pixels.
- `public ScreenPoint From { get; init; }` - _(no documentation)_
- `public ScreenPoint To { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenMask (record)

`internal sealed record ScreenMask : IEquatable<ScreenMask>`

Source: `src/PressToShape.App/Workspace/ScreenShape.cs:105-120`

A mask group to compose: content and mask are drawn apart and then combined.

**Members**

- `public ScreenMask(IReadOnlyList<ScreenShape> Content, IReadOnlyList<ScreenShape>? Mask, MaskType Type, bool Invert, double X, double Y, double Width, double Height)` - A mask group to compose: content and mask are drawn apart and then combined.
- `public IReadOnlyList<ScreenShape> Content { get; init; }` - The shapes of the content, in drawing order.
- `public IReadOnlyList<ScreenShape>? Mask { get; init; }` - The shapes of the mask, or null if the content is not masked because the mask is hidden. For a clipping mask they are painted solid.
- `public MaskType Type { get; init; }` - What the mask does.
- `public bool Invert { get; init; }` - Whether the mask works the other way round.
- `public double X { get; init; }` - Left edge of the area that can show anything, in screen pixels.
- `public double Y { get; init; }` - Top edge of that area.
- `public double Width { get; init; }` - Width of that area.
- `public double Height { get; init; }` - Height of that area.
- `public IReadOnlyList<ScreenShape> Under { get; init; }` - What is drawn below the masked content: the fills of the base of a clip group, empty for a mask.
- `public IReadOnlyList<ScreenShape> Over { get; init; }` - What is drawn above the masked content: the strokes of the base of a clip group, empty for a mask.

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenShape`

## ScreenMirrorHandle (record)

`internal readonly record ScreenMirrorHandle : IEquatable<ScreenMirrorHandle>`

Source: `src/PressToShape.App/Workspace/SelectionOverlay.cs:22-22`

A handle of a mirror axis, in screen pixels.

**Members**

- `public ScreenMirrorHandle(int Axis, MirrorHandleType Type, ScreenPoint Center)` - A handle of a mirror axis, in screen pixels.
- `public int Axis { get; init; }` - _(no documentation)_
- `public ScreenPoint Center { get; init; }` - _(no documentation)_
- `public MirrorHandleType Type { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenNodeOverlay (record)

`internal sealed record ScreenNodeOverlay : IEquatable<ScreenNodeOverlay>`

Source: `src/PressToShape.App/Workspace/ScreenNodeOverlay.cs:7-7`

What the canvas shows for the node tools, in screen pixels of the canvas area: every node of the selected shapes, with the handles that are shown.

**Members**

- `public ScreenNodeOverlay(IReadOnlyList<ScreenOverlayNode> Nodes)` - What the canvas shows for the node tools, in screen pixels of the canvas area: every node of the selected shapes, with the handles that are shown.
- `public IReadOnlyList<ScreenOverlayNode> Nodes { get; init; }` - The nodes of all editable selected shapes, shape by shape in drawing order and in node order.

## ScreenOverlayNode (record)

`internal readonly record ScreenOverlayNode : IEquatable<ScreenOverlayNode>, IScreenNodeHandles`

Source: `src/PressToShape.App/Workspace/ScreenOverlayNode.cs:11-18`

One node of the overlay of the node tools, in screen pixels of the canvas area.

**Members**

- `public ScreenOverlayNode(double X, double Y, bool IsSelected, double? InX = null, double? InY = null, double? OutX = null, double? OutY = null)` - One node of the overlay of the node tools, in screen pixels of the canvas area.
- `public double? InX { get; init; }` - The shown in handle point, or null when there is none or it is not shown.
- `public double? InY { get; init; }` - The shown in handle point, or null.
- `public bool IsSelected { get; init; }` - Whether the node is one of the selected nodes.
- `public double? OutX { get; init; }` - The shown out handle point, or null when there is none or it is not shown.
- `public double? OutY { get; init; }` - The shown out handle point, or null.
- `public double X { get; init; }` - Anchor x.
- `public double Y { get; init; }` - Anchor y.
- `public bool HasIn { get; }` - Whether the in handle is shown.
- `public bool HasOut { get; }` - Whether the out handle is shown.

**Relationships**

- Implements `PressToShape.App.Workspace.IScreenNodeHandles`

## ScreenPath (record)

`internal sealed record ScreenPath : IEquatable<ScreenPath>`

Source: `src/PressToShape.App/Workspace/ScreenPath.cs:13-13`

The outline of a path ready to draw: every node is already in screen pixels, relative to the top left corner of the PressToShape.App.Workspace.ScreenShape that holds it. A segment is a curve if the node it starts at has an out handle or the node it ends at has an in handle, otherwise a line.

**Members**

- `public ScreenPath(ImmutableArray<ScreenSubPath> SubPaths, FillRule FillRule)` - The outline of a path ready to draw: every node is already in screen pixels, relative to the top left corner of the PressToShape.App.Workspace.ScreenShape that holds it. A segment is a curve if the node it starts at has an out handle or the node it ends at has an in handle, otherwise a line.
- `public FillRule FillRule { get; init; }` - How the inside is decided where the path crosses itself and across the sub-paths.
- `public ImmutableArray<ScreenSubPath> SubPaths { get; init; }` - The sub-paths in drawing order, at least one. They are drawn as one geometry, so the fill rule makes a sub-path inside another one a hole.

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenShape`

## ScreenPathNode (record)

`internal readonly record ScreenPathNode : IEquatable<ScreenPathNode>, IScreenNodeHandles`

Source: `src/PressToShape.App/Workspace/ScreenPathNode.cs:10-17`

A node of a PressToShape.App.Workspace.ScreenPath in screen pixels, relative to the top left corner of the shape's box.

**Members**

- `public ScreenPathNode(double X, double Y, double? InX = null, double? InY = null, double? OutX = null, double? OutY = null)` - A node of a PressToShape.App.Workspace.ScreenPath in screen pixels, relative to the top left corner of the shape's box.
- `public double? InX { get; init; }` - Handle point on the side of the previous node, or null for no handle.
- `public double? InY { get; init; }` - Handle point on the side of the previous node, or null for no handle.
- `public double? OutX { get; init; }` - Handle point on the side of the next node, or null for no handle.
- `public double? OutY { get; init; }` - Handle point on the side of the next node, or null for no handle.
- `public double X { get; init; }` - Anchor x.
- `public double Y { get; init; }` - Anchor y.
- `public bool HasIn { get; }` - Whether the node has an in handle.
- `public bool HasOut { get; }` - Whether the node has an out handle.

**Relationships**

- Implements `PressToShape.App.Workspace.IScreenNodeHandles`

## ScreenPenOverlay (record)

`internal sealed record ScreenPenOverlay : IEquatable<ScreenPenOverlay>`

Source: `src/PressToShape.App/Workspace/ScreenPenOverlay.cs:12-31`

What the canvas shows over the unfinished path of the Pen, in screen pixels of the canvas area: the nodes with their handle points. The positions are absolute here, not relative to a box as in PressToShape.App.Workspace.ScreenPath.

**Members**

- `public ScreenPenOverlay(IReadOnlyList<ScreenPathNode> Nodes, bool HighlightFirst)` - What the canvas shows over the unfinished path of the Pen, in screen pixels of the canvas area: the nodes with their handle points. The positions are absolute here, not relative to a box as in PressToShape.App.Workspace.ScreenPath.
- `public bool HighlightFirst { get; init; }` - Whether the first node is highlighted because a click would close the path.
- `public IReadOnlyList<ScreenPathNode> Nodes { get; init; }` - The nodes drawn so far, in order.
- `public ScreenPenOverlay From(PenOverlay overlay, double zoomPercent, double originX, double originY)` - Converts the overlay from document coordinates to the screen with the same mapping the canvas uses for shapes.

## ScreenPoint (record)

`internal readonly record ScreenPoint : IEquatable<ScreenPoint>`

Source: `src/PressToShape.App/Workspace/ScreenPolygon.cs:7-7`

A point in screen pixels.

**Members**

- `public ScreenPoint(double X, double Y)` - A point in screen pixels.
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenCopyHandle`
- Injected into `PressToShape.App.Workspace.ScreenCopyMarker`
- Injected into `PressToShape.App.Workspace.ScreenGeneratorHandle`
- Injected into `PressToShape.App.Workspace.ScreenGradientHandle`
- Injected into `PressToShape.App.Workspace.ScreenHandle`
- Injected into `PressToShape.App.Workspace.ScreenLabel`
- Injected into `PressToShape.App.Workspace.ScreenLine`
- Injected into `PressToShape.App.Workspace.ScreenMirrorHandle`
- Injected into `PressToShape.App.Workspace.ScreenRadiusHandle`
- Injected into `PressToShape.App.Workspace.ScreenWidthPoint`

## ScreenPolygon (record)

`internal sealed record ScreenPolygon : IEquatable<ScreenPolygon>`

Source: `src/PressToShape.App/Workspace/ScreenPolygon.cs:13-29`

A closed shape of straight lines in screen pixels, for example the turned outline of a shape. Always four points here.

**Members**

- `public ScreenPolygon(IReadOnlyList<ScreenPoint> Points)` - A closed shape of straight lines in screen pixels, for example the turned outline of a shape. Always four points here.
- `public IReadOnlyList<ScreenPoint> Points { get; init; }` - _(no documentation)_
- `public ScreenPolygon FromBox(double centerX, double centerY, double width, double height, double rotationDegrees)` - The corners of a box turned around its center, in the order top left, top right, bottom right, bottom left.

**Relationships**

- Injected into `PressToShape.App.Workspace.CropOverlay`
- Injected into `PressToShape.App.Workspace.SelectionOverlay`

## ScreenRadiusHandle (record)

`internal readonly record ScreenRadiusHandle : IEquatable<ScreenRadiusHandle>`

Source: `src/PressToShape.App/Workspace/ScreenRadiusHandle.cs:6-6`

A radius handle to draw: the corner it belongs to, its center and its side length, in screen pixels.

**Members**

- `public ScreenRadiusHandle(Corner Corner, ScreenPoint Center, double Size)` - A radius handle to draw: the corner it belongs to, its center and its side length, in screen pixels.
- `public ScreenPoint Center { get; init; }` - _(no documentation)_
- `public Corner Corner { get; init; }` - _(no documentation)_
- `public double Size { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## ScreenRect (record)

`internal readonly record ScreenRect : IEquatable<ScreenRect>`

Source: `src/PressToShape.App/Workspace/ScreenRect.cs:4-4`

A rectangle in screen pixels, for example the outline of the selected shape.

**Members**

- `public ScreenRect(double X, double Y, double Width, double Height)` - A rectangle in screen pixels, for example the outline of the selected shape.
- `public double Height { get; init; }` - _(no documentation)_
- `public double Width { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

## ScreenRulerGuide (record)

`internal readonly record ScreenRulerGuide : IEquatable<ScreenRulerGuide>`

Source: `src/PressToShape.App/Workspace/ScreenSmartMarker.cs:8-8`

A ruler guide in screen pixels, ready to draw across the canvas.

**Members**

- `public ScreenRulerGuide(bool IsVertical, double Position, bool IsSelected, bool IsActive)` - A ruler guide in screen pixels, ready to draw across the canvas.
- `public bool IsActive { get; init; }` - Whether the current drag is snapped to the guide.
- `public bool IsSelected { get; init; }` - Whether the user selected the guide.
- `public bool IsVertical { get; init; }` - Whether the guide is a vertical line (at an x) or a horizontal one (at a y).
- `public double Position { get; init; }` - The x of a vertical guide or the y of a horizontal one.

## ScreenShape (record)

`internal readonly record ScreenShape : IEquatable<ScreenShape>`

Source: `src/PressToShape.App/Workspace/ScreenShape.cs:34-62`

A shape ready to draw: position, size and stroke width are already in screen pixels. PressToShape.App.Workspace.ScreenShape.Stroke is null when nothing should be stroked, which includes a stroke width of zero.

**Members**

- `public ScreenShape(ScreenShapeType Type, double X, double Y, double Width, double Height, Paint? Fill, Paint? Stroke, double StrokeWidth, double Opacity, double RotationDegrees = 0, bool IsDimmed = false, ScreenPath? Path = null, CornerRadii? Corners = null, ScreenText? Text = null, ScreenLayer? Layer = null, ScreenMask? Masked = null, StrokeCapType StrokeCap = Flat, StrokeJoinType StrokeJoin = Sharp, StrokeDash Dash = default(StrokeDash), ScreenImage? Image = null, IReadOnlyList<IReadOnlyList<(double X, double Y)>>? StrokePieces = null)` - A shape ready to draw: position, size and stroke width are already in screen pixels. PressToShape.App.Workspace.ScreenShape.Stroke is null when nothing should be stroked, which includes a stroke width of zero.
- `public ScreenShapeType Type { get; init; }` - Rectangle, ellipse, path or text.
- `public double X { get; init; }` - Left edge in screen pixels.
- `public double Y { get; init; }` - Top edge in screen pixels.
- `public double Width { get; init; }` - Width in screen pixels.
- `public double Height { get; init; }` - Height in screen pixels.
- `public Paint? Fill { get; init; }` - Fill color, or null for no fill.
- `public Paint? Stroke { get; init; }` - Stroke color, or null for no stroke.
- `public double StrokeWidth { get; init; }` - Stroke width in screen pixels. Zero when there is no stroke.
- `public double Opacity { get; init; }` - Opacity of the whole shape, 0 to 1.
- `public double RotationDegrees { get; init; }` - Rotation in degrees, clockwise, around the center of the box. 0 for an upright shape.
- `public bool IsDimmed { get; init; }` - Whether the shape is drawn faded because a group is entered and the shape is not inside it.
- `public ScreenPath? Path { get; init; }` - The outline of a path, relative to the top left corner of the box. null for every type except PressToShape.App.Workspace.ScreenShapeType.Path.
- `public CornerRadii? Corners { get; init; }` - The corner radii of a rectangle in screen pixels (the radii that are really used, see PressToShape.Core.Shapes.RectangleShape.EffectiveRadii). null for square corners and for every other type.
- `public ScreenText? Text { get; init; }` - The laid-out lines and the font of a text. null for every type except PressToShape.App.Workspace.ScreenShapeType.Text.
- `public ScreenLayer? Layer { get; init; }` - The layer the shape is part of, or null.
- `public ScreenMask? Masked { get; init; }` - What a mask group draws. null for every type except PressToShape.App.Workspace.ScreenShapeType.Masked.
- `public StrokeCapType StrokeCap { get; init; }` - How the open ends of the stroke look.
- `public StrokeJoinType StrokeJoin { get; init; }` - How the corners of the stroke look.
- `public StrokeDash Dash { get; init; }` - How the stroke is broken into dashes.
- `public ScreenImage? Image { get; init; }` - The picture of an image. null for every type except PressToShape.App.Workspace.ScreenShapeType.Image.
- `public IReadOnlyList<IReadOnlyList<(double X, double Y)>>? StrokePieces { get; init; }` - What the stroke of a path with width points covers, relative to the top left corner of the box; filled with the non-zero rule in place of a pen line. null for an even stroke.
- `public ScreenLayer? DocumentLayer { get; init; }` - The faded layer of the document the shape is on, around PressToShape.App.Workspace.ScreenShape.Layer. null on an opaque layer.
- `public ScreenSketch? Sketch { get; init; }` - What a sketch layer draws. null for every type except PressToShape.App.Workspace.ScreenShapeType.Sketch.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenImage`
- Depends on (constructor) `PressToShape.App.Workspace.ScreenLayer`
- Depends on (constructor) `PressToShape.App.Workspace.ScreenMask`
- Depends on (constructor) `PressToShape.App.Workspace.ScreenPath`
- Depends on (constructor) `PressToShape.App.Workspace.ScreenText`
- Depends on (constructor) `PressToShape.Core.Shapes.Paint`
- Depends on (constructor) `PressToShape.Core.Shapes.StrokeDash`
- Injected into `PressToShape.App.Workspace.CropOverlay`
- Injected into `PressToShape.App.Workspace.LiveChildOutline`

## ScreenShapeType (enum)

`internal enum ScreenShapeType`

Source: `src/PressToShape.App/Workspace/ScreenShapeType.cs:4-23`

The geometry a PressToShape.App.Workspace.ScreenShape is drawn with.

**Members**

- `public Rectangle` - _(no documentation)_
- `public Ellipse` - _(no documentation)_
- `public Path` - A path of lines and curves. The shape's PressToShape.App.Workspace.ScreenShape.Path holds its outline.
- `public Text` - A text. The shape's PressToShape.App.Workspace.ScreenShape.Text holds its lines.
- `public Masked` - A mask group, see PressToShape.App.Workspace.ScreenShape.Masked.
- `public Sketch` - The pixels of a sketch layer, see PressToShape.App.Workspace.ScreenShape.Sketch.
- `public Image` - A picture, see PressToShape.App.Workspace.ScreenShape.Image.

## ScreenSketch (record)

`internal sealed record ScreenSketch : IEquatable<ScreenSketch>`

Source: `src/PressToShape.App/Workspace/ScreenShape.cs:73-85`

The pixels of a sketch layer on the screen.

**Members**

- `public ScreenSketch(SketchRaster Raster, double X, double Y, double Scale, double PageX, double PageY, double PageWidth, double PageHeight)` - The pixels of a sketch layer on the screen.
- `public SketchRaster Raster { get; init; }` - The pixels.
- `public double X { get; init; }` - Screen position of the raster's origin.
- `public double Y { get; init; }` - Screen position of the raster's origin.
- `public double Scale { get; init; }` - Screen pixels per pixel of the raster.
- `public double PageX { get; init; }` - Left edge of the artboard, which cuts the sketch off.
- `public double PageY { get; init; }` - Top edge of the artboard.
- `public double PageWidth { get; init; }` - Width of the artboard.
- `public double PageHeight { get; init; }` - Height of the artboard.
- `public ScreenFloating? Floating { get; init; }` - A picture that floats over the layer, or null.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.SketchRaster`
- Injected into `PressToShape.App.Controls.SketchRenderer.Operation`

## ScreenSmartMarker (record)

`internal readonly record ScreenSmartMarker : IEquatable<ScreenSmartMarker>`

Source: `src/PressToShape.App/Workspace/ScreenSmartMarker.cs:21-21`

A smart guide marker in screen pixels with its label text. A line along an axis from From to To at Cross on the other axis. A PressToShape.App.Workspace.SmartMarkerType.PathPoint is the point (From, Cross) of a horizontal marker.

**Members**

- `public ScreenSmartMarker(SmartMarkerType Type, bool IsHorizontal, double From, double To, double Cross, string? Text)` - A smart guide marker in screen pixels with its label text. A line along an axis from From to To at Cross on the other axis. A PressToShape.App.Workspace.SmartMarkerType.PathPoint is the point (From, Cross) of a horizontal marker.
- `public double Cross { get; init; }` - The position across, on the other axis.
- `public double From { get; init; }` - Where the line starts along its direction.
- `public bool IsHorizontal { get; init; }` - Whether the line runs left to right (its x values change) or up and down.
- `public string? Text { get; init; }` - The number to show next to the line, in the number format of the language, or null for none.
- `public double To { get; init; }` - Where the line ends along its direction.
- `public SmartMarkerType Type { get; init; }` - What the marker shows.

## ScreenSnapGuide (record)

`internal readonly record ScreenSnapGuide : IEquatable<ScreenSnapGuide>`

Source: `src/PressToShape.App/Workspace/ScreenSnapGuide.cs:8-8`

A snap guide line in screen pixels, ready to draw. A vertical line stands at an x and reaches from From to To in y.

**Members**

- `public ScreenSnapGuide(bool IsVertical, double Position, double From, double To)` - A snap guide line in screen pixels, ready to draw. A vertical line stands at an x and reaches from From to To in y.
- `public double From { get; init; }` - Where the line starts along its direction.
- `public bool IsVertical { get; init; }` - Whether the line is vertical (a guide of the x axis) or horizontal (a guide of the y axis).
- `public double Position { get; init; }` - The x of a vertical line or the y of a horizontal one.
- `public double To { get; init; }` - Where the line ends along its direction.

## ScreenSubPath (record)

`internal sealed record ScreenSubPath : IEquatable<ScreenSubPath>`

Source: `src/PressToShape.App/Workspace/ScreenSubPath.cs:8-8`

One sub-path of a PressToShape.App.Workspace.ScreenPath, with its nodes already in screen pixels.

**Members**

- `public ScreenSubPath(ImmutableArray<ScreenPathNode> Nodes, bool IsClosed)` - One sub-path of a PressToShape.App.Workspace.ScreenPath, with its nodes already in screen pixels.
- `public bool IsClosed { get; init; }` - Whether the last node connects back to the first one.
- `public ImmutableArray<ScreenPathNode> Nodes { get; init; }` - The nodes in drawing order, at least two.

## ScreenText (record)

`internal sealed record ScreenText : IEquatable<ScreenText>`

Source: `src/PressToShape.App/Workspace/ScreenText.cs:21-29`

A text ready to draw: its lines and the font, with sizes already in screen pixels.

**Members**

- `public ScreenText(IReadOnlyList<ScreenTextLine> Lines, string FontFamily, double FontSize, bool IsBold, bool IsItalic, double LetterSpacing, TextAlignType Alignment = Left, bool IsArea = false)` - A text ready to draw: its lines and the font, with sizes already in screen pixels.
- `public IReadOnlyList<ScreenTextLine> Lines { get; init; }` - The lines from top to bottom. Empty for an empty text.
- `public string FontFamily { get; init; }` - The font family name of the document, see TextFonts.
- `public double FontSize { get; init; }` - The font size in screen pixels.
- `public bool IsBold { get; init; }` - Whether the font is bold.
- `public bool IsItalic { get; init; }` - Whether the font is italic.
- `public double LetterSpacing { get; init; }` - The letter spacing in screen pixels.
- `public TextAlignType Alignment { get; init; }` - How the lines are aligned. The line positions follow it already, the editor needs it too.
- `public bool IsArea { get; init; }` - Whether the text wraps at the width of its box.

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenShape`

## ScreenTextLine (record)

`internal readonly record ScreenTextLine : IEquatable<ScreenTextLine>`

Source: `src/PressToShape.App/Workspace/ScreenText.cs:10-10`

One line of a text ready to draw. Positions are in screen pixels from the top left corner of the text's box.

**Members**

- `public ScreenTextLine(string Text, double X, double Baseline)` - One line of a text ready to draw. Positions are in screen pixels from the top left corner of the text's box.
- `public double Baseline { get; init; }` - The baseline of the line, from the top edge of the box.
- `public string Text { get; init; }` - The characters of the line.
- `public double X { get; init; }` - Where the line starts, from the left edge of the box. It follows the alignment.

## ScreenWidthPoint (record)

`internal sealed record ScreenWidthPoint : IEquatable<ScreenWidthPoint>`

Source: `src/PressToShape.App/Workspace/CanvasScene.Width.cs:10-10`

A width point with its two handles, in screen pixels of the canvas area.

**Members**

- `public ScreenWidthPoint(ScreenPoint Center, ScreenPoint First, ScreenPoint Second, bool IsSelected)` - A width point with its two handles, in screen pixels of the canvas area.
- `public ScreenPoint Center { get; init; }` - _(no documentation)_
- `public ScreenPoint First { get; init; }` - _(no documentation)_
- `public bool IsSelected { get; init; }` - _(no documentation)_
- `public ScreenPoint Second { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPoint`

## SelectionAlignment (class)

`internal static class SelectionAlignment`

Source: `src/PressToShape.App/Workspace/SelectionAlignment.cs:13-91`

The distances that align or distribute objects. Pure functions on the bounds of the objects (a group is one object): they return one offset per object, in the order of the input, and never change anything themselves. An offset of less than PressToShape.App.Workspace.SelectionAlignment.Tolerance is 0, so objects that already are in place stay unchanged.

**Members**

- `public double Tolerance` - Offsets smaller than this, in document units, are treated as 0. It only hides rounding noise.
- `public Bounds SelectionBounds(IReadOnlyList<Bounds> units)` - The box around all the bounds, or an empty box at the origin when there are none.
- `public IReadOnlyList<(double Dx, double Dy)> Align(IReadOnlyList<Bounds> units, Bounds target, AlignType type)` - The offset of each object that puts the chosen edge or center of it on the same edge or center of the target. Only one axis moves.
- `public IReadOnlyList<(double Dx, double Dy)> Distribute(IReadOnlyList<Bounds> units, DistributeAxis axis)` - The offset of each object that makes the gaps between neighbors equal. The objects are ordered by their center along the axis (equal centers keep their input order). The first and the last stay where they are. The gap can be negative when the objects overlap. Fewer than three objects give no offsets.

## SelectionBounds (class)

`internal static class SelectionBounds`

Source: `src/PressToShape.App/Workspace/SelectionBounds.cs:9-36`

The box around shapes, for snapping and nudging. Pure function.

**Members**

- `public Bounds? Union(IReadOnlyList<Shape> shapes)` - The axis-aligned bounds around the turned outlines of the shapes, or null for no shapes.

## SelectionBox (record)

`internal readonly record SelectionBox : IEquatable<SelectionBox>`

Source: `src/PressToShape.App/Workspace/SelectionBox.cs:8-8`

A rectangle in document units. Used for the selection box that is dragged on empty space.

**Members**

- `public SelectionBox(double X, double Y, double Width, double Height)` - A rectangle in document units. Used for the selection box that is dragged on empty space.
- `public double Height { get; init; }` - Height, not negative.
- `public double Width { get; init; }` - Width, not negative.
- `public double X { get; init; }` - Left edge.
- `public double Y { get; init; }` - Top edge.

## SelectionEditor (class)

`internal partial sealed class SelectionEditor`

Source: `src/PressToShape.App/Workspace/SelectionEditor.Transform.cs:11-146`

Edits that work on the selected shapes and do not need the mouse: select all, deselect, copy, cut, paste, duplicate (and, in the same class, nudging and property edits). Every change of the document is one history step.

**Members**

- `public bool CanTransform { get; }` - Whether there is a selection to rotate or flip.
- `public bool CanAlign { get; }` - Whether Align can run: with the artboard as target one object is needed, with every other target two. A group counts as one object.
- `public bool CanDistribute { get; }` - Whether Distribute can run: at least three objects are needed, whatever the target. A group counts as one object.
- `public SelectionEditor(EditorState state, Func<Guid>? idSource = null)` - _(no documentation)_
- `public void RotateQuarter(bool clockwise)` - Turns the selection by 90 degrees around the center of its frame, as one step.
- `public void Flip(FlipAxis axis)` - Mirrors the selection on the line through the center of its frame, as one step.
- `public bool CanCopy { get; }` - Whether there is a selection to copy.
- `public bool CanCut { get; }` - Whether there is a selection to cut.
- `public void AlignSelection(AlignType type)` - Lines the selected objects up to the target of PressToShape.App.Workspace.AlignPreferences (the box around them, or the artboard), as one step. No step if every object is in place or PressToShape.App.Workspace.SelectionEditor.CanAlign is false.
- `public bool CanDuplicate { get; }` - Whether there is a selection to duplicate.
- `public bool CanPaste { get; }` - Whether something can be pasted: the clipboard has shapes and the active layer is visible and not locked.
- `public void SelectAll()` - Selects every shape of every visible, unlocked layer.
- `public void Deselect()` - Clears the selection.
- `public void Copy()` - Puts the selected shapes on the clipboard. The document stays unchanged.
- `public void DistributeSelection(DistributeAxis axis)` - Spaces the selected objects evenly along the axis, as one step. No step if the gaps are equal or PressToShape.App.Workspace.SelectionEditor.CanDistribute is false.
- `public void Cut()` - Copies the selected shapes and removes them from the document, as one step.
- `public void Paste(bool inPlace)` - Adds copies of the clipboard shapes to the top of the active layer, as one step, and selects them. Each paste moves the copies 10 units further right and down, unless inPlace is true.
- `public void PasteCentered(IReadOnlyList<Shape> shapes, double x, double y)` - Adds shapes that come from outside the drawing, such as pasted SVG, to the top of the active layer, as one step, with the box around them centered on this point, and selects them.
- `public void Duplicate()` - Adds copies of the selected shapes and groups, each at the top of its own layer or group, 10 units right and down, as one step, and selects them. The clipboard is not touched.
- `public void Nudge(double dx, double dy)` - Moves the selected shapes by the distance in document units, not limited to the artboard. Repeated nudges of the same selection become one history step, as long as the document was not changed by anything else in between.
- `public void Apply(HistoryStepType type, Func<Shape, Shape> change)` - Applies the change to every selected shape as one step. A selected group is not changed itself: the change is applied to the shapes below it. No step if no shape changed.
- `public void ApplyTransform(HistoryStepType type, Func<IReadOnlyList<Shape>, IReadOnlyList<Shape>> change)` - Replaces the shapes of the selection by the returned list, which must have the same shapes (same ids) in the same order, as one step. For changes that need all shapes together. The shapes are those below the selected groups. No step if nothing changed.
- `public void ApplyTransformWithFrame(HistoryStepType type, Func<IReadOnlyList<Shape>, SelectionFrame, IReadOnlyList<Shape>> change, FlipAxis? flip = null)` - Like PressToShape.App.Workspace.SelectionEditor.ApplyTransform, and the change also gets the frame of the selection. A selected group makes the frame upright and around all its shapes, as for several shapes.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## SelectionFrame (record)

`internal sealed record SelectionFrame : IEquatable<SelectionFrame>`

Source: `src/PressToShape.App/Workspace/SelectionFrame.cs:13-13`

The box around the selection, in document units: one shape gives its own (possibly turned) box, several shapes give the upright box around all of them.

**Members**

- `public SelectionFrame(double CenterX, double CenterY, double Width, double Height, double Rotation, bool IsSingle)` - The box around the selection, in document units: one shape gives its own (possibly turned) box, several shapes give the upright box around all of them.
- `public double CenterX { get; init; }` - Center, horizontal.
- `public double CenterY { get; init; }` - Center, vertical.
- `public double Height { get; init; }` - Height before turning.
- `public bool IsSingle { get; init; }` - Whether the frame belongs to exactly one shape.
- `public double Rotation { get; init; }` - Degrees, clockwise on the screen. Always 0 for several shapes.
- `public double Width { get; init; }` - Width before turning.

## SelectionGeometry (class)

`internal static class SelectionGeometry`

Source: `src/PressToShape.App/Workspace/SelectionGeometry.cs:9-157`

Where the selection frame and its handles are, and which handle a point hits. Pure functions, document units.

**Members**

- `public double RotateHandleDistance` - How far the rotate handle is from the top edge, in screen pixels.
- `public double GrabSize` - The size of the area that grabs a handle with a mouse or a pen, in screen pixels.
- `public double TouchHandleSize` - The size of the node squares of the tablet layout, as SelectionHandleSize of the theme draws them.
- `public double TouchGrabSize` - The size of the area that grabs a handle with a finger, in screen pixels. The tablet layout can set its own through the theme.
- `public SelectionFrame? FrameOf(IReadOnlyList<Shape> shapes)` - The frame of the shapes, or null for none.
- `public (int X, int Y) Direction(HandleType handle)` - The direction of a handle from the frame center in frame units: (-1, -1) is the top left corner.
- `public (double X, double Y) HandlePosition(SelectionFrame frame, HandleType handle, double zoomPercent)` - The center of the handle in document units. The handles turn with the frame.
- `public HandleType? HitHandle(SelectionFrame frame, double x, double y, double zoomPercent, double grabSize = 10, HandleLayout layout = Desktop)` - The handle whose grab area contains the document point, or null. The closest handle wins, then the priority order. A grab area larger than PressToShape.App.Workspace.SelectionGeometry.GrabSize (for a finger) is limited to a quarter of the shorter side of the frame, so that the handles of a small shape do not cover its middle and the shape can still be moved by it. In the touch layout a handle is also ignored where the frame center is nearer than the handle, which keeps the middle free on shapes of only a few pixels.
- `public double HandleDirectionDegrees(HandleType handle, double rotation)` - The direction in which a handle points on the screen, in degrees [0, 360): 0 is right, 90 is down. For choosing a cursor.

## SelectionOverlay (record)

`internal sealed record SelectionOverlay : IEquatable<SelectionOverlay>`

Source: `src/PressToShape.App/Workspace/SelectionOverlay.cs:38-337`

Everything the canvas draws for the selection, in screen pixels: an outline for every selected shape, the box and handles around the selection, the line to the rotate handle, and the box that is being dragged on empty space.

**Members**

- `public SelectionOverlay(IReadOnlyList<ScreenPolygon> Outlines, ScreenPolygon? Box, IReadOnlyList<ScreenHandle> Handles, ScreenLine? RotateLink, ScreenRect? SelectionBox, ScreenPolygon? EnteredGroup = null)` - Everything the canvas draws for the selection, in screen pixels: an outline for every selected shape, the box and handles around the selection, the line to the rotate handle, and the box that is being dragged on empty space.
- `public IReadOnlyList<ScreenPolygon> Outlines { get; init; }` - One turned outline per selected shape. For every tool.
- `public ScreenPolygon? Box { get; init; }` - The frame around the selection (Select tool only).
- `public IReadOnlyList<ScreenHandle> Handles { get; init; }` - The eight resize handles and the rotate handle (Select tool only).
- `public ScreenLine? RotateLink { get; init; }` - The line from the middle of the top edge to the rotate handle (Select tool only).
- `public ScreenRect? SelectionBox { get; init; }` - The box being dragged, if any (Select tool only).
- `public ScreenPolygon? EnteredGroup { get; init; }` - The outline of the entered group, if one is entered. Drawn for every tool.
- `public IReadOnlyList<ScreenRadiusHandle> RadiusHandles { get; init; }` - The four radius handles of the one selected rectangle (Select and Direct Select only). Empty for anything else, and for a rectangle that is small on the screen.
- `public IReadOnlyList<ScreenGeneratorHandle> GeneratorHandles { get; init; }` - The layout handles of the one selected generator (Select tool only). Empty for anything else.
- `public IReadOnlyList<ScreenPoint> GeneratorOutline { get; init; }` - The ring of a circle generator or the edge of a scatter area (Select tool only). Empty for anything else.
- `public IReadOnlyList<ScreenPoint> GeneratorTrack { get; init; }` - The covered range of a circle generator, drawn inside its copies (Select tool only). Empty for anything else.
- `public ScreenPoint? GeneratorHome { get; init; }` - Where the spiral knob makes a plain circle again, or null.
- `public IReadOnlyList<ScreenCopyMarker> CopyMarkers { get; init; }` - The markers on the first and last copy of the selected generator (Select tool only).
- `public IReadOnlyList<ScreenCopyHandle> CopyHandles { get; init; }` - The handles of the open copy, or none.
- `public IReadOnlyList<ScreenPoint> CopyOutline { get; init; }` - The outline of the open copy, or none.
- `public ScreenLine? CopySlider { get; init; }` - The line of the opacity slider of the open copy, or null.
- `public ScreenLine? GeneratorMeasure { get; init; }` - The spacing that is hovered or dragged, as a line between two copy centers, or null.
- `public ScreenLabel? GeneratorLabel { get; init; }` - The name of the hovered generator handle, or the value of the dragged one, or null.
- `public IReadOnlyList<ScreenLine> MirrorAxes { get; init; }` - The axes of the selected or entered mirror. For every tool.
- `public IReadOnlyList<ScreenMirrorHandle> MirrorHandles { get; init; }` - The move and turn handles of those axes (Select tool only).
- `public ScreenLabel? MirrorLabel { get; init; }` - The name of the hovered or dragged axis handle, or null.
- `public IReadOnlyList<ScreenGradient> Gradients { get; init; }` - The gradient handles of the selected shapes (Gradient tool only).
- `public double HandleSize` - The side of a handle in screen pixels.
- `public SelectionOverlay Empty { get; }` - An overlay without anything to draw.
- `public SelectionOverlay Build(Document document, IEnumerable<Guid> selectedIds, Tool tool, double zoomPercent, double originX, double originY, SelectionBox? selectionBox = null, Guid? enteredGroupId = null, CopyEndType editedCopy = None, PaintSlot slot = Fill, int selectedStop = 0, Guid? stopShapeId = null, HandleLayout handleLayout = Desktop)` - Builds the overlay. Shapes of hidden or locked layers are not part of it, even if their ids are in the selection. Handles, the box and the link exist only for the Select tool; outlines and the dragged box exist for every tool.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.ScreenPolygon`

## SelectionQueries (class)

`internal static class SelectionQueries`

Source: `src/PressToShape.App/Workspace/SelectionQueries.cs:15-218`

Questions about which shapes can be selected and which shapes a selection box touches. A shape can be selected when its layer and every group around it are visible and not locked, and it is visible and not locked itself. Results are in document order: bottom layer first, and within a layer or group bottom shape first, a group before its children. Groups are shapes too: a click selects the group, and only after the group was entered (see PressToShape.App.Workspace.EditorState.EnteredGroupId) its children.

**Members**

- `public bool IsSelectable(Document document, Guid shapeId)` - Whether the document has a shape or group with this id that can be selected.
- `public IReadOnlyList<Shape> Selectable(Document document, Guid? enteredGroupId = null)` - The shapes and groups a click or a box can select: the direct children of the entered group, or, without one, the top-level shapes of every layer. Hidden and locked ones, and the ones in hidden or locked layers or groups, are left out.
- `public IReadOnlyList<Shape> ShapesTouching(Document document, double x, double y, double width, double height, Guid? enteredGroupId = null)` - The selectable shapes (see PressToShape.App.Workspace.SelectionQueries.Selectable) whose axis-aligned bounds, after rotation, overlap the rectangle. Touching edges count.
- `public Shape? TargetFor(Document document, Shape hit, Guid? enteredGroupId = null)` - The shape or group that a hit on hit selects. Without an entered group it is the outermost group around the hit shape, or the shape itself. With one it is the direct child of the entered group that holds the hit shape, and null when the hit shape is not inside the entered group.
- `public IReadOnlyList<Shape> SelectedShapes(Document document, IEnumerable<Guid> shapeIds)` - The shapes and groups with these ids, in document order. Unknown ids are ignored.
- `public IReadOnlyList<Shape> SelectedSelectable(Document document, IEnumerable<Guid> shapeIds)` - The shapes and groups with these ids that can be selected, in document order. One pass, however many ids.
- `public IReadOnlyList<Shape> SelectedTransformLeaves(Document document, IEnumerable<Guid> shapeIds)` - What move, resize, rotate, flip and align work on: like PressToShape.App.Workspace.SelectionQueries.SelectedLeaves, but a live group and a mask group give their children, because their box follows them and cannot be changed itself. A mask group that is selected itself and not linked gives its content only, so the mask stays. The frame of a selected group is upright and around all its shapes either way.
- `public IReadOnlyList<Shape> SelectedLeaves(Document document, IEnumerable<Guid> shapeIds)` - The shapes below the selected shapes and groups that are not groups, in document order: what move, resize, rotate and the appearance work on. A selected plain shape is its own leaf. Each leaf appears once.
- `public IReadOnlyDictionary<Guid, Guid?> SelectableWithParents(Document document, IReadOnlySet<Guid> wanted)` - Of the wanted ids, the ones that can be selected, each with the id of its closest group (null on the top level of a layer). One pass over the document.

## SelectionSummaryText (class)

`internal static class SelectionSummaryText`

Source: `src/PressToShape.App/Workspace/SelectionSummaryText.cs:7-15`

The translated selection text: "Nothing selected", "1 selected" or "N selected".

**Members**

- `public string Format(ILocalizer localizer, int selectedCount)` - _(no documentation)_

## SelectionTransforms (class)

`internal partial static class SelectionTransforms`

Source: `src/PressToShape.App/Workspace/SelectionTransforms.Quarter.cs:11-75`

The math of resizing, rotating and moving the selection and of the Properties fields. Pure functions: they return new shapes in the same order, never change their input, and return the input list itself when the input makes no sense (a number that is not finite, a handle that does not apply) or the result would not be finite. Resizing does not change strokes. A flip past the opposite edge keeps the rotation of a shape as it is. A point text is always scaled uniformly and its font size and letter spacing scale with it (a text has no box of its own, see PressToShape.Core.Shapes.TextShape); an area text only changes its box.

**Members**

- `public IReadOnlyList<Shape> RotateQuarter(IReadOnlyList<Shape> shapes, SelectionFrame frame, bool clockwise)` - Turns the shapes by 90 degrees around the center of the frame, as one unit: every shape moves around the center and its own rotation changes by 90 degrees. A single shape turns in place.
- `public double SnapDegrees` - The step of snapped rotation, in degrees.
- `public bool HasPointText(IReadOnlyList<Shape> shapes)` - Whether a point text is among the shapes. Its size is its font, so a selection with one scales uniformly.
- `public bool NeedsUniformScale(IReadOnlyList<Shape> shapes)` - Whether the shapes can only scale uniformly: a point text or a generator is among them.
- `public IReadOnlyList<Shape> Flip(IReadOnlyList<Shape> shapes, SelectionFrame frame, FlipAxis axis)` - Mirrors the shapes on the line through the center of the frame, as one unit. Rectangles, ellipses and paths look mirrored: the shape is mirrored in its own frame and its center and rotation follow the mirror. A text is not mirrored, so it stays readable: its box takes the mirrored place and its rotation is mirrored, on both axes.
- `public bool HasImage(IReadOnlyList<Shape> shapes)` - Whether an image is among the shapes, also inside a group. A corner handle and the size boxes then keep the proportions, so that pictures are not distorted by accident. Unlike PressToShape.App.Workspace.SelectionTransforms.NeedsUniformScale the side handles still stretch.
- `public bool KeepsProportions(IReadOnlyList<Shape> shapes, HandleType handle, bool shift)` - Whether dragging this handle keeps the ratio of width to height, as far as Shift and images decide it: Shift keeps it, except for a corner handle of a selection with an image, where it is the other way round.
- `public IReadOnlyList<Shape> Resize(IReadOnlyList<Shape> startShapes, SelectionFrame frame, HandleType handle, double pointerX, double pointerY, bool keepProportions, bool fromCenter)` - Resizes by dragging a handle to the pointer. A single shape scales in its turned frame, several shapes scale in the upright frame, each shape through the same scale. If a rotated shape is among several, the scale is uniform.
- `public IReadOnlyList<Shape> Rotate(IReadOnlyList<Shape> startShapes, SelectionFrame frame, double startX, double startY, double pointerX, double pointerY, bool snap)` - Rotates by dragging the rotate handle. A single shape gets the angle of the pointer around its center; with snap the resulting angle is a multiple of 15 degrees. Several shapes turn around the frame center by the angle the pointer moved (snapped in steps of 15 degrees), and each shape's own rotation changes by the same angle.
- `public IReadOnlyList<Shape> Move(IReadOnlyList<Shape> startShapes, double dx, double dy)` - Moves every shape by the distance.
- `public IReadOnlyList<Shape> SetPosition(IReadOnlyList<Shape> shapes, SelectionFrame frame, double? x, double? y)` - Moves the selection so the top left corner of its frame (the unturned box of a single shape, or the box around several) is at the given place. A null coordinate stays as it is.
- `public IReadOnlyList<Shape> SetSize(IReadOnlyList<Shape> shapes, SelectionFrame frame, double? width, double? height, bool keepProportions)` - Sets the width and height of the frame, keeping its top left corner in place (in the turned frame for a rotated single shape). A null value stays as it is. With keepProportions, or with an image among the shapes, the other side follows the ratio of the frame. Several shapes scale together, uniformly if one of them is rotated. Negative sizes are treated as 0.
- `public IReadOnlyList<Shape> SetRotation(IReadOnlyList<Shape> shapes, SelectionFrame frame, double angle)` - Sets the rotation to the angle. A single shape gets the angle itself. Several shapes turn together around the frame center by the angle (their frame counts as 0 degrees).
- `public IReadOnlyList<Shape> ResetRotation(IReadOnlyList<Shape> shapes)` - Sets the rotation of every shape to 0, each around its own center.

## SelectionValues (record)

`internal sealed record SelectionValues : IEquatable<SelectionValues>`

Source: `src/PressToShape.App/Workspace/SelectionValues.cs:59-108`

The values the Properties tab shows for a selection. Position and size are those of the selection frame (one shape: its own box, several or a group: the box around all of them, with rotation 0). Appearance values are those of the shapes below the groups and are mixed when they differ. Images count for the opacity only.

**Members**

- `public SelectionValues(double X, double Y, double Width, double Height, double Rotation, bool IsSingle, Mixed<Paint?> Fill, Mixed<Paint?> Stroke, Mixed<double> StrokeWidth, Mixed<double> Opacity, Mixed<StrokeCapType> StrokeCap, Mixed<StrokeJoinType> StrokeJoin, Mixed<StrokeDashType> DashType, Mixed<double> DashLength, Mixed<double> GapLength)` - The values the Properties tab shows for a selection. Position and size are those of the selection frame (one shape: its own box, several or a group: the box around all of them, with rotation 0). Appearance values are those of the shapes below the groups and are mixed when they differ. Images count for the opacity only.
- `public double X { get; init; }` - Left edge of the frame.
- `public double Y { get; init; }` - Top edge of the frame.
- `public double Width { get; init; }` - Width of the frame.
- `public double Height { get; init; }` - Height of the frame.
- `public double Rotation { get; init; }` - Rotation in degrees. 0 for several shapes.
- `public bool IsSingle { get; init; }` - Whether exactly one shape is selected.
- `public Mixed<Paint?> Fill { get; init; }` - Fill color or gradient, null inside means no fill.
- `public Mixed<Paint?> Stroke { get; init; }` - Stroke color or gradient, null inside means no stroke.
- `public Mixed<double> StrokeWidth { get; init; }` - Stroke width.
- `public Mixed<double> Opacity { get; init; }` - Opacity from 0 to 1.
- `public Mixed<StrokeCapType> StrokeCap { get; init; }` - How open ends of the stroke look.
- `public Mixed<StrokeJoinType> StrokeJoin { get; init; }` - How corners of the stroke look.
- `public Mixed<StrokeDashType> DashType { get; init; }` - The dash style of the stroke.
- `public Mixed<double> DashLength { get; init; }` - The dash of a custom style, 0 for the other styles.
- `public Mixed<double> GapLength { get; init; }` - The gap of a custom style, 0 for the other styles.
- `public SelectionValues? From(IReadOnlyList<Shape> shapes)` - The values of the shapes, or null for an empty list.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.Mixed<T>`

## ShapeClipboard (class)

`internal sealed class ShapeClipboard`

Source: `src/PressToShape.App/Workspace/ShapeClipboard.cs:12-48`

The shapes that were copied or cut. A copy kept by the app: nothing goes to the system clipboard. The shapes are immutable, so the clipboard holds them as they were when they were copied.

**Members**

- `public double PasteStep` - The distance in document units that each paste moves the shapes further.
- `public EventHandler? Changed` - Raised when the content changes.
- `public IReadOnlyList<Shape> Shapes { get; }` - The copied shapes in document order.
- `public bool IsEmpty { get; }` - Whether there is nothing to paste.
- `public void Set(IEnumerable<Shape> shapes)` - Replaces the content. The next paste starts at the first offset again.
- `public void Clear()` - Empties the clipboard.
- `public double NextPasteOffset()` - The offset for the next paste: 10 units for the first paste, 20 for the second, and so on.

## SimplifySession (class)

`internal sealed class SimplifySession`

Source: `src/PressToShape.App/Workspace/SimplifySession.cs:19-163`

Simplify while its bar is open: the paths of the selection are tried out at a strength and shown on the canvas. The document only changes with PressToShape.App.Workspace.SimplifySession.ApplyAsync. A change of the document, the selection or the tool closes the session.

**Members**

- `public double StartStrength` - The strength every session starts with: gentle, so the first preview barely changes the shape.
- `public SimplifySession(EditorState state, Func<Func<Dictionary<Guid, Shape>>, Task<Dictionary<Guid, Shape>>>? background = null)` - _(no documentation)_
- `public EventHandler? Changed` - Raised when the session opens or closes and when its numbers change.
- `public bool IsOpen { get; }` - _(no documentation)_
- `public double Strength { get; private set; }` - From 0, the gentlest, to 1.
- `public int NodesBefore { get; private set; }` - _(no documentation)_
- `public int NodesAfter { get; private set; }` - The nodes of the shown result.
- `public bool CanStart { get; }` - Whether a path is selected, also inside a selected group, that is shown and not locked, and no drag is going on.
- `public Task StartAsync()` - Opens the session for the selected paths and shows the first result.
- `public Task SetStrengthAsync(double strength)` - Tries the strength. Of several calls that overlap only the last one is shown.
- `public Task ApplyAsync()` - Makes the shown result the drawing, as one step, and closes. Nothing is recorded if no node is removed.
- `public void Close()` - Closes the session without a change.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.SimplifyBarViewModel`

## SizeText (class)

`internal static class SizeText`

Source: `src/PressToShape.App/Workspace/SizeText.cs:8-37`

An artboard size as the text of a number field in a unit: what New Document and Document Settings have in common.

**Members**

- `public bool TryGetPx(string text, SizeUnit unit, CultureInfo culture, out double px)` - _(no documentation)_
- `public string Format(double px, SizeUnit unit, CultureInfo culture)` - _(no documentation)_
- `public string Convert(string text, SizeUnit from, SizeUnit to, CultureInfo culture)` - The text in another unit. A value that is not a number is left as the user typed it.
- `public string? Error(string text, SizeUnit unit, ILocalizer localizer)` - The error under a field, or null. An empty field shows none.

## SizeUnit (enum)

`public enum SizeUnit`

Source: `src/PressToShape.App/Workspace/DocumentSize.cs:6-11`

A unit in which the user enters a document size.

**Members**

- `public Px` - _(no documentation)_
- `public Mm` - _(no documentation)_
- `public In` - _(no documentation)_

## SketchInteraction (class)

`internal sealed class SketchInteraction`

Source: `src/PressToShape.App/Workspace/SketchInteraction.cs:17-215`

One stroke of the pencil or the eraser on the active sketch layer. While it is drawn the canvas shows PressToShape.App.Workspace.EditorState.SketchPreview and the document stays as it is; PressToShape.App.Workspace.SketchInteraction.Finish records the stroke as one step.

**Members**

- `public SketchInteraction(EditorState state)` - _(no documentation)_
- `public bool CanPaint { get; }` - Whether the active layer is a sketch layer that can be painted on: shown and not locked.
- `public bool TryBegin(double x, double y, double? pressure, bool erase = false, bool straight = false)` - Starts a stroke here. Returns false, and does nothing, unless PressToShape.App.Workspace.SketchInteraction.CanPaint.
- `public void MoveTo(IReadOnlyList<BrushSample> samples, bool straight = false)` - The pointer moved through these positions, in document units. With straight the line is straight.
- `public void SetStraight(bool straight)` - Turns the line straight, or back into the freehand one, while the pointer rests.
- `public void Finish()` - Ends the line and records it, if it changed anything.
- `public void Fill(double x, double y)` - Fills the area at this position with the sketch color, as one step. Without enough memory the drawing stays as it is and the state reports it.
- `public void Cut(IReadOnlyList<(double X, double Y)> outline)` - Lets the pixels inside the outline float, to move, resize, turn or delete them.
- `public void Abandon()` - Drops a stroke in progress without a trace. Does nothing without one.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## SketchParts (enum)

`internal enum SketchParts`

Source: `src/PressToShape.App/Workspace/CanvasScene.cs:13-23`

What of the sketch layers a scene holds.

**Members**

- `public None` - Nothing: sketch layers are left out.
- `public Drawing` - What is drawn, without the reference pictures.
- `public All` - What is drawn and the reference pictures below it.

## SketchPreferences (class)

`internal sealed class SketchPreferences`

Source: `src/PressToShape.App/Workspace/SketchPreferences.cs:13-118`

The color of the sketch tools and the sizes of pencil and eraser, kept in the settings file. The stored values are untrusted: a missing or invalid value gives the default for that value. Every real change raises PressToShape.App.Workspace.SketchPreferences.Changed.

**Members**

- `public double MinSize` - _(no documentation)_
- `public double MaxPencilSize` - _(no documentation)_
- `public double MaxEraserSize` - _(no documentation)_
- `public double DefaultPencilSize` - _(no documentation)_
- `public double DefaultEraserSize` - _(no documentation)_
- `public Color DefaultColor` - Graphite.
- `public SketchPreferences(ISettingsStore? store = null)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after a value changed.
- `public Color Color { get; set; }` - The color of the pencil and of the fill.
- `public double PencilSize { get; set; }` - The width of the pencil in document units.
- `public double EraserSize { get; set; }` - The width of the eraser in document units.
- `public void PreviewColor(Color color)` - Changes the color without writing the settings file, while the color picker is still moving.
- `public void SaveColor()` - Writes the color to the settings file.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.Workspace.EditorState`

## SketchPreview (record)

`internal sealed record SketchPreview : IEquatable<SketchPreview>`

Source: `src/PressToShape.App/Workspace/SketchPreview.cs:7-7`

What the canvas shows of a sketch layer in place of the pixels in the document: during a stroke, or while a picture floats.

**Members**

- `public SketchPreview(Guid LayerId, SketchRaster Raster, FloatingSketch? Floating = null)` - What the canvas shows of a sketch layer in place of the pixels in the document: during a stroke, or while a picture floats.
- `public FloatingSketch? Floating { get; init; }` - _(no documentation)_
- `public Guid LayerId { get; init; }` - _(no documentation)_
- `public SketchRaster Raster { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.FloatingSketch`
- Depends on (constructor) `PressToShape.Core.Sketching.SketchRaster`

## SketchReferenceEditor (class)

`internal sealed class SketchReferenceEditor`

Source: `src/PressToShape.App/Workspace/SketchReferenceEditor.cs:12-103`

The reference picture of the active sketch layer: load or replace, place again, fade and remove.

**Members**

- `public SketchReferenceEditor(EditorState state)` - _(no documentation)_
- `public bool CanEdit { get; }` - Whether the active layer is a sketch layer that may be changed.
- `public ImageShape? Reference { get; }` - The reference picture of the active layer, or null.
- `public void Load(PictureData picture)` - Lets a new picture float, to place it as the reference. It takes the fade of the one it replaces.
- `public void Adjust()` - Lets the reference be moved, resized and turned again.
- `public void Remove()` - _(no documentation)_
- `public void SetFade(double opacity)` - Fades the reference, 0 to 1, as one step.
- `public void PreviewFade(double opacity)` - Shows this opacity without recording a step, while a slider moves. End it with PressToShape.App.Workspace.SketchReferenceEditor.CommitFade.
- `public void CommitFade()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## SmartBox (record)

`internal readonly record SmartBox : IEquatable<SmartBox>`

Source: `src/PressToShape.App/Workspace/SmartTargets.cs:11-11`

A box of an object that smart guides compare the dragged box with, in document units (the bounds of the turned outline).

**Members**

- `public SmartBox(Guid Id, Bounds Bounds)` - A box of an object that smart guides compare the dragged box with, in document units (the bounds of the turned outline).
- `public Bounds Bounds { get; init; }` - _(no documentation)_
- `public Guid Id { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Geometry.Bounds`

## SmartGap (record)

`internal readonly record SmartGap : IEquatable<SmartGap>`

Source: `src/PressToShape.App/Workspace/SmartTargets.cs:17-17`

A gap between two boxes on one axis: Size is its length, it runs from From to To along the axis, at Cross on the other axis (the middle of the part where the two boxes overlap).

**Members**

- `public SmartGap(double Size, double From, double To, double Cross)` - A gap between two boxes on one axis: Size is its length, it runs from From to To along the axis, at Cross on the other axis (the middle of the part where the two boxes overlap).
- `public double Cross { get; init; }` - _(no documentation)_
- `public double From { get; init; }` - _(no documentation)_
- `public double Size { get; init; }` - _(no documentation)_
- `public double To { get; init; }` - _(no documentation)_

## SmartMarker (record)

`internal readonly record SmartMarker : IEquatable<SmartMarker>`

Source: `src/PressToShape.App/Workspace/SmartMarker.cs:30-30`

One thing the canvas draws while a smart guide is active, in document units. A line along Axis (X: horizontal line, the x values change) from From to To at Cross on the other axis. A PressToShape.App.Workspace.SmartMarkerType.PathPoint is the point (From, Cross) and has no length.

**Members**

- `public SmartMarker(SmartMarkerType Type, SnapAxis Axis, double From, double To, double Cross, double Value)` - One thing the canvas draws while a smart guide is active, in document units. A line along Axis (X: horizontal line, the x values change) from From to To at Cross on the other axis. A PressToShape.App.Workspace.SmartMarkerType.PathPoint is the point (From, Cross) and has no length.
- `public SnapAxis Axis { get; init; }` - The axis the line runs along.
- `public double Cross { get; init; }` - The position on the other axis.
- `public double From { get; init; }` - Where the line starts along its axis.
- `public double To { get; init; }` - Where the line ends along its axis.
- `public SmartMarkerType Type { get; init; }` - What the marker shows.
- `public double Value { get; init; }` - The number to show next to the line (a distance or a size), or System.Double.NaN for none.

## SmartMarkerType (enum)

`internal enum SmartMarkerType`

Source: `src/PressToShape.App/Workspace/SmartMarker.cs:4-17`

What a smart marker shows.

**Members**

- `public Distance` - The distance between the dragged box and a neighbour: a measure line with a number.
- `public EqualGap` - A gap that is equal to another gap: a measure line with end ticks and a number.
- `public EqualSize` - A side of a box whose size equals the size of another box: a bracket along the side.
- `public PathPoint` - A segment middle or a crossing that a point snapped to: a small cross.

## SmartNeighbour (record)

`internal readonly record SmartNeighbour : IEquatable<SmartNeighbour>`

Source: `src/PressToShape.App/Workspace/SmartNeighbour.cs:11-11`

A box next to the dragged box: how far away it is and where the measure line between them runs.

**Members**

- `public SmartNeighbour(double Gap, double From, double To, double Cross)` - A box next to the dragged box: how far away it is and where the measure line between them runs.
- `public double Cross { get; init; }` - The middle of the part where the two boxes overlap on the other axis.
- `public double From { get; init; }` - Where the gap starts along the axis.
- `public double Gap { get; init; }` - The distance between the two boxes along the axis. More than 0.
- `public double To { get; init; }` - Where the gap ends along the axis.

## SmartNeighbours (class)

`internal static class SmartNeighbours`

Source: `src/PressToShape.App/Workspace/SmartNeighbour.cs:14-63`

Finds the box next to a dragged box. Pure function, used by the distance labels and the equal spacing snap.

**Members**

- `public SmartNeighbour? Nearest(Bounds dragged, SmartTargets targets, SnapAxis axis, bool before)` - The nearest box before (left, above) or after (right, below) the dragged box along the axis that is clear of it (a gap of more than 0) and overlaps it on the other axis. A dragged box without extent on the other axis overlaps a box it lies strictly inside of. null if there is none.
- `public SnapAxis Other(SnapAxis axis)` - The other axis.
- `public (double Start, double End) Span(Bounds bounds, SnapAxis axis)` - The start and the end of the bounds along the axis.

## SmartSize (record)

`internal readonly record SmartSize : IEquatable<SmartSize>`

Source: `src/PressToShape.App/Workspace/SmartTargets.cs:20-20`

The width or the height of a box.

**Members**

- `public SmartSize(double Size, Bounds Box)` - The width or the height of a box.
- `public Bounds Box { get; init; }` - _(no documentation)_
- `public double Size { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Geometry.Bounds`

## SmartSnap (class)

`internal static class SmartSnap`

Source: `src/PressToShape.App/Workspace/SmartSnap.cs:27-169`

The snaps of the smart guides that need the other objects: equal spacing and equal size. Each function returns candidates that PressToShape.App.Workspace.Snapper compares with the edge, guide and grid snaps. Pure functions; input that is not finite gives no candidate.

**Members**

- `public IReadOnlyList<SnapCandidate> EqualSpacing(Bounds dragged, SmartTargets targets, double tolerance, SpacingSides? x = null, SpacingSides? y = null)` - The equal spacing snaps for a dragged box, on both axes. A gap to the nearest neighbour on a side that is within the tolerance of a gap that exists between two other boxes snaps to that gap. A box with a neighbour on each side snaps to the middle between them when the two gaps are within the tolerance of being equal (each gap changes by half the difference, so the offset is that half). The markers show the gaps that are equal after the snap.
- `public IReadOnlyList<SnapCandidate> EqualSize(Bounds box, int directionX, int directionY, bool fromCenter, SmartTargets targets, double tolerance)` - The equal size snaps for a box that is being resized or drawn. On an axis where an edge moves (the direction is not 0) the width or height of the box snaps to the width or height of another box within the tolerance. The offset is for the pointer on that axis: the edge that the pointer drags moves by the size difference, and with fromCenter (both edges move) by half of it. The markers are a bracket along the side of the dragged box as it will be and one along the same side of the matching box.

## SmartTargets (class)

`internal sealed class SmartTargets`

Source: `src/PressToShape.App/Workspace/SmartTargets.cs:28-236`

What the smart guides compare a drag with, collected once at the press: the boxes of all visible objects that are not part of the drag, the gaps that exist between them, and their widths and heights. Hidden layers, hidden shapes and the members of hidden groups are left out, locked objects count. A group counts by its own box and its members count too. A group that is excluded gives no box of its own, its members are still visited. A gap is measured between a box and its nearest neighbour on a side that overlaps it on the other axis, so there are at most as many gaps as boxes.

**Members**

- `public SmartTargets Empty { get; }` - No boxes, gaps or sizes.
- `public IReadOnlyList<SmartBox> Boxes { get; }` - The boxes, in document order.
- `public IReadOnlyList<SmartGap> Gaps(SnapAxis axis)` - The gaps between boxes along an axis (X: between boxes side by side), ordered by size.
- `public IReadOnlyList<SmartSize> Sizes(SnapAxis axis)` - The widths of the boxes (axis X) or the heights (axis Y), ordered by size.
- `public SmartTargets Collect(Document document, IReadOnlySet<Guid> excludedIds)` - Collects the targets of a document.
- `public IReadOnlyList<SmartGap> FindGaps(SnapAxis axis, double size, double tolerance, int max)` - The gaps on the axis whose size is within the tolerance (inclusive) of the size, the nearest size first, at most max. Nothing for a size or tolerance that is not finite.
- `public SmartSize? FindSize(SnapAxis axis, double size, double tolerance)` - The nearest width (axis X) or height (axis Y) of a box within the tolerance (inclusive) of the size, or null. Of two at the same distance the smaller one wins.

## SnapAxis (enum)

`internal enum SnapAxis`

Source: `src/PressToShape.App/Workspace/SnapAxis.cs:4-11`

The axis a snap works on.

**Members**

- `public X` - Horizontal positions: a vertical guide line stands at an x value.
- `public Y` - Vertical positions: a horizontal guide line stands at a y value.

## SnapCandidate (record)

`internal sealed record SnapCandidate : IEquatable<SnapCandidate>`

Source: `src/PressToShape.App/Workspace/SnapTypes.cs:44-44`

A snap that a smart guide offers on one axis: move the dragged box by Offset and show the Markers. PressToShape.App.Workspace.Snapper compares it with the other snaps of that axis.

**Members**

- `public SnapCandidate(SnapAxis Axis, double Offset, IReadOnlyList<SmartMarker> Markers)` - A snap that a smart guide offers on one axis: move the dragged box by Offset and show the Markers. PressToShape.App.Workspace.Snapper compares it with the other snaps of that axis.
- `public SnapAxis Axis { get; init; }` - The axis the offset is on.
- `public IReadOnlyList<SmartMarker> Markers { get; init; }` - What to draw while the snap is active.
- `public double Offset { get; init; }` - How far to move, in document units.

**Relationships**

- Injected into `PressToShape.App.Workspace.Snapper.AxisSnap`

## SnapGuide (record)

`internal readonly record SnapGuide : IEquatable<SnapGuide>`

Source: `src/PressToShape.App/Workspace/SnapTypes.cs:22-22`

A guide line to draw while a point is snapped to an object. All numbers are document units.

**Members**

- `public SnapGuide(SnapAxis Axis, double Position, double From, double To)` - A guide line to draw while a point is snapped to an object. All numbers are document units.
- `public SnapAxis Axis { get; init; }` - X for a vertical line at an x position, Y for a horizontal line at a y position.
- `public double From { get; init; }` - Where the line starts along the other axis.
- `public double Position { get; init; }` - The x or the y of the line.
- `public double To { get; init; }` - Where the line ends along the other axis.

## SnapPreferences (class)

`internal sealed class SnapPreferences`

Source: `src/PressToShape.App/Workspace/SnapPreferences.cs:12-170`

The grid, snapping and ruler switches and the grid spacing, kept in the settings file. They are user settings, not part of the document. The stored values are untrusted: a missing, damaged or invalid value gives the default for that value. A setter that gets an invalid spacing keeps the old one. Every real change is saved at once and raises PressToShape.App.Workspace.SnapPreferences.Changed.

**Members**

- `public double MinSpacing` - The smallest grid spacing, in document units.
- `public double MaxSpacing` - The largest grid spacing, in document units.
- `public double DefaultSpacing` - The grid spacing of a new installation, in document units.
- `public bool DefaultShowGrid` - Whether the grid is shown on a new installation.
- `public bool DefaultSnapToGrid` - Whether points snap to the grid on a new installation.
- `public bool DefaultSnapToObjects` - Whether points snap to other objects on a new installation.
- `public bool DefaultSmartGuides` - Whether the smart guides are on in a new installation.
- `public bool DefaultShowGuides` - Whether the ruler guides are shown on a new installation.
- `public SnapPreferences(ISettingsStore store, bool defaultShowRulers = true, bool persist = true)` - _(no documentation)_
- `public SnapPreferences InMemory(bool defaultShowRulers = true)` - Preferences that are kept only in memory, with the defaults. For a state that has no settings file, such as most tests.
- `public EventHandler? Changed` - Raised after a value changed.
- `public bool ShowGrid { get; set; }` - Whether the grid is drawn.
- `public bool SnapToGrid { get; set; }` - Whether points snap to the grid lines.
- `public bool SnapToObjects { get; set; }` - Whether points snap to the edges, centers and nodes of other objects.
- `public bool ShowRulers { get; set; }` - Whether the rulers are shown.
- `public bool SmartGuides { get; set; }` - Whether distance labels, equal spacing, equal size and the segment middles and crossings are on.
- `public bool ShowGuides { get; set; }` - Whether the ruler guides are drawn, can be moved and are snapped to.
- `public double GridSpacing { get; set; }` - The distance between grid lines in document units, from PressToShape.App.Workspace.SnapPreferences.MinSpacing to PressToShape.App.Workspace.SnapPreferences.MaxSpacing. An invalid value is ignored.
- `public bool IsValidSpacing(double value)` - Whether a value is a usable grid spacing.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.Tests.SettingsViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Injected into `PressToShape.App.Workspace.EditorState`

## SnapResult (record)

`internal sealed record SnapResult : IEquatable<SnapResult>`

Source: `src/PressToShape.App/Workspace/SnapTypes.cs:25-35`

The correction a snap gives: add the offsets to the dragged position. The guides are the object targets that were hit.

**Members**

- `public SnapResult(double OffsetX, double OffsetY, IReadOnlyList<SnapGuide> Guides)` - The correction a snap gives: add the offsets to the dragged position. The guides are the object targets that were hit.
- `public IReadOnlyList<SnapGuide> Guides { get; init; }` - _(no documentation)_
- `public double OffsetX { get; init; }` - _(no documentation)_
- `public double OffsetY { get; init; }` - _(no documentation)_
- `public IReadOnlyList<SmartMarker> Markers { get; init; }` - The markers of the smart guide snap that won on an axis, to draw while the drag lasts.
- `public IReadOnlyList<Guid> ActiveGuideIds { get; init; }` - The ids of the ruler guides the drag snapped to. The canvas draws them as active.
- `public SnapResult None { get; }` - No snap: no offset and no guide.

## SnapSettings (record)

`internal readonly record SnapSettings : IEquatable<SnapSettings>`

Source: `src/PressToShape.App/Workspace/SnapTypes.cs:10-15`

Which snaps are on and the grid spacing, as PressToShape.App.Workspace.Snapper needs them.

**Members**

- `public SnapSettings(bool SnapToGrid, bool SnapToObjects, double GridSpacing)` - Which snaps are on and the grid spacing, as PressToShape.App.Workspace.Snapper needs them.
- `public double GridSpacing { get; init; }` - The distance between grid lines in document units.
- `public bool SnapToGrid { get; init; }` - Whether points snap to grid lines.
- `public bool SnapToObjects { get; init; }` - Whether points snap to the targets of other objects.
- `public SnapSettings From(SnapPreferences preferences)` - The current state of the preferences.

## SnapTarget (record)

`internal readonly record SnapTarget : IEquatable<SnapTarget>`

Source: `src/PressToShape.App/Workspace/SnapTargets.cs:33-33`

One position that a point can snap to on one axis. From and To are the extent of the target along the other axis, so a guide line can start and end at the target. Id is the id of a ruler guide (type PressToShape.App.Workspace.SnapTargetType.Guide).

**Members**

- `public SnapTarget(double Value, SnapTargetType Type, double From, double To, Guid? Id = null)` - One position that a point can snap to on one axis. From and To are the extent of the target along the other axis, so a guide line can start and end at the target. Id is the id of a ruler guide (type PressToShape.App.Workspace.SnapTargetType.Guide).
- `public double From { get; init; }` - _(no documentation)_
- `public Guid? Id { get; init; }` - _(no documentation)_
- `public double To { get; init; }` - _(no documentation)_
- `public SnapTargetType Type { get; init; }` - _(no documentation)_
- `public double Value { get; init; }` - _(no documentation)_

## SnapTargetType (enum)

`internal enum SnapTargetType`

Source: `src/PressToShape.App/Workspace/SnapTargets.cs:11-27`

What a snap target is.

**Members**

- `public BoxEdge` - An edge of the bounding box of a shape or group.
- `public BoxCenter` - The center line of the bounding box of a shape or group.
- `public PathNode` - The anchor of a path node.
- `public Artboard` - An edge or center line of the artboard.
- `public Guide` - A ruler guide of the document. It wins a tie with the other types.

## SnapTargets (class)

`internal sealed class SnapTargets`

Source: `src/PressToShape.App/Workspace/SnapTargets.cs:41-225`

The positions a drag can snap to, collected once at the press of a drag so that the pointer moves only search them. For every visible shape and group that is not excluded: the edges and the center of its bounding box (the box of the turned outline) and, for a path, its anchor nodes with the rotation applied. The artboard adds its edges and its center lines. Hidden shapes, shapes of hidden groups and hidden layers are no targets, locked shapes are. A group that is excluded gives no box of its own, its members are still visited.

**Members**

- `public SnapTargets Empty { get; }` - No targets.
- `public IReadOnlyList<SnapTarget> X { get; }` - The targets on the x axis, ordered by value.
- `public IReadOnlyList<SnapTarget> Y { get; }` - The targets on the y axis, ordered by value.
- `public SnapTargets Collect(Document document, IReadOnlySet<Guid> excludedIds, bool includeGuides = false)` - Collects the targets of a document.
- `public SnapTargets WithNodes(IEnumerable<(double X, double Y)> nodes)` - These targets and the given anchor positions (document units) as node targets: the nodes of a path that is drawn or edited.
- `public bool TryFindNearest(SnapAxis axis, double value, double tolerance, out SnapTarget nearest)` - The target on the axis that is nearest to the value, if one is within the tolerance (inclusive). Of two targets at the same distance the one with the smaller value wins, and a ruler guide wins over the others at the same value.

## Snapper (class)

`internal static class Snapper`

Source: `src/PressToShape.App/Workspace/Snapper.cs:14-215`

Finds the correction that makes a dragged point or box line up with a target. The x axis and the y axis snap on their own. On an axis the nearest object target within the tolerance wins; only when there is none the nearest grid line does, so an object target beats a grid line that is nearer. Of several candidates (the left edge, the center and the right edge of a box) the one with the smallest distance to a target decides. The tolerance is PressToShape.App.Workspace.Snapper.TolerancePixels on the screen, so it feels the same at every zoom. Pure functions: no input that is not finite gives NaN or infinity, it gives no snap.

**Members**

- `public double TolerancePixels` - How close, in screen pixels, a point must be to a target or a grid line to snap.
- `public IReadOnlyList<double> CandidatesX(Bounds bounds)` - The left edge, the center and the right edge of the bounds: the candidates on the x axis.
- `public IReadOnlyList<double> CandidatesY(Bounds bounds)` - The top edge, the center and the bottom edge of the bounds: the candidates on the y axis.
- `public SnapResult Snap(IReadOnlyList<double> xCandidates, IReadOnlyList<double> yCandidates, SnapTargets? targets, SnapSettings settings, double zoomPercent, Bounds? dragged = null, IReadOnlyList<SnapCandidate>? extras = null)` - The offsets that put the best candidate on a target or a grid line, and the guide lines of the object targets that were hit.

## SpacingSides (record)

`internal readonly record SpacingSides : IEquatable<SpacingSides>`

Source: `src/PressToShape.App/Workspace/SmartSnap.cs:8-21`

Which equal spacing snaps apply on an axis: the gap before the box (left, above), the gap after it, and the middle between the two.

**Members**

- `public SpacingSides(bool Before, bool After, bool Centered)` - Which equal spacing snaps apply on an axis: the gap before the box (left, above), the gap after it, and the middle between the two.
- `public bool After { get; init; }` - _(no documentation)_
- `public bool Before { get; init; }` - _(no documentation)_
- `public bool Centered { get; init; }` - _(no documentation)_
- `public SpacingSides All { get; }` - All three.
- `public SpacingSides None { get; }` - None: the axis is skipped.
- `public SpacingSides AfterOnly { get; }` - Only the gap after the box: for a resize that drags the right or the bottom edge.
- `public SpacingSides BeforeOnly { get; }` - Only the gap before the box: for a resize that drags the left or the top edge.

## StoredPaletteActions (class)

`internal sealed class StoredPaletteActions`

Source: `src/PressToShape.App/Workspace/StoredPaletteActions.cs:15-119`

Loads a stored palette into the swatches of the drawing and stores the swatches as a palette.

**Members**

- `public StoredPaletteActions(EditorState state, IPaletteStore? store, IMessageDialogs messages, ILocalizer localizer, Func<string> suggestedName, Action? finishEditing = null)` - _(no documentation)_
- `public bool CanStore { get; }` - Whether palettes can be stored on this device.
- `public IReadOnlyList<string> Names { get; }` - The names of the palettes that can be loaded, the built-in one first.
- `public Task<bool> AddAskingAsync(PaletteLibrary library, IMessageDialogs messages, string name, IReadOnlyCollection<Color> colors)` - Adds a palette to the library, and asks what to do if the name is taken. Returns false if the user cancels. The library is not saved.
- `public Task LoadAsync(string name)` - Puts the colors of a stored palette into the swatches, as one undo step.
- `public Task SaveAsync()` - Asks for a name and stores the swatches under it.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Settings.IPaletteStore`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`

## SvgLoader (class)

`internal sealed class SvgLoader`

Source: `src/PressToShape.App/Workspace/SvgLoader.cs:17-100`

Reads SVG files and texts for opening, importing and pasting, off the calling context, and words what the user is told about them.

**Members**

- `public SvgLoader(ITextMeasurer measurer, IPictureImporter pictures, ILocalizer localizer)` - _(no documentation)_
- `public bool IsSvg(byte[] file)` - Whether the content of a file is SVG, plain or compressed.
- `public bool IsSvgText(string? text)` - Whether a text, such as one on the clipboard, is SVG.
- `public Task<SvgImportResult> ReadAsync(byte[] file, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_
- `public string ReasonOf(SvgImportError error)` - Why nothing was read.
- `public string? MessageOf(IReadOnlyList<SvgNote> notes, string? name)` - The one message about what was left out or changed, or null if everything was read as it was.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IPictureImporter`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.Workspace.DocumentFileService`
- Injected into `PressToShape.App.Workspace.ImageImport`

## TextDefaults (record)

`internal sealed record TextDefaults : IEquatable<TextDefaults>`

Source: `src/PressToShape.App/Workspace/TextDefaults.cs:15-57`

The formatting of the next text that is created: what the user chose last. Editor state, not part of the document.

**Members**

- `public TextDefaults(string FontFamily, double FontSize, bool IsBold, bool IsItalic, TextAlignType Alignment, double LineSpacing, double LetterSpacing)` - The formatting of the next text that is created: what the user chose last. Editor state, not part of the document.
- `public string FontFamily { get; init; }` - The font family name.
- `public double FontSize { get; init; }` - The font size.
- `public bool IsBold { get; init; }` - Whether the font is bold.
- `public bool IsItalic { get; init; }` - Whether the font is italic.
- `public TextAlignType Alignment { get; init; }` - The alignment of the lines.
- `public double LineSpacing { get; init; }` - The line spacing multiplier.
- `public double LetterSpacing { get; init; }` - The letter spacing.
- `public TextDefaults Initial { get; }` - The formatting before the user chose anything: the defaults of PressToShape.Core.Shapes.TextShape.
- `public TextDefaults With(TextFormatChange change)` - These defaults with the values of the change that are set. Invalid values are not checked here, the text checks them.
- `public TextShape NewText(double x, double y, double width, double height, bool isArea, string content, Appearance appearance)` - A new text at the position with these formatting values, the given content and appearance.

## TextEditOutcome (enum)

`internal enum TextEditOutcome`

Source: `src/PressToShape.App/Workspace/TextEditSession.cs:7-20`

What leaving the editing of a text does to the document.

**Members**

- `public None` - Nothing: an existing text is as it was, or a new text stayed empty.
- `public Create` - A new text with content is added. The text was not in the document while it was edited.
- `public Update` - The content, the format or the color of an existing text changed.
- `public Delete` - An existing text became empty, so it is removed.

## TextEditResult (class)

`internal static class TextEditResult`

Source: `src/PressToShape.App/Workspace/TextEditResult.cs:13-53`

What ending a text edit does to a document. The commit of the edit and the recovery copy of a running edit both use it, so they cannot differ.

**Members**

- `public Document Apply(Document document, TextEditSession session, Guid activeLayerId, ITextMeasurer? measurer)` - The document with the edited text in it: a new text added to the layer, the content of an existing one replaced, or an emptied one removed. Returns the same instance when the edit changes nothing, also when the layer cannot take a new text.
- `public Document Snapshot(EditorState state, ITextMeasurer? measurer)` - The drawing as it would be kept now: the last recorded step, so a drag or preview that is still going on is left out, with a running text edit applied. Neither the state nor its history changes.

## TextEditSession (class)

`internal sealed class TextEditSession`

Source: `src/PressToShape.App/Workspace/TextEditSession.cs:26-113`

The editing of one text. It keeps the text that is edited with its draft content, and decides at the end what happens to the document, so the whole editing is one history step. The document is not touched while typing.

**Members**

- `public TextEditSession(TextShape text, bool isNew)` - Starts editing.
- `public TextShape Text { get; private set; }` - The text with its draft content.
- `public bool IsNew { get; }` - Whether the text was created by this session and is not in the document yet.
- `public Guid TextId { get; }` - The id of the text.
- `public void SetContent(string content)` - Replaces the draft content.
- `public bool IsRestyled { get; }` - Whether the format or the color of the draft differs from the text the editing started with.
- `public void SetFormat(TextFormatChange change)` - Gives the draft the format. The content is kept; the box is not measured again here.
- `public void SetAppearance(Func<Appearance, Appearance> change)` - Changes fill, stroke or another part of the look of the draft.
- `public TextShape WithStyleOf(TextShape text)` - The given text with the format and the look of the draft, its content and box kept.
- `public void SetBox(double x, double y, double width, double height)` - Replaces the draft with a text of another size or box, for example after it was measured. The content is kept.
- `public TextEditOutcome Outcome { get; }` - What ending the editing now does to the document.

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.TextShape`

## TickType (enum)

`internal enum TickType`

Source: `src/PressToShape.App/Workspace/RulerTick.cs:3-8`

_(no documentation)_

**Members**

- `public Major` - _(no documentation)_
- `public Medium` - _(no documentation)_
- `public Minor` - _(no documentation)_

## Tool (enum)

`internal enum Tool`

Source: `src/PressToShape.App/Workspace/Tool.cs:4-28`

The drawing and editing tools shown in the tool column.

**Members**

- `public Select` - _(no documentation)_
- `public DirectSelect` - _(no documentation)_
- `public Pen` - _(no documentation)_
- `public Brush` - _(no documentation)_
- `public Node` - _(no documentation)_
- `public Width` - _(no documentation)_
- `public Eraser` - _(no documentation)_
- `public Knife` - _(no documentation)_
- `public Scissors` - _(no documentation)_
- `public Text` - _(no documentation)_
- `public Rectangle` - _(no documentation)_
- `public Ellipse` - _(no documentation)_
- `public Eyedropper` - _(no documentation)_
- `public Gradient` - _(no documentation)_
- `public Hand` - _(no documentation)_
- `public Zoom` - _(no documentation)_
- `public Pencil` - _(no documentation)_
- `public SketchEraser` - _(no documentation)_
- `public Fill` - _(no documentation)_
- `public Lasso` - _(no documentation)_

## ToolDefinition (record)

`internal sealed record ToolDefinition : IEquatable<ToolDefinition>`

Source: `src/PressToShape.App/Workspace/ToolDefinition.cs:14-21`

Display data for one tool: name, optional single-key shortcut, icon, and the layers it works on.

**Members**

- `public ToolDefinition(Tool Tool, string Name, char? ShortcutKey, MaterialIconKind Icon, ToolLayers Layers = Shapes)` - Display data for one tool: name, optional single-key shortcut, icon, and the layers it works on.
- `public MaterialIconKind Icon { get; init; }` - _(no documentation)_
- `public ToolLayers Layers { get; init; }` - _(no documentation)_
- `public string Name { get; init; }` - _(no documentation)_
- `public char? ShortcutKey { get; init; }` - _(no documentation)_
- `public Tool Tool { get; init; }` - _(no documentation)_
- `public bool Fits(bool sketch)` - Whether the tool is offered while a sketch layer is active, or else while a layer of shapes is.
- `public string ToolTip { get; }` - Tooltip text such as "Select (V)", or just the name when there is no shortcut.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Editor.ToolItemViewModel`

## ToolDefinitions (class)

`internal static class ToolDefinitions`

Source: `src/PressToShape.App/Workspace/ToolDefinitions.cs:9-46`

The ordered list of tools, in the order shown in the mockup, with Illustrator-style shortcuts.

**Members**

- `public IReadOnlyList<ToolDefinition> All { get; }` - _(no documentation)_
- `public ToolDefinition Get(Tool tool)` - _(no documentation)_
- `public ToolDefinition? FindByShortcut(char key, bool sketch = false)` - Finds the tool for a shortcut key, ignoring case, among the tools of a sketch layer or of a layer of shapes. Returns null for unknown keys.

## ToolFavorites (class)

`internal sealed class ToolFavorites`

Source: `src/PressToShape.App/Workspace/ToolFavorites.cs:14-93`

The favorite tools of the tablet layout, one set for layers of shapes and one for sketch layers, in the order they were pinned and kept in the settings file. The stored values are untrusted: a missing or damaged value gives the defaults, and entries that are unknown, twice there, of the other layer type or beyond PressToShape.App.Workspace.ToolFavorites.Limit are skipped. An empty list stays empty. Every change is saved at once.

**Members**

- `public int Limit` - The most tools a set holds.
- `public ToolFavorites(ISettingsStore store)` - _(no documentation)_
- `public EventHandler? Changed` - Raised after a set changed.
- `public IReadOnlyList<Tool> Get(bool sketch)` - The set for a sketch layer or for a layer of shapes.
- `public bool TryToggle(Tool tool, bool sketch)` - Pins the tool at the end of the set, or unpins it.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ToolMenuViewModel`

## ToolLayers (enum)

`internal enum ToolLayers`

Source: `src/PressToShape.App/Workspace/ToolDefinition.cs:6-11`

On which layers a tool works.

**Members**

- `public Shapes` - _(no documentation)_
- `public Sketch` - _(no documentation)_
- `public Both` - _(no documentation)_

## ToolMenuGroup (record)

`internal sealed record ToolMenuGroup : IEquatable<ToolMenuGroup>`

Source: `src/PressToShape.App/Workspace/ToolMenuGroups.cs:7-7`

A titled group of the tool menu. The title is English and translated when it is shown.

**Members**

- `public ToolMenuGroup(string Title, IReadOnlyList<Tool> Tools)` - A titled group of the tool menu. The title is English and translated when it is shown.
- `public string Title { get; init; }` - _(no documentation)_
- `public IReadOnlyList<Tool> Tools { get; init; }` - _(no documentation)_

## ToolMenuGroups (class)

`internal static class ToolMenuGroups`

Source: `src/PressToShape.App/Workspace/ToolMenuGroups.cs:10-29`

The groups of the tool menu of the tablet layout, in order.

**Members**

- `public IReadOnlyList<ToolMenuGroup> For(bool sketch)` - The groups for a sketch layer or for a layer of shapes.

## ToolSelection (class)

`internal static class ToolSelection`

Source: `src/PressToShape.App/Workspace/ToolSelection.cs:12-30`

Whether the selection stays when the user chooses a tool. A drawing tool starts something new, so nothing stays selected, unless it can work on what is selected: the Pen and the Brush add to a path, and the Node and Width tools edit shapes that are or convert to paths.

**Members**

- `public bool Keeps(Tool tool, EditorState state)` - _(no documentation)_

## ToolbarOverflow (class)

`internal static class ToolbarOverflow`

Source: `src/PressToShape.App/Workspace/ToolbarOverflow.cs:8-34`

Decides how many toolbar groups fit. The groups that do not fit are the last ones.

**Members**

- `public int CountFitting(IReadOnlyList<double> widths, double spacing, double available, double buttonWidth)` - _(no documentation)_

## TouchGestureStep (record)

`internal readonly record TouchGestureStep : IEquatable<TouchGestureStep>`

Source: `src/PressToShape.App/Workspace/TouchGestureStep.cs:10-19`

One decision of the PressToShape.App.Workspace.TouchGestureTracker. All positions are screen positions of the canvas.

**Members**

- `public TouchGestureStep(TouchGestureStepType Type, double X = 0, double Y = 0, double TargetZoom = 0, double PreviousMidX = 0, double PreviousMidY = 0)` - One decision of the PressToShape.App.Workspace.TouchGestureTracker. All positions are screen positions of the canvas.
- `public TouchGestureStepType Type { get; init; }` - What to do.
- `public double X { get; init; }` - The position of the press, move or release, or the midpoint of the two fingers for a gesture.
- `public double Y { get; init; }` - See X.
- `public double TargetZoom { get; init; }` - For a gesture: the zoom in percent, within the zoom range.
- `public double PreviousMidX { get; init; }` - For a gesture: the midpoint of the two fingers before this event.
- `public double PreviousMidY { get; init; }` - For a gesture: see PreviousMidX.
- `public TouchGestureStep Ignored { get; }` - _(no documentation)_

## TouchGestureStepType (enum)

`internal enum TouchGestureStepType`

Source: `src/PressToShape.App/Workspace/TouchGestureStepType.cs:4-26`

What the canvas has to do after a touch event, as decided by PressToShape.App.Workspace.TouchGestureTracker.

**Members**

- `public Ignore` - Nothing. The finger is not used.
- `public NotTracked` - The event is not a finger (mouse or pen). The caller handles it as usual.
- `public Press` - The first finger went down: the active tool acts, like a mouse press at X, Y.
- `public Move` - The first finger moved: like a mouse move at X, Y.
- `public Release` - The first finger went up: like a mouse release at X, Y.
- `public CancelPress` - The one-finger action that was running must be cancelled without a result, because a second finger arrived or the gesture was cancelled.
- `public Gesture` - Two fingers moved: zoom to TargetZoom around the previous midpoint, then move the view by the midpoint's change.

## TouchGestureTracker (class)

`internal sealed class TouchGestureTracker`

Source: `src/PressToShape.App/Workspace/TouchGestureTracker.cs:13-147`

Decides what the fingers on the canvas mean. One finger acts with the active tool, like the mouse. A second finger cancels that action (so nothing stray stays in the drawing) and the two fingers then move and zoom the view around their midpoint. When a finger of the two lifts, the rest is ignored until every finger is up, so a lifting hand does not draw. Mouse and pen are not tracked. The tracker works on plain numbers and holds no document or view state. A pointer id only has to be unique from a finger's press to its release.

**Members**

- `public bool IsGestureActive { get; }` - Whether two fingers are moving the view right now.
- `public TouchGestureStep PointerDown(int id, InputPointerType type, double x, double y, double currentZoomPercent)` - _(no documentation)_
- `public TouchGestureStep PointerMove(int id, double x, double y)` - _(no documentation)_
- `public TouchGestureStep PointerUp(int id, double x, double y)` - _(no documentation)_
- `public TouchGestureStep Cancel()` - The system took the fingers away (for example the pointer capture was lost). Forgets every finger. A running one-finger action must be cancelled.

## UnreadableCopy (record)

`internal sealed record UnreadableCopy : IEquatable<UnreadableCopy>`

Source: `src/PressToShape.App/Workspace/RecoveryMigration.cs:15-15`

A recovery copy that cannot be read. It stays where it is, held, until the user deletes it.

**Members**

- `public UnreadableCopy(IOrphanedCopy Copy, string? Name, DateTimeOffset? WrittenAt)` - A recovery copy that cannot be read. It stays where it is, held, until the user deletes it.
- `public IOrphanedCopy Copy { get; init; }` - The copy.
- `public string? Name { get; init; }` - The name of the drawing's file, or null when it is not known.
- `public DateTimeOffset? WrittenAt { get; init; }` - When the copy was written, or null when it is not known.

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IOrphanedCopy`

## ViewGeometry (class)

`internal static class ViewGeometry`

Source: `src/PressToShape.App/Workspace/ViewGeometry.cs:10-85`

The math of the view over the drawing, on plain numbers in screen pixels: where the artboard is, how far the view may be moved, and what a zoom around a point does. The view offset (pan) is the distance of the artboard from its centered position. Non-finite input (devices can send it) never produces NaN or infinity.

**Members**

- `public double MinimumVisible` - The part of the artboard, in screen pixels, that must stay visible on each axis.
- `public double WheelStep` - The distance the view moves for a wheel delta of 1, in screen pixels.
- `public double WheelZoomFactor` - The zoom factor for a wheel delta of 1.
- `public double Origin(double viewport, double artboardScreen, double pan)` - The screen position of the artboard's edge on one axis. The artboard is centered, then moved by the offset.
- `public double PanLimit(double viewport, double artboardScreen)` - How far the offset may go in each direction, so that at least PressToShape.App.Workspace.ViewGeometry.MinimumVisible pixels of the artboard (or all of it, if it is smaller) stay in view. Without a known viewport (zero or less) there is no limit.
- `public double ClampPan(double pan, double viewport, double artboardScreen)` - Limits the offset to what PressToShape.App.Workspace.ViewGeometry.PanLimit allows. A non-finite offset becomes zero.
- `public double PanAfterZoom(double pan, double viewport, double oldZoom, double newZoom, double artboardDocumentSize, double anchor)` - The offset that keeps the document point under anchor (a screen position on this axis) at the same place when the zoom changes. The result is not limited yet, call PressToShape.App.Workspace.ViewGeometry.ClampPan with the new artboard size.
- `public double WheelZoom(double zoomPercent, double deltaY)` - The zoom after a wheel turn: zoom * 1.1^deltaY, kept in the zoom range. Non-finite input leaves the zoom unchanged.

## WidthHandles (class)

`internal static class WidthHandles`

Source: `src/PressToShape.App/Workspace/WidthHandles.cs:33-175`

Where the width points and their handles are. The paths are the ones on the screen (rotation applied, see PressToShape.App.Workspace.EditablePath.AsOnScreen). Used for the hit tests and for drawing.

**Members**

- `public double GrabSize` - The size of the area that grabs a point or a handle with a mouse or a pen, in screen pixels.
- `public double TouchGrabSize` - The same for a finger.
- `public IReadOnlyList<WidthPointGeometry> Of(IReadOnlyList<PathShape> paths, double zoomPercent, HandleLayout layout)` - The width points of the paths.
- `public WidthHit Hit(IReadOnlyList<PathShape> paths, double x, double y, double zoomPercent, double grabSize, HandleLayout layout)` - The point or handle nearest to the position, or else the line under it.
- `public (double Position, double Distance) Nearest(DocumentSubPath line, double x, double y)` - The place of a sub-path nearest to the position, and its distance.
- `public ((double X, double Y) Center, (double X, double Y) Normal) At(DocumentSubPath line, double position)` - The point at a position of a sub-path and the unit direction across the line there.
- `public double StrokeWidthOf(Shape shape)` - The stroke width that width factors count against. A shape that gets its first point with a width of 0 gets 1.

## WidthHit (record)

`internal readonly record WidthHit : IEquatable<WidthHit>`

Source: `src/PressToShape.App/Workspace/WidthHandles.cs:27-27`

What the Width tool has under the pointer.

**Members**

- `public WidthHit(WidthHitType Type, WidthPointRef Ref, double Position, int Side)` - What the Width tool has under the pointer.
- `public double Position { get; init; }` - The position on the sub-path, for a hit on the line.
- `public WidthPointRef Ref { get; init; }` - _(no documentation)_
- `public int Side { get; init; }` - +1 or -1 for the handle along or against the normal.
- `public WidthHitType Type { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.WidthPointRef`

## WidthHitType (enum)

`internal enum WidthHitType`

Source: `src/PressToShape.App/Workspace/WidthHandles.cs:8-14`

_(no documentation)_

**Members**

- `public None` - _(no documentation)_
- `public Point` - _(no documentation)_
- `public Handle` - _(no documentation)_
- `public Line` - _(no documentation)_

## WidthPointGeometry (record)

`internal sealed record WidthPointGeometry : IEquatable<WidthPointGeometry>`

Source: `src/PressToShape.App/Workspace/WidthHandles.cs:17-22`

A width point in document units, with the direction across its line and its two handles.

**Members**

- `public WidthPointGeometry(WidthPointRef Ref, (double X, double Y) Center, (double X, double Y) Normal, (double X, double Y) First, (double X, double Y) Second)` - A width point in document units, with the direction across its line and its two handles.
- `public WidthPointRef Ref { get; init; }` - _(no documentation)_
- `public (double X, double Y) Center { get; init; }` - _(no documentation)_
- `public (double X, double Y) Normal { get; init; }` - _(no documentation)_
- `public (double X, double Y) First { get; init; }` - _(no documentation)_
- `public (double X, double Y) Second { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.WidthPointRef`

## WidthPointRef (record)

`internal readonly record WidthPointRef : IEquatable<WidthPointRef>`

Source: `src/PressToShape.App/Workspace/WidthPointRef.cs:6-6`

One width point of a path: the shape, the sub-path and the index of the point on it.

**Members**

- `public WidthPointRef(Guid ShapeId, int SubPath, int Index)` - One width point of a path: the shape, the sub-path and the index of the point on it.
- `public int Index { get; init; }` - _(no documentation)_
- `public Guid ShapeId { get; init; }` - _(no documentation)_
- `public int SubPath { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.Workspace.WidthHit`
- Injected into `PressToShape.App.Workspace.WidthPointGeometry`

## WindowPlacement (record)

`internal sealed record WindowPlacement : IEquatable<WindowPlacement>`

Source: `src/PressToShape.App/Workspace/WindowPlacement.cs:18-103`

Where the window was: its position in screen pixels and its size in window units, both of the window when it is not maximized.

**Members**

- `public WindowPlacement(int X, int Y, double Width, double Height, bool Maximized)` - Where the window was: its position in screen pixels and its size in window units, both of the window when it is not maximized.
- `public double Height { get; init; }` - _(no documentation)_
- `public bool Maximized { get; init; }` - _(no documentation)_
- `public double Width { get; init; }` - _(no documentation)_
- `public int X { get; init; }` - _(no documentation)_
- `public int Y { get; init; }` - _(no documentation)_
- `public WindowPlacement? Read(JsonElement? value)` - The stored placement, or null if there is none or it is damaged.
- `public JsonElement ToJson()` - _(no documentation)_
- `public WindowPlacement? Fit(IReadOnlyList<ScreenArea> screens)` - The placement to open with on the connected screens: unchanged if at least half of the window and enough of its top to drag it are on them, else centered on the main screen and no larger than it. null without a screen.
- `public WindowPlacement OnScreen(ScreenArea screen)` - The placement for a window that is on screen now. If the normal position is on another screen, which happens when a maximized window is moved, it is centered on this one.

## ZoomLevels (class)

`internal static class ZoomLevels`

Source: `src/PressToShape.App/Workspace/ZoomLevels.cs:6-72`

Zoom limits, preset steps and fit calculation. Pure logic, values are percent.

**Members**

- `public double Min` - _(no documentation)_
- `public double Max` - _(no documentation)_
- `public double Default` - _(no documentation)_
- `public double[] Presets` - Preset zoom steps in percent, ascending. Used by zoom in, zoom out and the zoom drop-down.
- `public double Clamp(double percent)` - _(no documentation)_
- `public double NextIn(double current)` - The smallest preset above the current zoom, or PressToShape.App.Workspace.ZoomLevels.Max if there is none.
- `public double NextOut(double current)` - The largest preset below the current zoom, or PressToShape.App.Workspace.ZoomLevels.Min if there is none.
- `public double? FitToViewport(double viewportWidth, double viewportHeight, double artboardWidth, double artboardHeight, double margin = 24)` - The zoom at which the artboard fits into the viewport with a margin on every side. Returns null when any size is not positive, so callers can leave the zoom unchanged.
