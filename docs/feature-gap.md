# Feature gap: what a vector drawing app is expected to have, and where PressToShape is

Status: **first draft** (2026-11-15), updated 2026-12-26 for pinch resizing, opening files from the system, image import, the ZIP project file, the tablet gallery and the tablet actions panel, 2026-12-25 for the freehand brush, the Export dialog, copy and paste of appearance, stroke caps and joins and the removal of the controls that did nothing, Document Settings, dashed strokes, Stroke to Path and Simplify, 2026-12-24 for mirrors and masks, 2026-12-19 for autosave and crash recovery, 2026-12-02 for Rotate 90°, flip, align and distribute, 2026-11-18 for text (point and area text, formatting, SVG export, Convert to Outlines), for ruler guides and smart guides, and for the grid, snapping to the grid and to objects and the Show Rulers switch, and 2026-11-17 for groups, arrange, lock and hide, the object list, the ring context menu, the path model with the Pen tool, the Node and Direct Select tools, rounded corners on rectangles, layer management, compound paths with the boolean operations, and Convert Object to Path and Reverse Direction. Based on the code and the steering docs, not on a user survey. It is a planning aid, not a commitment. Scope decisions are in `.spec-workflow/steering/product.md`.

Columns:
- **Done**: works in the app now.
- **UI only**: a menu item, button or tool exists, but it does nothing yet (disabled or no behavior).
- **Missing**: nothing exists.
- **Stage**: where `product.md` puts it. *MVP*, *After MVP*, *Out of scope*, or *Unplanned* (not mentioned there).

## Summary

The shell, the canvas, rectangles, ellipses and paths drawn with the Pen, selection and transform, node editing, appearance, undo and redo, groups and arrange, lock and hide, the object list, layer management, boolean operations, combine and break apart, convert to path and reverse direction, the grid and snapping, ruler guides and smart guides, the freehand brush, image import, the tablet gallery, and file save, load and export (PNG, JPEG, WebP, SVG, PDF) work. All MVP features are built; the tablet still has open device checks. Of the larger items planned after the MVP, effects, the assets panel and SVG import are missing. Opening a drawing from outside the app (double-click in the file manager, a path on the command line, "Open with" on the tablet) is missing too and is definitely needed.

The structural base is in place: **`PathShape`** (line and cubic bezier segments, open or closed, non-zero or even-odd fill) keeps the box and rotation of every other shape and stores its nodes as fractions of the box, so move, resize, rotate, groups and arrange work on it unchanged. A path can have several sub-paths (compound paths), which is what the boolean operations, Combine and Break Apart produce. Text, masks and SVG import build on it.

## 1. Drawing tools

| Feature | State | Stage |
|---|---|---|
| Rectangle, ellipse | Done | MVP |
| Pen / bezier (click, drag, preview, close, continue, add and delete points) | Done | MVP |
| Node / curve tool, Direct Select | Done: select and move nodes and handles, bend segments, node types, pick shapes inside groups | MVP |
| Star | Out: not planned, the tool was removed | Out of scope |
| Spiral | Out: not planned, the tool was removed | Out of scope |
| Freehand pencil / brush with pen pressure | Done: the Brush (B) draws a smoothed line; stylus pressure and tapered ends become width points (not checked with a pen on a device yet) | Unplanned |
| Line and polyline | Done (an open path of the Pen) | Unplanned |
| Rounded corners on rectangles | Done: four radii per rectangle, set in the Properties panel or by radius handles, saved, exported to SVG | Unplanned |
| Arc, pie and polygon (n sides) | Missing | Unplanned |
| Text | Done: point text (click) and area text (drag a box), typed on the canvas, see section 7 | After MVP |
| Eraser, knife / scissors | Missing | Unplanned |

## 2. Selection and editing

