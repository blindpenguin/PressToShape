# Design Document

## Overview
The work is almost all in `App`. Handle positions and drag math stay pure functions in `Workspace`, as `GeneratorHandles` is today. Looks are pure functions on `GeneratorSettings` in `Core`. The floating bar is a new view model and view inside the canvas area, so desktop and tablet share it. The document model and file format do not change.

## Decisions Taken (confirmed with the owner)
All of `requirements.md` (with the count steppers of R9), and: grid spacing also has a pill handle between the first two columns and rows, so it works when copies overlap (R2.2).

## Decisions made in this design (change on request)
- **Handle places** are chosen so that they do not lie on each other (sizes in screen pixels, from the box or ring):
  - Count steppers: 28 px below the box (columns, circle, scatter) and 28 px right of it (rows), centered on that side. Spacing pills halfway between the first two columns and the first two rows.
  - Circle: the ring is the line itself. A thin solid arc (the track) runs inside the copies from start to end, following a spiral; a round knob sits exactly on each end, the start filled and the end hollow. The track lies 6 screen pixels inside the inner edge of the copies (their half size), and is left out with its knobs while the radius left for it is under 24 pixels.
  - Circle radius handle (type `Ring`, now also a point handle): a round knob with a double arrow pointing in and out, on the ring halfway between two neighboring copies, the gap nearest to 135° (bottom left). The gap that closes a full circle is left to the spiral knob. With one copy it sits opposite the copy (full circle) or in the middle of the arc. Hidden while the radius is under 24 screen pixels; the ring line can still be dragged.
  - Spiral knob (type `SpiralRadius`): a round knob with a small spiral, on the ring at the end radius, just after the last copy (half its size plus 14 screen pixels further along, at most halfway to the next copy of a full circle, or halfway across the open part of an arc). An end radius within 8 screen pixels of the start radius snaps to it. While the radii differ, a faint ring marks the place at the start radius.
  - Scatter: width on the right of the area, height at its bottom.
  - Markers: at the center of the first and last copy. A click opens the copy handles; a drag on a marker moves the generator as a drag on the copy does today. Two markers on one spot are drawn side by side.
- **Copy handles:** corners for size, side middles for width and height, the rotate handle above, a small opacity slider below.
- **Width and height handles** are also hidden for a group with a rotated shape, because the generator ignores stretch there.
- **Randomness:** a copy handle shows on the drawn copy and changes the base value by the difference between the wanted and the drawn value.
- **Distance progression:** the innermost copy may not be at exactly 0. The start value is solved so that this copy gets the dragged value, then clamped. If its progress is within 0.01 of the other end, the drag changes nothing.
- **Jumble is shown as active** when random rotation is 30°, random size 20% and, except for scatter, the position jitter is above 0. The jitter is not compared exactly, so changing the spacing does not switch the look off.
- **Small generators:** like the radius handles, markers, pills and arc handles are hidden while the generator is small on the screen.
- **Count steppers are real buttons**, not drawn on the canvas, so they have accessible names, tooltips, a disabled state and touch targets. They do not take the keyboard focus, so Escape still reaches the canvas.
- **Holding an arrow:** the button repeats; after 15 repeats each repeat counts five times as far. The value is previewed and committed once on release.
- **History** keeps the one name "Change generator".

## Steering Document Alignment
- **tech.md:** no new package, every change goes through the history.
- **structure.md:** pure logic in `Workspace` and `Core/Generators`, view models and views in `Editor/`.

## Code Reuse Analysis
- `GeneratorHandles`, `CanvasInteraction.Generator`: extended (preview during the drag, one step on release, Escape).
- `GeneratorEditor.Change`: used by the bar, so limits and messages stay in one place.
- `GeneratorCopies.Of`: drawn copies for markers, gaps and copy handles.
- `RadiusHandles`: grab sizes for mouse and touch, hiding when small.
- `SelectionOverlay`, `DocumentCanvasControl.Generator`: drawing. Smart guide label drawing: the value label.
- `PanelPreferences`: pattern for the bar setting. `MenuItemViewModel.Toggle`: menu items.
- `CollapsibleSection`: the Advanced section.

## Architecture
```mermaid
graph TD
    View[CanvasAreaView] --> VM[CanvasAreaViewModel]
    VM --> Inter[CanvasInteraction.Generator]
    Inter --> H[GeneratorHandles]
    Inter --> C[GeneratorCopyHandles]
    VM --> Bar[GeneratorBarViewModel]
    Bar --> Ed[GeneratorEditor]
    Bar --> Looks[Core GeneratorLooks]
    VM --> Place[GeneratorBarPlacement]
```

## Components and Interfaces

### Core
- **`Generators/GeneratorLooks`**: `Apply(settings, look)`, `IsActive(settings, look)`, `Remove(settings, look)`, `Reset(settings)`. `GeneratorLookType`: FadeOut, Shrink, Twist, Jumble. Values as in R7.1. The distance between neighbors is the smaller grid spacing, or the arc length between two circle copies.
- **`GeneratorCopies.Result`** also reports which copy is first and which is last, following Progress by, and their progress.

