# Design Document: SVG import

## Overview

A reader in Core turns SVG bytes or text into layers of our shapes and a list of what was left out or changed. The App
uses that one result in three ways: as a new drawing (R1), as layers added to the open drawing (R2) and as objects
pasted onto the active layer (R3).

## Steering Document Alignment

- **tech.md**: no new packages. XML with `System.Xml.Linq`, `.svgz` with `GZipStream`, a small own CSS and path data
  reader. SVG stays an interchange format, `.p2s` stays the project format.
- **structure.md**: reading in `Core/IO` next to `SvgExport`, no Avalonia; the App only wires it to commands.

## Code Reuse Analysis

- `SvgExport.*`: the mapping to mirror (Inkscape layers, `clipPath`/`mask`, clip groups, text `tspan`s, pictures as data URIs).
- `PathShape.Create`, `GroupShape` with `MaskSettings`, `TextShape`, `ImageShape`, `Appearance`, `StrokeDash`, the paints.
- `ITextMeasurer` (`AvaloniaTextMeasurer`): places a text so that its baseline and anchor stay where the file has them.
- `IPictureImporter`: checks, converts and scales the embedded pictures, as for every other picture.
- `LayerOperations.Insert`, `ObjectNumbering`, `ShapeClipboard`/`SelectionEditor` paste, `DocumentFileService`,
  `GalleryViewModel.AddSharedDrawingAsync`, `CanvasAreaView.Drop`, `LinuxFileAssociation`.

## Architecture

```mermaid
graph TD
    Open[Open / command line / gallery / Open with / share] --> Loader
    Import[Import / drop] --> Loader
    Paste[Paste text] --> Loader
    Loader[App: SvgLoader - unpack, pictures, report] --> Reader[Core: SvgImport.ReadAsync]
    Reader --> Result[SvgImportResult: size, layers, notes or error]
    Result --> New[new Document]
    Result --> Add[insert layers]
    Result --> Put[paste shapes]
```

## Components and Interfaces

### Core: `IO/Svg/`
- **SvgImport**: `ReadAsync(bytes, SvgImportOptions, cancellation)`; options carry the `ITextMeasurer` and a
  `Func<byte[], CancellationToken, Task<PictureData?>>` for pictures. Handles limits, `.svgz`, XML, page size and layers.
- **SvgImport partials**: elements (shapes, groups, `use`, `switch`, nested `svg`), style, paint, text, clip and mask.
- **SvgPathData**: all path commands, arcs as cubics.
- **SvgTransform**: a 2 by 3 matrix, parsing and splitting into move, turn, scale and slant.
- **SvgStyleSheet**: attributes, `style`, and `<style>` rules with type, class and id selectors and lists of them, with
  CSS order of weight. Other selectors are reported.
- **SvgColor / SvgLength**: color names and functions; units at 96 px per inch, percentages of the viewport.

### App
- **SvgLoader** (`Workspace/`): reads with the measurer and `IPictureImporter`, off the UI thread, and words errors and notes.
- **Desktop open**: `DocumentFileService` takes `.svg`/`.svgz` in Open, the start file and the New dialog's "Open file…".
  The session has no path and is not dirty; Save asks for a `.p2s` named after the SVG. Nothing goes to Recent files.
- **Import**: "Import Image…" becomes "Import…" (desktop menu, toolbar, tablet actions) and takes pictures and SVG.
  Drop takes the same files. An SVG is added with `SvgImport` layers above the active layer, one history step.
- **Paste**: `ISystemClipboard` gets `ReadTextAsync`. Order: our own copy (marker), pictures, text that is an SVG
  document. The layers of the result are flattened onto the active layer, centered in the view, selected.
- **Tablet**: the gallery's Import, `SharedDrawing` from "Open with" and from the share sheet make a drawing.
  `MainActivity` gets a view filter for `image/svg+xml`, and shared SVG files go the drawing way, not the picture way.
- **Linux "Open with"**: `LinuxFileAssociation` takes its launcher name and MIME types as parameters. A second instance
  writes a `NoDisplay` launcher for `image/svg+xml` and `image/svg+xml-compressed` without setting a default. A second
  switch in Preferences (Linux only) turns it on and off.

## Mapping Rules

| SVG | Becomes |
|---|---|
| `rect` | Rectangle; with `rx` different from `ry`, a path |
| `circle`, `ellipse` | Ellipse |
| `line`, `polyline`, `polygon`, `path` | Path |
| `g`, nested `svg`, `use` | Group (a group with one child is kept, an empty one dropped) |
| Inkscape layer `g` at the top | Layer, with name, visibility, opacity and lock |
| `text`, `tspan` | Text in the first style; lines by their own `y` become line breaks |
| `image` with a data URI | Picture |
| `clipPath` | Clipping mask; several shapes in it become one mask path |
| `mask` | Opacity mask |

- **Transforms** are applied into the geometry. Turn, move and scale keep the shape type. Paths are exact under any
  transform. A slant on a rectangle, ellipse, text or picture is dropped, keeping center and side lengths. Text is not
  mirrored. Stroke width scales by the square root of the area factor; uneven scaling of a stroke is noted.
- **Gradients** are converted to fractions of the shape's box, with `gradientTransform` and both unit types; ours can
  hold them exactly. `spreadMethod` other than pad is noted. One stop becomes a solid color.
- **Dashes**: one dash and gap, matched to a preset where equal. A longer pattern keeps its first pair and is noted.
- **Opacity**: `fill-opacity` and `stroke-opacity` go into the color's alpha.
- **Hidden**: `display:none` and `visibility:hidden` import as hidden objects or layers.

## Data Models

```
SvgImportResult: Width, Height, Layers (Layer[]), Notes (SvgNote[]), Error (SvgImportError?)
SvgNote: Type (enum: Filter, Pattern, Marker, MixedTextStyle, Slant, LinkedPicture, ...), Count, Detail (file name)
```

No change to the document model or the project file.

## Limits

- 32 MB of XML (after unpacking), 20,000 objects, 200,000 path nodes, nesting 64 deep, `use` expanded at most within
  the object limit and never into itself.
- Model limits (sub-paths per path, text length, picture size) apply; an object over one is left out and noted.
- A page larger than the New Document dialog allows counts as over the size limit.

## Error Handling

1. **Not SVG, broken XML, bad gzip**: nothing changes; "not a readable SVG" message.
2. **Over a limit**: nothing changes; the message names the limit.
3. **One bad element** (bad number, unknown reference): it is left out and noted, the rest is read.
4. **XML safety**: no resolver (nothing is loaded from files or network), entity expansion capped, scripts and event
   attributes ignored.
5. **Notes**: one message after the import, a line per type with its count.

## Testing Strategy

- **Core unit tests**: each reader part with small SVG snippets; limits and hostile files; round trip
  `SvgExport` then `SvgImport` for every shape type, gradients, masks, clip groups and text.
- **App tests**: open, save-as, import as one undo step, paste, gallery import, shared file, the association files with
  a fake file system, the settings switch, translations.
- **Device**: on the tablet, "Open with", share, gallery Import and a large file.
- **Manual**: the user manual pages for opening, importing and Preferences; screenshots rendered again.
