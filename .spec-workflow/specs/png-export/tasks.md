# Tasks Document

- [x] 1. Render a document to PNG
  - Files: src/PressToShape.App/Services (IPictureRenderer.cs, PictureRenderer.cs), Controls/DocumentCanvasControl.cs and .Mask.cs, tests/PressToShape.App.Tests
  - Complete live shapes, generators and mirrors first; build the scene at the size's zoom; draw on white or transparent
  - A failed mask group or bitmap becomes one exception
  - Headless pixel tests
  - _Leverage: CanvasScene.Build, DocumentCanvasControl.DrawShapes, GeneratorCopies.Complete_
  - _Requirements: R1, R4.1_
  - _Prompt: Implement the task for spec png-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia rendering developer | Task: Render a document to PNG as listed above and in design.md, covering R1, R4.1 | Restrictions: The canvas behaves as before | _Leverage: CanvasScene.Build, DocumentCanvasControl.DrawShapes, GeneratorCopies.Complete | _Requirements: R1, R4.1 | Success: Pixel tests for background, hidden, clipped, scale, mask and generator pass. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 2. Add the export dialog view model
  - Files: src/PressToShape.App/ViewModels/Editor/ExportPngViewModel.cs, Settings/AppSettings.cs, tests/PressToShape.App.Tests
  - Width and height follow each other; 1x, 2x, 4x; 8192 limit
  - Remember scale and background, written only on Export
  - _Leverage: NewDocumentViewModel, NumberFieldViewModel, ISettingsStore_
  - _Requirements: R2.2, R2.3, R2.4, R2.5, R2.6, R2.7_
  - _Prompt: Implement the task for spec png-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add the export dialog view model as listed above and in design.md, covering R2.2, R2.3, R2.4, R2.5, R2.6, R2.7 | Restrictions: No Avalonia types | _Leverage: NewDocumentViewModel, NumberFieldViewModel, ISettingsStore | _Requirements: R2.2, R2.3, R2.4, R2.5, R2.6, R2.7 | Success: View model tests pass. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 3. Add the dialog view and the two ways of showing it
  - Files: src/PressToShape.App/Views (Editor/ExportPngView, a desktop window, a tablet overlay host), Services (IExportPngDialogs and implementations), AppLayout.cs
  - A modal window on the desktop, an overlay on the tablet, one shared view
  - German texts
  - _Leverage: AvaloniaNewDocumentDialogs, OverlayNewDocumentDialogs, NewDocumentDialogHost_
  - _Requirements: R2.1, R3.3_
  - _Prompt: Implement the task for spec png-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the dialog view and the two ways of showing it as listed above and in design.md, covering R2.1, R3.3 | Restrictions: Colors and sizes from the theme; touch sized on the tablet | _Leverage: AvaloniaNewDocumentDialogs, OverlayNewDocumentDialogs, NewDocumentDialogHost | _Requirements: R2.1, R3.3 | Success: Both layouts show the dialog and close it on Export, Cancel and Back. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 4. Export from the file service
  - Files: src/PressToShape.App/Workspace/DocumentFileService.cs, Services (IFileDialogs.cs, AvaloniaFileDialogs.cs, FileServices.cs), tests/PressToShape.App.Tests
  - ExportPngAsync: dialog, picker, render, atomic write, messages
  - _Leverage: DocumentFileService.ExportSvgAsync_
  - _Requirements: R2.7, R3.4, R3.5, R4.1_
  - _Prompt: Implement the task for spec png-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Export from the file service as listed above and in design.md, covering R2.7, R3.4, R3.5, R4.1 | Restrictions: The document's file and unsaved state do not change | _Leverage: DocumentFileService.ExportSvgAsync | _Requirements: R2.7, R3.4, R3.5, R4.1 | Success: Tests for cancel, success and failures pass. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 5. Add the commands to menus, shortcut and toolbar
  - Files: src/PressToShape.App/ViewModels (EditorShellViewModel.cs, FileMenuCommands.cs, Desktop, Tablet), Views/Desktop, docs/manual
  - Menu entry with Ctrl+E, tablet overflow entry, toolbar Export button with PNG… and SVG…
  - German texts with unique mnemonics, shortcuts.md, files.md, getting-started.md
  - _Leverage: ExportSvgCommand, ToolbarButtonViewModel_
  - _Requirements: R3.1, R3.2, R3.3_
  - _Prompt: Implement the task for spec png-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Add the commands to menus, shortcut and toolbar as listed above and in design.md, covering R3.1, R3.2, R3.3 | Restrictions: Keep Ctrl+Shift+E for SVG | _Leverage: ExportSvgCommand, ToolbarButtonViewModel | _Requirements: R3.1, R3.2, R3.3 | Success: Menu, shortcut and toolbar tests pass. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._

- [x] 6. Final checks
  - Files: docs/manual/images, docs/index
  - dotnet build, dotnet test, format check, screenshots, code index, zensical build
  - Visual check of dialog and exported pictures; time 1,000 shapes at 2000 x 2000
  - Check on the tablet over adb if it is connected
  - _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex_
  - _Requirements: R1, R2, R3, R4_
  - _Prompt: Implement the task for spec png-export, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Tester | Task: Final checks as listed above and in design.md, covering R1, R2, R3, R4 | Restrictions: No emulator; report what was not checked | _Leverage: tools/PressToShape.Screenshots, tools/PressToShape.CodeIndex | _Requirements: R1, R2, R3, R4 | Success: All checks pass and results are recorded. Set the task to [-] before starting, log it with log-implementation, then mark it [x]._
