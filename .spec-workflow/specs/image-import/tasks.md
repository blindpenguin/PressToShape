# Tasks Document

Notes for every task:
- Requirement IDs refer to `requirements.md`, component names to `design.md`.
- Follow `.claude/rules/`. Every new text goes into `Translations/de.po` in the same task. Search the implementation logs before writing code.
- After each task the build is warning-free and `dotnet test` passes.
- If something is unclear or the design does not work, stop and ask the owner. No new NuGet packages. Do not commit unless asked.

- [x] 1. Check what Avalonia can do with clipboard images and file drop
  - Files: `.spec-workflow/specs/image-import/platform-check.md`
  - Try, with throwaway code in the scratchpad or reverted afterwards: reading an image and image files from the clipboard on Linux and on the real tablet, and dropping files onto a window on Linux. Record what works.
  - _Leverage: Clipboard `TryGetBitmapAsync`, `DragDrop`, memory note on tablet testing_
  - _Requirements: R4, R5_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Try, with throwaway code in the scratchpad or reverted afterwards: reading an image and image files from the clipboard on Linux and on the real tablet, and dropping files onto a window on Linux. Record what works. | Restrictions: Follow .claude/rules; no emulator; leave no spike code in the repository | _Leverage: Clipboard `TryGetBitmapAsync`, `DragDrop`, memory note on tablet testing | _Requirements: R4, R5 | Success: The report says for each case whether it works. If Linux cannot do one, stop and ask the owner before task 2. An Android gap is noted for task 13. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Picture data and metadata
  - Files: `src/PressToShape.Core/Images/PictureData.cs`, `src/PressToShape.Core/Images/PictureMetadata.cs`, `tests/PressToShape.Core.Tests/PictureMetadataTests.cs`
  - Add `PictureData` (hash, format, size, bytes) and the pure reader and stripper for PNG, JPEG and WebP headers.
  - _Leverage: `Guard`_
  - _Requirements: R2.2, R2.6, R9.2, Security_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add `PictureData` (hash, format, size, bytes) and the pure reader and stripper for PNG, JPEG and WebP headers. | Restrictions: Follow .claude/rules; no decoding and no new package in Core; never trust lengths in the file | _Leverage: `Guard` | _Requirements: R2.2, R2.6, R9.2, Security | Success: Tests cover size and orientation reading, stripping without re-compression, truncated and hostile input. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. Image shape
  - Files: `src/PressToShape.Core/Shapes/ImageShape.cs`, `src/PressToShape.Core/Documents/ImageOperations.cs`, `tests/PressToShape.Core.Tests/ImageShapeTests.cs`
  - Add `ImageShape` with picture, crop and flip, adding to a layer, and crop geometry. Add `ObjectType.Image`, flipping in `ShapeMirroring`, and exclude images from path, boolean, live shape and Combine operations and from generator colors.
  - _Leverage: `Shape`, `ShapeTree`, `ShapeReflection`, every place that switches over shape types_
  - _Requirements: R1.1, R1.2, R1.5, R6.4, R6.5, R7_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add `ImageShape` with picture, crop and flip, adding to a layer, and crop geometry. Add `ObjectType.Image`, flipping in `ShapeMirroring`, and exclude images from path, boolean, live shape and Combine operations and from generator colors. | Restrictions: Follow .claude/rules; existing shapes behave as before | _Leverage: `Shape`, `ShapeTree`, `ShapeReflection`, every place that switches over shape types | _Requirements: R1.1, R1.2, R1.5, R6.4, R6.5, R7 | Success: Tests cover box hit test, mirroring and rotated crops keeping pixels in place, eligibility, generators and mirrors with an image. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Project file
  - Files: `src/PressToShape.Core/IO/ProjectFile.Image.cs`, `src/PressToShape.Core/IO/ProjectFileDtos.cs`, `tests/PressToShape.Core.Tests/ProjectFileImageTests.cs`
  - Write and read images as in design.md: `images` list, version 3 only with images, checks on read, cached base64.
  - _Leverage: `ProjectFile` partials and their tests_
  - _Requirements: R9.1-R9.3, R9.6, Security_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Write and read images as in design.md: `images` list, version 3 only with images, checks on read, cached base64. | Restrictions: Follow .claude/rules; files without images are written byte for byte as before | _Leverage: `ProjectFile` partials and their tests | _Requirements: R9.1-R9.3, R9.6, Security | Success: Tests cover round trip, stored once, unused data left out, both versions, missing reference, oversize and damaged data. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. SVG export
  - Files: `src/PressToShape.Core/IO/SvgExport.Image.cs`, `src/PressToShape.Core/IO/SvgExport.cs`, `tests/PressToShape.Core.Tests/SvgExportImageTests.cs`
  - Export images: data URI once in `<defs>`, `<use>`, crop, flip, opacity, masks.
  - _Leverage: `SvgExport` partials_
  - _Requirements: R7.1, R9.4_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Export images: data URI once in `<defs>`, `<use>`, crop, flip, opacity, masks. | Restrictions: Follow .claude/rules; no change to the SVG of other shapes | _Leverage: `SvgExport` partials | _Requirements: R7.1, R9.4 | Success: Tests cover crop, flip, rotation, a picture used many times written once, and a clipping mask. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Picture importer
  - Files: `src/PressToShape.App/Services/IPictureImporter.cs`, `src/PressToShape.App/Services/PictureImporter.cs`, `tests/PressToShape.App.Tests/PictureImporterTests.cs`
  - Turn bytes into `PictureData` or an error reason: limits before decoding, orientation, scaling to 4096, re-encoding only when needed, off the UI thread.
  - _Leverage: `PictureMetadata`, `DocumentExporter` (SkiaSharp use)_
  - _Requirements: R2.2, R2.5-R2.7, Performance, Security_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Turn bytes into `PictureData` or an error reason: limits before decoding, orientation, scaling to 4096, re-encoding only when needed, off the UI thread. | Restrictions: Follow .claude/rules; SkiaSharp only; no file access in the importer | _Leverage: `PictureMetadata`, `DocumentExporter` (SkiaSharp use) | _Requirements: R2.2, R2.5-R2.7, Performance, Security | Success: Tests cover each format, all orientations, scaling, kept bytes for small upright pictures and every refusal. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 7. Draw images
  - Files: `src/PressToShape.App/Controls/PictureBitmaps.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Image.cs`, `src/PressToShape.App/Workspace/CanvasScene.cs`
  - Add the image screen type, background decoding with placeholder, crop, flip and opacity, and images in clipping and opacity masks. Export and thumbnails wait for the bitmaps. Add headless rendering tests.
  - _Leverage: `CanvasScene`, `DocumentCanvasControl.Mask`, `DocumentExporter`_
  - _Requirements: R1.4, R7, R9.4, R9.5, Performance_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add the image screen type, background decoding with placeholder, crop, flip and opacity, and images in clipping and opacity masks. Export and thumbnails wait for the bitmaps. Add headless rendering tests. | Restrictions: Follow .claude/rules; colors and sizes from Theme.axaml | _Leverage: `CanvasScene`, `DocumentCanvasControl.Mask`, `DocumentExporter` | _Requirements: R1.4, R7, R9.4, R9.5, Performance | Success: Headless tests check pixels of a cropped, flipped, rotated and masked image and of a PNG export; a damaged picture draws a placeholder. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 8. Import flow and desktop command
  - Files: `src/PressToShape.App/Workspace/ImageImport.cs`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Images.cs`, `tests/PressToShape.App.Tests/ImageImportTests.cs`
  - The one import flow (placement, offsets, size limit, one history step, selection, one error message) and File > Import Image with a multiple-file picker (`IFileDialogs.PickImportAsync`).
  - _Leverage: `IFileStore`, `HistoryStepNames`, `MenuBarViewModel`, `IMessageDialogs`_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: The one import flow (placement, offsets, size limit, one history step, selection, one error message) and File > Import Image with a multiple-file picker (`IFileDialogs.PickImportAsync`). | Restrictions: Follow .claude/rules; the drawing stays unchanged when nothing can be imported | _Leverage: `IFileStore`, `HistoryStepNames`, `MenuBarViewModel`, `IMessageDialogs` | _Requirements: R2 | Success: Tests cover placement, several files, partly failing lists, the 64 MB limit, undo, and a locked or hidden active layer. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 9. Editing rules
  - Files: `src/PressToShape.App/Workspace/SelectionTransforms.cs`, `src/PressToShape.App/Workspace/AppearanceEditor.cs`, `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs`
  - Keep proportions on corner handles and in the properties panel when the selection holds an image (Shift frees), hide fill and stroke for images, and give images a name and icon in the Layers panel. Add tests.
  - _Leverage: `NeedsUniformScale`, `SelectionEditor.Transform`_
  - _Requirements: R1.1-R1.3, R1.5_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Keep proportions on corner handles and in the properties panel when the selection holds an image (Shift frees), hide fill and stroke for images, and give images a name and icon in the Layers panel. Add tests. | Restrictions: Follow .claude/rules; side handles keep stretching; other selections resize as before | _Leverage: `NeedsUniformScale`, `SelectionEditor.Transform` | _Requirements: R1.1-R1.3, R1.5 | Success: Tests cover single, multiple and grouped selections with and without Shift, and unavailable fill, stroke and path commands. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 10. Eyedropper
  - Files: `src/PressToShape.App/Workspace/CanvasInteraction.Pick.cs`, `src/PressToShape.App/Services/PictureSampler.cs`, `tests/PressToShape.App.Tests/EyedropperImageTests.cs`
  - Pick the picture's pixel under the point; fully transparent pixels continue with the object below, also inside generators and mirrors.
  - _Leverage: `PickAt`, `PictureBitmaps`_
  - _Requirements: R8_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Pick the picture's pixel under the point; fully transparent pixels continue with the object below, also inside generators and mirrors. | Restrictions: Follow .claude/rules; picking from shapes is unchanged | _Leverage: `PickAt`, `PictureBitmaps` | _Requirements: R8 | Success: Tests cover cropped, flipped and rotated images and transparency. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 11. Crop session
  - Files: `src/PressToShape.App/Workspace/EditorState.Crop.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Crop.cs`, `tests/PressToShape.App.Tests/CropSessionTests.cs`
  - Add crop mode: start, drag eight handles within the picture, confirm as one step, cancel by Escape, Back, button or tool change.
  - _Leverage: `SimplifySession`, `TextEditSession`, `ImageOperations`_
  - _Requirements: R6_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add crop mode: start, drag eight handles within the picture, confirm as one step, cancel by Escape, Back, button or tool change. | Restrictions: Follow .claude/rules; at least one picture pixel stays visible | _Leverage: `SimplifySession`, `TextEditSession`, `ImageOperations` | _Requirements: R6 | Success: Tests cover mouse and touch drags, limits, rotated and flipped images, confirm, cancel and undo. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 12. Crop on screen
  - Files: `src/PressToShape.App/Controls/DocumentCanvasControl.Crop.cs`, `src/PressToShape.App/Views/Editor/CropBarView.axaml`, `src/PressToShape.App/ViewModels/Editor/CropBarViewModel.cs`
  - Draw the dimmed picture, frame and handles; add the Confirm/Cancel bar in both layouts and the Crop command (Object menu, Properties panel, context ring). Include the Back order on the tablet. Add headless tests.
  - _Leverage: `GeneratorBarPlacement`, `TouchSizes`, `BackRequestGuard`_
  - _Requirements: R6, Usability_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Draw the dimmed picture, frame and handles; add the Confirm/Cancel bar in both layouts and the Crop command (Object menu, Properties panel, context ring). Include the Back order on the tablet. Add headless tests. | Restrictions: Follow .claude/rules; touch targets at least 48 dp; theme resources only | _Leverage: `GeneratorBarPlacement`, `TouchSizes`, `BackRequestGuard` | _Requirements: R6, Usability | Success: Crop works by mouse and touch in both layouts; headless tests cover handles and bar. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 13. Paste
  - Files: `src/PressToShape.App/Services/ISystemClipboard.cs`, `src/PressToShape.App/Services/AvaloniaSystemClipboard.cs`, `tests/PressToShape.App.Tests/PasteImageTests.cs`
  - Write the marker on Copy and Cut and choose between objects and pictures on Paste as in design.md. Implement the Android clipboard in the head if task 1 found a gap.
  - _Leverage: `ShapeClipboard`, `SelectionEditor.Paste`, `ImageImport`, platform-check.md_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Write the marker on Copy and Cut and choose between objects and pictures on Paste as in design.md. Implement the Android clipboard in the head if task 1 found a gap. | Restrictions: Follow .claude/rules; text editing paste is unchanged; an unreadable clipboard pastes objects | _Leverage: `ShapeClipboard`, `SelectionEditor.Paste`, `ImageImport`, platform-check.md | _Requirements: R4 | Success: Tests cover the decision table, Paste availability and Paste in Place. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 14. Drag and drop
  - Files: `src/PressToShape.App/Views/Editor/CanvasAreaView.axaml.cs`, `tests/PressToShape.App.Tests/ImageDropTests.cs`
  - Drop image files onto the desktop canvas, centered on the drop point.
  - _Leverage: `ImageImport`, `CanvasMapping`_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Drop image files onto the desktop canvas, centered on the drop point. | Restrictions: Follow .claude/rules; the view only passes files and the point on | _Leverage: `ImageImport`, `CanvasMapping` | _Requirements: R5 | Success: Tests cover the point to document mapping and non-image files; checked by hand on Linux. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 15. Tablet gallery and actions
  - Files: `src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs`, `src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs`, `tests/PressToShape.App.Tests/GalleryImageImportTests.cs`
  - Gallery Import takes `.p2s` files and images (each image a new drawing in its size). The actions panel File tab gets Import Image.
  - _Leverage: `ImportFileAsync`, `DrawingNames`, `ImageImport`_
  - _Requirements: R2.1, R3.1, R3.2_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Gallery Import takes `.p2s` files and images (each image a new drawing in its size). The actions panel File tab gets Import Image. | Restrictions: Follow .claude/rules; importing drawings works as before | _Leverage: `ImportFileAsync`, `DrawingNames`, `ImageImport` | _Requirements: R2.1, R3.1, R3.2 | Success: Tests cover mixed selections, names, sizes and errors. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 16. Android share
  - Files: `src/PressToShape.Android/MainActivity.cs`, `src/PressToShape.App/Services/IIncomingPictures.cs`, `src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.Images.cs`
  - Receive `SEND` and `SEND_MULTIPLE` of images, running or not: into the open drawing, or one new drawing. Add tests of the shell flow.
  - _Leverage: resume handling in `MainActivity`, `_switching` guard_
  - _Requirements: R3.3, R3.4, R3.6_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Receive `SEND` and `SEND_MULTIPLE` of images, running or not: into the open drawing, or one new drawing. Add tests of the shell flow. | Restrictions: Follow .claude/rules; handle each intent once; read the content at once | _Leverage: resume handling in `MainActivity`, `_switching` guard | _Requirements: R3.3, R3.4, R3.6 | Success: Tests cover open drawing, gallery, dialog open and layout not ready; the Android build has no warnings. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 17. Camera
  - Files: `src/PressToShape.Android/Camera.cs`, `src/PressToShape.App/Services/ICamera.cs`, `src/PressToShape.Android/Resources/xml/file_paths.xml`
  - Take Photo in the actions panel: camera intent into a cache file through a `FileProvider`, then import and delete. Add view model tests.
  - _Leverage: `AndroidX.Core`, `ImageImport`_
  - _Requirements: R3.5_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Take Photo in the actions panel: camera intent into a cache file through a `FileProvider`, then import and delete. Add view model tests. | Restrictions: Follow .claude/rules; no camera permission; no new package | _Leverage: `AndroidX.Core`, `ImageImport` | _Requirements: R3.5 | Success: Offered only with a camera app; cancel changes nothing; tests with a fake camera pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 18. Manual, checks and documents
  - Files: `docs/manual/`, `docs/index/`, `.spec-workflow/specs/image-import/device-check.md`
  - Update the manual, shortcuts page and screenshots; run the desktop and tablet checks of design.md (performance with several large photos, autosave time); regenerate the code index; request approval for one line in `product.md` and one decision in `tech.md`.
  - _Leverage: `tools/PressToShape.Screenshots`, `tools/PressToShape.CodeIndex`, user-manual rule_
  - _Requirements: R1-R9, Performance_
  - _Prompt: Implement the task for spec image-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Update the manual, shortcuts page and screenshots; run the desktop and tablet checks of design.md (performance with several large photos, autosave time); regenerate the code index; request approval for one line in `product.md` and one decision in `tech.md`. | Restrictions: Follow .claude/rules; use only own test pictures; do not browse or screenshot the owner's files; keep their drawings | _Leverage: `tools/PressToShape.Screenshots`, `tools/PressToShape.CodeIndex`, user-manual rule | _Requirements: R1-R9, Performance | Success: Results are recorded with what only the owner can judge; `dotnet test`, `dotnet build`, format and index checks pass; approvals done. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._