| Feature | State | Stage |
|---|---|---|
| Click, rubber-band and multi-select, select all, deselect | Done | MVP |
| Move, resize, rotate with handles | Done | MVP |
| Numeric X, Y, width, height, rotation, keep proportions | Done | MVP |
| Nudge with arrow keys | Done | MVP |
| Cut, copy, paste, paste in place, duplicate, delete | Done | MVP |
| Rotate 90° and flip | Done: Object menu, toolbar and the Transform section of the Properties tab (also on the tablet); a selection turns or mirrors as one unit; `Ctrl+]`, `Ctrl+[`, `Ctrl+Shift+H` on the desktop; text is not mirrored | MVP |
| Edit path nodes, handles, add and delete nodes | Done: Pen adds and continues, the node tools move, convert (corner, smooth, symmetric) and delete nodes, rectangles and ellipses become paths on the first edit | MVP |
| Mirror (live symmetry) | Done: a mirror keeps its source shapes and reflects them across one or two draggable axes at any angle; halves join on the axis or are copied; draw and edit inside it, Expand or Release it; Mirror at Center for symmetric pairs, Mirror menu, toolbar button, Properties tab, tablet actions panel | Unplanned |
| Skew / shear | Missing | Unplanned |
| Scale and rotate around a chosen origin | Missing | Unplanned |
| Select same fill or stroke, select by type | Missing | Unplanned |
| Lasso select | Missing | Unplanned |
| Transform again | Missing | Unplanned |
| Array / tiled clones | Done: generators (grid, circle and scatter layouts) | Unplanned |

## 3. Appearance

| Feature | State | Stage |
|---|---|---|
| Solid fill and stroke, stroke width, opacity | Done | MVP |
| Color picker, palette, recent colors, eyedropper | Done | MVP |
| Stroke cap and join | Done: canvas, project file and exports | Unplanned |
| Dashes | Done: dashed, dotted, dash-dot and one own dash and gap, in stroke widths. No longer sequences or offset | Unplanned |
| Variable line width | Done: width points on paths, rectangles and ellipses with the Width tool (W) and presets (taper, swell, nib); canvas, project file and exports. Both sides equal, no text | Unplanned |
| Stroke alignment | Missing | Unplanned |
| Gradients (linear, radial) | Done: fill and stroke of rectangles, ellipses, paths, text and live shapes; any number of stops with alpha, radial with focal point; Gradient tool with handles on the canvas, stop bar in Properties, eyedropper takes a color or with Ctrl (long press) the whole gradient; saved and exported to SVG. No gradient swatches, spread modes, conic gradients or one gradient across several shapes | After MVP |
| Patterns, mesh gradients | Missing | Unplanned |
| Blend modes | Missing | Unplanned |
| Effects: blur, drop shadow, filters | Missing | After MVP |
| Multiple fills and strokes per object | Missing | Unplanned |
| Markers (arrowheads) | Missing | Unplanned |
| Copy and paste appearance | Done (desktop Edit menu, tablet actions panel) | Unplanned |
| Style presets | Missing | Unplanned |

## 4. Layers and organization

| Feature | State | Stage |
|---|---|---|
| Layers: show, hide, lock | Done | MVP |
| Add, delete, rename, reorder, duplicate layers; merge a layer down (buttons in the Layers panel, Layer menu on desktop, drag a layer row onto another) | Done | MVP |
| Groups: group, ungroup, nested groups, enter a group with a double-click or double-tap | Done | MVP |
| Arrange: bring to front, forward, backward, send to back (within one layer or group) | Done | MVP |
| Lock and hide single objects, Show All and Unlock All | Done | MVP |
| Object names, an object list / outline (rename, expand, drag to reorder within a group) | Done | Unplanned |
| Move objects between layers (drag onto a layer row, or Layer menu: Move Selection to the layer above or below) | Done | Unplanned |
| Clipping masks, opacity masks | Done: a mask group whose topmost object clips the others or fades them by its brightness; invert, move the content without the mask, add and remove content, release; enter it to edit. Also clip groups (Clip to Bottom Shape): the bottom object is drawn and clips the ones above it, its outline on top, for shadows and highlights that follow a shape. Object > Mask menu, Properties tab, tablet actions panel; saved and exported to SVG. A gradient as opacity mask gives a soft fade; no layer masks | After MVP |
| Symbols and reusable assets | Missing | After MVP |

