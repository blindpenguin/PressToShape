# Tasks Document

- [x] 1. Container writing and reading
  - Files: `src/PressToShape.Core/IO/ProjectFile.cs`, `ProjectFile.Container.cs` (new), `ProjectFile.Image.cs`; also `ProjectFileDtos.cs`, `ProjectFileError.cs`, and a test helper with the tests that read the JSON as text
  - `Write` produces `drawing.json` and picture entries; `Read(ReadOnlyMemory<byte>)` opens containers and plain JSON versions 1 and 2, refuses version 3 as `UnsupportedFormat`; limits and `Fits`.
  - _Leverage: `ProjectFile`, `PictureData`, `System.IO.Compression`_
  - _Requirements: R1, R2.1, R2.3, R3.1, R3.2, R3.3, R3.5, R3.6_
  - _Prompt: Implement the task for spec zip-project-file, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Write `.p2s` as a ZIP container and read it and old plain JSON, as in design.md | Restrictions: No new package; entry names never become paths; do not trust declared sizes | _Leverage: `ProjectFile`, `PictureData`, `System.IO.Compression` | _Requirements: R1, R2.1, R2.3, R3.1-3, R3.5, R3.6 | Success: Tests cover every row of the reading table and the limits; all tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Missing and damaged pictures
  - Files: `src/PressToShape.Core/Images/PictureData.cs`, `IO/ProjectFile.Image.cs`, `IO/SvgExport.Image.cs`; also `App/Workspace/EditorState.Crop.cs` and tests
  - `PictureData.Missing`; the drawing opens with a placeholder; saving keeps the image without data; no crop, no SVG output.
  - _Leverage: placeholder of `PictureBitmaps`_
  - _Requirements: R3.4_
  - _Prompt: Implement the task for spec zip-project-file, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Missing and damaged pictures as in design.md | Restrictions: Position, size and crop are kept | _Leverage: `PictureBitmaps` | _Requirements: R3.4 | Success: Tests cover open, save again, crop, eyedropper and SVG export. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. The app: messages, size checks, recovery
  - Files: `src/PressToShape.App/Workspace/ProjectFileReasons.cs`, `ImageImport.cs`, `RecoveryFile.cs`; also `ViewModels/Tablet/GalleryViewModel.cs`, `TabletShellViewModel.Images.cs`, `Translations/de.po` and tests
  - The new message; size checks use `Fits`; recovery passes memory; tests that a plain JSON drawing is rewritten only by a save.
  - _Leverage: `ProjectFile.Fits`, existing file service and library tests_
  - _Requirements: R1.1, R2.1, R2.2, R3.1_
  - _Prompt: Implement the task for spec zip-project-file, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Adapt the app as in design.md | Restrictions: Follow .claude/rules; texts translated | _Leverage: `ProjectFile.Fits` | _Requirements: R1.1, R2.1, R2.2, R3.1 | Success: All tests pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Samples, manual, checks and documents
  - Files: `docs/manual/`, `.spec-workflow/steering/tech.md`, `.spec-workflow/specs/zip-project-file/device-check.md`; also `docs/index/`
  - Write `image.p2s` again; manual; code index; desktop and tablet checks with the save time of four large photos; Data Storage entry and decision in `tech.md`, with approval.
  - _Leverage: `tools/PressToShape.Screenshots`, `tools/PressToShape.CodeIndex`_
  - _Requirements: R2, Performance, Usability_
  - _Prompt: Implement the task for spec zip-project-file, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Samples, manual, checks and documents | Restrictions: Own test pictures only; keep the owner's drawings | _Leverage: `tools/PressToShape.Screenshots`, `tools/PressToShape.CodeIndex` | _Requirements: R2, Performance, Usability | Success: Results recorded; build, tests, format and index checks pass; approval done. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._
