# Design Document

## Overview

The PNG dialog and renderer of `png-export` become a general export dialog and exporter. Drawing stays the canvas code; only the target (bitmap, PDF page) and the encoder differ.

## Code Reuse Analysis

| Existing | Use |
|---|---|
| `PictureRenderer` | Becomes `DocumentExporter` (live shapes computed first, then `CanvasScene.Build`) |
| `DocumentCanvasControl.PaintPicture` | Draws bitmaps and PDF pages; gets a mask resolution parameter |
| `ExportPngViewModel`, view, window, overlay host | Renamed to `Export…` and extended |
| `SvgExport.ToUtf8` | SVG; gets a `whiteBackground` flag |
| `DocumentFileService.ExportPngAsync` | Becomes `ExportAsync`, replacing both export methods |

Project change: `PressToShape.App.csproj` references `Avalonia.Skia` (version from `Directory.Packages.props`).

## Components

### `ExportOptions` (App/Services)
`ExportFormat` (Png, Jpeg, Webp, Svg, Pdf), `Width`, `Height`, `Transparent`, `Quality`. A small table gives each format its file ending and which options it has (R2.1).

### `IDocumentExporter` / `DocumentExporter`
- `Task<byte[]> ExportAsync(Document, ExportOptions, CancellationToken)`: the file's bytes.
- `Task<ExportPreview> PreviewAsync(Document, ExportOptions, CancellationToken)`: `Bitmap? Picture`, `long FileSize`.
- PNG, JPEG, WebP: draw into a `RenderTargetBitmap` on the UI thread, copy the pixels, encode with SkiaSharp on a background thread. JPEG is always drawn on white.
- SVG: `SvgExport.ToUtf8` on a background thread.
- PDF: `SKDocument.CreatePdf`, one page of artboard size × 0.75 points. A small `PictureControl` draws the scene (zoom 100 %, scaled by 0.75) and is rendered onto the page with `DrawingContextHelper.RenderAsync`. Mask groups are composed at 300 dpi, lowered so that no side exceeds 8192 pixels.
- Failures become `ExportFailedException`.

### `ExportViewModel`
- Format (default PNG), the size logic as today, Transparent, Quality, and `ShowsSize`, `ShowsTransparent`, `ShowsQuality`.
- Preview: each change cancels the running one and starts a new one after 300 ms. The delay is a constructor parameter, so tests control it.
- States: working ("Updating preview…"), ready (picture and file size in KB or MB with the localizer culture), failed ("No preview available."). Export stays enabled in all of them.
- Preview picture: the file decoded for JPEG and WebP (shows the quality), the drawn picture for the others, at most 1024 pixels a side. For SVG and PDF it is the drawing as the canvas shows it.
- Export saves the settings and confirms; Cancel and closing stop the running preview.

### Views
`ExportView`: preview on the left (checkerboard from theme colors), options on the right, Export and Cancel below. `ExportWindow` on the desktop; on the tablet the overlay with touch sizes, closed by Back.

### Menus
One "Export…" item (`ExportCommand`) in `FileMenuCommands`, the desktop menu (`Ctrl+E`), the tablet overflow menu and the toolbar. `ToolbarExportButtonViewModel` and its template are removed again.

### Files
`IFileDialogs.PickExportAsync(suggestedName, format)` replaces the SVG and PNG pickers.

## Data Models

`AppSettings.Export` (replaces the uncommitted `PngExport`): `{ "format", "scale", "transparent", "quality" }`. Missing or invalid values fall back to PNG, 1, false, 90.

## Data Flow

Command → finish editing → `ExportViewModel` (preview through the exporter) → Export → file picker → `ExportAsync` → atomic write.

## Error Handling

| Case | Result |
|---|---|
| Preview fails | Dialog says so; Export stays possible |
| Export cannot be made | "Could not export …" message; suggests a smaller size for pictures |
| File cannot be written | Same message with the reason; no partial file |
| Document changes or app closes while the dialog is open | Not possible, the dialog is modal |

## Testing Strategy

- View model: options per format, remembered settings, preview restart and states (fake exporter and delay).
- Exporter (headless, Skia): pixels per raster format, white and transparent, quality changes the size; SVG background; PDF starts with `%PDF` and has the page size.
- File service and menus: existing tests adapted.
- Manual: open the PDF with `pdftoppm` and look at it; time the preview for 1,000 shapes; screenshot of the dialog for the manual; tablet over adb if connected.
