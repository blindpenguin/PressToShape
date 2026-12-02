# Design Document

## Overview
A live shape is a `GroupShape` that is marked live. Its children are rectangles, ellipses and closed paths, each with an operation (Add, Subtract, Intersect, Exclude). The shape shown on the canvas, hit-tested and exported is the result of folding the visible children from the bottom up with `BooleanEngine`. The result is never stored in the document. It is computed from the children and remembered per immutable shape instance, so it is always right and the file stays small. Five document commands (Make, Add, Remove, Expand, Release) and a mode setting go through the history like all other edits.

## Decisions Taken (confirmed with the owner)
All of `requirements.md` ("Decisions Taken"), plus:
- The box of a live shape is the union of its children's bounds, like a group (R1.6, revised 2026-12-02).

## Decisions made in this design (state the reason, change on request)
- **A live shape is a `GroupShape` with `IsLive`, not a new shape type.** Over 25 places pattern-match `GroupShape` (`ShapeTree`, arrange, layers, selection, enter and leave, snapping, copy and paste). A flag keeps all of them working (R1.2 "behaves as a group") and only the places that must act differently get an `IsLive` branch. Alternative: a new type next to `GroupShape` with a shared base class. It is cleaner in the type system but touches every one of those places and adds a rule to each. Rejected for cost.
- **The child operation is a property of the child, `Shape.LiveOperation`, of the existing type `PathOperationType`** (Union = Add, Difference = Subtract, Intersection = Intersect, Exclusion = Exclude). It survives reordering, copy, move and deletion of children without bookkeeping, and no second enum is needed. It is ignored outside a live shape and reset to Union when a child leaves it.
- **The result is memoized per `GroupShape` instance in Core (`LiveShapeGeometry`), not stored in the record.** A stored result would have to be computed whenever a group is built (it is built on every `with`, also on every drag step) and would need a refresh pass after every generic operation. Memoizing by instance gives the same answer, needs no refresh and costs nothing for live shapes that did not change. This is static state in Core (see "Deviations").
- **Large inputs are computed in the background by an App service, `LiveShapeResults`,** that keeps the last good result per shape id and primes the Core memo when the new one is ready (R2.5, R2.6, R2.8).
- **An empty result shows the child outlines even when the live shape is not selected** (R2.7 takes precedence over R4.2 for this one case). Otherwise an empty live shape would be invisible and could not be clicked.
- **`Shape.Leaves()` treats a live shape as one leaf.** The appearance commands then change the live shape's own fill, stroke and opacity (R3.1), and Convert to Path and Reverse leave its children alone.

## Steering Document Alignment

### Technical Standards (tech.md)
- Core stays free of Avalonia. No new package: Clipper2 is used only inside `BooleanEngine` (one new overload there).
- Every change goes through `EditorState.Edit` with a named step type.
- The project file follows "write only what differs" (decision 19): a normal group is written as before.
- Files are untrusted: validated on load, with limits.
- `tech.md` gets decision 21 for live shapes (a task, through the steering approval flow).

### Project Structure (structure.md)
- Model and computation in Core (`Shapes/`, `PathOperations/`, `Documents/`). Commands and the background service in `App/Workspace`. View models in `ViewModels/Editor`. Views stay thin.

## Code Reuse Analysis

### Existing Components to Leverage
- **`GroupShape`, `ShapeTree`, `GroupOperations.WithSiblings`:** the tree, ancestors' boxes, removal of an empty group (R6.3), enter and leave, selection, arrange, copy and paste.
- **`BooleanEngine`, `Outline`, `CurveFitting`:** the geometry. `Compute` gets an overload that takes an operation per operand.
- **`PathShapeOperations.Operands` / `IsUsable`:** the operand rules (visible, unlocked, rectangle, ellipse, closed path). They become an internal helper that both classes use.
- **`ShapeConversion.ToPath`, `PathShape.WithRotationApplied`, `PathShape.Create`:** child outlines and the result path.
- **`PathOperationResult`, `PathOperationFailure`:** the outcome type of the new document commands.
- **`PathEditor`:** the pattern for the command editor (can-run properties, one history step, selection after, message on failure, injected `background` delegate for tests).
- **`PathMenuCommands`, `MenuBarViewModel`, `OverflowMenuViewModel`, `MenuItemViewModel`:** the pattern for menu commands on both layouts.
- **`StatusBarViewModel.IsBusy` and "Working…":** the busy indicator.
- **`SelectionOverlay`, `DocumentCanvasControl` overlay drawing, `Theme.axaml`:** the child outlines.
- **`ProjectFile` group code, `DocumentValidation`, `SvgExport`:** extended.
- **`TranslationConsistencyTests`:** checks texts and mnemonics.

