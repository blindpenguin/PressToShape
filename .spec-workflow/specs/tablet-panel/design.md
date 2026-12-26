# Design Document

## Overview

Two independent changes in the tablet layout: the floating panel keeps its views and only hides them, and the canvas can
hand a press to the panel, which closes instead of the tool acting. The desktop layout is not affected.

## Steering Document Alignment

`tech.md` and `structure.md`: rules live in view models (testable without a UI), view-only work in code-behind, no new
packages. No user-visible text is added.

## Code Reuse Analysis

- `TabletPanelViewModel`: already knows what is open and applies pending values on `Close()`.
- `CanvasAreaViewModel.ApplyTouch`: already tells a one-finger press from a second finger (`CancelPress`).
- `RingMenu.Content`: the same pattern, the shell gives the canvas something it may ask.
- `ViewLocator`: still builds the three tab views.

## Components and Interfaces

### `ICanvasPressGuard` (new, `ViewModels/Editor/`)
```csharp
internal interface ICanvasPressGuard
{
    bool Claims(Tool tool);   // should this press be used up instead of reaching the tool?
    void Dismiss();           // called once for a claimed press
}
```
`TabletPanelViewModel` implements it: `Claims` is true while the panel is open and the tool is Pen, Brush, Rectangle,
Ellipse or Text; `Dismiss` calls `Close()`. `TabletShellViewModel` sets `Canvas.PressGuard = Panel`. The desktop sets none.

### `CanvasAreaViewModel`
A press is claimed when `PressGuard.Claims(tool)` and no color pick is running (R2.7). A claimed press starts nothing: no
long press, no brush cursor, and its moves and release are ignored.

- **Mouse and pen:** `Dismiss()` at once, in `PointerPressed` and `DoubleClick`.
- **Finger:** `Dismiss()` when the finger **lifts**, so that a second finger arriving first turns it into a pan or zoom
  with the panel still open (R2.5). A `CancelPress` or a system cancel only forgets the claim.

So a finger closes the panel on lifting and the pen on touching down.

Unchanged: the right button and the pen's barrel button still open the ring menu, the middle button pans, and a drag out
of a ruler makes a guide. These are deliberate actions, not drawing.

### `TabletShellView` (added after the first device test)
The shell view has a tunnel handler, `OnCanvasPressed`, that closes the panel on **every** press on the canvas before the
canvas sees it. It was missed in the first version of this design: with it the guard finds the panel closed and the tool
draws. It is **removed**, so the guard alone decides. This changes today's behavior as R2.4 and R2.5 require: with Select,
Direct Select, Node, Width, Gradient, Eyedropper, Hand and Zoom, and during a two-finger gesture, the panel now stays open.
A headless test presses on the canvas of the shell view, with a drawing tool and with Select.

### `TabletPanelView` and `TabletPanelViewModel`
- One `ContentControl` per tab (Properties, Layers, History), shown by `ShowsProperties`, `ShowsLayers`, `ShowsHistory`.
  `Content` is removed. A tab that was never shown is not built, because hidden controls are not laid out.
- Scroll positions stay by themselves (R1.4).
- When the panel is hidden or changes tab and the focus is inside it, the code-behind clears the focus, so that the
  on-screen keyboard does not stay. Today removing the view does this.

### Building ahead (R1.2)
- `TabletPanelViewModel.IsPreparing`: while true, the panel counts as visible for Properties, with `Opacity` 0 and no hit
  testing, so it is laid out once and nothing is seen.
- After a drawing opens, `TabletShellViewModel` calls `Panel.RequestPrepare()`. The view waits for the drawing to be shown
  (a background-priority post), sets `IsPreparing`, and ends it with a second post after the layout.
- It happens once per app run. Opening a tab during it ends it at once.

The UI is busy for about 0.7 s once, shortly after the first drawing appears.

## Data Models

None.

## Error Handling

1. **A tool change between finger down and up:** the claim was made at the press and is kept; the panel closes.
2. **The panel is closed by its icon or Back while a finger is claimed:** `Dismiss()` on a closed panel does nothing.
3. **The preparing is interrupted** (gallery opened again): the next post ends it; a prepared view stays usable.

## Testing Strategy

- `TabletPanelViewModelTests`: `Claims` per tool, open and closed; `Dismiss` applies pending values; which tab shows;
  preparing once, and ended by opening a tab.
- `CanvasAreaViewModelTouchTests` and `CanvasAreaViewModelTests`: a claimed press leaves document and selection alone for
  mouse, pen and finger; the next press draws; two fingers keep the panel; a color pick is not claimed.
- Headless test of `TabletPanelView`: the same view instance after closing and reopening, and nothing visible while
  preparing.
- On the tablet (release build): opening and closing times as before, a tap and a two-finger zoom with a drawing tool,
  the keyboard after closing with a focused field, a color picker open while the panel closes, and whether drawing and
  dragging feel slower with the panel's views kept.
