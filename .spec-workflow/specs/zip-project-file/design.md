# Design Document

## Overview

`ProjectFile` in the core writes a ZIP container instead of JSON text. Its callers keep handing over and receiving bytes, so file services, the tablet library, recovery files and the gallery stay as they are.

## Steering Document Alignment

- **tech.md**: the Data Storage entry and a new decision record the container (approval needed). `System.IO.Compression` is part of .NET, so no new package.
- **structure.md**: the format stays in `PressToShape.Core/IO`.

## Code Reuse Analysis

- `ProjectFile` and its DTOs: the JSON stays as it is, apart from the picture list.
- `PictureData`: hash, format and bytes are what an entry needs.
- The picture placeholder of the canvas (`PictureBitmaps` returns no bitmap).
- `ProjectFileReasons`: one new message.
- `LocalFileStore.WriteAllBytesAtomic`: unchanged, so a failed save keeps the old file.

## Architecture

### The container
```
drawing.json                 the JSON of today, "version": 4, deflated
pictures/<sha256>.png|jpg|webp   the picture's bytes, stored without compression
```
- The `images` list of the JSON holds only the ids. The file name follows from the id and the bytes' format.
- Entries have a fixed time stamp, so the same drawing gives the same bytes.

### Reading
The first bytes decide: `PK` is a container, anything else is read as plain JSON.

| Content | Result |
|---|---|
| Plain JSON, version 1 or 2 | Opens |
| Plain JSON, version 3 | `UnsupportedFormat` (new) |
| Container, version 4 | Opens |
| Version above 4, in either | `NewerVersion` |
| Container without `drawing.json`, or with a version below 4, or a broken ZIP | `NotProjectFile` |
| Plain JSON with version 4 | `NotProjectFile` |

Entry names are only compared with the expected ones and never become paths. Other entries are ignored.

### Limits
- The file: 64 MB (`MaxBytes`), as today.
- Unpacked, all entries that are read together: 128 MB (`MaxUnpackedBytes`). The bytes are counted while unpacking; the sizes a ZIP declares are not trusted.
- At most 10,000 entries.
- Plain JSON keeps the 64 MB limit.

The places that check today whether a picture still fits (`ImageImport`, gallery import, shared pictures) compare only the written length. They move to one core method, `ProjectFile.Fits(document)`, which checks both limits, so the app never writes a picture into a file that it then refuses to open.

### A missing or damaged picture
If an entry is missing, or its bytes do not fit its id or have no accepted header, the drawing opens and that image shows the placeholder.
- `PictureData.Missing(id)`: no bytes, size 1 x 1, `IsMissing = true`. Position, size and crop of the image are kept, because crop is stored as fractions.
- Saving writes the image with its id but no entry, so the picture's data is gone for good and the placeholder stays.
- Crop is not offered for it, the eyedropper takes what lies below, SVG export draws nothing for it, and the other exports fail as they do today for a picture that cannot be decoded.

## Components and Interfaces

| File | Change |
|---|---|
| `Core/IO/ProjectFile.cs` | `Write` returns a container; `Read(ReadOnlyMemory<byte>)` tells the two apart; `Fits`, `MaxUnpackedBytes` |
| `Core/IO/ProjectFile.Container.cs` (new) | Writing and reading the ZIP, with the limits |
| `Core/IO/ProjectFile.Image.cs`, `ProjectFileDtos.cs` | Pictures as entries instead of base64 |
| `Core/IO/ProjectFileError.cs`, `App/Workspace/ProjectFileReasons.cs` | `UnsupportedFormat` and its message, English and German |
| `Core/Images/PictureData.cs` | `Missing`; `Base64` stays for SVG export |
| `Core/IO/SvgExport.Image.cs`, `App/Workspace/EditorState.Crop.cs` | Skip a missing picture |
| `App/Workspace/RecoveryFile.cs` | Passes the project part on as memory |
| `App/Workspace/ImageImport.cs`, `ViewModels/Tablet/*` | Use `Fits` |
| `docs/manual/samples/image.p2s` | Written again in the new format |

## Data Models

No change to the document model apart from the missing state of `PictureData`.

## Error Handling

1. **Broken or foreign ZIP:** `NotProjectFile`; "This is not a PressToShape file."
2. **Too large, packed or unpacked:** `TooLarge`; "The file is too large."
3. **Old format with pictures:** `UnsupportedFormat`; "The file stores its pictures in an old format that is no longer supported." The file is not touched.
4. **Missing or damaged picture:** opens with a placeholder, no message.

## Testing Strategy

### Unit Testing
- Round trip with no, one and repeated pictures; entry list, compression and equal bytes for equal drawings.
- Every row of the reading table; limits with crafted ZIPs (false declared size, expanding entry, too many entries); names with `../`.
- Missing and damaged pictures, and saving such a drawing again.
- Tests that read the written JSON as text get one helper that takes `drawing.json` out of the container.

### Integration Testing
- Existing file service, recovery, gallery and drawing library tests run against the container unchanged.
- A plain JSON drawing opens and is written as a container at the next save, not by opening.

### End-to-End Testing
- Desktop: save, reopen, open an old drawing. Tablet: an existing library with plain JSON drawings, and the save time of the four-photo drawing.
