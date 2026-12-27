# Requirements: sketch layer

## Introduction

To try out an illustration before building it, a user now draws in a paint app and imports the result. This spec adds the
**sketch layer**: a layer of pixels inside the drawing, drawn with a pencil and traced over with shapes and paths. A
reference image can lie under it. It also adds two features for all layers: opacity and merging the visible ones.

It is meant to get a feel for the end result, not to paint finished artwork.

## Alignment with Product Vision

It serves hobbyists on desktop and tablet ("approachable first", "touch and stylus are first-class"). `product.md` lists
raster image editing as out of scope; it is changed together with this spec to allow painting on sketch layers only.

## Requirements

### R1: Sketch layers

**User story:** As a user, I want sketches on their own layers, so that they never mix with my artwork.

1. The Layers panel SHALL offer to add a sketch layer. It starts at the bottom of the layers and becomes the active one.
2. A drawing MAY have several sketch layers. They SHALL be reordered, renamed, hidden, locked and deleted like other
   layers, and be told apart from them in the panel.
3. A sketch layer SHALL have an opacity like every layer (R10).
4. A sketch layer SHALL hold no shapes, and shapes SHALL NOT be movable into it.
5. A sketch layer SHALL be duplicable, with its reference image.
6. A sketch layer SHALL never merge with a vector layer (an ordinary layer of shapes). WHEN the layer below a sketch
   layer is a sketch layer THEN the two SHALL be mergeable, each at its opacity; the result has full opacity.
7. WHEN both merged layers have a reference image THEN the app SHALL ask which one to keep. Cancel merges nothing.

### R2: Tools

**User story:** As a user, I want the sketch tools as soon as I select a sketch layer, so that I can just draw.

1. WHILE a sketch layer is active THEN the tool column SHALL show the sketch tools (pencil, eraser, fill, lasso) and the
   view tools, instead of the shape tools.
2. WHEN an ordinary layer becomes active THEN the shape tools SHALL return.
3. WHILE a sketch layer is active THEN shapes SHALL stay visible but not be selectable or editable.
4. IF the user pastes shapes, or runs another command that adds shapes, while a sketch layer is active THEN the app SHALL
   change nothing and say why.
5. IF the active sketch layer is hidden or locked THEN the sketch tools SHALL change nothing.

### R3: Pencil and eraser

**User story:** As a user, I want a pencil that feels like one, so that sketching is pleasant.

1. The pencil line SHALL show a paper grain that is fixed to the page, and darken where it is drawn over again.
2. WHEN drawn with a pen THEN more pressure SHALL give a darker and slightly wider line.
3. WHEN drawn with a mouse or finger THEN the line SHALL be even, at medium darkness.
4. The eraser SHALL remove the sketch pixels of the active layer completely, with a hard edge.
5. Pencil and eraser SHALL each have their own size.
6. Pencil and fill SHALL use a sketch color of their own. It starts as graphite, is chosen with the app's color picker,
   and does not change the fill or stroke color of shapes.

### R4: Color fill

**User story:** As a user, I want to fill an area with color, so that I see roughly how it will look.

1. WHEN the user taps with the fill tool THEN the connected area around the point SHALL take the sketch color.
2. Only the lines of the active sketch layer SHALL bound the area, and the artboard edge. The reference image and other
   layers SHALL be ignored.
3. The fill SHALL leave no pale seam along pencil lines, and the lines SHALL stay visible.
4. An area with a gap in its outline fills past the gap; gaps are not closed.

### R5: Lasso

**User story:** As a user, I want to move part of a sketch, so that I can fix proportions without redrawing.

1. WHEN the user draws around an area with the lasso THEN the sketch pixels inside SHALL become a selection.
2. The selection SHALL be movable, scalable, rotatable and deletable.
3. WHEN the user confirms, taps outside it or switches the tool or layer THEN the pixels SHALL be placed. Cancel puts
   them back.
4. Pixels moved off the artboard SHALL be discarded when placed.

### R6: Pictures in a sketch

**User story:** As a user, I want to drop a picture into my sketch, so that I can reuse something I have.

