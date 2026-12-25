# Design Document

## Overview

The picture is drawn by the same code as the canvas, into an off-screen bitmap of the chosen size, and saved as PNG. A small dialog asks for size and background. No new packages.

## Steering Document Alignment

- **tech.md**: export is SVG and PNG; no Avalonia in `Core`.
- **structure.md**: drawing and dialogs are in `App` (`Controls`, `Services`, `ViewModels`, `Views`).

## Code Reuse Analysis

- `CanvasScene.Build`: gives the shapes at a zoom factor, without hidden ones and, without an entered group, without dimming.
- `DocumentCanvasControl.DrawShapes`: draws them, including gradients, text, layers and mask groups.
- `GeneratorCopies.Complete`, `MirrorGeometry.Complete`, `LiveShapeGeometry.ComputeNow`: what SVG export uses so nothing is left out.
- `DocumentFileService.ExportSvgAsync`: file name, picker, atomic write, error message, release of the picked file.
- New Document dialog (`NewDocumentViewModel`, window on the desktop, `OverlayDialogHost` on the tablet): the pattern for the export dialog.

## Architecture

```mermaid
graph TD
    A[Menu, Ctrl+E, toolbar] --> B[DocumentFileService.ExportPngAsync]
    B --> C[ExportPngViewModel in a dialog]
    B --> D[File picker]
    B --> E[IPictureRenderer] --> F[CanvasScene + DocumentCanvasControl]
    B --> G[IFileStore atomic write]
```

Order: dialog, file picker, render, write.

### Rendering (R1)

- `IPictureRenderer.RenderPngAsync(document, width, height, transparent)` returns the PNG bytes.
- `PictureRenderer`: first computes every live shape, generator and mirror completely on a background thread (the results are remembered by `Core`). Then, on the UI thread, builds the scene at zoom `width / artboard width` with origin 0,0 and draws it into a `RenderTargetBitmap`, on white unless transparent.
- `DocumentCanvasControl` gets a static `PaintPicture(context, shapes, size)` that uses a control that is never shown, so its screen scaling is 1 and no editor drawing happens.
- A mask group that cannot be composed is silently left out on the canvas. For a picture it throws instead, so the export fails visibly (R4).
- Drawing and PNG encoding block the UI for the moment they take; a progress display is not worth its complexity here.

### Dialog (R2)

- `ExportPngViewModel`: width and height fields that follow each other, commands for 1x, 2x, 4x (disabled above 8192), `Transparent`, Export and Cancel.
- The last size factor and background are kept in `AppSettings.PngExport` and written only on Export.
- `IExportPngDialogs`: a modal window on the desktop, an overlay host on the tablet. The view `ExportPngView` is shared.

### Commands (R3)

- `ExportPngCommand` in `EditorShellViewModel` and `FileMenuCommands`; menu item above "Export as SVG…" on the desktop and in the tablet overflow menu; `Ctrl+E`.
- The toolbar's Export button gets a flyout with "PNG…" and "SVG…": `ToolbarButtonViewModel` gets an optional list of choices.

## Data Models

```
AppSettings.PngExport: { "scale": number, "transparent": bool }   // missing or invalid: 1, false
```

## Error Handling

1. **Rendering fails** (memory, graphics backend): the renderer turns it into one exception type; the service shows "Could not export …".
2. **Writing fails**: the same message as for SVG; the old file stays.
3. **Bad settings value**: the defaults are used.

## Testing Strategy

- **Dialog view model**: proportions, rounding, the 8192 limit, presets, remembering, cancel.
- **Service**: with a fake renderer and dialogs: cancel writes nothing, file name, `.png` ending, failure messages, document state unchanged.
- **Renderer** (headless with Skia): pixel colors for white and transparent background, a hidden shape, a clipped shape, scale, a mask group, a generator.
- **Commands**: menu entries, shortcut, toolbar choices, tablet menu.
- **By hand**: the desktop dialog and a real export; the tablet over `adb`, if connected. 1,000 shapes at 2000 x 2000 are timed once.
