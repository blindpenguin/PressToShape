# Design Document: Modifier buttons on the tablet

## Overview

Two on-screen buttons feed a small modifier state. `CanvasAreaViewModel` combines that state with the keyboard flags it
already receives, so the existing `Shift` and `Alt` behaviors work without changes to the tools. Separately, the stroke
tools (Brush, pencil, erasers, knife) learn a straight mode driven by the same `Shift`.

## Steering Document Alignment

- `tech.md`: Avalonia and MVVM with CommunityToolkit, no new packages.
- `structure.md`: geometry in Core, logic in `App/Workspace`, view model and view under `Tablet/`.

## Code Reuse Analysis

- `CanvasInteraction.PointerPressed/Moved/Released` already take `shift` and `alt`.
- `BrushPreview`, `BrushStrokes.Line`, `SketchSession`, `SketchStroke` and `CutTool.Slice/Erase` draw straight strokes
  from ordinary samples; no new painting code.
- `TimeProvider` (as in `LocalDrawingLibrary`) makes the tap time testable.
- `LocalizedViewModel`, the floating button styles and sizes of `Theme.axaml`.

## Architecture

```mermaid
graph TD
    V[ModifierButtonsView] --> M[ModifierButtonsViewModel]
    M --> S[ModifierState]
    S --> C[CanvasAreaViewModel]
    K[Keyboard flags] --> C
    C --> I[CanvasInteraction]
    I --> L[StraightLine in Core]
```

## Components and Interfaces

### ModifierState (`App/Workspace`)
- **Purpose:** what the buttons say. `IsShift`, `IsAlt` = held or locked.
- **Interface:** `Press(ModifierType)`, `Release(ModifierType)`, `Cancel(ModifierType)`, `ActionStarted()`,
  `ActionEnded()`, `Clear()`, event `Changed`.
- **Tap or hold:** a release is a tap if it comes within 400 ms and no canvas action used the button meanwhile. A tap
  toggles the lock. Any other release only ends the hold.
- `ActionEnded()` removes the locks and marks held buttons as used.
- **Cut-off hold (R2.8):** a `Release` or `Cancel` that ends a hold notes its time. `ActionStarted()` turns a button
  whose hold ended at most 100 ms ago on again until `ActionEnded()`. The canvas calls it on a pen press, before it
  reads the modifiers. It does this for every tablet: where fingers are reported properly, a release right before a
  stroke counts the same way.
- One instance in `EditorState`; on the desktop nothing presses it.

### CanvasAreaViewModel
- For presses that are not from a finger: `shift = keyShift || state.IsShift`, the same for `alt`. The input type of the
  press is remembered for the moves and the release. Finger taps get no modifier.
- `ActionEnded()` is called after the release of a canvas action. Not after panning, a pinch, a cancelled press, a press
  that was claimed (question, ring) or a use of the Zoom tool.
- It remembers the last move of a drag. On `ModifierState.Changed` it hands that position to the interaction again with
  the new flags, so the preview follows at once. Strokes are only re-shaped, no sample is added.
- A `Shift` key on the desktop takes effect with the next mouse movement, as for the other tools.

### StraightLine (`Core/Geometry`)
- `End(start, pointer)`: the end of the line, turned to the nearest multiple of 45 degrees if it is within 3 degrees,
  keeping its length.
- `Points(start, end, spacing)`: evenly spaced points, so that tapered ends have something to shape.

### Straight strokes (`CanvasInteraction`)
Each keeps its freehand samples as now and only shapes differently while straight, so releasing `Shift` restores them.
- **Brush:** preview and result are built from `StraightLine.Points` without pressure. Carrying on an existing line uses
  the same points.
- **Pencil and sketch eraser** (`SketchInteraction`): each change starts a new session from the layer's raster and paints
  one line with the current pressure. Back to freehand replays all samples into a new session. The release uses the
  pressure of the last move.
- **Vector eraser and knife:** `CutPoints()` returns start and end. The knife then cuts with `CutTool.Slice`.

### Buttons (`ViewModels/Tablet`, `Views/Tablet`)
- `ModifierButtonsViewModel`: `IsVisible` (pen only), `IsShiftOn`, `IsAltOn`, `Press`, `Release`, `Cancel`.
- `ModifierButtonsView`: two round buttons side by side, labelled "Shift" and "Alt" (key names, not translated; their
  accessible names are). They handle pointer pressed, released and capture lost, are not focusable, and mark the events
  handled.
- Placed in `TabletShellView` at the bottom left of the canvas row, below the favorite column, which already keeps a
  bottom margin of 69. The tool menu opens above them.
- `Clear()` when the app is deactivated, the buttons become hidden or the drawing is closed. A lost capture releases
  without locking.

### Removal of the knife's "Straight" switch
`CutPreferences`, `AppSettings.KnifeStraight`, `PropertiesViewModel.Cut`, `PropertiesView`, `SettingsBarViewModel`,
`SettingsBarView`, `de.po` and the manual. An old settings file with the value is read and the value ignored. The knife
then has no settings of its own.

## Data Models

`ModifierType { Shift, Alt }`. Nothing is saved.

## Error Handling

1. **Capture lost or finger taken by the system:** the button is released, not locked (R2.8 still applies).
2. **Sketch session without enough memory while re-shaping:** handled as in the current stroke code.
3. **Straight stroke without length:** same as a click of that tool.

## Testing Strategy

- **Core:** `StraightLine` (snap at 2.9 and 3.1 degrees, all eight directions, spacing).
- **App:** `ModifierState` with a fake `TimeProvider`; canvas view model (lock ends after one action, not after pan;
  press and release mid-drag; finger taps unaffected); each stroke tool straight, back to freehand, result; view model
  visibility; a headless test that the buttons press and release.
- **Device:** done first, the tablet does not deliver a finger while the pen draws (`device-report.md`). Then hold for
  one stroke, lock, straight lines of all five tools, and resting the palm.
