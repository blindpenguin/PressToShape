# Design: sketch layer

## Overview

A `Layer` gets an opacity and, for a sketch layer, pixel content and an optional reference picture. The pixels are
immutable tiles, so undo shares what did not change. Core does the painting with SkiaSharp; App shows the tiles and
feeds it pen input. Layer opacity and Merge visible come first and work without any sketching.

## Steering Document Alignment

- **tech.md**: a new decision records SkiaSharp 3.119.4 as a reference of `PressToShape.Core` (chosen by the owner), with
  the Linux native assets for the Core tests. The version is the one Avalonia already ships, so the apps grow by nothing.
- **structure.md**: pixel logic in `Core/Sketching/`, tool logic in `App/Workspace/`, drawing in `App/Controls/`.

## Code Reuse Analysis

| Existing | Use |
|---|---|
| `LayerEditor`, `LayerOperations` (duplicate, merge down) | Extended for sketch layers, opacity and Merge visible |
| `ScreenLayer` (fades generator copies as one) | Fades a whole document layer as one |
| `ImageShape`, `PictureData`, `PictureImporter`, `PictureBitmaps` | Reference picture and pasted pictures, with the same limits and cleaning |
| `SelectionFrame`, `HandleLayout`, `SelectionTransforms` | Handles that move, scale and rotate a floating part |
| `BrushStrokeState` pattern | A stroke in progress is shown without being in the history yet |
| `ImageImport.CanImport` / "layer accepts shapes" check | Refusing shapes on a sketch layer |
| `ProjectFile` container, `SvgExport`, `DocumentExporter` | Saving and export |
| `ToolDefinitions`, `ToolGroups`, color picker | Sketch tools and the sketch color |

## Architecture

```mermaid
graph LR
  Input[CanvasInteraction.Sketch] --> Session[SketchSession - Core]
  Session --> Raster[SketchRaster - immutable tiles]
  Raster --> Layer
  Layer --> History[DocumentHistory]
  Raster --> Renderer[SketchRenderer - App]
  Session --> Renderer
```

## Components and Interfaces

### Core: model
- `Layer.Opacity` (0 to 1). `Layer.Sketch` (`SketchContent?`); not null makes it a sketch layer. `DocumentValidation`
  rejects a sketch layer with shapes, so no operation can put one there.
- `SketchContent`: `Raster`, `Reference` (an `ImageShape` or null; its own opacity is the fade). The reference is not in
  `Shapes`, so hit tests, snapping and export never see it.
- `SketchRaster`: immutable. Tiles of 128 x 128 premultiplied RGBA pixels, only where something is drawn, plus
  `UnitsPerPixel = max(1, longer artboard side / 4096)`, fixed when the layer is made.
- `Document.ResizeArtboard` moves the raster and reference with the shapes. The raster keeps an origin in document units,
  so nothing is cut off or resampled; what lies outside the artboard is hidden, as shapes are.

### Core: `Sketching/`
- `SketchSession`: opened on a raster, copies a tile into an `SKBitmap` the first time it is touched, and `Commit()`
  returns a new raster. Reports the touched tiles for redrawing. Disposable.
- `PencilBrush`: dabs at even spacing with a page-fixed grain shader, as in the accepted test app. Pressure sets
  darkness (mainly) and width. No pressure means medium.
- `EraserBrush`: hard round stroke with `SKBlendMode.Clear`.
- `FloodFill`: own scanline fill on the pixels, inside the artboard. The region is what matches the tapped pixel, so a
  filled area can be recolored. Against grain holes in pencil lines, a wall counts 1 px wider while searching; the result
  is then grown 2 px and painted *under* the lines, so no pale seam shows.
- `SketchSelection`: cuts a lasso path into a floating picture (`Cut`), and draws a floating picture back with move,
  scale and rotation (`Place`).
- `SketchComposite`: merges two rasters, applying each layer's opacity.

