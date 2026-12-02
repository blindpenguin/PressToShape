# Design Document

## Overview
Add eight selection commands: Rotate 90° (clockwise, counterclockwise), Flip (horizontal, vertical), Align (six edges and centers) and Distribute (horizontal, vertical). The math is pure and lives in `SelectionTransforms` (rotate, flip), a new `SelectionAlignment` (align, distribute) and one new Core helper that mirrors a shape in its own frame. The commands run through `SelectionEditor`, so each is one undo step. The align target (Selection, Artboard, First selected, Last selected, Largest, Smallest; changed 2026-12-02 from a two-state toggle) is a user setting in a new `AlignPreferences`. Requirements: `requirements.md` (R1 to R7).

No change to the project file or to the SVG export: a rotated or flipped shape is still a shape with a box, a rotation and (for a path) nodes as fractions of the box.

## Steering Document Alignment

### Technical Standards (tech.md)
- All edits go through `EditorState.Edit` and the immutable `Document`, so undo and redo work unchanged.
- The user setting is one more entry in `settings.json`, read as untrusted input, kept as a raw JSON value like the snapping switches. Unknown entries stay.
- No new package.

### Project Structure (structure.md)
- `PressToShape.Core/Shapes`: mirroring of one shape in its own frame (needs the nodes and corner radii of `PathShape` and `RectangleShape`).
- `PressToShape.App/Workspace`: pure selection math, preferences and the editor entry points. `ViewModels/Editor`, `ViewModels/Desktop`, `Views/Editor`, `Views/Desktop` for commands, menus, buttons and shortcuts.
- Files stay under about 400 lines: `SelectionTransforms.cs` is at 398, so the new rotate and flip math goes into a partial file `SelectionTransforms.Quarter.cs`, and align and distribute into their own class.

## Code Reuse Analysis

### Existing Components to Leverage
- **`SelectionTransforms.TurnAround` (private)**: turns shapes around the frame center and adds the angle to each rotation. Rotate 90° calls it with ±90 (made `internal` through a small public wrapper `RotateQuarter`). It already handles one shape (turns in place, rotation + 90) and several (as one unit).
- **`SelectionGeometry.FrameOf`**: the center of the bounds of the selection (the frame). Single shape: its own center. Several shapes or a group: the upright box around the units' `RotatedBounds`.
- **`SelectionEditor.ApplyTransformWithFrame`**: gives the leaves (`SelectedTransformLeaves`: groups give their leaves, a live group its children) and the frame, and makes one history step. Rotate and flip use it unchanged.
- **`SelectionTransforms.Move`**: moves shapes by a distance. Align and distribute move the leaves of each unit with it.
- **`SnapPreferences`**: the pattern for a persisted setting (`ReadBool`, `Set`, `Changed`, `InMemory`, `NoStore`). `AlignPreferences` copies the pattern for one string value.
- **`PropertiesViewModel`, `PropertiesSections`, `PropertiesView.axaml`**: Transform and Align sections already exist and are shared by both layouts. Buttons get commands.
- **`ObjectMenuCommands`, `EditorShellViewModel`, `MenuBarViewModel`, `ToolbarViewModel`**: the desktop wiring of existing commands (Group, Arrange). `DesktopShellView.EditShortcut`: the place for shortcuts, which are handled there and not as key bindings so a text box keeps its keys.
- **`HistoryStepType`, `HistoryStepNames`**: new step types and their translated names.

### Integration Points
- **`EditorState`**: owns the new `AlignPreferences` next to `Snapping`, created in the same place.
- **`Document.ArtboardWidth/Height`**: the artboard is the box (0, 0, width, height).
- **`de.po`**: new texts. `TranslationConsistencyTests` checks them.

## Architecture

```mermaid
graph TD
    UI[Menu, toolbar, Properties buttons, shortcuts] --> CMD[EditorShellViewModel: Rotate, Flip, Align, Distribute commands]
    CMD --> SE[SelectionEditor: ApplyTransformWithFrame, MoveUnits]
    SE --> ST[SelectionTransforms.RotateQuarter / Flip]
    SE --> SA[SelectionAlignment: Align, Distribute]
    ST --> MIR[Core: ShapeMirroring.MirrorX]
    SA --> AP[AlignPreferences: target]
    SE --> ES[EditorState.Edit]
```

### Modular Design Principles
- Pure functions in the workspace, tested without a UI. Commands and buttons contain no math.
- Mirroring one shape in its own frame is in Core, because it needs the internals of the shape types. How the shapes move in the world is in App.

## Components and Interfaces

