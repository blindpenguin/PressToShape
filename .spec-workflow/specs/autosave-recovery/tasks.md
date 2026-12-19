# Tasks Document

- [x] 1. Extract the text edit result and add the autosave snapshot
  - Files: `src/PressToShape.App/Workspace/TextEditResult.cs (new)`, `src/PressToShape.App/Workspace/CanvasInteraction.Text.cs`, `tests/PressToShape.App.Tests/TextEditResultTests.cs (new)`
  - Move the create, update and delete part of CommitTextEdit into one pure function, keeping the active layer check and the measured box, and use it in CommitTextEdit and in a snapshot function: History.Current with a running text edit applied
  - _Leverage: CanvasInteraction.Text.cs, EditorState_
  - _Requirements: R1.5, R1.6_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Move the create, update and delete part of CommitTextEdit into one pure function, keeping the active layer check and the measured box, and use it in CommitTextEdit and in a snapshot function: History.Current with a running text edit applied | Restrictions: No behavior change to CommitTextEdit, no history step from the snapshot | _Leverage: CanvasInteraction.Text.cs, EditorState | _Requirements: R1.5, R1.6 | Success: Tests cover drag preview left out, text create, update, delete and unchanged; existing tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Add the recovery copy format
  - Files: `src/PressToShape.App/Workspace/RecoveryFile.cs (new)`, `tests/PressToShape.App.Tests/RecoveryFileTests.cs (new)`
  - Write and parse the header line plus project bytes as in the design; hide the path when it is a storage reference and keep the name
  - _Leverage: ProjectFile, StorageFileRegistry.IsReference_
  - _Requirements: R1.4, R4.6, R5.1_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Write and parse the header line plus project bytes as in the design; hide the path when it is a storage reference and keep the name | Restrictions: Pure, never throw on bad content, header limit 64 KiB, project limit ProjectFile.MaxBytes | _Leverage: ProjectFile, StorageFileRegistry.IsReference | _Requirements: R1.4, R4.6, R5.1 | Success: Round trip and each damaged, too large and newer case tested; a damaged project keeps a readable header | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Add the recovery store with locks
  - Files: `src/PressToShape.App/Services/IRecoveryStore.cs (new)`, `src/PressToShape.App/Services/LocalRecoveryStore.cs (new)`, `tests/PressToShape.App.Tests/LocalRecoveryStoreTests.cs (new)`
  - Implement slots and orphan claiming with a .lock file held with FileShare.None, writing through LocalFileStore.WriteAllBytesAtomic made internal static; remove leftover temporary and lone lock files
  - _Leverage: LocalFileStore, LocalFileStoreTests_
  - _Requirements: R1.1, R3.2, R7.2_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Implement slots and orphan claiming with a .lock file held with FileShare.None, writing through LocalFileStore.WriteAllBytesAtomic made internal static; remove leftover temporary and lone lock files | Restrictions: The folder is a constructor argument; the only other change in LocalFileStore is the visibility | _Leverage: LocalFileStore, LocalFileStoreTests | _Requirements: R1.1, R3.2, R7.2 | Success: Tests show a held slot is not claimed, a released one is, two claimers do not share a copy | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Add the autosave schedule and setting
  - Files: `src/PressToShape.App/Workspace/AutosaveSchedule.cs (new)`, `src/PressToShape.App/Workspace/AutosavePreferences.cs (new)`, `src/PressToShape.App/Settings/AppSettings.cs`
  - Pure schedule fed with timestamps: due 10 s after the last change or 30 s after the oldest unwritten one. Preference stored as raw JSON, missing means on, with a Changed event. Add AutosaveScheduleTests and AutosavePreferencesTests
  - _Leverage: LongPressTracker, AlignPreferences_
  - _Requirements: R1.1, R1.2, R6.1_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Pure schedule fed with timestamps: due 10 s after the last change or 30 s after the oldest unwritten one. Preference stored as raw JSON, missing means on, with a Changed event. Add AutosaveScheduleTests and AutosavePreferencesTests | Restrictions: No clock or timer inside the schedule | _Leverage: LongPressTracker, AlignPreferences | _Requirements: R1.1, R1.2, R6.1 | Success: Both limits and damaged stored values tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Add the autosave controller
  - Files: `src/PressToShape.App/Workspace/AutosaveController.cs (new)`, `src/PressToShape.App/Workspace/DocumentSession.cs`, `tests/PressToShape.App.Tests/AutosaveControllerTests.cs (new)`
  - Tick, FlushNow and Stop: compare snapshot and typed text between ticks, serialize and write on a pool thread, queue writes and deletes, delete when nothing is unsaved or the setting is off, report the first failure once and not during a drag. Session tells whether a given document is the saved one
  - _Leverage: TextEditResult snapshot, ManualTimeProvider, IMessageDialogs_
  - _Requirements: R1.1, R1.2, R1.7, R1.8, R2.1, R2.3, R6.2, R6.4, R7.1, R7.2_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Tick, FlushNow and Stop: compare snapshot and typed text between ticks, serialize and write on a pool thread, queue writes and deletes, delete when nothing is unsaved or the setting is off, report the first failure once and not during a drag. Session tells whether a given document is the saved one | Restrictions: No Avalonia types; a late write must not bring back a deleted copy | _Leverage: TextEditResult snapshot, ManualTimeProvider, IMessageDialogs | _Requirements: R1.1, R1.2, R1.7, R1.8, R2.1, R2.3, R6.2, R6.4, R7.1, R7.2 | Success: Tests with a fake store cover each listed rule | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Implement the overwrite question dialogs
  - Files: `src/PressToShape.App/Services/IMessageDialogs.cs`, `src/PressToShape.App/Services/AvaloniaMessageDialogs.cs`, `src/PressToShape.App/Services/OverlayMessageDialogs.cs`
  - Add the three-way question to the interface, the window and the in-layout implementation, translated in de.po
  - _Leverage: AskUnsavedChangesAsync, UnsavedChoice_
  - _Requirements: R4.4_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Add the three-way question to the interface, the window and the in-layout implementation, translated in de.po | Restrictions: Reuse MessageDialogView | _Leverage: AskUnsavedChangesAsync, UnsavedChoice | _Requirements: R4.4 | Success: Build and translation tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Add the file hash, restore and overwrite question
  - Files: `src/PressToShape.App/Workspace/DocumentSession.cs`, `src/PressToShape.App/Workspace/DocumentFileService.cs`, `tests/PressToShape.App.Tests/DocumentFileServiceTests.cs`
  - Session keeps the SHA-256 of the file as read or written and gets Restore(path). DocumentFileService gets Restore, and the first Save of a restored drawing asks Overwrite, Save As or Cancel when the file differs; a missing file is written without asking
  - _Leverage: WriteProjectAsync, SaveAsAsync_
  - _Requirements: R4.1, R4.3, R4.4, R4.5, R4.6_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Session keeps the SHA-256 of the file as read or written and gets Restore(path). DocumentFileService gets Restore, and the first Save of a restored drawing asks Overwrite, Save As or Cancel when the file differs; a missing file is written without asking | Restrictions: Normal Save behavior stays unchanged; use the IMessageDialogs question from the task before | _Leverage: WriteProjectAsync, SaveAsAsync | _Requirements: R4.1, R4.3, R4.4, R4.5, R4.6 | Success: Each answer, the unchanged and the missing file are tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Add the recovery view model
  - Files: `src/PressToShape.App/ViewModels/Editor/RecoveryViewModel.cs (new)`, `src/PressToShape.App/Services/IRecoveryDialogs.cs (new)`, `tests/PressToShape.App.Tests/RecoveryViewModelTests.cs (new)`
  - Rows newest first with name or Untitled and date and time in ILocalizer.Culture, Restore and Discard, unreadable rows with Discard only, CanClose and the chosen outcome
  - _Leverage: NewDocumentViewModel, IOrphanedCopy, RecoveryFile_
  - _Requirements: R3.3, R3.4, R3.5, R3.7, R5.1, R5.2_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Rows newest first with name or Untitled and date and time in ILocalizer.Culture, Restore and Discard, unreadable rows with Discard only, CanClose and the chosen outcome | Restrictions: Extend LocalizedViewModel, no Avalonia types | _Leverage: NewDocumentViewModel, IOrphanedCopy, RecoveryFile | _Requirements: R3.3, R3.4, R3.5, R3.7, R5.1, R5.2 | Success: Order, close rule and language change tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Add the recovery view and desktop window
  - Files: `src/PressToShape.App/Views/Editor/RecoveryView.axaml(.cs) (new)`, `src/PressToShape.App/Views/Desktop/RecoveryWindow.axaml(.cs) (new)`, `src/PressToShape.App/Services/AvaloniaRecoveryDialogs.cs (new)`
  - Show the rows; the window refuses to close unless CanClose or the system shuts down. Add texts to de.po and a headless test of the forced close
  - _Leverage: NewDocumentWindow, NewDocumentView, AvaloniaNewDocumentDialogs_
  - _Requirements: R3.3, R3.4, R3.5_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Show the rows; the window refuses to close unless CanClose or the system shuts down. Add texts to de.po and a headless test of the forced close | Restrictions: Sizes and colors from Theme.axaml, compiled bindings, touch usable | _Leverage: NewDocumentWindow, NewDocumentView, AvaloniaNewDocumentDialogs | _Requirements: R3.3, R3.4, R3.5 | Success: Headless and translation tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. Add the tablet overlay and Back handling
  - Files: `src/PressToShape.App/Services/OverlayRecoveryDialogs.cs (new, with RecoveryDialogHost)`, `src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs`, `src/PressToShape.App/Views/Tablet/TabletShellView.axaml`
  - Show the recovery view inside the layout; Back while it is open leaves at once and releases the claims
  - _Leverage: OverlayNewDocumentDialogs, NewDocumentDialogHost_
  - _Requirements: R3.1, R3.8_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Show the recovery view inside the layout; Back while it is open leaves at once and releases the claims | Restrictions: No question on that Back | _Leverage: OverlayNewDocumentDialogs, NewDocumentDialogHost | _Requirements: R3.1, R3.8 | Success: View model and headless tests cover Back | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Wire start, restore, close and tick into the shell
  - Files: `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Autosave.cs (new)`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Guard.cs`, `src/PressToShape.App/Services/FileServices.cs`
  - Create the controller, expose AutosaveTick and FlushAutosave, offer orphans in TryStartAsync (restore: write own copy, then delete the orphan; otherwise new document dialog), and stop with delete when ConfirmCloseAsync allows closing. Add EditorShellAutosaveTests
  - _Leverage: GuardAsync, TryStartAsync_
  - _Requirements: R2.2, R2.4, R3.1, R3.6, R3.7, R4.2_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Create the controller, expose AutosaveTick and FlushAutosave, offer orphans in TryStartAsync (restore: write own copy, then delete the orphan; otherwise new document dialog), and stop with delete when ConfirmCloseAsync allows closing. Add EditorShellAutosaveTests | Restrictions: Recovery null means off; a failure never blocks the start or ends the app | _Leverage: GuardAsync, TryStartAsync | _Requirements: R2.2, R2.4, R3.1, R3.6, R3.7, R4.2 | Success: Start, restore, discard and close paths tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Connect the platforms: services, timer, shutdown and background
  - Files: `src/PressToShape.App/AppLayout.cs`, `src/PressToShape.App/Views/MainWindow.axaml.cs`, `src/PressToShape.App/Views/Tablet/TabletShellView.axaml.cs`
  - Create the store under LocalApplicationData/PressToShape/recovery, run a 1 s DispatcherTimer, flush on OSShutdown and on the Android background event, and release the previous tablet slot when a new shell is built
  - _Leverage: CanvasAreaView long press timer, AppLayoutTests_
  - _Requirements: R1.3, R3.2_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Create the store under LocalApplicationData/PressToShape/recovery, run a 1 s DispatcherTimer, flush on OSShutdown and on the Android background event, and release the previous tablet slot when a new shell is built | Restrictions: Heads stay unchanged; view code only forwards | _Leverage: CanvasAreaView long press timer, AppLayoutTests | _Requirements: R1.3, R3.2 | Success: Build is warning free and layout tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Add the settings switch
  - Files: `src/PressToShape.App/ViewModels/Editor/SettingsViewModel.cs (and .Navigation.cs)`, `src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Settings.cs`
  - Autosave checkbox in General, part of HasChanges, Apply and Restore defaults, applied to the shell preference; translate and test
  - _Leverage: SettingsViewModel, AutosavePreferences_
  - _Requirements: R6.1, R6.2, R6.3, R6.4_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Autosave checkbox in General, part of HasChanges, Apply and Restore defaults, applied to the shell preference; translate and test | Restrictions: Follow the other switches | _Leverage: SettingsViewModel, AutosavePreferences | _Requirements: R6.1, R6.2, R6.3, R6.4 | Success: Settings tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [-] 14. Docs, code index and desktop check (done except the log-out check, which needs the owner)
  - Files: `docs/feature-gap.md`, `docs/index/ (generated)`
  - Update the autosave row, regenerate the index, run build, test and format check, then check on the desktop: kill and restart, two instances, log out, write failure
  - _Leverage: .claude/rules/code-index.md, memory notes on manual runs_
  - _Requirements: all_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Update the autosave row, regenerate the index, run build, test and format check, then check on the desktop: kill and restart, two instances, log out, write failure | Restrictions: Do not commit unless asked; report what was not checked; if log out is not reported to the window, tell the owner | _Leverage: .claude/rules/code-index.md, memory notes on manual runs | _Requirements: all | Success: Clean build, tests and format; check results reported | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [ ] 15. Tablet check (deferred until the device is available)
  - Files: `.spec-workflow/specs/autosave-recovery/device-report.md (new)`
  - Check over adb: background then kill, restart and restore, the dialog by touch, Back, a restored picked file, then write the report
  - _Leverage: .spec-workflow/specs/settings-window/device-report.md, memory note on tablet testing_
  - _Requirements: R1.3, R3.8, R4.6_
  - _Prompt: Implement the task for spec autosave-recovery, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Check over adb: background then kill, restart and restore, the dialog by touch, Back, a restored picked file, then write the report | Restrictions: Leave open while the tablet is not available; real device only | _Leverage: .spec-workflow/specs/settings-window/device-report.md, memory note on tablet testing | _Requirements: R1.3, R3.8, R4.6 | Success: Report written, problems fixed or listed | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
