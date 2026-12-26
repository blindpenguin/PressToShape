# Device and desktop check

Date: 2026-12-26. Tablet: TB336FU, Android 16, Debug build. Desktop: Linux, on a private virtual X screen with its own settings and data folders. The test drawing on the tablet was deleted afterwards.

## Tablet (one finger, over adb)
| Check | Result |
|---|---|
| Width tool in the group of Pen, Brush and Node | Listed; selects |
| Brush stroke with Taper ends | Pointed ends, editable points |
| Drag away from a line | A point is added and the width follows |
| Width section: fields and buttons | Touch sized, all reachable by scrolling |
| Delete width point, and the toolbar's Delete | Removes the point, the line stays |
| Preset Taper start | Applied |
| Restart and reopen | Widths kept; gallery thumbnail shows them |

## Desktop
| Check | Result |
|---|---|
| Width tool on a rectangle | Becomes a path with the point, in one gesture |
| Stroke width change | The widths scale with it |
| `Delete` | Removes the point, the shape stays |
| German texts | Shown |

## Seen
- A tapered Brush line gets about three points at each end. On a short taper their circles overlap, so they are hard to pick apart at low zoom, mainly by finger.

## Not checked
- Pen pressure, and feel of the handles with a pen or a finger (owner).
- Dragging on a line of 100 nodes on the tablet (only the benchmark on the desktop).
- The exported PNG, JPEG, WebP, SVG and PDF files, opened in another program (covered by tests).
- Windows.