## 5. Canvas and precision

| Feature | State | Stage |
|---|---|---|
| Zoom, pan, wheel zoom, fit artboard, 100% | Done | MVP |
| Rulers | Done: the "Show Rulers" switch hides and shows them and is remembered | MVP |
| Touch pan and pinch zoom | Done | MVP |
| Snapping to grid and objects | Done: moves, resizes, new shapes, Pen points and handles, node moves and arrow-key nudges snap to grid lines, to the edges and centers of other objects and the artboard, and to path nodes (8 screen pixels, guide lines, hold Ctrl on desktop to suspend; switches in the View menu on desktop and in the status bar, saved as user settings) | MVP |
| Grid | Done: shown on the artboard, behind the shapes, spacing 1 to 1000 (default 10), thinned at low zoom, not exported | MVP |
| Guides (drag from the ruler) | Done: drag out of a ruler, move by dragging, delete by dropping on the ruler or with Delete, saved in the project file, snapped to with Snap to Objects, "Show Guides" switch | Unplanned |
| Align and distribute | Done: six aligns and equal-gap distribute (three or more objects), to the selection, the artboard, the first or last selected, or the largest or smallest object (dropdown, remembered), Object menu, toolbar and the Align & Distribute section of the Properties tab | After MVP |
| Smart guides | Done: distance labels, equal spacing, equal size while moving, resizing and drawing, and segment middles and crossings for Pen points and nodes, one "Smart Guides" switch (off by default) | Unplanned |
| Smart guides for rows of evenly spaced objects, snap to segment middles for moves | Missing | Unplanned |
| Outline / wireframe view | Missing | Unplanned |
| Multiple artboards | Missing | Unplanned |
| Document settings (artboard size, units, color mode) | Done for the artboard size (px, mm or in, with an anchor; content is not scaled). Color mode and editor units are missing | Unplanned |
| Units other than px | Missing | Unplanned |

## 6. Path operations

| Feature | State | Stage |
|---|---|---|
| Convert object to path | Done: rectangles and ellipses (also inside selected groups) become paths that look the same, one undo step, `Ctrl+Shift+O` on the desktop, also in the tablet Path submenu | After MVP |
| Stroke to path | Done: rectangles, ellipses and paths, with width, width points, cap, join and dashes, within 0.1 px; a filled shape becomes a group of fill and outline | After MVP |
| Union, difference, intersection, exclusion | Done: on rectangles, ellipses and closed paths, curves are kept where unchanged, one undo step, large inputs run in the background | After MVP |
| Live shapes | Done: a group can be made live, each child is added, subtracted, intersected or excluded, the result updates while shapes move, Expand makes a plain path, Release gives the shapes back, saved in the project file and exported to SVG as one path | After MVP |
| Generators | Done: shapes become the sources of copies in a grid, circle or scatter layout, with start, end and random values for size, rotation, opacity and more, an own color list, shuffle, canvas handles, Expand and Release, saved in the project file and exported to SVG | After MVP |
| Combine, break apart | Done: compound paths with holes (even-odd), Break Apart keeps rotation and place | After MVP |
| Reverse direction | Done: paths (also inside selected groups), every sub-path reversed in place, one undo step | After MVP |
| Simplify | Done: selected paths, strength slider with preview and node count, corners and ends stay | After MVP |
| Offset path, inset and outset | Missing | Unplanned |
| Path effects, trace bitmap | Missing | Unplanned |
| Blend and envelope distort | Missing | Unplanned |

## 7. Text

| Feature | State | Stage |
|---|---|---|
| Point and area text | Done: the Text tool (T) creates point text with a click and area text with a drag, snapped like shapes; typed on the canvas (double-click with the Select tool edits it); saved in the project file and exported as SVG `<text>` (the tablet was not checked yet) | After MVP |
| Font, size, weight, alignment, spacing | Done: one format for the whole text (font, size, bold, italic, left/center/right, line and letter spacing) in the Text section of the Properties tab; the next text uses the last values. No formatting of single characters | After MVP |
| Text on a path | Missing | Unplanned |
| Convert text to path | Done: "Convert Text to Path" (Text menu) and "Convert Object to Path" make one compound path per text with the counters as holes; boolean operations wait until the text is converted | After MVP |
| Font fallback and missing-font handling | Done: a font that is not installed keeps its name in the file, is drawn with the platform fallback and is marked "(not installed)" in the font list | Unplanned |

