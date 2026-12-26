# Requirements Document

## Introduction

On the tablet, changing one value means opening the Properties panel, finding the section, changing it and closing the panel
(`docs/tablet-usability.md`, item 4). A floating bar over the canvas offers the few settings that fit what is selected or which
tool is active.

## Alignment with Product Vision

"Touch and stylus are first-class" and "Approachable first" (`product.md`). The bar floats only while it has something to offer.

## Terms

- **Panel**: the Properties panel.
- **Text**: a selected text object, a text being edited, or the Text tool with nothing selected.

## Requirements

### R1. Where and when

**User story:** As a tablet user, I want the settings at hand without the panel, so that I keep drawing.

1. The bar SHALL appear in the tablet layout only, centered at the top edge of the canvas.
2. It SHALL work with finger and pen.
3. It SHALL show the content of the first row that applies, and be hidden when none does:

   | Situation | Content |
   |---|---|
   | Node or Direct Select tool with picked nodes | Node (R4) |
   | Brush | Brush (R3) |
   | Text | Text (R5) |
   | Something selected, whatever the tool | Object (R2) |
   | Rectangle, Ellipse or Pen, nothing selected | Object, for the next shape: fill, stroke, stroke width |

4. WHILE the panel is open, a drag or a stroke is going on, or an image is cropped or a path simplified, the bar SHALL be hidden.
   An open Layers or History panel does not hide it.

### R2. Object

**User story:** As a tablet user, I want to change the look of an object in two taps.

1. The bar SHALL offer fill, stroke, stroke width and opacity of the selection.
2. It SHALL offer each only where the panel offers it for that selection, and show different values of several objects as the
   panel does.

### R3. Brush

**User story:** As a tablet user, I want to change the brush between strokes.

1. The bar SHALL offer width, smoothing and stroke color.
2. WHEN one line is selected, width and color SHALL change both that line and the next stroke, as one undo step.
3. Smoothing SHALL change the next stroke only.

### R4. Node

**User story:** As a tablet user, I want to change nodes without searching the panel.

1. The bar SHALL offer Corner, Smooth, Symmetric, straight segment, curved segment and delete, with the current node type marked.
2. With both tools, each SHALL be available whenever it can act on the picked nodes, under the same conditions as with the Node
   tool in the panel. The panel itself does not change.

### R5. Text

**User story:** As a tablet user, I want to format text where I write it.

1. The bar SHALL offer font size, bold, italic, alignment and text color (the fill).
2. Using the bar WHILE a text is edited SHALL not end the editing.

### R6. Changing values

**User story:** As a user with a pen, I want controls I can hit.

1. WHEN a number is tapped (stroke width, opacity, brush width, smoothing, font size) THEN a popup SHALL open with a large slider
   and the number, which can also be typed.
2. WHEN a color is tapped THEN the color editor of the app SHALL open.
3. The canvas SHALL show the change at once, and one slider movement SHALL be one undo step.
4. WHEN a popup is open and the canvas is pressed THEN the popup SHALL close and nothing SHALL be drawn or changed.
5. The bar and its popups SHALL show the same values as the panel.

### R7. More

**User story:** As a user, I want the rest of the settings close by.

1. The bar SHALL have a "More" button that opens the panel at the section that matches the content of the bar.

## Out of scope

- The desktop layout.
- A setting to hide the bar, and choosing or ordering what is on it.
- Duplicate and delete of objects (they are in the top toolbar).
- Changes to the ring menu.
- Moving the bar, or placing it next to the selection.

## Non-Functional Requirements

- **Performance:** the bar appears without a noticeable delay and does not slow drawing (`brush-performance` stays met).
- **Usability:** touch-sized targets; all texts and accessible names translated; colors and sizes from the theme.
- **Code:** no new packages; the values and rules of the panel are reused, not copied.
