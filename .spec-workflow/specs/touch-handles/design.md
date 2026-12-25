# Design Document

## Overview

The handle positions stay pure functions in `Workspace/`. They get one extra input, the **handle layout**, which says whether they are computed for the desktop or the tablet layout. Drawing (`SelectionOverlay`) and hit testing (`CanvasInteraction`) pass the same value, so what is drawn is what can be grabbed.

## Steering Document Alignment

- `tech.md` / `structure.md`: the change stays in `PressToShape.App` (`Workspace/`, `ViewModels/`), with no new dependency and nothing in Core.
- The handle numbers stay constants next to the code that uses them, like `RadiusHandles.MinInset` today. They are geometry, not theme sizes.

## Code Reuse Analysis

- `RadiusHandles`, `GeneratorHandles`, `MirrorHandles`, `SelectionGeometry`: extended with the layout parameter.
- `EditorShellViewModel` already takes a layout-dependent constructor argument (`showRulersByDefault`, set by `TabletShellViewModel`). The handle layout goes the same way, so it is testable without a view or theme.

## Architecture

```mermaid
graph TD
    T[TabletShellViewModel: HandleLayout.Touch] --> E[EditorShellViewModel]
    D[DesktopShellViewModel: default] --> E
    E --> C[CanvasAreaViewModel]
    C --> I[CanvasInteraction: hit tests]
    C --> O[SelectionOverlay.Build: drawing]
    I --> H[RadiusHandles, GeneratorHandles, MirrorHandles, SelectionGeometry]
    O --> H
```

## Components and Interfaces

### HandleLayout (new, `Workspace/HandleLayout.cs`)

`internal enum HandleLayout { Desktop, Touch }`. It is an optional last parameter with the default `Desktop`, so existing calls and tests keep their behavior (R5.1). The input type plays no part in it (R5.2).

### Radius handles (R1, R2)

- `IsShown`: the shorter side must be at least 64 px (desktop) or 100 px (touch).
- `Position`: desktop as today. Touch: the drawn inset runs from 24 px to `half side - 26 px` instead of to `half side`. A center is then at least 26 px from the middle on each axis, and its 36 px grab area leaves the middle 16 x 16 px free.
- `GrabOffset` and `RadiusAt` are **not** changed: the radius still follows the pointer as on desktop, over the whole range, without a jump at the press. Only the drawn handle moves less.
- Consequence: at exactly 100 px the drawn handle does not move while the radius changes; the outline and the fields show the change.

### Free center on tiny shapes (R1.2)

Below 10 px on screen, even the smallest resize grab areas reach the middle. In the touch layout `SelectionGeometry.HitHandle` therefore ignores a handle when the point is nearer to the frame center than to that handle. For all normal sizes this changes nothing.

### Radial generator handles (R3)

In the touch layout `GeneratorHandles.Positions`, for a circle:

1. Arc knobs: when their ends are closer than 36 px, move them apart along the track (today: 14 px) so that they are at least 36 px from each other.
2. Spiral knob: move it further along the ring, the same way it already points, until it is 36 px from both arc knobs. `Home` uses the same angle.
3. Radius (ring) handle: of its possible places between copies, take only those 36 px from the others.
4. If there is no such arrangement (the circle is too small), leave out the spiral and arc knobs and keep the radius handle (R3.2). They return on zooming in (R3.3).

Drags are computed from the press point (distance outward, angle turned), not from the knob position, so a moved knob does not cause a jump (R3.4). A drag that makes the circle too small goes on until release, although the knob is hidden.

Grid and scatter handles are unchanged.

### Mirror axis handles (R4)

`MirrorHandles.Line` uses an overhang of 60 px in the touch layout (desktop 44). The rotate handle is 24 px above the frame, so every end of an axis is at least 36 px further along than the rotate handle, at any axis angle.

### Wiring

- `EditorShellViewModel`: new constructor argument `handleLayout`, passed to `CanvasAreaViewModel`.
- `CanvasAreaViewModel`: passes it to `CanvasInteraction` and `SelectionOverlay.Build`.
- `CanvasInteraction.*`: passes it in presses, hover and context menu.

## Data Models

None. Nothing is saved; the file format does not change.

## Error Handling

No new error cases. A handle that is left out cannot be hit, and the press falls through to the shape or the box selection as it does today.

## Testing Strategy

### Unit Testing

- `RadiusHandles`: shown at 99/100 px per layout; center never hits at any radius and rotation; radius at press unchanged; full range reachable.
- `SelectionGeometry`: center of a tiny frame hits no handle in touch.
- `GeneratorHandles`: pairwise distance of 36 px on a full circle, an empty arc and a spiral; extras left out on a small circle; desktop positions unchanged.
- `MirrorHandles`: distance to the rotate handle at several axis angles.

### Integration Testing

- `CanvasInteraction` in touch layout: dragging a small and a fully rounded rectangle from the center moves it; pressing the rotate handle of a mirror rotates.
- Shell test: the tablet shell uses `Touch`, the desktop shell `Desktop`.

### End-to-End Testing

On the owner's tablet over `adb`: the four cases of R1 to R4. Feel with finger and stylus: owner.

## Documentation

The user manual covers the desktop app, which does not change, so no manual page changes. Code index is regenerated.
