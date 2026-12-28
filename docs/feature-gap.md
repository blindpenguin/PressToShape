# Feature gap: what a vector drawing app is expected to have, and where PressToShape is

Last updated 2026-12-28 (first draft 2026-11-15, the changes since are in the git history). Based on the code and the steering docs, not on a user survey. A planning aid, not a commitment; scope decisions are in `.spec-workflow/steering/product.md`.

| Icon | Meaning |
|:---:|---|
| ✅ | **Done**: works in the app now |
| 🟡 | **Partly**: works, with a part still missing |
| ❌ | **Missing**: nothing exists |
| 💤 | **Parked**: shelved, or only an idea |
| 🚫 | **Not planned** |
| ❗ | Definitely needed |

**Stage** is where `product.md` puts a feature: *MVP*, *After MVP*, *Out of scope* or *Unplanned* (not mentioned there).

## At a glance

All MVP features are built; the tablet still has open device checks.

| Area | ✅ | 🟡 | ❌ | Still open |
|---|:---:|:---:|:---:|---|
| [Drawing tools](#1-drawing-tools) | 8 |  | 1 | Arc, pie and polygon (n sides) |
| [Selection and editing](#2-selection-and-editing) | 10 | 1 | 7 | Node types (corner, smooth, symmetric) with Direct Select; Rounded corners on paths (corner radius at a node); Skew / shear; Scale and rotate around a chosen origin; Select same fill or stroke, select by type; Lasso select; Transform again; Push tool (model a shape by pushing its outline) |
| [Appearance](#3-appearance) | 7 |  | 7 | Stroke alignment; Patterns, mesh gradients; Blend modes; Effects: blur, drop shadow, filters; Multiple fills and strokes per object; Markers (arrowheads); Style presets |
| [Layers and organization](#4-layers-and-organization) | 8 |  | 1 | Symbols and reusable assets |
| [Canvas and precision](#5-canvas-and-precision) | 8 | 1 | 4 | Document settings (artboard size, units, color mode); Smart guides for rows of evenly spaced objects, snap to segment middles for moves; Outline / wireframe view; Multiple artboards; Units other than px |
| [Path operations](#6-path-operations) | 8 |  | 3 | Offset path, inset and outset; Path effects, trace bitmap; Blend and envelope distort |
| [Text](#7-text) | 4 |  | 1 | Text on a path |
| [History and files](#8-history-and-files) | 13 | 1 | 1 | Double-click registration on Windows; Export of a selection or area |
| [Touch and stylus (tablet)](#9-touch-and-stylus-tablet) | 7 | 1 | 5 | Left-handed mode; Checkboxes on Android; Pinch to resize the selected objects (quality of life); Pen tilt; Customizable ring slots; Other stylus-button actions |
| [Standards and interoperability](#10-standards-and-interoperability) | 1 | 1 |  | Accessibility (keyboard navigation, screen reader names) |

## The base

The structural base is in place: **`PathShape`** (line and cubic bezier segments, open or closed, non-zero or even-odd fill) keeps the box and rotation of every other shape and stores its nodes as fractions of the box, so move, resize, rotate, groups and arrange work on it unchanged. A path can have several sub-paths (compound paths), which is what the boolean operations, Combine and Break Apart produce. Text, masks and SVG import build on it.

## 1. Drawing tools

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Rectangle, ellipse | MVP |  |
| ✅ | Pen / bezier (click, drag, preview, close, continue, add and delete points) | MVP |  |
| ✅ | Node / curve tool, Direct Select | MVP | Select and move nodes and handles, bend segments, node types, pick shapes inside groups |
| ✅ | Freehand pencil / brush with pen pressure | Unplanned | The Brush (B) draws a smoothed line; stylus pressure and tapered ends become width points (not checked with a pen on a device yet). A stroke from the end of a line carries it on, redraws its tail, closes it or joins another line |
| ✅ | Line and polyline | Unplanned | An open path of the Pen |
| ✅ | Rounded corners on rectangles | Unplanned | Four radii per rectangle, set in the Properties panel or by radius handles, saved, exported to SVG |
| ✅ | Text | After MVP | Point text (click) and area text (drag a box), typed on the canvas, see section 7 |
| ❌ | Arc, pie and polygon (n sides) | Unplanned |  |
| ✅ | Eraser, knife, scissors | Unplanned | On vector layers: the eraser removes area, the knife splits, also with a gap, the scissors break an outline |
| ✅ | Sketch layer: pixel drawing inside the app, to trace with paths and shapes | After MVP | Pencil, eraser, color fill, lasso, pictures and a reference image on their own layer |
| 🚫 | Star | Out of scope | Not planned, the tool was removed |
| 🚫 | Spiral | Out of scope | Not planned, the tool was removed |

## 2. Selection and editing

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Click, rubber-band and multi-select, select all, deselect | MVP |  |
| ✅ | Move, resize, rotate with handles | MVP |  |
| ✅ | Numeric X, Y, width, height, rotation, keep proportions | MVP |  |
| ✅ | Nudge with arrow keys | MVP |  |
| ✅ | Cut, copy, paste, paste in place, duplicate, delete | MVP |  |
| ✅ | Rotate 90° and flip | MVP | Object menu, toolbar and the Transform section of the Properties tab (also on the tablet); a selection turns or mirrors as one unit; `Ctrl+]`, `Ctrl+[`, `Ctrl+Shift+H` on the desktop; text is not mirrored |
| ✅ | Edit path nodes, handles, add and delete nodes | MVP | Pen adds and continues, the node tools move, convert (corner, smooth, symmetric) and delete nodes, rectangles and ellipses become paths on the first edit |
| 🟡 | Node types (corner, smooth, symmetric) with Direct Select | Unplanned | On the tablet the floating bar offers them. The Node section of the Properties tab offers them with the Node tool only |
| ✅ | Merge nodes | Unplanned | Stretches of neighbors, closing a line and joining two, at the first, middle or last picked node. By touch, holding a node picks it |
| ❌ | Rounded corners on paths (corner radius at a node) | Unplanned | Only rectangles have a corner radius |
| ✅ | Mirror (live symmetry) | Unplanned | A mirror keeps its source shapes and reflects them across one or two draggable axes at any angle; halves join on the axis or are copied; draw and edit inside it, Expand or Release it; Mirror at Center for symmetric pairs, Mirror menu, toolbar button, Properties tab, tablet actions panel |
| ✅ | Array / tiled clones | Unplanned | Generators (grid, circle and scatter layouts) |
| ❌ | Skew / shear | Unplanned |  |
| ❌ | Scale and rotate around a chosen origin | Unplanned |  |
| ❌ | Select same fill or stroke, select by type | Unplanned |  |
| ❌ | Lasso select | Unplanned |  |
| ❌ | Transform again | Unplanned |  |
| ❌ | Push tool (model a shape by pushing its outline) | Unplanned | An idea of the owner (2026-12-28): drag a round brush over an outline and what is inside moves with it, most in the middle, like soft clay. Start with push and a size; pen pressure could set the strength; twirl and bloat later. To solve: add nodes where pushed and simplify afterwards, keep sharp corners, turn rectangles and ellipses into paths, stay smooth on the tablet. Elsewhere: Inkscape's Tweak tool, Illustrator's Warp, CorelDRAW's Smear, Nudge in Concepts |

## 3. Appearance

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Solid fill and stroke, stroke width, opacity | MVP |  |
| ✅ | Color picker, palette, recent colors, eyedropper | MVP |  |
| ✅ | Stroke cap and join | Unplanned | Canvas, project file and exports |
| ✅ | Dashes | Unplanned | Dashed, dotted, dash-dot and one own dash and gap, in stroke widths. No longer sequences or offset |
| ✅ | Variable line width | Unplanned | Width points on paths, rectangles and ellipses with the Width tool (W) and presets (taper, swell, nib); canvas, project file and exports. Both sides equal, no text |
| ✅ | Gradients (linear, radial) | After MVP | Fill and stroke of rectangles, ellipses, paths, text and live shapes; any number of stops with alpha, radial with focal point; Gradient tool with handles on the canvas, stop bar in Properties, eyedropper takes a color or with Ctrl (long press) the whole gradient; saved and exported to SVG. No gradient swatches, spread modes, conic gradients or one gradient across several shapes |
| ✅ | Copy and paste appearance | Unplanned | Desktop Edit menu, tablet actions panel |
| ❌ | Stroke alignment | Unplanned |  |
| ❌ | Patterns, mesh gradients | Unplanned |  |
| ❌ | Blend modes | Unplanned |  |
| ❌ | Effects: blur, drop shadow, filters | After MVP |  |
| ❌ | Multiple fills and strokes per object | Unplanned |  |
| ❌ | Markers (arrowheads) | Unplanned |  |
| ❌ | Style presets | Unplanned |  |

## 4. Layers and organization

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Layers: show, hide, lock | MVP |  |
| ✅ | Add, delete, rename, reorder, duplicate layers; layer opacity; merge a layer down or all visible neighbors (buttons in the Layers panel, Layer menu on desktop, drag a layer row onto another) | MVP |  |
| ✅ | Groups: group, ungroup, nested groups, enter a group with a double-click or double-tap | MVP |  |
| ✅ | Arrange: bring to front, forward, backward, send to back (within one layer or group) | MVP |  |
| ✅ | Lock and hide single objects, Show All and Unlock All | MVP |  |
| ✅ | Object names, an object list / outline (rename, expand, drag to reorder within a group) | Unplanned |  |
| ✅ | Move objects between layers (drag onto a layer row, or Layer menu: Move Selection to the layer above or below) | Unplanned |  |
| ✅ | Clipping masks, opacity masks | After MVP | A mask group whose topmost object clips the others or fades them by its brightness; invert, move the content without the mask, add and remove content, release; enter it to edit. Also clip groups (Clip to Bottom Shape): the bottom object is drawn and clips the ones above it, its outline on top, for shadows and highlights that follow a shape. Object > Mask menu, Properties tab, tablet actions panel; saved and exported to SVG. A gradient as opacity mask gives a soft fade; no layer masks |
| ❌ | Symbols and reusable assets | After MVP |  |

## 5. Canvas and precision

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Zoom, pan, wheel zoom, fit artboard, 100% | MVP |  |
| ✅ | Rulers | MVP | The "Show Rulers" switch hides and shows them and is remembered |
| ✅ | Touch pan and pinch zoom | MVP |  |
| ✅ | Snapping to grid and objects | MVP | Moves, resizes, new shapes, Pen points and handles, node moves and arrow-key nudges snap to grid lines, to the edges and centers of other objects and the artboard, and to path nodes (8 screen pixels, guide lines, hold Ctrl on desktop to suspend; switches in the View menu on desktop and in the status bar, saved as user settings) |
| ✅ | Grid | MVP | Shown on the artboard, behind the shapes, spacing 1 to 1000 (default 10), thinned at low zoom, not exported |
| ✅ | Guides (drag from the ruler) | Unplanned | Drag out of a ruler, move by dragging, delete by dropping on the ruler or with Delete, saved in the project file, snapped to with Snap to Objects, "Show Guides" switch |
| ✅ | Align and distribute | After MVP | Six aligns and equal-gap distribute (three or more objects), to the selection, the artboard, the first or last selected, or the largest or smallest object (dropdown, remembered), Object menu, toolbar and the Align & Distribute section of the Properties tab |
| ✅ | Smart guides | Unplanned | Distance labels, equal spacing, equal size while moving, resizing and drawing, and segment middles and crossings for Pen points and nodes, one "Smart Guides" switch (off by default) |
| 🟡 | Document settings (artboard size, units, color mode) | Unplanned | Artboard size works (px, mm or in, with an anchor; content is not scaled). Color mode and editor units are missing |
| ❌ | Smart guides for rows of evenly spaced objects, snap to segment middles for moves | Unplanned |  |
| ❌ | Outline / wireframe view | Unplanned |  |
| ❌ | Multiple artboards | Unplanned |  |
| ❌ | Units other than px | Unplanned |  |

## 6. Path operations

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Convert object to path | After MVP | Rectangles and ellipses (also inside selected groups) become paths that look the same, one undo step, `Ctrl+Shift+O` on the desktop, also in the tablet Path submenu |
| ✅ | Stroke to path | After MVP | Rectangles, ellipses and paths, with width, width points, cap, join and dashes, within 0.1 px; a filled shape becomes a group of fill and outline |
| ✅ | Union, difference, intersection, exclusion | After MVP | On rectangles, ellipses and closed paths, curves are kept where unchanged, one undo step, large inputs run in the background |
| ✅ | Live shapes | After MVP | A group can be made live, each child is added, subtracted, intersected or excluded, the result updates while shapes move, Expand makes a plain path, Release gives the shapes back, saved in the project file and exported to SVG as one path |
| ✅ | Generators | After MVP | Shapes become the sources of copies in a grid, circle or scatter layout, with start, end and random values for size, rotation, opacity and more, an own color list, shuffle, canvas handles, Expand and Release, saved in the project file and exported to SVG |
| ✅ | Combine, break apart | After MVP | Compound paths with holes (even-odd), Break Apart keeps rotation and place |
| ✅ | Reverse direction | After MVP | Paths (also inside selected groups), every sub-path reversed in place, one undo step |
| ✅ | Simplify | After MVP | Selected paths, strength slider with preview and node count, corners and ends stay |
| ❌ | Offset path, inset and outset | Unplanned |  |
| ❌ | Path effects, trace bitmap | Unplanned | Among the effects: hand-drawn line looks (wobble, rough edges, several passes) |
| ❌ | Blend and envelope distort | Unplanned |  |

## 7. Text

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Point and area text | After MVP | The Text tool (T) creates point text with a click and area text with a drag, snapped like shapes; typed on the canvas (double-click with the Select tool edits it); saved in the project file and exported as SVG `<text>` (the tablet was not checked yet) |
| ✅ | Font, size, weight, alignment, spacing | After MVP | One format for the whole text (font, size, bold, italic, left/center/right, line and letter spacing) in the Text section of the Properties tab; the next text uses the last values. No formatting of single characters |
| ✅ | Convert text to path | After MVP | "Convert Text to Path" (Text menu) and "Convert Object to Path" make one compound path per text with the counters as holes; boolean operations wait until the text is converted |
| ✅ | Font fallback and missing-font handling | Unplanned | A font that is not installed keeps its name in the file, is drawn with the platform fallback and is marked "(not installed)" in the font list |
| ❌ | Text on a path | Unplanned |  |

## 8. History and files

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Undo, redo, named history panel | MVP |  |
| ✅ | New, open, save, save as, recent files | MVP |  |
| ✅ | New document dialog (start screen) | Unplanned | Shown at start and for New; presets (paper, screen, square, device), custom size in px, mm or in, portrait or landscape, Open file… and the recent files |
| ✅ | Drawing gallery (tablet) | Unplanned | The start screen; drawings are kept in the app's data folder and save themselves; New, Import, Rename, Duplicate, Save a Copy and Delete. Takes the place of recent files on the tablet |
| ✅ | Unsaved-changes prompt | MVP |  |
| ✅ | Export | MVP | One Export dialog with preview for PNG, JPEG, WebP, SVG and PDF of the artboard |
| ✅ | Autosave and crash recovery | Unplanned (principle 5: "no lost work") | On desktop a private recovery copy of unsaved work, offered at the next start, with a switch in General settings; on the tablet drawings save themselves into the gallery (autosave checked on the device) |
| ✅ | Import of raster images | After MVP | PNG, JPEG and WebP by file picker, paste and drag and drop, on the tablet also from the gallery, a share or the camera; crop, mask and pick colors; stored inside the drawing. Not every tablet route is checked on a device yet. No linked pictures, HEIC, GIF or BMP, and no pixel editing |
| ✅ | Project file | MVP | `.p2s` is a ZIP container with the drawing and each picture as a file of its own |
| ✅ | Preferences (settings dialog) | Unplanned | Edit > Preferences… (desktop window) and the actions panel (tablet, list first and then the page); categories General (language), Canvas (rulers, grid, grid spacing) and Snapping (snap and guide switches); OK, Cancel and Restore defaults per page |
| ✅ | User manual, keyboard shortcut list, about box | Unplanned | Desktop |
| ✅ | Translations (English, German) | Beyond the steering docs |  |
| 🟡 | Open a drawing from outside the app | Unplanned | A path on the command line (Linux and Windows), double-click after a switch in Preferences (Linux), "Open with" on the tablet (a copy in the gallery). Missing: double-click registration on Windows |
| ✅ | SVG import | After MVP | Open, Import, drag and drop, paste of SVG text and "Open with"; .svg and .svgz; Inkscape layers, shapes, paths, groups, text, gradients, pictures and masks stay editable; what cannot be shown is left out and listed |
| ❌ | Export of a selection or area | Unplanned |  |

## 9. Touch and stylus (tablet)

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | Tablet layout, floating panels, grouped tools | MVP |  |
| ✅ | Pinch zoom, two-finger pan, long press | MVP |  |
| ✅ | Pen pressure | Unplanned | For the Brush, as width points (not checked on a device yet) |
| ✅ | Ring context menu (right-click, long press, Menu key): group, ungroup, duplicate, delete, lock, hide, arrange; paste and select all on empty canvas | Unplanned | Fixed slots; the barrel button of a pen is not checked on a device yet |
| ✅ | Draw with the pen only | Unplanned | Off by default, asked at the first pen touch; fingers then move the view and select |
| ✅ | Floating bar with the settings of the brush, text, selection or next shape | Unplanned | At the top of the canvas; "More" opens the panel at the matching section |
| 🟡 | Checkboxes on Android | Unplanned | They work, but sit slightly low |
| ❌ | Pinch to resize the selected objects (quality of life) | Unplanned | A pinch only zooms the canvas. Wanted: with objects selected, a pinch can also resize them. How it is told apart from zooming is still to be decided |
| ❌ | Pen tilt | Unplanned |  |
| ❌ | Customizable ring slots | Unplanned | The settings dialog now exists, it has no ring page yet |
| ❌ | Other stylus-button actions | Unplanned | The eraser end erases (not checked with such a pen yet) |
| ✅ | On-screen modifier keys (Shift, Alt) | Unplanned | Two buttons on the tablet, held or tapped, while drawing with the pen only. No Ctrl button: snapping is switched in the status bar |
| 💤 | Palm rejection | Unplanned | Shelved, see [palm-detection.md](palm-detection.md) |
| ❌ | Left-handed mode | Unplanned | The tool column and the settings column at the right, the panels at the left. To be looked at later (the owner, 2026-12-28) |
| 💤 | Switch tools by voice | Unplanned | An idea of the owner (2026-12-28): say a tool name while the pen keeps drawing. Open: microphone permission, recognition without a network, false triggers |

## 10. Standards and interoperability

| | Feature | Stage | Notes |
|:---:|---|---|---|
| ✅ | SVG 1.1 export of rect, ellipse and groups | MVP |  |
| 🟡 | Accessibility (keyboard navigation, screen reader names) | Unplanned | Accessible names exist. To be looked at as a whole later (the owner, 2026-12-28), together with the left-handed mode of section 9 |
| 💤 | W3C SVG conformity as a goal | Not decided | Idea, see [svg-conformity.md](svg-conformity.md) |