### Integration Points
- **`Document.HitTest`:** takes the entered group, so a live shape is hit only where its result is (R1.8) and its children only when it is entered.
- **`CanvasScene`:** draws a live shape as one path.
- **`EditorState`:** owns the `LiveShapeResults` service.

## Architecture

```mermaid
graph TD
    Menu[Path menu desktop / Path submenu tablet] --> Cmds[LiveShapeMenuCommands]
    Props[Properties panel: mode of a child] --> LE
    Cmds --> LE[LiveShapeEditor: can-run, history step, selection, messages]
    LE --> Ops[LiveShapeOperations in Core.Documents: document in, document or failure out]
    Ops --> Rules[PathShapeOperations operand rules]
    Doc[Document, ShapeTree, HitTest, ProjectFile, SvgExport] --> Geo
    Scene[CanvasScene, outlines overlay] --> LR[LiveShapeResults in App: last good result, background work, busy]
    LR --> Geo[LiveShapeGeometry in Core: fold + memo per instance]
    Geo --> Eng[BooleanEngine Compute with an operation per operand]
```

### Modular Design Principles
- `LiveShapeGeometry` is a pure function of a live `GroupShape`. It knows nothing of documents, selection or threads.
- `LiveShapeOperations` is a pure function of a document. It knows nothing of the UI.
- `LiveShapeResults` is the only place with threads and "last good result" state.
- One class per concern, files under 400 lines.

## Components and Interfaces

### Model (Core/Shapes)
- **`GroupShape.IsLive`** (`init`, default false). For a live group `Appearance` is its own fill, stroke and opacity (R3). `Children` keeps its rule (at least one, none null). The box still follows the children (R1.6). The remark "do not set the appearance of a group" now applies to a normal group only.
- **`Shape.LiveOperation`** (`PathOperationType`, `init`, default `Union`). The bottom child's value is stored but has no effect (R1.5, R7.3).
- **Child rules** are checked by `DocumentValidation` and by the commands, not by the record: a child of a live group is a `RectangleShape`, `EllipseShape` or a closed `PathShape`; there is no group, text or open path (R1.3). A live group may stand inside a normal group. A live group inside a live group is not allowed (R1.3, R1.4).
- **`ShapeTree.CollectLeaves`:** a live group is a leaf.
- **`ShapeTree.HitTest` and `Document.HitTest(x, y, Guid? enteredGroupId = null)`:** for a live group the hit test uses `LiveShapeGeometry.Contains`. If the point is inside the result, the visible children under it are added as for any group, so existing code maps the hit to the group (`SelectionQueries.TargetFor`). If it is outside, nothing is added, so a hole in the result cannot be clicked (R1.8). When the live group is the entered group (or contains it), its visible children under the point are added without that test, so a cutter can be selected. Hidden children are skipped as always.

