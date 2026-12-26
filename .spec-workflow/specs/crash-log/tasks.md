# Tasks Document

- [x] 1. Build the report text and remove personal data
  - Files: Services/CrashReportText.cs (new), its tests
  - _Leverage: LocalRecoveryStoreTests, design.md_
  - _Requirements: R1, R3_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Write a pure builder for the report (version, commit, OS, .NET, time, exception chain) that scrubs as the design lists, with tests for Linux, Windows and Android paths, quoted and unquoted paths, spaces and own source files (requirements R1, R3) | Restrictions: No file or environment access inside the builder; values are passed in | Success: Tests show no home folder or user file name survives, and type and method names stay. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 2. Store, keep and take reports
  - Files: Services/ICrashReportStore.cs, CrashReportStore.cs (new), their tests
  - _Leverage: LocalFileStore.WriteAllBytesAtomic, LocalRecoveryStore.DefaultFolder_
  - _Requirements: R1, R4_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Implement Write, TakeUnannounced and Folder as in the design (requirements R1, R4) | Restrictions: Write and TakeUnannounced never throw; atomic writes; tests use a temporary folder | Success: Tests cover 5 kept, taken once, damaged and oversized files, unwritable folder, parallel writes. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 3. Install the exception handlers
  - Files: Services/CrashReporting.cs (new), its tests
  - _Leverage: CrashReportStore_
  - _Requirements: R1, R2_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add CrashReporting.Install hooking unhandled and unobserved task exceptions, with the handling in methods tests can call (requirements R1, R2) | Restrictions: Do not mark exceptions as handled for the unhandled case; write one exception object once | Success: Tests show a crash and a background error are stored with the right type. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 4. Show the commit of local builds
  - Files: Services/AppVersion.cs, Translations/de.po, tests
  - _Leverage: AssemblyInformationalVersionAttribute_
  - _Requirements: R1_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Read the commit from the informational version and show development build plus the short commit in parentheses when there is no nightly tag (requirements R1) | Restrictions: No build file change | Success: About tests cover tag, commit and neither; the report gets the same text. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 5. Crash report view model and clipboard text
  - Files: ViewModels/Editor/CrashReportViewModel.cs, Services/ICrashDialogs.cs (new), Services/ISystemClipboard.cs and AvaloniaSystemClipboard.cs, Translations/de.po, tests
  - _Leverage: RecoveryViewModel, IUriLauncher, ICamera_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add the view model with Copy report, Open log folder, Share and Close, and ISystemClipboard.WriteTextAsync returning whether it worked (requirements R5) | Restrictions: Open log folder only without a sharer; a failed action shows a text and keeps the dialog open | Success: View model tests cover each action, its failure and visibility. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 6. Crash report dialog on both layouts
  - Files: Views/Editor/CrashReportView, Views/Desktop/CrashReportWindow, Services/AvaloniaCrashDialogs.cs, OverlayCrashDialogs.cs, ViewModels/Tablet/CrashReportDialogHost.cs, the tablet shell view
  - _Leverage: RecoveryWindow, AvaloniaRecoveryDialogs, OverlayNewDocumentDialogs, OverlayDialogHost_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Add the shared view, the desktop window and the tablet overlay, including the Back key closing it (requirements R5) | Restrictions: Theme resources only; all texts translated with accessible names | Success: Headless tests show the dialog opens and closes on both layouts. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7. Announce at start
  - Files: Services/FileServices.cs, ViewModels/Editor/EditorShellViewModel.*, ViewModels/Tablet/TabletShellViewModel.cs, AppLayout.cs, tests
  - _Leverage: TryRecoverAsync, StartAsync of both shells_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Announce an unannounced crash after recovery and before the normal start, as the design's start flow says (requirements R5) | Restrictions: Both services are optional; a failure never blocks the start; nothing is announced when recovery ended the app | Success: Start order tests pass for both layouts. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 8. Wire the heads
  - Files: PressToShape.Desktop/Program.cs, PressToShape.Android (Application, MainActivity), PressToShape.App/PressToShapeApp
  - _Leverage: PressToShapeApp.TakePhoto_
  - _Requirements: R1, R5_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Install crash reporting first in both heads, hook AndroidEnvironment.UnhandledExceptionRaiser and provide the share action (requirements R1, R5) | Restrictions: Heads contain only platform wiring; the whole solution builds without warnings | Success: Build passes and the Android app gets a share action. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 9. Document and index
  - Files: docs/manual/files.md, .spec-workflow/steering/tech.md, docs/index/**
  - _Leverage: .claude/rules/user-manual.md_
  - _Requirements: R1, R5_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Describe the message and the report folders, add decision 29 to tech.md, regenerate the code index (requirements R1, R5) | Restrictions: Describe only what works | Success: Index check, format check and all tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 10. Check on real desktop and tablet
  - Files: no committed files
  - _Leverage: memory notes on manual runs and tablet testing_
  - _Requirements: R1, R3, R5_
  - _Prompt: Implement the task for spec crash-log, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# / Avalonia developer | Task: Crash each app once through a temporary trigger, then check the report, the message and each action, and remove the trigger (requirements R1, R3, R5) | Restrictions: The trigger is never committed; no emulator; report what could not be checked | Success: Results reported honestly and git diff holds no trigger. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._
