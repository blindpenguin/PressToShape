# Design Document

## Overview

A new shape type, `ImageShape`, holds a reference to immutable picture data. Being a `Shape`, it gets layers, transforms, groups, undo, masks, generators and mirrors from the existing code. Core stores and validates bytes; only the App decodes pixels.

## Steering Document Alignment

- `tech.md`: Core stays UI-independent and gets no new dependency. SkiaSharp (already referenced by the App) decodes and scales. No new NuGet package. Android uses `AndroidX.Core` (`FileProvider`), already there through the splash screen package.
- `structure.md`: `Desktop/Android -> App -> Core`. Platform access sits behind interfaces in `App/Services`; the Android head implements them.
- `product.md`: gets one line for image import (approval flow).

## Code Reuse Analysis

- **`Shape`, `ShapeTree`, `SelectionTransforms`**: move, resize, rotate, hit test (box), groups and arrange need no new geometry.
- **`CanvasScene` / `DocumentCanvasControl`**: one new screen type. `PaintPicture` then covers PNG, JPEG, WebP, PDF export and gallery thumbnails.
- **`ProjectFile`, `SvgExport`**: extended.
- **`IFileStore`, `StorageFileRegistry`**: reads picked files on both platforms.
- **`EditorState` sessions** (as for text and simplify): the pattern for crop mode.
- **`ShapeClipboard`**: stays the store for copied objects.

## Architecture

```mermaid
graph TD
    Sources[Picker / paste / drop / share / camera] --> Importer[PictureImporter]
    Importer --> Meta[PictureMetadata: header, strip]
    Importer --> Skia[decode, orient, scale]
    Importer --> Data[PictureData]
    Data --> Shape[ImageShape]
    Shape --> Scene[CanvasScene] --> Control[DocumentCanvasControl]
    Control --> Cache[PictureBitmaps]
    Shape --> File[ProjectFile / SvgExport]
```

## Data Models

```
PictureData            (Core/Images; immutable, shared by reference)
  Hash      SHA-256 of the bytes, hex; identity and equality
  Format    Png | Jpeg | Webp
  Width     1..4096 pixels
  Height    1..4096 pixels
  Bytes     the encoded file, without metadata

ImageShape : Shape     (Core/Shapes)
  Picture   PictureData
  Crop      Left, Top, Right, Bottom as fractions of the picture (default 0,0,1,1); visible part at least 1 pixel
  IsFlipped mirrored left to right
  (box = the visible part; Appearance: only Opacity is used)
```

A vertical flip is `IsFlipped` plus the rotation, as `ShapeReflection` already does.

### File format
- A top-level `images` list: `{ "id": <hash>, "data": <base64> }`, only for hashes that a shape uses.
- A shape: `"type": "image", "image": <hash>, "crop": [l,t,r,b]` (left out when full), `"flipped": true` (left out when false).
- `version` is 3 when the document has an image, otherwise 2. The reader accepts up to 3. Older apps report "newer version".
- Reading: format and size come from the bytes, not from the file's claims. A reference to a missing entry, or a size over 4096, is an invalid file. Bytes that fail to decode later show a placeholder.
- The base64 text is cached per `PictureData`, so autosave does not encode it again.

## Components and Interfaces

### Core
- **`Images/PictureMetadata`** (pure): reads format, width, height and orientation from PNG, JPEG and WebP headers; removes metadata from the container without re-compressing (JPEG APP1, APP13, COM; PNG text, `eXIf`, `tIME`; WebP `EXIF`, `XMP`). The color profile stays.
- **`Documents/ImageOperations`**: add images to a layer, set a crop (keeps the visible pixels in place, also rotated and flipped).
- **Changed**: `ObjectType.Image`; `ShapeMirroring` toggles `IsFlipped`; `PathShapeOperations`, live shape and boolean eligibility exclude images (`ShapeConversion.ToPath` returns `null`); generator colors skip images; `ProjectFile`; `SvgExport`.
- **SVG**: each picture once in `<defs>` as a data URI, shown with `<use>`; a crop is a nested `<svg viewBox>`; a clipping mask uses the box as a rectangle.

