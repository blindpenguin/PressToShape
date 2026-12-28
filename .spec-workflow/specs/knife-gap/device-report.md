# Device report: Knife gap

Tablet TB336FU, Android 17, Release build. Pen input injected with `adb`, not a real pen.

| Check | Result |
|---|---|
| Gap field in the top bar, set with the slider | 0 px at first, 44 px after dragging |
| Freehand cut through a filled rectangle, preview while the pen is down | strip with flat ends and the knife line; two pieces came apart exactly along it |
| Straight cut (Shift tapped) through an empty rectangle | two closed frames with an even, upright gap |

Not checked: a real pen, a thick outline, and the gap on the desktop (covered by tests only).