### Geometry (Core/PathOperations and Core/Shapes)
- **`BooleanEngine.Compute(IReadOnlyList<(PathOperationType Operation, Outline Outline)>, CancellationToken)`:** the fold of the existing method with an operation per operand. The first operand's operation is ignored. The existing `Compute(type, outlines)` calls it with one type, so there is one fold. A Subtract, Intersect or Exclude on an empty result so far stays empty or follows Clipper2 as usual.
- **`LiveShapeGeometry`** (`Core/Shapes`, static):
  - `ToPath(GroupShape live)`: `PathShape?` — the result as one path (even-odd, no rotation) with the live shape's appearance, name and flags, or null if empty (R2.7). Used by canvas, SVG export and Expand.
  - `Contains(live, x, y)`: the hit test above, using `ToPath(...).Contains`.
  - `Compute(live)`: the fold. It takes the visible children bottom first, turns each into an `Outline` (`ShapeConversion.ToPath`, `WithRotationApplied`) and calls the engine. It returns a `LiveResult` (`SubPaths`, or a failure type: `Empty` or `Invalid`). A non-finite number or a Clipper2 exception becomes `Invalid` and is never thrown.
  - **Memo:** a `ConditionalWeakTable<GroupShape, LiveResult>`. A shape instance is immutable, so its result never changes, and the entry goes away with the instance. `TryGetCached(live)` and `Prime(live, result)` let the App put in a result computed in the background.
  - Without a cached result, `Compute` runs inline if the total node count of the visible children is at most `BooleanEngine.BackgroundNodeLimit`. Above it, `Contains` falls back to "a visible child is under the point" and `ToPath` returns null until the entry is primed. Callers that can wait use `LiveShapeResults`.

### Document commands (Core/Documents `LiveShapeOperations`)
Each returns a `PathOperationResult` (new document and the ids to select, or a failure `Empty`/`Invalid`), never changes its input, and checks its input first.
- **`Make(document, ids, operation, newId)`** (R5): operands by the shared rules; at least two; not a group, text, open path, live shape, locked or hidden. Orders them by stacking, replaces the bottom operand's place with `GroupShape { IsLive = true, Id = newId, Appearance = bottom.Appearance, Children = operands }`, removes the other operands. The bottom child has `LiveOperation = Union`, the others `operation`. Children keep their own appearance (R5.3).
- **`Add(document, liveId, ids, operation)`** (R6.1): the objects (same eligibility) leave their places and are appended as top children in stacking order with `LiveOperation = operation`. A live shape that is locked, hidden or inside a hidden or locked parent is refused.
- **`Remove(document, childId)`** (R6.2 to R6.4): moves the child directly above its live shape in the same parent, `LiveOperation = Union`. If it was the last child the live shape goes (the existing `ShapeTree.Remove` rule).
- **`Expand(document, liveId, newId)`** (R8.1, R8.2): `LiveShapeGeometry.ToPath` replaces the live shape in place, with the live shape's id kept. Empty gives `Empty`.
- **`Release(document, liveId)`** (R8.3): replaces the live shape with its children in order, `LiveOperation = Union`, own appearance unchanged.
- **`SetOperation(document, childId, operation)`** (R7.1): `UpdateShapes` of one child. A bottom child accepts it (stored) but has no effect.
- **`Eligible` helper** (internal in `PathShapeOperations`, shared) for "can this object be a child".

### App
- **`LiveShapeResults`** (`Workspace`, owned by `EditorState`): `PathFor(GroupShape live)` returns the result path for drawing:
  1. If `LiveShapeGeometry` has it (or the shape is small, then it computes inline) → use it and remember it as the last good result for the shape id.
  2. If the shape is large and not cached → return the last good path for that id (or null), cancel an older run for the same id, and start a background run through the injected `background` delegate (default `Task.Run`, as in `PathEditor`). When it ends, `LiveShapeGeometry.Prime` is called and `Changed` is raised (the canvas redraws). The result is dropped if the token was cancelled (R2.6).
  3. If the result is `Invalid` → return the last good path and raise `Failed(id)` once until the shape works again. The shell shows one message (R2.8).
  - `IsBusy` and `BusyChanged` (true while any run is going). `StatusBarViewModel.IsBusy` becomes `path editing busy OR live results busy`; the text is the same "Working…" (R2.5).