### App
- **`Services/PictureImporter`**: bytes to `PictureData` or an error reason. Order: size limit (source at most 100 MB and 16384 px per side) before decoding; format by content; if the picture is upright and at most 4096 px, keep the bytes and strip metadata; otherwise decode, orient, scale and encode again (PNG stays PNG, JPEG quality 92, WebP quality 92). Runs off the UI thread.
- **`Controls/PictureBitmaps`**: decoded bitmaps per `PictureData` (`ConditionalWeakTable`, the documented memo exception). The canvas decodes in the background and draws a placeholder until ready; export and thumbnails wait.
- **`Workspace/ImageImport`**: the one import flow for all sources: import each, place (R2.3, offset 10 units), check `ProjectFile.Write(candidate).Length <= MaxBytes`, one history step, select, report failures together.
- **`ScreenShapeType.Image`** with `ScreenImage(Picture, Crop, IsFlipped)`; drawn with medium interpolation.
- **Resizing**: `SelectionTransforms.NeedsUniformScale` is not changed (it also locks side handles). A new rule keeps the ratio for corner handles when the selection holds an image, anywhere inside it, and Shift is not held. Shift frees it; side handles stretch. For the properties panel, width and height follow the same lock as a corner.
- **Fill and stroke**: images are left out of the appearance targets; only opacity applies, also for pasted appearance.
- **Crop mode**: `EditorState` crop session and `CanvasInteraction.Crop`: the whole picture with the rest dimmed, eight handles, a small Confirm/Cancel bar over the canvas in both layouts. Enter or Confirm applies one step; Escape, Back, Cancel or choosing a tool discard. Back order on the tablet: crop comes right after dialogs and flyouts.
- **Eyedropper**: `PickAt` asks the sampler for the pixel under the point (crop, flip and rotation applied); a fully transparent pixel continues with the object below.
- **Commands**: desktop File > Import Image and Object > Crop Image; tablet actions panel File tab "Import Image", "Take Photo"; Crop also in the Properties panel of an image and in the context ring.
- **Gallery**: Import picks `.p2s` and images, several at once (`IFileDialogs.PickImportAsync`); each image becomes a drawing with the artboard in its size, named after the file.

### Paste (`Services/ISystemClipboard`)
- Copy and Cut put the objects into `ShapeClipboard` and write an app marker (with a per-copy id) to the system clipboard.
- Paste: marker with the current id -> paste objects. Otherwise a bitmap or image files -> import. Otherwise (empty or unreadable clipboard) -> paste objects, so Paste never gets worse than today.
- Paste is enabled from the last known state, refreshed after copy and when the app is activated.
- A bitmap from the clipboard is stored as PNG.

### Drag and drop (desktop)
`DragDrop` handlers on the canvas view take files and hand them to `ImageImport` with the drop point.

### Android (`PressToShape.Android`)
- **Share**: intent filters for `SEND` and `SEND_MULTIPLE` with `image/*`; the activity becomes `singleTask` and handles `OnNewIntent`. An intent is handled once (not again after recreation or from the recents list). The content is read into memory at once, because the permission is temporary.
- **Camera**: `ACTION_IMAGE_CAPTURE` into a file in the app's cache through a `FileProvider`, deleted after import. No camera permission is declared. Offered only when a camera app exists.
- Both reach the App through `IIncomingPictures` and `ICamera`. Pictures shared during a dialog or before the layout is ready wait until it is.

### To verify first
Avalonia 12 offers `TryGetBitmapAsync`, but support differs by platform, and file drop on Linux is not certain. The first task tries clipboard images and file drop on Linux and clipboard images on the tablet. Where Avalonia lacks it on Android, `ISystemClipboard` is implemented in the Android head. If Linux cannot do one of them with Avalonia, I stop and ask before going on. Windows cannot be tried here.

## Error Handling

1. **Unreadable or unsupported file:** skipped; one message lists names and reasons.
2. **Too large source, or out of memory while decoding:** same list.
3. **Drawing would exceed 64 MB:** that picture and the following ones are not added; the message says so.
4. **Damaged picture data in a drawing:** placeholder box, the object stays usable, saving keeps the bytes; export fails with the existing export message.
5. **Camera or share fails or is cancelled:** nothing changes; a failure shows a message.

## Testing Strategy

- **Core**: metadata reading and stripping (small hand-built files, truncated and hostile ones), crop geometry, mirroring, file round trip, version 2 versus 3, dedupe, SVG.
- **App**: importer (orientation, scaling, limits), import flow with fakes (placement, one undo step, errors, size limit), resize rule, paste decision table, crop session, eyedropper, gallery and share flows.
- **Headless**: rendered pixels of a cropped, flipped, masked image; crop handles.
- **Device and desktop checks**: picker, share, camera, paste, drop, performance with several 4096 px photos, autosave time.
