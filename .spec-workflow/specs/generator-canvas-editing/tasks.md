# Tasks Document

- [x] 1. Looks in Core
  - Files: `src/PressToShape.Core/Generators/GeneratorLooks.cs (new)`, `src/PressToShape.Core/Generators/GeneratorLookType.cs (new)`, `tests/PressToShape.Core.Tests/Generators/GeneratorLooksTests.cs (new)`
  - Public pure functions Apply, IsActive, Remove and Reset on GeneratorSettings with the values of R7.1 and the Jumble rules of the design. Looks stack; Fade out, Shrink and Twist keep randomness; scatter gets no jitter.
  - _Leverage: src/PressToShape.Core/Generators/GeneratorSettings.cs, Variation.cs_
  - _Requirements: R7.1-R7.5_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer of pure C# domain logic | Task: Public pure functions Apply, IsActive, Remove and Reset on GeneratorSettings with the values of R7.1 and the Jumble rules of the design. Looks stack; Fade out, Shrink and Twist keep randomness; scatter gets no jitter. | Restrictions: No new settings, no file format change | _Leverage: src/PressToShape.Core/Generators/GeneratorSettings.cs, Variation.cs | _Requirements: R7.1-R7.5 | Success: Tests cover apply, active, remove, stacking, reset and scatter for every look. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 2. First and last copy
  - Files: `src/PressToShape.Core/Generators/GeneratorCopies.cs`, `src/PressToShape.Core/Generators/GeneratorLayout.cs`, `tests/PressToShape.Core.Tests/Generators/GeneratorEndCopyTests.cs (new)`
  - GeneratorCopies.Result reports the index and progress of the first and last copy: by copy number, or innermost and outermost with Progress by distance. One copy has only a first.
  - _Leverage: src/PressToShape.Core/Generators/GeneratorLayout.cs (progress, farthest)_
  - _Requirements: R5.1, R5.6_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: GeneratorCopies.Result reports the index and progress of the first and last copy: by copy number, or innermost and outermost with Progress by distance. One copy has only a first. | Restrictions: Placements and drawing stay unchanged | _Leverage: src/PressToShape.Core/Generators/GeneratorLayout.cs (progress, farthest) | _Requirements: R5.1, R5.6 | Success: Tests cover both progressions, one copy, hidden sources and the copy limit. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 3. Grid handles
  - Files: `src/PressToShape.App/Workspace/GeneratorHandles.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Generator.cs`, `tests/PressToShape.App.Tests/GeneratorHandlesTests.cs`
  - Replace GridSpacing and GridCount by Columns, Rows, SpacingX and SpacingY: count handles outside the box edges, spacing pills, hit on any gap between copies, first copy stays in place, ValueOf for the label.
  - _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs (Anchored, ToLocal)_
  - _Requirements: R2.1-R2.3, R1.4_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer of canvas geometry | Task: Replace GridSpacing and GridCount by Columns, Rows, SpacingX and SpacingY: count handles outside the box edges, spacing pills, hit on any gap between copies, first copy stays in place, ValueOf for the label. | Restrictions: Pure functions; keep circle and scatter working | _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs (Anchored, ToLocal) | _Requirements: R2.1-R2.3, R1.4 | Success: Tests cover positions, hits, drags, overlap, mirrored and turned generators. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 4. Circle handles
  - Files: `src/PressToShape.App/Workspace/GeneratorHandles.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Generator.cs`, `tests/PressToShape.App.Tests/GeneratorHandlesTests.cs`
  - Ring, SpiralRadius, ArcStart, ArcEnd and CircleCount as in the design, replacing StartRadius and EndRadius.
  - _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs (Polar)_
  - _Requirements: R3.1-R3.4_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer of canvas geometry | Task: Ring, SpiralRadius, ArcStart, ArcEnd and CircleCount as in the design, replacing StartRadius and EndRadius. | Restrictions: Radii never below 0; sweep at most one full turn | _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs (Polar) | _Requirements: R3.1-R3.4 | Success: Tests cover ring on circle and spiral, arc ends, count, negative sweep and mirrored generators. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 5. Scatter handles
  - Files: `src/PressToShape.App/Workspace/GeneratorHandles.cs`, `tests/PressToShape.App.Tests/GeneratorHandlesTests.cs`, `tests/PressToShape.App.Tests/GeneratorDragTests.cs`
  - AreaWidth, AreaHeight and ScatterCount (one copy per 4 screen pixels), replacing AreaSize.
  - _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs_
  - _Requirements: R4.1, R4.2, R1.4_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer of canvas geometry | Task: AreaWidth, AreaHeight and ScatterCount (one copy per 4 screen pixels), replacing AreaSize. | Restrictions: Pure functions | _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs | _Requirements: R4.1, R4.2, R1.4 | Success: Tests cover positions and drags; a drag records one step and Escape cancels it. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 6. Draw the layout handles
  - Files: `src/PressToShape.App/Workspace/SelectionOverlay.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs`, `tests/PressToShape.App.Tests/GeneratorOverlayTests.cs (new)`
  - The overlay carries handle type, position and direction plus ring and area outlines; each type gets its own shape. Pills and arc handles hide when the generator is small on screen; nothing shows for locked or hidden generators or other tools.
  - _Leverage: src/PressToShape.App/Workspace/RadiusHandles.cs (IsShown), src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs_
  - _Requirements: R1.1, R1.3, R1.5_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia custom drawing developer | Task: The overlay carries handle type, position and direction plus ring and area outlines; each type gets its own shape. Pills and arc handles hide when the generator is small on screen; nothing shows for locked or hidden generators or other tools. | Restrictions: Colors and sizes only from Theme.axaml (add them there if needed) | _Leverage: src/PressToShape.App/Workspace/RadiusHandles.cs (IsShown), src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs | _Requirements: R1.1, R1.3, R1.5 | Success: Tests cover the overlay content and the hiding rules; a headless render does not fail. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7. Handle names, values and cursors
  - Files: `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs`, `src/PressToShape.App/Translations/de.po`
  - Hover shows the translated handle name, a drag shows the value in the localizer culture, and the cursor shows the drag direction.
  - _Leverage: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs (CursorForHandle), smart guide label drawing in src/PressToShape.App/Controls/DocumentCanvasControl.cs_
  - _Requirements: R1.2, R1.3_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Hover shows the translated handle name, a drag shows the value in the localizer culture, and the cursor shows the drag direction. | Restrictions: All texts translated; add tests to a new GeneratorLabelTests.cs | _Leverage: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs (CursorForHandle), smart guide label drawing in src/PressToShape.App/Controls/DocumentCanvasControl.cs | _Requirements: R1.2, R1.3 | Success: Tests cover hover, drag, cursor and language change. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7.1. Count stepper logic and view model
  - Files: `src/PressToShape.App/Workspace/CountSteppers.cs (new)`, `src/PressToShape.App/ViewModels/Editor/CountStepperViewModel.cs (new)`, `tests/PressToShape.App.Tests/CountStepperTests.cs (new)`
  - Which steppers a generator has, their value, screen place from its box, limits of each arrow; press with Shift, repeat (by 5 after 15 repeats), release and cancel through GeneratorEditor Preview and Commit; grid changes keep the first copy.
  - _Leverage: src/PressToShape.App/Workspace/GeneratorEditor.cs (Preview, Commit), src/PressToShape.App/Workspace/GeneratorHandles.cs (Anchored)_
  - _Requirements: R9.1-R9.7, R2.1_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and MVVM developer | Task: Which steppers a generator has, their value, screen place from its box, limits of each arrow; press with Shift, repeat (by 5 after 15 repeats), release and cancel through GeneratorEditor Preview and Commit; grid changes keep the first copy. | Restrictions: No Avalonia types in the logic; upright for rotated generators | _Leverage: src/PressToShape.App/Workspace/GeneratorEditor.cs (Preview, Commit), src/PressToShape.App/Workspace/GeneratorHandles.cs (Anchored) | _Requirements: R9.1-R9.7, R2.1 | Success: Tests cover every layout, rows up adds, limits, Shift, repeat speed, one undo step, cancel. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7.2. Count stepper view on the canvas
  - Files: `src/PressToShape.App/Views/Editor/CountStepperView.axaml (new, with code-behind)`, `src/PressToShape.App/Views/Editor/CanvasAreaView.axaml`, `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Generator.cs`
  - Buttons with tooltips and accessible names placed on the canvas; not focusable; hold repeats; Escape cancels; shown only with Select and one editable generator; touch-sized on the tablet; texts into de.po.
  - _Leverage: TextEditorControl hosting in CanvasAreaView.axaml_
  - _Requirements: R9.3, R9.4, R9.6, R9.8, R1.5_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view developer | Task: Buttons with tooltips and accessible names placed on the canvas; not focusable; hold repeats; Escape cancels; shown only with Select and one editable generator; touch-sized on the tablet; texts into de.po. | Restrictions: Colors and sizes from Theme.axaml; add CountStepperViewTests.cs | _Leverage: TextEditorControl hosting in CanvasAreaView.axaml | _Requirements: R9.3, R9.4, R9.6, R9.8, R1.5 | Success: Headless tests: a click changes the count, keeps the selection, one undo step. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7.3. Remove the drag knobs
  - Files: `src/PressToShape.App/Workspace/GeneratorHandles.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs`, `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Generator.cs`
  - Remove the handle types Columns, Rows, CircleCount and ScatterCount with their drawing, cursors, hints, translations and tests.
  - _Leverage: Tasks 7.1 and 7.2_
  - _Requirements: R9, R1.1_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Remove the handle types Columns, Rows, CircleCount and ScatterCount with their drawing, cursors, hints, translations and tests. | Restrictions: Spacing, ring, arc, spiral and area handles unchanged | _Leverage: Tasks 7.1 and 7.2 | _Requirements: R9, R1.1 | Success: No count handle remains; all tests pass; no unused translation. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7.4. Arc track with end knobs
  - Files: `src/PressToShape.App/Workspace/GeneratorHandles.cs`, `src/PressToShape.App/Workspace/SelectionOverlay.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs`
  - Replace the arc triangles by a solid track just inside the copies with a round knob on each end (start filled, end hollow), following a spiral; knobs that would overlap move apart; hidden when the radius left is under 24 px. The stop where the ends meet is already in. Tests in GeneratorHandlesTests and GeneratorOverlayTests.
  - _Leverage: GeneratorHandles.Positions, Outline; DrawGeneratorHandles_
  - _Requirements: R3.3_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia C# developer | Task: Replace the arc triangles by a solid track just inside the copies with a round knob on each end (start filled, end hollow), following a spiral; knobs that would overlap move apart; hidden when the radius left is under 24 px. The stop where the ends meet is already in. | Restrictions: Other handles unchanged; colors and sizes from the theme | _Leverage: GeneratorHandles, SelectionOverlay | _Requirements: R3.3 | Success: knobs lie on the track, both can be grabbed at a full circle, tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 8. Copy markers
  - Files: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs (new)`, `src/PressToShape.App/Workspace/EditorState.cs`, `tests/PressToShape.App.Tests/GeneratorCopyMarkerTests.cs (new)`
  - Marker positions (side by side when on one spot) and EditorState.EditedCopy, reset on change of selection, tool or layout.
  - _Leverage: GeneratorCopies.Result from task 2_
  - _Requirements: R5.1, R5.2, R5.6_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Marker positions (side by side when on one spot) and EditorState.EditedCopy, reset on change of selection, tool or layout. | Restrictions: No drag math yet | _Leverage: GeneratorCopies.Result from task 2 | _Requirements: R5.1, R5.2, R5.6 | Success: Tests cover positions, hits, small size, hidden sources and every reset. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 9. Copy handle drags
  - Files: `src/PressToShape.App/Workspace/GeneratorCopyHandles.cs`, `tests/PressToShape.App.Tests/GeneratorCopyHandlesTests.cs (new)`
  - Size, rotation, opacity, width and height handles and their drag math, with randomness and distance progression as in the design. No width or height for text or a group with a rotated shape.
  - _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs (ToLocal)_
  - _Requirements: R5.2-R5.5_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer of canvas geometry | Task: Size, rotation, opacity, width and height handles and their drag math, with randomness and distance progression as in the design. No width or height for text or a group with a rotated shape. | Restrictions: Change only Start or End of one property; values clamped | _Leverage: src/PressToShape.App/Workspace/GeneratorHandles.cs (ToLocal) | _Requirements: R5.2-R5.5 | Success: Tests cover each handle, randomness, mirrored, turn with circle, distance progression and text. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 10. Copy handles on the canvas
  - Files: `src/PressToShape.App/Workspace/CanvasInteraction.Generator.cs`, `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs`, `tests/PressToShape.App.Tests/GeneratorCopyDragTests.cs (new)`
  - A click on a marker opens the handles, a drag on a marker moves the generator, a click elsewhere or Escape closes them; drags preview and record one step.
  - _Leverage: src/PressToShape.App/Workspace/CanvasInteraction.Generator.cs_
  - _Requirements: R5.2, R5.3, R1.4_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Canvas interaction developer | Task: A click on a marker opens the handles, a drag on a marker moves the generator, a click elsewhere or Escape closes them; drags preview and record one step. | Restrictions: Escape order: drag first, then close handles, then selection | _Leverage: src/PressToShape.App/Workspace/CanvasInteraction.Generator.cs | _Requirements: R5.2, R5.3, R1.4 | Success: Tests cover open, close, move, each drag, Escape and undo. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 11. Draw markers and copy handles
  - Files: `src/PressToShape.App/Workspace/SelectionOverlay.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs`, `src/PressToShape.App/Translations/de.po`
  - Draw markers, the copy handles and the opacity slider, with names and values as in task 7.
  - _Leverage: Task 6 and 7 drawing and labels_
  - _Requirements: R5.1, R5.2, R1.1-R1.3_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia custom drawing developer | Task: Draw markers, the copy handles and the opacity slider, with names and values as in task 7. | Restrictions: Theme.axaml for colors and sizes; add tests to GeneratorOverlayTests.cs | _Leverage: Task 6 and 7 drawing and labels | _Requirements: R5.1, R5.2, R1.1-R1.3 | Success: Tests cover the overlay with and without an edited copy. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 11.1. Radius handle and spiral knob of the circle
  - Files: src/PressToShape.App/Workspace/GeneratorHandles.cs, src/PressToShape.App/Workspace/SelectionOverlay.cs, src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs
  - A point handle for Ring (double arrow) in the gap nearest the bottom left; the spiral knob on the ring after the last copy, drawn as a small spiral, snapping to the start radius; a faint ring at the start radius while the radii differ. Tests in GeneratorHandlesTests and GeneratorOverlayTests.
  - _Leverage: GeneratorHandles.Positions, Drag and Outline
  - _Requirements: 3.1, 3.2
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia C# developer | Task: Add the radius point handle and move and redraw the spiral knob as in the design, with the snap and the faint ring. | Restrictions: Drag math stays pure in Workspace; no colors or sizes outside Theme.axaml. | _Leverage: GeneratorHandles | _Requirements: 3.1, 3.2 | Success: Handles never share a gap, the knob snaps back to a circle, tests pass. Set the task to [-] before starting, log it with log-implementation and set it to [x] after._

- [x] 12. Bar preference and placement
  - Files: `src/PressToShape.App/Workspace/GeneratorBarPreferences.cs (new)`, `src/PressToShape.App/Workspace/GeneratorBarPlacement.cs (new)`, `tests/PressToShape.App.Tests/GeneratorBarPlacementTests.cs (new)`
  - ShowGeneratorBar setting (add to AppSettings.cs, default on) and the pure position: below (under the count stepper), else above, else bottom edge, always inside the canvas and clear of the steppers.
  - _Leverage: src/PressToShape.App/Workspace/PanelPreferences.cs_
  - _Requirements: R6.2, R6.4_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: ShowGeneratorBar setting (add to AppSettings.cs, default on) and the pure position: below (under the count stepper), else above, else bottom edge, always inside the canvas and clear of the steppers. | Restrictions: Keep unknown settings; also add GeneratorBarPreferencesTests.cs | _Leverage: src/PressToShape.App/Workspace/PanelPreferences.cs | _Requirements: R6.2, R6.4 | Success: Tests cover damaged values, save and reload and every placement case. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 13. Bar view model
  - Files: `src/PressToShape.App/ViewModels/Editor/GeneratorBarViewModel.cs (new)`, `tests/PressToShape.App.Tests/GeneratorBarViewModelTests.cs (new)`, `src/PressToShape.App/Translations/de.po`
  - Layout, looks with active state, Reset, Use palette (disabled when empty), Clear and Shuffle, each one history step.
  - _Leverage: src/PressToShape.App/Workspace/GeneratorEditor.cs, src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs, GeneratorLooks_
  - _Requirements: R6.1, R6.5, R7.3, R7.6, R8.3_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: CommunityToolkit.Mvvm developer | Task: Layout, looks with active state, Reset, Use palette (disabled when empty), Clear and Shuffle, each one history step. | Restrictions: Change only through GeneratorEditor; extend LocalizedViewModel | _Leverage: src/PressToShape.App/Workspace/GeneratorEditor.cs, src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs, GeneratorLooks | _Requirements: R6.1, R6.5, R7.3, R7.6, R8.3 | Success: Tests cover every command, states and refresh after undo. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 14. Bar view on the canvas
  - Files: `src/PressToShape.App/Views/Editor/GeneratorBarView.axaml (new, with code-behind)`, `src/PressToShape.App/Views/Editor/CanvasAreaView.axaml`, `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs`
  - Icon buttons with tooltips and accessible names, placed by GeneratorBarPlacement; hidden during drags, pan, two-finger gestures, open copy handles, other tools and when off. Touch targets on the tablet.
  - _Leverage: GeneratorBarPreferences, RingMenuControl hosting in CanvasAreaView.axaml_
  - _Requirements: R6.1-R6.3, R1.5_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia view developer | Task: Icon buttons with tooltips and accessible names, placed by GeneratorBarPlacement; hidden during drags, pan, two-finger gestures, open copy handles, other tools and when off. Touch targets on the tablet. | Restrictions: No text fields; colors and sizes from Theme.axaml; headless tests in GeneratorBarViewTests.cs; new texts into de.po | _Leverage: GeneratorBarPreferences, RingMenuControl hosting in CanvasAreaView.axaml | _Requirements: R6.1-R6.3, R1.5 | Success: Headless tests cover place, visibility and a button click in both layouts. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 15. Generator Bar menu item
  - Files: `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs`, `src/PressToShape.App/ViewModels/Tablet/OverflowMenuViewModel.cs`, `src/PressToShape.App/Translations/de.po`
  - Checkable "Generator _Bar" in the desktop View menu and the tablet overflow, bound to the preference.
  - _Leverage: MenuItemViewModel.Toggle, the Properties item in MenuBarViewModel.cs_
  - _Requirements: R6.4_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Checkable "Generator _Bar" in the desktop View menu and the tablet overflow, bound to the preference. | Restrictions: Unique mnemonics; wire the shared preference in the shell view models | _Leverage: MenuItemViewModel.Toggle, the Properties item in MenuBarViewModel.cs | _Requirements: R6.4 | Success: Menu tests cover check state and toggle in both layouts. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 16. Simpler generator panel
  - Files: `src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs`, `src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml`, `src/PressToShape.App/Translations/de.po`
  - Collapsed Advanced section with the random amounts, random position, random mirroring, Blend by and Source order; the Sources section goes; rename labels as in the design table.
  - _Leverage: CollapsibleSection, GeneratorVariationViewModel_
  - _Requirements: R8.1-R8.3, R7.5_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Collapsed Advanced section with the random amounts, random position, random mirroring, Blend by and Source order; the Sources section goes; rename labels as in the design table. | Restrictions: Every setting stays reachable; adjust GeneratorPanelViewModelTests.cs | _Leverage: CollapsibleSection, GeneratorVariationViewModel | _Requirements: R8.1-R8.3, R7.5 | Success: Tests cover the collapsed default, labels and translations. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 17. Benchmark, index and manual check
  - Files: `tests/PressToShape.Core.Tests/GeneratorBenchmarks.cs`, `docs/index/ (regenerated)`
  - Add a benchmark for a handle drag with 500 copies, regenerate the code index, run all tests and the format check, and try the handles and bar in the desktop app.
  - _Leverage: GeneratorBenchmarks.cs, tools/PressToShape.CodeIndex_
  - _Requirements: All, Performance_
  - _Prompt: Implement the task for spec generator-canvas-editing, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Test engineer | Task: Add a benchmark for a handle drag with 500 copies, regenerate the code index, run all tests and the format check, and try the handles and bar in the desktop app. | Restrictions: No emulator; report anything not checked by hand | _Leverage: GeneratorBenchmarks.cs, tools/PressToShape.CodeIndex | _Requirements: All, Performance | Success: All green, benchmark within 33 ms, tablet check listed as open for the owner. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._
