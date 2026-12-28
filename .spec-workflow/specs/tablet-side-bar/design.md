# Design Document

## Overview

The floating bar of the tablet becomes the **side bar**: a docked column between the tool column and the canvas. It keeps the
content rules, values and popups of the bar. What changes is its place and layout, when it shows, that it holds still while the
pointer is down, and that the drawing stays in place when it appears or disappears.

## Steering Document Alignment

### Technical Standards (tech.md)
Avalonia and CommunityToolkit.Mvvm as before, no new packages. Sizes and colors come from `Styles/Theme.axaml`.

### Project Structure (structure.md)
Logic in `Workspace/` and view models, views stay thin. Tablet files stay in `ViewModels/Tablet` and `Views/Tablet`.
The desktop layout does not change.

## Code Reuse Analysis

### Existing Components to Leverage
- **`FloatingBarViewModel`**: content rules (`Fitting`), node commands, More. Renamed to `SideBarViewModel`.
- **`FloatingBarView`**: buttons, color flyouts, merge choices, `HoldName`. Renamed to `SideBarView`, laid out vertically.
- **`BarNumberView` / `BarNumberViewModel`**: the number buttons and their slider popup.
- **`EditorState.SetViewport` / `SetPan`**: the existing pan limit gives R3.3.

### Integration Points
- **`CanvasAreaViewModel`**: tells whether the pointer is down, and takes the shift of its left edge.
- **`TabletShellView`**: hosts the column and reports the shift.

## Architecture

```mermaid
graph TD
    Shell[TabletShellView] -->|left edge moved| Canvas[CanvasAreaViewModel]
    Canvas -->|size and shift| State[EditorState.SetViewport]
    Canvas -->|IsPointerDown| Bar[SideBarViewModel]
    State -->|selection, tool, drag, crop| Bar
    Bar --> View[SideBarView]
```

### Holding still (R4.1, R4.2)
`IsDragInProgress` alone is too late: a press can change the selection before a drag is flagged. `CanvasAreaViewModel` gets
an observable `IsPointerDown`, set before the press is handled and cleared on release and cancel. While it or
`IsDragInProgress` is true, `SideBarViewModel` leaves `Content` and `IsVisible` as they are, and refreshes when both are false.

### Drawing stays in place (R3.2, R3.3)
The drawing is centered in the canvas, so when the left edge moves right by `d` and the width shrinks by `d`, the drawing would
move by `d / 2`. The pan makes up for it: `pan x - d / 2`.

- `TabletShellView` watches the position of the canvas cell and calls `Canvas.ExpectLeftShift(d)`. The first layout, with no
  width yet, is not a shift.
- The layout pass then gives the canvas its new width, and `OnViewportWidthChanged` passes width and shift together to
  `EditorState.SetViewport`, which sets the size, shifts the pan and applies the limit once. So the limit is never taken with
  the old width.

The shift comes from the measured position, so it needs no knowledge of the column's width. The desktop never calls it.

## Components and Interfaces

### SideBarViewModel
- **Purpose:** what the column shows, and whether it shows and is usable.
- **Interfaces:** as the bar today, plus `IsEnabled`: false while an image is cropped, a path simplified or the ring menu is
  open (R4.4). `IsVisible` depends only on having something to offer (R3.1) and no longer on drags, tasks or the panel (R4.3).
- **Dependencies:** `EditorState`, `PropertiesViewModel`, `TabletPanelViewModel` (More), `CanvasAreaViewModel`.

### SideBarView
- **Purpose:** the column: a `Border.sideBar` of fixed width `SideBarWidth`, a vertical `ScrollViewer` (R2.7) and the buttons
  top to bottom. Node separators become horizontal lines.
- **Layout:** toggle and choice buttons show their icon. A color button shows its icon above its swatch (the sketch color only
  the swatch, as today). Flyouts and tooltips open to the right (R2.6). "More" is last.

### BarNumberView
- Icon above a small value text, flyout to the right (R2.3). Same behavior.

### CanvasAreaViewModel
- `IsPointerDown` (observable), `ExpectLeftShift(double)`.

### EditorState
- `SetViewport(width, height, leftShift = 0)`.

### TabletShellView
- Columns `Auto,Auto,*`: tool column, side bar, canvas. The properties panel and the other floating bars stay over the canvas.

## Data Models

No new or changed data. Nothing is saved.

## Error Handling

### Error Scenarios
1. **A press ends without a release** (lost capture, a second finger starts a gesture):
   - **Handling:** `Cancel` clears `IsPointerDown`.
   - **User Impact:** the column catches up; it cannot stay frozen.
2. **The drawing was panned almost fully to the left and the column appears:**
   - **Handling:** the pan limit (R3.3).
   - **User Impact:** the drawing moves right just far enough to stay in view.

## Testing Strategy

### Unit Testing
- `SideBarViewModel`: stays unchanged while the pointer is down or a drag runs, and updates after; stays with a panel open;
  greyed out during crop, Simplify and the ring; hidden without a setting.
- `EditorState.SetViewport` with a shift: screen position of the artboard unchanged; limit applied for a far-left pan.
- `CanvasAreaViewModel`: `IsPointerDown` after press, release and cancel.

### Integration Testing (headless)
- The existing bar tests, moved to the column.
- The column takes width from the canvas and gives it back, and the artboard keeps its place on screen.

### End-to-End Testing (tablet)
- Draw with brush and pencil: nothing blinks. Select and deselect: the drawing does not move.
- Popups open beside the column; scrolling with finger and pen while the keyboard is open; portrait and landscape.