## 8. History and files

| Feature | State | Stage |
|---|---|---|
| Undo, redo, named history panel | Done | MVP |
| New, open, save, save as, recent files | Done | MVP |
| New document dialog (start screen) | Done: shown at start and for New; presets (paper, screen, square, device), custom size in px, mm or in, portrait or landscape, Open file… and the recent files | Unplanned |
| Drawing gallery (tablet) | Done: the start screen; drawings are kept in the app's data folder and save themselves; New, Import, Rename, Duplicate, Save a Copy and Delete. Takes the place of recent files on the tablet | Unplanned |
| Unsaved-changes prompt | Done | MVP |
| Export | Done: one Export dialog with preview for PNG, JPEG, WebP, SVG and PDF of the artboard | MVP |
| Autosave and crash recovery | Done: on desktop a private recovery copy of unsaved work, offered at the next start, with a switch in General settings; on the tablet drawings save themselves into the gallery (autosave checked on the device) | Unplanned (principle 5: "no lost work") |
| Open a drawing from outside the app: double-click in the file manager (`.p2s` file association) and a path on the command line | Missing, **definitely needed** on every platform that allows it: Linux and Windows (double-click and console), Android ("Open with" for a `.p2s` file) | Unplanned |
| SVG import | Missing | After MVP |
| Export of a selection or area | Missing | Unplanned |
| Import of raster images | Done: PNG, JPEG and WebP by file picker, paste and drag and drop, on the tablet also from the gallery, a share or the camera; crop, mask and pick colors; stored inside the drawing. Not every tablet route is checked on a device yet. No linked pictures, HEIC, GIF or BMP, and no pixel editing | After MVP |
| Project file | Done: `.p2s` is a ZIP container with the drawing and each picture as a file of its own | MVP |
| Preferences (settings dialog) | Done: Edit > Preferences… (desktop window) and the actions panel (tablet, list first and then the page); categories General (language), Canvas (rulers, grid, grid spacing) and Snapping (snap and guide switches); OK, Cancel and Restore defaults per page | Unplanned |
| User manual, keyboard shortcut list, about box | Done (desktop) | Unplanned |
| Translations (English, German) | Done | Beyond the steering docs |

## 9. Touch and stylus (tablet)

| Feature | State | Stage |
|---|---|---|
| Tablet layout, floating panels, grouped tools | Done | MVP |
| Pinch zoom, two-finger pan, long press | Done | MVP |
| Pinch to resize the selected objects (quality of life) | Missing: a pinch only zooms the canvas. Wanted: with objects selected, a pinch can also resize them. How it is told apart from zooming is still to be decided | Unplanned |
| Pen pressure | Done for the Brush, as width points (not checked on a device yet) | Unplanned |
| Pen tilt | Missing | Unplanned |
| Palm rejection | Shelved, see [palm-detection.md](palm-detection.md) | Unplanned |
| Ring context menu (right-click, long press, Menu key): group, ungroup, duplicate, delete, lock, hide, arrange; paste and select all on empty canvas | Done (fixed slots; the barrel button of a pen is not checked on a device yet) | Unplanned |
| Customizable ring slots | Missing (the settings dialog now exists, it has no ring page yet) | Unplanned |
| Other stylus-button actions, eraser end | Missing | Unplanned |
| On-screen modifier keys (shift, ctrl) | Missing | Unplanned |

## 10. Standards and interoperability

| Feature | State | Stage |
|---|---|---|
| SVG 1.1 export of rect, ellipse and groups | Done | MVP |
| W3C SVG conformity as a goal | Idea, see [svg-conformity.md](svg-conformity.md) | Not decided |
| Accessibility (keyboard navigation, screen reader names) | Partly: accessible names exist | Unplanned |
