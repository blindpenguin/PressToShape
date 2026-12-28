# Tasks Document: Modifier buttons on the tablet

- [x] 1. Modifier state
  - Files: src/PressToShape.App/Workspace/ModifierState.cs, ModifierType.cs, tests/PressToShape.App.Tests/ModifierStateTests.cs
  - Hold, tap to lock within 400 ms, unlock after an action, clear; one instance in EditorState
  - _Leverage: TimeProvider as in LocalDrawingLibrary_
  - _Requirements: R2_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement ModifierState as in design.md, see design.md and requirements R2 | Restrictions: No UI code; no real time in tests | Success: All R2 cases tested with a fake TimeProvider. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 2. Buttons view model
  - Files: src/PressToShape.App/ViewModels/Tablet/ModifierButtonsViewModel.cs, TabletShellViewModel.cs, ModifierButtonsViewModelTests.cs
  - Visibility with pen only, press, release, cancel, clear when hidden or the drawing closes
  - _Leverage: LocalizedViewModel, EditorState.Pen_
  - _Requirements: R1.1, R1.2, R1.4, R2.7_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Implement the view model of the two buttons, see design.md and requirements R1.1, R1.2, R1.4, R2.7 | Restrictions: No Avalonia types in the view model | Success: Visibility and state are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 3. Buttons view
  - Files: src/PressToShape.App/Views/Tablet/ModifierButtonsView.axaml(.cs), TabletShellView.axaml(.cs), Translations/de.po
  - Two round buttons at the bottom left, pointer press, release and capture lost, cleared on deactivate; headless test
  - _Leverage: floating button styles, Theme.axaml_
  - _Requirements: R1, R2_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Add the view and place it as in design.md, see design.md and requirements R1, R2 | Restrictions: Colors and sizes only in Theme.axaml; not focusable | Success: Headless test presses and releases the buttons; they cover no other control. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 4. Canvas uses the modifiers
  - Files: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs, CanvasAreaViewModel.Brush.cs, ModifierCanvasTests.cs
  - Combine with the keyboard flags, not for fingers; end of an action; re-shape a drag when a button changes
  - _Leverage: PointerPressed/Moved/Released_
  - _Requirements: R2.3, R2.5, R3_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Feed ModifierState into the canvas as in design.md, see design.md and requirements R2.3, R2.5, R3 | Restrictions: Tools must not know the source of shift and alt | Success: Lock, mid-drag change, finger tap and pan are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 5. Device check: finger and pen together
  - Files: .spec-workflow/specs/tablet-modifiers/device-report.md
  - Build for Android and check on the tablet that a button held by a finger works while the pen draws
  - _Leverage: adb, Release build_
  - _Requirements: R1.5, R1.6_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Check multi-touch on the real tablet; needs a finger on the screen, so the owner helps if adb cannot do it, see design.md and requirements R1.5, R1.6 | Restrictions: Never use an emulator | Success: Result is written down; stop and ask if it does not work. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 6. Keep a cut-off hold for the stroke
  - Files: src/PressToShape.App/Workspace/ModifierState.cs, ViewModels/Editor/CanvasAreaViewModel.cs, ModifierStateTests.cs
  - A hold that ended at most 100 ms before a pen press counts until that action ends; then a tablet check
  - _Leverage: ModifierState, TimeProvider_
  - _Requirements: R2.8_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add ActionStarted to ModifierState and call it on a pen press, see design.md and requirements R2.8 | Restrictions: A tap still locks for one action only; no real time in tests | Success: 100 ms and 101 ms are tested, the owner can hold Shift and draw a square on the tablet. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 7. Straight line geometry
  - Files: src/PressToShape.Core/Geometry/StraightLine.cs, tests/PressToShape.Core.Tests/StraightLineTests.cs
  - Snap within 3 degrees of 45 degree steps keeping the length; evenly spaced points
  - _Leverage: PointMath_
  - _Requirements: R4.1, R4.2_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Implement StraightLine, see design.md and requirements R4.1, R4.2 | Restrictions: No Avalonia | Success: 2.9 and 3.1 degrees and all directions are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 8. Straight brush
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs, CanvasInteraction.cs, StraightStrokeTests.cs
  - Even width, tapered ends, back to freehand, also when carrying on a line
  - _Leverage: BrushPreview, BrushStrokes.Line_
  - _Requirements: R4.1-R4.5_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the straight mode to the Brush, see design.md and requirements R4.1-R4.5 | Restrictions: Freehand samples stay recorded | Success: Preview, result, release of Shift and extension are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 9. Straight pencil and sketch eraser
  - Files: src/PressToShape.App/Workspace/SketchInteraction.cs, CanvasInteraction.Sketch.cs, StraightStrokeTests.cs
  - Repaint the line from the layer's raster; pencil takes the current pressure
  - _Leverage: SketchSession, SketchStroke_
  - _Requirements: R4.1-R4.3, R4.5, R4.6_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the straight mode to sketch strokes, see design.md and requirements R4.1-R4.3, R4.5, R4.6 | Restrictions: Sessions and strokes are disposed | Success: Pixels of straight and restored freehand strokes are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 10. Straight eraser and knife
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.Cut.cs, CutInteractionTests.cs
  - Start and end with snapping while Shift is on
  - _Leverage: CutPoints, CutTool.Slice_
  - _Requirements: R4.1-R4.3, R4.5, R4.6_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Make eraser and knife straight with shift, see design.md and requirements R4.1-R4.3, R4.5, R4.6 | Restrictions: Scissors unchanged | Success: Trail and cut are tested for both tools. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 11. Remove the Straight switch: view models
  - Files: src/PressToShape.App/Workspace/CutPreferences.cs, Settings/AppSettings.cs, ViewModels (PropertiesViewModel.Cut, SettingsBarViewModel)
  - Remove the setting and the knife's bar content, with their tests
  - _Requirements: R5_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Remove the knife's Straight setting, see design.md and requirements R5 | Restrictions: Old settings files still load | Success: Nothing refers to the setting; tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 12. Remove the Straight switch: views and texts
  - Files: src/PressToShape.App/Views/Editor/PropertiesView.axaml, Views/Tablet/SettingsBarView.axaml, Translations/de.po
  - Remove the switch and its text
  - _Requirements: R5_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia UI developer | Task: Remove the switch from both layouts, see design.md and requirements R5 | Restrictions: Keep texts still used elsewhere | Success: Translation tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 13. Manual
  - Files: docs/manual/drawing.md, shortcuts.md, docs/feature-gap.md
  - Describe the buttons and straight strokes, mark the gap as done, render screenshots again
  - _Leverage: tools/PressToShape.Screenshots_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Update the manual, see design.md and requirements R4 | Restrictions: Describe only what works | Success: Manual tests pass; screenshots rendered. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 14. Final checks
  - Files: docs/index/, .spec-workflow/specs/tablet-modifiers/device-report.md
  - Code index, all tests, format check, Android Release build, tablet check of hold, lock, the five straight tools and a resting palm
  - _Requirements: All_
  - _Prompt: Implement the task for spec tablet-modifiers, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Run all checks and the device check, see design.md and requirements All | Restrictions: Never use an emulator; do not commit unless asked | Success: All checks pass and the report says what was and was not checked. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._
