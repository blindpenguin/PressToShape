# Design Document

## Overview

The floating bar of the tablet becomes the **side bar**: a docked column between the tool column and the canvas. It keeps the
content rules, values and popups of the bar. What changes is its place and layout, when it shows, that it holds still while the
pointer is down, and that the drawing stays in place when it appears or disappears. The colors are not in the column: they are buttons at the bottom of
the tool column (R5).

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
- **`ColorPickerView`** and the color fields of `PropertiesViewModel`: the new color buttons.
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
- **Purpose:** what the column and the color buttons show, and whether they show and are usable.
- **Interfaces:** as the bar today, plus `IsEnabled`: false while an image is cropped, a path simplified or the ring menu is
  open (R4.4). `IsVisible` depends only on having something to offer (R3.1) and no longer on drags, tasks or the panel (R4.3).
- **Colors (R5):** `ShowFill`, `ShowStroke`, `ShowBrush` and `ShowSketchColor` say which color buttons show. They are set in
  `Refresh`, so they hold still with the rest (R5.5), and follow the tool first and the content second:

  | Tool or content, in this order | Buttons |
  |---|---|
  | brush | brush |
  | sketch pencil, sketch fill; lasso or hand on a sketch layer | sketch color |
  | sketch eraser | none |
  | text | fill |
  | anything else | fill and stroke |

  Fill and stroke also need the selection to offer colors (`ShowAppearance` and `ShowFillAndStroke`), else none shows (R5.4).
- **Hiding (R3.1):** `IsVisible` is false too when only "More" would be left: sketch fill, lasso and hand (no sketch size),
  and a shape tool or selection whose column has no setting besides the colors.
- **Dependencies:** `EditorState`, `PropertiesViewModel`, `TabletPanelViewModel` (More), `CanvasAreaViewModel`.

### SideBarView
- **Purpose:** the column: a `Border.sideBar` of fixed width `SideBarWidth`, a vertical `ScrollViewer` (R2.7) and the buttons
  top to bottom. Node separators become horizontal lines.
- **Layout:** toggle and choice buttons show their icon. Flyouts and tooltips open to the right (R2.6). "More" is last. The
  color buttons move out (R2.4).

### ToolColorsView (new, `Views/Tablet`)
- **Purpose:** the color buttons at the bottom of the tool column, fill above stroke, `TouchTargetSize` each.
- **Look:** the fill is a filled rounded square, the stroke a ring in the stroke color (R5.2), the brush a ring and the sketch
  color a filled square. No color is an empty outline; a mixed selection adds "Mixed", as the column does today.
- **Popups:** the `ColorPickerView` flyouts and their open and close code move here from `SideBarView`, unchanged, opening to
  the right (R5.1).
- **Data:** the `SideBarViewModel`. It closes these popups on `ContextChanged` too.

### TabletToolColumnViewModel
- `Colors` (the `SideBarViewModel`) replaces `ColorSwatch`. The shell creates the `SideBarViewModel` before the tool column.

### Removed
- `TabletColorSwatchViewModel`, `TabletColorSwatchView`, their tests, the text "Fill and stroke color" and the two swatch
  sizes in the theme, replaced by the sizes the new buttons need.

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
- `SideBarViewModel`: the color buttons for each row of the table, and hidden when only "More" would be left.
- `CanvasAreaViewModel`: `IsPointerDown` after press, release and cancel.

### Integration Testing (headless)
- The existing bar tests, moved to the column.
- A color button opens its picker and not the Properties panel; the right buttons show for brush, sketch and text.
- The column takes width from the canvas and gives it back, and the artboard keeps its place on screen.

### End-to-End Testing (tablet)
- Draw with brush and pencil: nothing blinks. Select and deselect: the drawing does not move.
- Each color button opens its picker on screen, in landscape and portrait.
- Popups open beside the column; scrolling with finger and pen while the keyboard is open; portrait and landscape.