1. WHEN a picture is pasted or imported while a sketch layer is active THEN it SHALL arrive as a selection (R5) on that
   layer, fitted into the artboard if larger, and become sketch pixels when placed.

### R7: Reference image

**User story:** As a user, I want a reference image under my sketch, so that I can figure out the shapes.

1. Each sketch layer SHALL take at most one reference image, loaded by its own command, not by pasting or importing.
2. On loading, the user SHALL be able to move, scale and rotate it. After confirming, it SHALL stay put until the user
   chooses to adjust it again.
3. It SHALL lie under the layer's pixels, have its own fade from 0 to 100 %, and hide and move with the layer.
4. It SHALL be replaceable and removable.
5. It SHALL never appear in an export.

### R8: Saving, undo and export

**User story:** As a user, I want my sketch kept with the drawing but out of the finished picture.

1. Sketch layers, their reference images and their settings SHALL be saved in the drawing file, and be covered by
   autosave.
2. Every stroke, fill, placed selection, reference change and layer operation SHALL be one undo step, in the same history
   as all other edits.
3. The export view SHALL have **Include sketches**, unticked by default. Ticked, visible sketch layers are exported as
   pictures in their place among the layers, in every export format.
4. The tablet gallery preview SHALL show visible sketch layers, without reference images.

### R9: Canvas and input

**User story:** As a user, I want sketching to work like the rest of the app on both devices.

1. Sketch layers SHALL work on the desktop (mouse, pen) and the tablet (pen, finger).
2. On the tablet, fingers SHALL follow the "Pen only" setting: on, they pan and zoom; off, one finger draws.
3. Sketching SHALL happen on the artboard only; strokes are cut off at its edge.
4. A sketch SHALL have one pixel per document px, at most 4096 on the longer side.
5. All texts SHALL be translated, and the user manual SHALL describe sketching.

### R10: Layer features for all layers

**User story:** As a user, I want to fade layers and merge several at once, so that I can manage a drawing with many.

1. Every layer SHALL have an opacity from 0 to 100 %, 100 % by default. The layer SHALL fade as one picture, so that its
   objects do not show through each other.
2. Layer opacity SHALL show on the canvas and in the gallery preview, apply in every export and be saved. A change SHALL
   be one undo step.
3. WHEN vector layers are merged THEN the opacity of each object SHALL be multiplied by the opacity of its layer, and the
   merged layer has full opacity. Where objects of a faded layer overlap, they then show through each other.
4. **Merge visible** SHALL merge each unbroken run of two or more neighboring layers that are visible, not locked and of
   one type into one layer, named like the lowest of the run. Stacking order SHALL NOT change, and hidden and locked
   layers SHALL stay.
5. IF there is no such run THEN Merge visible SHALL be unavailable.
6. WHEN more than one sketch layer of a run has a reference image THEN the app SHALL ask which one to keep, as in R1.7.
7. Merge visible SHALL be one undo step and be offered where merge down is: the Layers panel and the desktop Layer menu.

## Non-goals

- Turning a sketch into paths automatically.
- Pen tilt shading, smudging, blending, other brushes and an ink pen.
- Closing gaps when filling.
- Blend modes.
- Changing the pixels of imported pictures (`ImageShape`).
- Sketching outside the artboard.

## Non-Functional Requirements

### Code Architecture and Modularity

- Pixel operations (pencil, eraser, fill, lasso) are testable without a UI.
- The document model stays immutable and free of Avalonia.

### Performance

- On the owner's tablet, the line SHALL follow the pen without a noticeable delay, as in the accepted test app, and
  SHALL not get slower as the sketch fills up.
- A fill of the whole artboard SHALL take less than 1 second on that tablet.
- 100 undo steps of pencil strokes SHALL NOT make the app run out of memory.

### Security

- Reference images and pasted pictures are limited and cleaned as imported pictures are.

### Reliability

- A drawing with damaged sketch data SHALL still open; the damaged part is reported as missing.
- Drawings without sketch layers and with fully opaque layers SHALL look and export as before.

### Usability

- Sketch tools have touch-sized targets on the tablet.