### Core: `ShapeMirroring` (new, `Shapes/ShapeMirroring.cs`)
- **Purpose:** mirror one shape left to right in its own, unrotated frame.
- **Interface:** `public static Shape MirrorX(Shape shape)`.
  - `RectangleShape`: swap the radii left and right (top left with top right, bottom left with bottom right).
  - `EllipseShape`: unchanged.
  - `PathShape`: every anchor and handle x becomes `1 - x` (fractions of the box), so the box does not change. Node types and the order of nodes stay. The direction of drawing changes, which is not visible with the fill rules and strokes the model has today.
  - `TextShape`: returned unchanged (the glyphs are not mirrored, R2.4).
  - `GroupShape`: never passed in (the callers work on leaves). Throws `ArgumentException`, so a misuse fails loudly.
- **Dependencies:** `PathNode`, `SubPath`, `CornerRadii`.
- **Reuses:** the `with` copies of the shape records, and the checks in their setters.

### App: `SelectionTransforms` additions (`SelectionTransforms.Quarter.cs`, partial)
- `RotateQuarter(shapes, frame, bool clockwise)`: `TurnAround(shapes, frame, ±90)`.
- `Flip(shapes, frame, FlipAxis axis)`: for each shape, with the frame center `c`:
  1. The new center is the center mirrored on the axis through `c` (`x' = 2·cx − x` for horizontal, `y' = 2·cy − y` for vertical).
  2. Rotation: a mirror on the vertical axis turns a shape with rotation θ into one with rotation −θ whose own frame is mirrored left to right (`ShapeMirroring.MirrorX`). A flip on the horizontal axis is the vertical flip followed by a half turn about the same center, so it gives rotation 180 − θ with the same local mirror. This keeps rectangles, ellipses and paths exactly mirrored without a skew or negative size.
  3. Text: the box takes the mirrored center, `MirrorX` leaves the glyphs alone, and the rotation becomes −θ for both axes. A box is the same box after a half turn, so the text stays readable and only the box and its angle follow the mirror.
- Both functions return the input list when a result is not finite (existing `Guarded` and `Result`).
- `FlipAxis` is a new enum (`Horizontal`, `Vertical`) in the same folder.

### App: `SelectionAlignment` (new, `Workspace/SelectionAlignment.cs`)
- **Purpose:** the offsets that align or distribute units.
- **Interface:**
  - `IReadOnlyList<(double Dx, double Dy)> Align(IReadOnlyList<Bounds> units, Bounds target, AlignType type)`
  - `IReadOnlyList<(double Dx, double Dy)> Distribute(IReadOnlyList<Bounds> units, DistributeAxis axis)`
  - `Bounds SelectionBounds(IReadOnlyList<Bounds> units)`
- A unit is a selected shape that has no selected ancestor (a group is one unit). Its bounds are `RotatedBounds` of the shape; for a group that is the derived upright box of its leaves.
- `AlignType` has Left, Center, Right, Top, Middle, Bottom. Offsets are 0 on the other axis, and an offset smaller than 1e-9 counts as 0, so an already aligned selection changes nothing (R3.9).
- Distribute sorts units by their center on the axis (ties keep document order), keeps the first and the last in place, and gives the gap `(span − sum of sizes) / (n − 1)` between neighbors. The gap may be negative (R4.2). Fewer than three units: all offsets 0.
- **Dependencies:** `Bounds` (Core), nothing from Avalonia.

### App: `AlignPreferences` (new, `Workspace/AlignPreferences.cs`)
- `AlignTarget Target { get; set; }` with `Selection` (default), `Artboard`, `FirstSelected`, `LastSelected`, `Largest`, `Smallest`, `Changed` event, `InMemory()`. Stored as the text `"selection"`, `"artboard"`, `"first"`, `"last"`, `"largest"` or `"smallest"` in a new `AppSettings.AlignTarget` raw JSON value. A missing, damaged or unknown value gives Selection (R5.3). Saved at once when it changes.
- Owned by `EditorState` (`State.Align`), like `State.Snapping`.