- **`LiveShapeEditor`** (`Workspace`, like `PathEditor`): `CanMake`, `CanAdd`, `CanRemove`, `CanExpand`, `CanRelease`; `Make(op)`, `Add(op)`, `Remove()`, `Expand()`, `Release()`, `SetOperation(op)` for the selected child. Each success is one `EditorState.Edit` step and sets the selection. `Expand` with an empty result and failures use `IMessageDialogs.ShowErrorAsync`. Disabled during a drag (R10.3), as `PathEditor` does.
- **`LiveShapeMenuCommands`** (`ViewModels/Editor`): a record of 11 `ICommand`s (Make ×4, Add ×4, Remove, Expand, Release), created in `EditorShellViewModel`, passed to `MenuBarViewModel` and `OverflowMenuViewModel`.
- **Menus (R10.1, R10.2):** desktop `_Path` menu gets a submenu "_Live Shape" with "_Make" (Union, Difference, Intersection, Exclusion), "_Add to" (the same four), "_Remove", "_Expand" and "Re_lease". The tablet overflow "Path" submenu gets the same submenu. Mnemonics are unique per menu (the test checks it).
- **History:** new `HistoryStepType` values `MakeLiveShape`, `AddToLiveShape`, `RemoveFromLiveShape`, `ExpandLiveShape`, `ReleaseLiveShape`, `ChangeLiveOperation`, each with a translated name in `HistoryStepNames`.
- **Properties panel (R3, R7, R10.2):** a new partial `PropertiesViewModel.LiveShape`:
  - A selected child of a live shape shows a "Mode" control with Add, Subtract, Intersect, Exclude (disabled for the bottom child) and hides fill, stroke and opacity (R3.2).
  - A selected live shape shows its appearance as for any shape and, if its result is empty, a text "The result is empty." (R2.7).
  - The control is a touch-sized segmented choice in `PropertiesView`, with sizes from `Theme.axaml`.
- **Canvas (R4):**
  - `CanvasScene` draws a visible live group as one `ScreenShape` built from `LiveShapeResults.PathFor`, dimmed like other shapes when another group is entered. It no longer draws the children.
  - A new `LiveChildOutlines` (pure, in `Workspace`) lists, for every live shape that is selected, entered, has a selected child, or has an empty result, its visible children as outlines with a role (bottom, adds, cuts). `DocumentCanvasControl` draws them in the overlay pass: a thin solid line for the bottom and Add children, a dashed line for Subtract, Intersect and Exclude children, with brushes `LiveOutlineAdd` and `LiveOutlineCut` from `Theme.axaml` (light and dark). The line style, not only the color, tells them apart.
  - Entering, leaving, selecting children, node editing of path children and moving children use the existing group and node code.
- **Layers panel:** a live shape row uses the name "Live shape" if it has none, with its own icon. Dropping rows into a live shape or one of its children is refused (non-goal; Add and Remove are the commands). `Ungroup` is disabled for a live shape (Release is its command). `Group` can take a live shape into a normal group.
- **Strings and styles:** every new text goes into `de.po`. New resources in `Theme.axaml`: `LiveOutlineAdd`, `LiveOutlineCut`, the outline thickness and dash.

### Project file and export
- **`ShapeDto`:** a live group is `{ "type": "group", "live": true, "fill", "stroke", "strokeWidth", "opacity", "children": [...] }` (the same appearance fields as other shapes). A child with an operation other than union has `"op": "difference" | "intersection" | "exclusion"`. A normal group is written as before, so old files and files without live shapes are unchanged (R9.2).
- **Load:** a live group needs its appearance fields, at least one child, each child a rectangle, ellipse or closed path (not a group, text, open path or live shape), a known `op`, and at most `MaxLiveChildren` (1,000) children and `MaxPathNodes` nodes over all children. A violation fails with `InvalidValue`/`NotProjectFile` like the other loaders (R9.3). `op` or `live` on anything else is ignored or refused as the existing code does for unknown entries; the design test pins which.
- **`DocumentValidation`:** the same child rules for a `Document` built in code.
- **SVG (R9.4):** `SvgExport.WriteShape` writes a live group as the `<path>` of `LiveShapeGeometry.ToPath` with the live shape's appearance, nothing for an empty result, and nothing of the children. An invalid result is treated as empty.

## Data Models

```
Shape            + LiveOperation : PathOperationType   (default Union; meaningful for a child of a live group)
GroupShape       + IsLive : bool                       (default false; true: own Appearance, children fold into one result)
LiveResult       = SubPaths : IReadOnlyList<DocumentSubPath> | Failure : Empty | Invalid
LiveChildOutline = Path : ScreenPath, Role : Bottom | Add | Cut
```