### App, `Workspace/`
- **`GeneratorHandles`**: types `SpacingX`, `SpacingY`, `Ring`, `SpiralRadius`, `ArcStart`, `ArcEnd`, `AreaWidth`, `AreaHeight`. They replace `GridSpacing`, `GridCount`, `StartRadius`, `EndRadius`, `AreaSize`. `Positions`, `Hit` (also the gaps between copies and the ring line), `Drag`, and `ValueOf` for the label.
  - Ring: adds the same change to both radii, limited so that neither goes below 0.
  - Arc start moves start angle and sweep so that the end stays; arc end changes the sweep. Both stop where the ends meet, at a full turn or at nothing; the drag adds up the pointer's way around the center move by move, so more than half a turn works. When the knobs would overlap (full circle or nothing), they move apart along the track by half a knob each, so both can be grabbed.
- **`CountSteppers`** (new, pure): from the generator and the view to the steppers: which counts, their value, their place in screen pixels, and whether each arrow can act. A column or row change keeps the first copy in place.
- **`GeneratorCopyHandles`** (new): markers and the handles of one copy, with their drag math (Size, Rotation, Opacity, Width, Height).
- **`EditorState.EditedCopy`** (`None`, `First`, `Last`): set by a click on a marker; reset on a click elsewhere, Escape, a change of selection or tool, and when the generator changes its layout.
- **`CanvasInteraction.Generator`**: the drags above; one history step per drag.
- **`GeneratorBarPlacement`** (new, pure): box of the generator, viewport size and bar size to a position: below (under the stepper), else above, else the bottom edge; always inside the canvas and clear of the steppers (R6.2).
- **`GeneratorBarPreferences`** (new): `ShowGeneratorBar` in `AppSettings`, default on, untrusted value handled as in `PanelPreferences`.
- **`SelectionOverlay`**: `GeneratorHandles` carries type, position and direction; adds the ring and area outlines and the copy handles.

### App, view models and views
- **`CanvasAreaViewModel`**: hover and drag label (translated name, or value in the localizer culture), cursor per handle (existing resize, rotate and hand cursors), bar visibility and position.
- **`CountStepperViewModel`** and **`CountStepperView`** (new, `Editor/`), hosted in the canvas area like the text editor: two arrow buttons and the number. Press, repeat, release and cancel go to `GeneratorEditor.Preview` and `Commit`.
- **`GeneratorBarViewModel`** and **`GeneratorBarView`** (new, `Editor/`): three layout toggles, four looks, Reset, Use palette, Clear, Shuffle; icon buttons with tooltips and accessible names. The view reports its size; the view model places it. Hidden during any canvas drag, pan or two-finger gesture, while copy handles are open, and when switched off.
- **`DocumentCanvasControl.Generator`**: draws each handle type with its own simple geometry, outlines and label. Colors and sizes from `Theme.axaml`, larger targets on touch.
- **Menus:** "Generator _Bar" in the desktop View menu and in the tablet overflow.
- **`GeneratorPanelViewModel` / `View`**: an "Advanced" section, collapsed by default, holds the randomness per property, position randomness, random flip, Blend by and Source order. The Sources section is gone.

### Panel labels (R8.2)
| Today | New |
|---|---|
| Sweep angle | Arc |
| Start angle | Starts at |
| Start radius | Radius |
| End radius | Spiral end radius |
| Start / End | First copy / Last copy |
| Randomness | Random amount |
| Position jitter | Random position |
| Random flip | Random mirroring |
| Progress by | Blend by |
| Turn to center | Turn with the circle |
| Apply to | Color applies to |

The other labels stay.

## Data Models
No change to the document. New setting: `ShowGeneratorBar` (bool).

## Error Handling
1. **A drag or look exceeds a limit:** as today, the count is reduced and the message shows once.
2. **A value would leave its range:** clamped.
3. **The generator disappears during a drag (undo, delete):** the drag is dropped, nothing is recorded.
4. **All sources hidden:** no markers or copy handles; layout handles stay.
5. **Damaged setting value:** default.

## Testing Strategy
- **Count steppers:** positions per layout, limits, Shift, repeat speed, one undo step per press, Escape; headless: a click on an arrow changes the count and keeps the selection.
- **Core:** every look (apply, active, remove, stacking, reset, scatter without jitter), first and last copy for both progressions.
- **App:** handle positions, hits and drags per type, including mirrored and turned generators; copy handle drags with randomness and distance progression; bar placement; bar view model and visibility; preferences; panel; menus and translations.
- **Headless:** a drag through the view records one step; the bar is shown at its place and its buttons work.
- **Benchmark:** a handle drag with 500 copies (`GeneratorBenchmarks`).
- **Manual:** desktop run; tablet check by the owner.