### App: `SelectionEditor` additions
- `RotateQuarter(bool clockwise)`, `Flip(FlipAxis)`: `ApplyTransformWithFrame` with the new history step types.
- `AlignSelection(AlignType)`, `DistributeSelection(DistributeAxis)`: new private method `MoveUnits(type, offsets)`: finds the units (`SelectionQueries.SelectedShapes` minus shapes that have a selected ancestor), computes the bounds, gets the offsets, and moves the leaves of each unit (`SelectedTransformLeaves` of the unit's id) with `SelectionTransforms.Move`. One `EditorState.Edit`, and no step when all offsets are 0 (the existing `ReplaceShapes` already skips unchanged shapes, and `Edit` skips an unchanged document).
- Key object (R3a, R5.6, R5.7): `Units()` returns the units in document order. `FirstSelected`/`LastSelected` pick the unit whose id comes first/last in `EditorState.SelectedShapeIds`, which already keeps the order of selection (`SetSelection` keeps the given order, `ToggleSelected` appends), so no new tracking is needed. `Largest`/`Smallest` pick by `RotatedBounds` area; the first of equal ones in document order (lowest in the stack) wins. The target bounds are the key unit's bounds; its offset is 0 by itself.
- Can-run rules (used by the commands): `HasSelection`; Align: target Artboard needs one or more units, every other target needs two or more; Distribute: three or more units, target ignored.

### App: commands, menu, toolbar, panel, shortcuts
- `ObjectMenuCommands` gets `RotateClockwise`, `RotateCounterclockwise`, `FlipHorizontal`, `FlipVertical`, `AlignLeft`, `AlignCenter`, `AlignRight`, `AlignTop`, `AlignMiddle`, `AlignBottom`, `DistributeHorizontally`, `DistributeVertically`. `EditorShellViewModel` makes the `RelayCommand`s with the same can-execute and notify pattern as `GroupCommand`, including the busy check while a canvas action or a text edit is in progress (R6.7: the existing commands' guard is reused).
- `MenuBarViewModel`: Object > Transform items get commands and shortcut texts (`Ctrl+]`, `Ctrl+[`, `Ctrl+Shift+H`). New Object > Align submenu with the six align and two distribute items.
- `ToolbarViewModel`: the Rotate 90° (clockwise), Flip Horizontal and the six Align buttons get their commands. The single "Distribute" button becomes "Distribute Horizontally", and a new "Distribute Vertically" button follows it. Enabled state follows the commands.
- `PropertiesView.axaml`: the Align & Distribute section binds its buttons, adds the vertical distribute button and a `ComboBox` "Align to" (six entries, translated) bound to `AlignPreferences`. The Transform section gets a row of four icon buttons (rotate counterclockwise, rotate clockwise, flip horizontal, flip vertical). `PropertiesViewModel` exposes the commands and an `AlignTargetChoice` property (an item with a translated name, two-way) that replaces the earlier `AlignToArtboard`; the check box goes.
- `DesktopShellView.EditShortcut`: `(Control, OemCloseBrackets)`, `(Control, OemOpenBrackets)` and `(Control | Shift, H)`.
- Tablet: no new view model. It uses the shared Properties panel, so R6.3 is met in both layouts.

## Data Models
No change to documents or files. New enums:
```
AlignType        Left, Center, Right, Top, Middle, Bottom
DistributeAxis   Horizontal, Vertical
FlipAxis         Horizontal, Vertical
AlignTarget      Selection, Artboard, FirstSelected, LastSelected, Largest, Smallest
HistoryStepType  RotateQuarter, Flip, AlignShapes, DistributeShapes
```
`AppSettings.AlignTarget: JsonElement?` (raw value).

## Error Handling
1. **A result is not finite** (huge coordinates): the transform returns the input, nothing changes, no history step (existing `Guarded` and `Result`).
2. **A live shape would become invalid** (child out of limits): moves and turns of children do not change the number of children or nodes, so the existing live-shape validation holds. A flip that fails validation is rejected as a whole with no step.
3. **Damaged align target in `settings.json`**: Selection is used and the file is not touched.
4. **No change** (already aligned, already distributed): no history step.
5. **Command not available**: the command is disabled, so it cannot run from the menu, a button or a shortcut.

## Testing Strategy

### Unit tests (xUnit, `Method_Scenario_Expected`)
- `ShapeMirroringTests` (Core): rectangle radii swap, path nodes and handles mirror, mirror twice is the identity, text unchanged, group throws.
- `SelectionTransformsQuarterTests`: rotate 90° of one shape (also already rotated), of several shapes as a unit, a group's leaves, four turns are the identity; flip of rectangle, ellipse and path on both axes (the world geometry equals the mirrored geometry, tested with points through `PathShape.WithRotationApplied`), a rotated shape, a text (box mirrored, rotation −θ, not mirrored), two flips are the identity.
- `SelectionAlignmentTests`: each align type to a selection and to the artboard, rotated shapes by `RotatedBounds`, no change when aligned, distribute with 3 and more units, unordered input, overlapping (negative gap), fewer than three units.
- `AlignPreferencesTests`: default, store and read back for each of the six values, old values kept, damaged value, unknown value, `Changed`. `SelectionEditorTransformTests`: each key-object target (first and last by click order, largest and smallest, tie), key object does not move, one object disables Align for key targets, Distribute ignores the target.
- `SelectionEditorTransformTests`: one undo step each, selection stays, no step when unchanged, a group and a live group are units or moved through their children, a selected group and its selected member are one unit, locked and hidden shapes are untouched.
- View model tests: can-execute of every command for 0, 1, 2 and 3 selected units and for both targets, toolbar and menu items are bound, `PropertiesViewModel.AlignTargetChoice` writes the preference.
- Existing `TranslationConsistencyTests` cover `de.po` and the menu mnemonics.

### Integration tests
- Save, load and SVG export of a rotated and flipped drawing give the same shapes and the same picture (R7), using the existing file and export tests as the pattern.
- Headless UI test: `Ctrl+]` on the desktop shell rotates the selection, and does nothing while a text box has focus.

### End-to-end
- Run the app on the desktop and check each command and the toggle by hand. The tablet panel is checked by the owner on the device (the Properties sections are shared).