### Core: layers, history, files
- `LayerOperations`: `SetOpacity`; `MergeDown` refuses mixed types, multiplies the opacity of a faded layer into its
  objects (an ordinary group has no opacity of its own, so into the objects in it; live shapes, generators, mirrors and
  mask groups take it themselves), and composites sketches; `MergeVisible` merges each run of neighbors of one type. The caller passes which
  reference to keep.
- `DocumentHistory`: a memory budget of 256 MB for sketch tiles, counted once per tile across all steps. Over budget,
  the oldest steps are dropped; the last step is always kept.
- `ProjectFile`: format version 5 for every saved file; 1, 2 and 4 still open. A layer gets `opacity`, and `sketch`
  (origin, scale, tile list, reference). Tiles are entries `sketch/<layer id>/<x>_<y>` with raw pixels, deflated; the
  compressed bytes are cached on the tile, so autosave packs only new tiles. The file limit rises from 64 MB to
  512 MB; unpacked tiles have their own limit of 512 MB, and the entry limit rises to 40,000. Saving (Save, Save As,
  autosave, gallery, recovery copy) refuses a drawing that is over a limit and could not be opened again.
- `SvgExport`: a layer with opacity becomes a `<g opacity>`. With sketches included, a sketch layer becomes an
  `<image>` with a PNG data URI.

### App
- `Workspace/SketchInteraction` (used by `CanvasInteraction.Sketch.cs`): pencil, eraser, fill and lasso input.
- `Workspace/PlacementSession`: one floating box with handles, used for the lasso selection, a pasted or imported
  picture and adjusting the reference. Enter or a tap outside confirms, Escape cancels.
- `Tool` gets `Pencil`, `SketchEraser`, `Fill`, `Lasso`. The tool column of both layouts lists these plus Hand and Zoom
  while a sketch layer is active. Switching layer types restores the last tool used there. Keys B, E, G, L.
- `EditorState`: sketch color (graphite at first), pencil and eraser size; the sizes and color are kept in the settings.
- `Controls/SketchRenderer`: one `SKImage` per tile, cached by tile instance, drawn by a custom draw operation in the
  layer's place; during a stroke only touched tiles are uploaded. Export draws through the same code.
- `LayersView`: add sketch layer button, a mark on sketch layers, opacity slider for the active layer, Merge visible;
  for a sketch layer also load, adjust, fade and remove the reference. The tablet uses the same view.
- `ExportView`: **Include sketches**, off. `ExportOptions.IncludeSketches`. The gallery thumbnail sets it.
- "Layer accepts shapes" is false for a sketch layer. Paste, generators and the other adding commands show one message.
  Import and picture paste go to `PlacementSession` instead.

## Data Models

```
Layer          + double Opacity, SketchContent? Sketch
SketchContent  SketchRaster Raster, ImageShape? Reference
SketchRaster   double Left, Top, UnitsPerPixel; map (x, y) -> SketchTile
SketchTile     128 x 128 x 4 bytes, immutable
```

## Error Handling

| Case | Handling | User sees |
|---|---|---|
| Damaged or missing tile | The tile is empty | New message on open: "Parts of a sketch could not be read and are empty." |
| Drawing over the size limits | Not written, old file stays | The "Could not save" message, saying that the drawing is too large |
| Not enough memory for a fill or merge | Caught around the operation, document unchanged | A message |
| Tool on a hidden or locked sketch layer | Nothing happens | As with other tools |

## Testing Strategy

- **Core unit tests**: pencil (darker when repeated and with more pressure), eraser, fill (seam, grain holes, recolor,
  artboard edge), cut and place, merge and Merge visible, history budget, file round trip and damaged tiles, SVG.
- **App tests**: tool column per layer type, refusal of shapes, undo per action, export option, reference and placement.
- **Headless**: a stroke draws on the canvas; a faded layer with overlapping shapes fades as one.
- **Device**: pen latency after many strokes, fill time on a full page, pressure feel, on the owner's tablet.
- User manual page, shortcuts table, screenshots and translations are updated with the features.