## Error Handling

### Error Scenarios
1. **Result is empty** (everything cut away)
   - **Handling:** `ToPath` returns null, the live shape stays, draws nothing, shows the child outlines.
   - **User Impact:** the Properties panel says "The result is empty."
2. **Computation invalid** (non-finite number, Clipper2 exception)
   - **Handling:** `LiveResult.Invalid`; `LiveShapeResults` keeps and draws the last good path and raises `Failed` once.
   - **User Impact:** one message, no damage to the document.
3. **Large input**
   - **Handling:** background run, old result stays, a newer change cancels the older run.
   - **User Impact:** "Working…" in the status bar.
4. **Command not allowed** (wrong selection, group or text among the objects, locked, hidden)
   - **Handling:** disabled in the UI, and the Core command still checks and returns `Invalid`.
   - **User Impact:** disabled menu entries.
5. **Expand with empty result**
   - **Handling:** `Empty`, document unchanged. **User Impact:** a message.
6. **Corrupt file** (a text child, a group child, an unknown op, too many children or nodes)
   - **Handling:** fails safely on load. **User Impact:** the usual open-file error.
7. **A command or a drop that would put a group, text, open path or live shape into a live shape**
   - **Handling:** refused by the command; `DocumentValidation` is the safety net. **User Impact:** disabled command.

## Deviations from the project rules
- `LiveShapeGeometry` holds static state (the memo). `csharp.md` prefers injected services over static state. Reason: `Document.HitTest`, `SvgExport` and `ProjectFile` are static Core code that must reach the result of a shape instance, and the memo is a pure cache of an immutable value that the garbage collector clears. Passing a cache object through all those calls would touch many signatures for no gain.

## Testing Strategy

### Unit Testing (Core.Tests)
- `BooleanEngine` with an operation per operand: Add, Subtract, Intersect, Exclude, order dependence, first operand's operation ignored, equal to the existing result when all operations are the same.
- `LiveShapeGeometry`: result for the four modes, hidden child skipped, empty result, invalid (NaN) gives `Invalid`, same instance gives the same cached result, determinism, `Contains` in a hole and in the result, entered hit test returns children.
- `LiveShapeOperations`: Make (place, order, appearance copied, children untouched, refuse a group, text, open path, locked, hidden), Add, Remove (above the live shape, mode reset, last child removes the group, bottom child shifts), Expand (path equals result, empty gives `Empty`), Release (children back, appearance kept), `SetOperation`.
- `Shape.Leaves` of a live shape; arrange and group operations keep `IsLive` and the operations of children.
- Project file: round trip, an old file without live shapes, corrupt cases of R9.3, the limits.
- `DocumentValidation` child rules. SVG: one path, nothing for empty, no children.

### Unit Testing (App.Tests)
- `LiveShapeEditor`: can-run rules and selection after each command, one history step each, undo restores.
- `LiveShapeResults` with a fake `background` delegate: last good result while pending, cancellation, `Failed` raised once, busy flag.
- `CanvasScene`: a live shape gives one path shape and no child shapes. `LiveChildOutlines`: when outlines are shown and with which role.
- `PropertiesViewModel`: mode control, bottom child disabled, appearance hidden for a child, empty text.
- Menu commands and mnemonics, `TranslationConsistencyTests` (every new text in `de.po`), `HistoryStepNames`.
- Layers: a drop into a live shape is refused, Ungroup disabled.

### Integration and Manual Testing
- One headless canvas test: a live shape draws its result and its child outlines when selected (`[Collection(HeadlessUi.CollectionName)]`).
- A benchmark `LiveShapeBenchmarks` in `tests/PressToShape.Benchmarks`: 200 nodes per child with four children in all modes, to check the 200 ms goal and to check that `BackgroundNodeLimit` is right for a fold with more than two operands.
- Manual: run the desktop app, make a gear and a ring, drag the cutter, undo, Expand and Release, save and reopen, export SVG and open it in a viewer. The tablet layout is checked on the device by the owner (touch size of the mode control and the submenu).
