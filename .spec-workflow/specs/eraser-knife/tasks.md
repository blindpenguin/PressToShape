# Tasks Document: Eraser, knife and scissors

- [x] 1. Cut tool, result and gradient rebase
  - Files: src/PressToShape.Core/Cutting/CutTool.cs, CutResult.cs, GradientRebase.cs
  - Erase, slice and break tools; result with piece ids, skipped types, failure; gradients moved to an unrotated new box, with tests
  - _Leverage: GradientGeometry, PathShape.WithRotationApplied_
  - _Requirements: R6.4_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Add the types and the gradient rebase, see design.md and requirements R6.4 | Restrictions: No Avalonia; no model changes | Success: Tests show linear and radial colors unchanged at sample points. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 2. Area cut: parts and eraser
  - Files: src/PressToShape.Core/Cutting/AreaCut.cs, tests/PressToShape.Core.Tests/AreaCutTests.cs
  - Group sub-paths into parts, trail area, difference, rings to pieces, slivers, widths
  - _Leverage: BooleanEngine, StrokeOutliner.Pieces, WidthTransfer_
  - _Requirements: R3.1, R3.3, R6.2, R6.3, R6.5_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Implement the eraser on filled paths, see design.md and requirements R3.1, R3.3, R6.2, R6.3, R6.5 | Restrictions: Untouched parts keep their exact nodes | Success: Holes, compound paths, taps, full cover and slivers are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 3. Area cut: knife and open filled paths
  - Files: src/PressToShape.Core/Cutting/AreaCut.Knife.cs, AreaCut.Open.cs, AreaCutKnifeTests.cs
  - Trim the line to outside-to-outside stretches, 0.01 strip; reopen along the old closing side
  - _Leverage: AreaCut from task 2_
  - _Requirements: R4.3, R4.4, R6.3_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Implement the knife and the open filled path rule, see design.md and requirements R4.3, R4.4, R6.3 | Restrictions: A line that does not cross changes nothing | Success: Partial cuts, rings and open filled paths are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 4. Line cut
  - Files: src/PressToShape.Core/Cutting/LineCut.cs, src/PressToShape.Core/Shapes/WidthRemap.cs, LineCutTests.cs
  - Eraser, knife and break on center lines; closed lines; exact widths (Slice)
  - _Leverage: Bezier.Split, ArcLengths, WidthRemap_
  - _Requirements: R3.2, R4.5, R5.2, R5.3, R6.5_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Implement line splitting, see design.md and requirements R3.2, R4.5, R5.2, R5.3, R6.5 | Restrictions: Split curves exactly; drop lines under 1 unit | Success: Open, closed, multiple crossings, ends and widths are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 5. Cut operations on the document
  - Files: src/PressToShape.Core/Cutting/CutOperations.cs, CutOperationsTests.cs
  - Selection or all, containers, hidden, locked, masks, skipped types, naming, limits, empty containers
  - _Leverage: ShapeTree, ShapeConversion.ToPath, AreaCut, LineCut_
  - _Requirements: R2.1-R2.5, R2.7, R3.3, R5.1, R5.4, R6.1, R6.2, R6.6_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Apply a cut tool to a document, see design.md and requirements R2.1-R2.5, R2.7, R3.3, R5.1, R5.4, R6.1, R6.2, R6.6 | Restrictions: Unreached shapes stay the same instance; a failure changes nothing | Success: Each rule of R2 and R6 has a test. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 6. Mirrors
  - Files: src/PressToShape.Core/Cutting/MirrorFold.cs, CutOperations.cs, MirrorCutTests.cs
  - Fold the tool into the source side, with and without joined halves
  - _Leverage: MirrorAxis, MirrorSettings_
  - _Requirements: R2.4, R2.6_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Cut mirror sources through their reflections, see design.md and requirements R2.4, R2.6 | Restrictions: Hidden halves stay untouched | Success: Dragging over a copy cuts the source at the reflected place, for one and two axes. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 7. Tools, shortcuts and menu
  - Files: src/PressToShape.App/Workspace/Tool.cs, ToolDefinitions.cs, ToolMenuGroups.cs
  - Eraser, Knife, Scissors with E, K, C, group Cut, history step types and names, translations, docs/manual/shortcuts.md
  - _Leverage: ToolDefinitions, HistoryStepNames, de.po_
  - _Requirements: R1_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Register the three tools, see design.md and requirements R1 | Restrictions: Texts translated; sketch layers unchanged | Success: Shortcut, menu and translation tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 8. Cut preferences
  - Files: src/PressToShape.App/Workspace/CutPreferences.cs, Settings/AppSettings.cs, CutPreferencesTests.cs
  - Eraser size 1-200 default 30, knife straight; untrusted values
  - _Leverage: SketchPreferences, BrushPreferences_
  - _Requirements: R3.5, R4.2_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the settings, see design.md and requirements R3.5, R4.2 | Restrictions: Follow the existing preference pattern | Success: Defaults, clamping and persistence are tested. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 9. Canvas interaction
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.Cut.cs, CanvasInteraction.cs, EditorState.Cut.cs
  - Trail, commit on release, scissors click, Shift and Straight, background run, selection, one step, cancel, message event; tests
  - _Leverage: CanvasInteraction.Brush, NodeHits, CutOperations_
  - _Requirements: R2, R3.1, R4, R5, R6.7, R6.8_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Connect the tools to the pointer, see design.md and requirements R2, R3.1, R4, R5, R6.7, R6.8 | Restrictions: No document change before release | Success: App tests cover one undo step, selection, cancel and messages. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 10. Canvas view: trail, ring and keys
  - Files: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Cut.cs, Views/Editor/CanvasAreaView.axaml, Styles/Theme.axaml
  - Trail and size ring, cursors, [ and ], message dialog
  - _Leverage: CanvasAreaViewModel.Brush, EditorShellViewModel messages_
  - _Requirements: R3.4, R3.5, R4.1, R2.7_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Show the trail and ring, see design.md and requirements R3.4, R3.5, R4.1, R2.7 | Restrictions: Colors only in Theme.axaml | Success: Trail and ring visible in light and dark. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 11. Tool settings on desktop and tablet
  - Files: src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Cut.cs, Views/Editor/PropertiesView.axaml, Views/Tablet/SettingsBarView.axaml (with SettingsBarViewModel)
  - Eraser size in both; Straight on the tablet
  - _Leverage: PropertiesViewModel.Sketch, SettingsBarViewModel_
  - _Requirements: R3.5, R4.2_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the settings views, see design.md and requirements R3.5, R4.2 | Restrictions: Sizes and colors from the theme | Success: View model tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 12. Stylus eraser end
  - Files: src/PressToShape.App/Views/Editor/CanvasAreaView.axaml.cs, Workspace/CanvasInteraction.cs, SketchInteraction.cs
  - Pass IsEraser; erase with the layer's eraser without changing the tool; ring on hover; tests
  - _Leverage: PointerPointProperties.IsEraser_
  - _Requirements: R7_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Support the eraser end, see design.md and requirements R7 | Restrictions: ActiveTool does not change | Success: Tests for vector and sketch layers pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 13. Manual and screenshots
  - Files: docs/manual/, docs/feature-gap.md
  - Page section on cutting, limitations, screenshots, feature gap rows
  - _Leverage: tools/PressToShape.Screenshots_
  - _Requirements: R1-R7_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Document the tools, see design.md and requirements R1-R7 | Restrictions: Describe only what works | Success: Screenshots render, manual tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 14. Index, checks and device test
  - Files: docs/index/, .spec-workflow/specs/eraser-knife/device-report.md
  - Code index, all tests, format check, Android Release build, tablet check of the three tools
  - _Leverage: Earlier device reports_
  - _Requirements: R1-R6_
  - _Prompt: Implement the task for spec eraser-knife, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Verify and report, see design.md and requirements R1-R6 | Restrictions: Real tablet only; leave the owner's drawings alone | Success: The report says what was and was not checked. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._
