# Tasks Document: Select mode in the gallery

- [x] 1. Select mode in the view models
  - Files: src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.Select.cs, GalleryViewModel.cs, GalleryItemViewModel.cs, ViewModels/MessageDialogViewModel.cs, TabletShellViewModel.cs, Translations/de.po (with tests)
  - Mode, ticks, select all, cancel, delete the ticked drawings and copies after one question; Back leaves the mode
  - _Leverage: ChangeLibraryAsync, DeleteCopyAsync, ForDeleteDrawing, RequestBackAsync_
  - _Requirements: R1, R2_
  - _Prompt: Implement the task for spec gallery-select, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Implement select mode in the view models, see design.md and requirements R1, R2 | Restrictions: No Avalonia types in view models; the library stays unchanged; all texts translated | Success: Tests cover the cases of the design's testing strategy. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 2. Select mode in the view
  - Files: src/PressToShape.App/Views/Tablet/GalleryView.axaml(.cs), Styles/Theme.axaml if needed, tests/PressToShape.App.Tests/GalleryViewTests.cs
  - Two header rows, tap ticks, check mark and accent border, no menu in the mode
  - _Leverage: galleryAction style, MaterialIcon, theme resources_
  - _Requirements: R1_
  - _Prompt: Implement the task for spec gallery-select, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Show select mode, see design.md and requirements R1 | Restrictions: Colors and sizes only in Theme.axaml | Success: Headless tests tick a tile without opening it and find no menu. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 3. Final checks
  - Files: docs/index, .spec-workflow/specs/gallery-select/device-report.md
  - Code index, all tests, format check, Android Release build, tablet check of select, cancel and delete
  - _Leverage: README build commands_
  - _Requirements: all_
  - _Prompt: Implement the task for spec gallery-select, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Run all checks and try select mode on the tablet | Restrictions: Never use an emulator; delete only drawings made for the test | Success: All checks pass and the report says what was and was not checked. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._
