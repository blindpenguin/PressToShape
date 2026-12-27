# Tasks Document

- [x] 1. Launcher and start order on the desktop
  - File: src/PressToShape.App/Services/IAppLauncher.cs, ProcessAppLauncher.cs (new)
  - File: src/PressToShape.App/ViewModels/Editor/StartRequest.cs (new), EditorShellViewModel.Guard.cs, Workspace/DocumentFileService.cs
  - File: tests/PressToShape.App.Tests/StartWithFilesTests.cs (new)
  - _Leverage: StartAsync, OpenPathWithoutAskingAsync, FileServices_
  - _Requirements: R1.3-R1.6, R2_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Open start paths after recovery and crash notice, further ones in new windows, as in the design. | Restrictions: A start without paths behaves as before. | Success: Tests: with and without recovery, several paths, a failing path, a failing launch, launcher arguments with and without APPIMAGE. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 2. Pass the arguments in
  - File: src/PressToShape.Desktop/Program.cs
  - File: src/PressToShape.App/PressToShapeApp.axaml.cs, AppLayout.cs
  - _Leverage: ResumeState hand-over in PressToShapeApp_
  - _Requirements: R1.1, R1.2, R2_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Turn arguments into full paths and --opened-by-app, and give them to the shell. | Restrictions: No Avalonia calls before AppMain. | Success: Tests of the argument reading; a manual run with a relative path opens the drawing. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 3. Linux file association
  - File: src/PressToShape.App/Services/IFileAssociation.cs, LinuxFileAssociation.cs (new)
  - File: src/PressToShape.App/Services/IUserFiles.cs, IProcessRunner.cs (new, with implementations)
  - File: tests/PressToShape.App.Tests/LinuxFileAssociationTests.cs (new)
  - _Leverage: packaging/presstoshape.desktop and .png (embedded), LocalFileStore_
  - _Requirements: R3.2, R3.3, R3.5-R3.7_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Register, unregister and refresh under XDG_DATA_HOME, with rollback. | Restrictions: Tests never touch the real user folders or run real tools. | Success: Tests: written content, quoting of the path, refresh only on a changed path, removal, rollback. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 4. The switch in Preferences
  - File: src/PressToShape.App/ViewModels/Editor/SettingsViewModel*.cs, EditorShellViewModel.Settings.cs, Views/Editor/GeneralSettingsPageView.axaml
  - File: src/PressToShape.App/Services/FileServices.cs, AppLayout.cs, Translations/de.po
  - File: tests/PressToShape.App.Tests/FileAssociationSettingsTests.cs (new)
  - _Leverage: the autosave switch_
  - _Requirements: R3.1, R3.3-R3.8_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Offer the switch on Linux, apply it after OK, report failures, refresh at start. | Restrictions: Not on Windows or the tablet. | Success: Tests: shown only when supported, OK applies, Cancel does not, Restore defaults, failure message, refresh at start; translation tests pass. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 5. Drawings in the incoming queue and the gallery
  - File: src/PressToShape.App/Services/IncomingPictures.cs, IIncomingPictures.cs (generic queue)
  - File: src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs, TabletShellViewModel*.cs, PressToShapeApp.axaml.cs, AppLayout.cs
  - File: tests/PressToShape.App.Tests/TabletReceiveDrawingTests.cs (new)
  - _Leverage: ReceiveWaiting, SwitchAsync, ImportFileAsync_
  - _Requirements: R4.2-R4.6_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Take drawings that arrive, copy them into the gallery and open the first. | Restrictions: Shared pictures behave as before. | Success: Tests: gallery open, drawing open, dialog open, several files, a bad file. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 6. Android: Open with
  - File: src/PressToShape.Android/MainActivity.cs, SharedPictures.cs
  - File: docs/index
  - _Leverage: Receive, SharedPictures.Read_
  - _Requirements: R4.1, R4.7_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Android developer | Task: Add the VIEW intent filter and hand the files to the app. | Restrictions: Only content: addresses; no emulator. | Success: The Release build has no errors. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 7. Manual and feature gap
  - File: docs/manual/files.md
  - File: docs/feature-gap.md, docs/manual/img (only if a picture changes)
  - _Leverage: .claude/rules/user-manual.md_
  - _Requirements: R1, R3_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Describe the command line and the Linux switch; update the gap list. | Restrictions: Describe only what works. | Success: scripts/check-manual.py and tests pass. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [-] 8. Device and desktop check
  - File: .spec-workflow/specs/open-from-outside/device-report.md (new)
  - _Leverage: adb, the owner's PC_
  - _Requirements: R1-R4_
  - _Prompt: Implement the task for spec open-from-outside, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA developer | Task: Check the command line and, after asking the owner, registration on this PC; check Open with on the tablet; record it. | Restrictions: No emulator. Ask before changing the owner's user folders. Delete only own scratch drawings. | Success: The report says what passed and what was not checked. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._
