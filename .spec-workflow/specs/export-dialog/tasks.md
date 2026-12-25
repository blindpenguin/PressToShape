# Tasks Document

- [x] 1. Exporter for all five formats
  - Files: `App/Services/DocumentExporter.cs` with `IDocumentExporter`, `ExportOptions` (replace `PictureRenderer`), `Core` `SvgExport.cs`
  - Include `PictureControl`, the mask resolution parameter of `PaintPicture`, the `Avalonia.Skia` reference and exporter tests
  - _Requirements: R2.3, R2.4, R4, R5_
  - _Leverage: PictureRenderer, DocumentCanvasControl.PaintPicture, SvgExport_
  - _Prompt: Role: Avalonia/Skia developer. Task: turn PictureRenderer into DocumentExporter for PNG, JPEG, WebP, SVG and PDF with previews, as in design.md. Restrictions: no new NuGet packages besides the project reference to Avalonia.Skia; canvas drawing unchanged. Success: tests verify pixels, white and transparent background, quality, SVG background, PDF page size; build has no warnings. Mark in tasks.md, log with log-implementation._

- [x] 2. Export dialog view model
  - Files: `App/ViewModels/Editor/ExportViewModel.cs` (replaces `ExportPngViewModel`), `App/Settings/AppSettings.cs`, tests
  - _Requirements: R2, R3.3-R3.6_
  - _Leverage: ExportPngViewModel_
  - _Prompt: Role: MVVM developer. Task: add format, quality, option visibility, debounced cancellable preview and remembered settings. Restrictions: injected delay, no real time in tests. Success: tests cover options per format, settings, preview restart and states. Mark and log._

- [x] 3. Export dialog view
  - Files: `ExportView.axaml`, `ExportWindow.axaml`, dialog services and overlay host (renamed from `…ExportPng…`), `de.po`
  - _Requirements: R1.3, R1.4, R3.1, R3.5, R3.6_
  - _Leverage: ExportPngView, ExportPngWindow, ExportPngDialogHost, Theme.axaml_
  - _Prompt: Role: Avalonia UI developer. Task: preview with checkerboard left, options right, desktop window and tablet overlay. Restrictions: colors and sizes from Theme.axaml, all texts translated. Success: dialog works in both shells, Back closes it on the tablet. Mark and log._

- [x] 4. One export command
  - Files: `DocumentFileService.cs`, file dialogs, `FileMenuCommands` and menus, toolbar, key binding, tests
  - _Requirements: R1, R5_
  - _Leverage: ExportPngAsync, ExportSvgAsync_
  - _Prompt: Role: .NET developer. Task: one ExportAsync with PickExportAsync; "Export…" with Ctrl+E in menu, overflow menu and toolbar; remove the old entries, Ctrl+Shift+E and ToolbarExportButtonViewModel. Restrictions: document unchanged by export. Success: tests adapted and passing. Mark and log._

- [x] 5. Documentation and final checks
  - Files: `docs/manual/` (files, getting-started, shortcuts), `tools/PressToShape.Screenshots`, `docs/index`
  - _Requirements: all, performance_
  - _Leverage: Shots.cs, docs/manual/samples_
  - _Prompt: Role: developer and tester. Task: update the manual, add a dialog screenshot, regenerate screenshots and code index, run build, tests, format check and strict manual build, look at the dialog and each written format, time the preview for 1,000 shapes at 2000x2000 (under 2 s), check on the tablet if adb shows one. Restrictions: no emulator. Success: all checks pass; what was not checked is reported. Mark and log._
