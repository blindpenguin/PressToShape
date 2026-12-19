# Tasks Document

- [x] 1. Add the generator settings and random function
  - Files: `src/PressToShape.Core/Generators/GeneratorSettings.cs`, `src/PressToShape.Core/Generators/GeneratorRandom.cs`, `tests/PressToShape.Core.Tests/GeneratorSettingsTests.cs`
  - Validated immutable settings record with its enums and Variation as in the design data models, and the SplitMix64 hash of seed, copy index and channel
  - _Leverage: Appearance, Guard_
  - _Requirements: R3.1-R3.5, R4.1-R4.6, R5.1-R5.3_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Validated immutable settings record with its enums and Variation as in the design data models, and the SplitMix64 hash of seed, copy index and channel | Restrictions: Core only; no System.Random | _Leverage: Appearance, Guard | _Requirements: R3.1-R3.5, R4.1-R4.6, R5.1-R5.3 | Success: Ranges and defaults tested; fixed expected random values | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Add placements for the three layouts
  - Files: `src/PressToShape.Core/Generators/GeneratorLayout.cs`, `src/PressToShape.Core/Generators/Placement.cs`, `tests/PressToShape.Core.Tests/GeneratorLayoutTests.cs`
  - Grid, circle (arc, spiral, turn to center) and scatter placements in the layout frame (origin, angle, mirrored), with the 2000 copy and 10,000 shape limits and a flag that a limit applied
  - _Leverage: GeneratorSettings, GeneratorRandom_
  - _Requirements: R3.1-R3.8_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Grid, circle (arc, spiral, turn to center) and scatter placements in the layout frame (origin, angle, mirrored), with the 2000 copy and 10,000 shape limits and a flag that a limit applied | Restrictions: Pure; no access to documents | _Leverage: GeneratorSettings, GeneratorRandom | _Requirements: R3.1-R3.8 | Success: Each layout and both limits tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Add variation, progression and colors to placements
  - Files: `src/PressToShape.Core/Generators/GeneratorLayout.cs`, `src/PressToShape.Core/Generators/GeneratorColors.cs`, `tests/PressToShape.Core.Tests/GeneratorVariationTests.cs`
  - Progression by number or distance, start/end plus random per property, position jitter, flip share, source pick, color modes
  - _Leverage: GeneratorLayout_
  - _Requirements: R2.7, R4.1-R4.9, R5.2-R5.4_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Progression by number or distance, start/end plus random per property, position jitter, flip share, source pick, color modes | Restrictions: Each property has its own random channel; split the file if it passes 400 lines | _Leverage: GeneratorLayout | _Requirements: R2.7, R4.1-R4.9, R5.2-R5.4 | Success: Tests show changing one property leaves the others unchanged | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Make a group able to be a generator
  - Files: `src/PressToShape.Core/Shapes/GroupShape.cs`, `src/PressToShape.Core/Generators/GeneratorLayout.cs`, `tests/PressToShape.Core.Tests/GeneratorShapeTests.cs`
  - GroupShape.Generator, exclusive with IsLive, box from placements recomputed by both setters, placements memoized per instance, box of the children without visible sources
  - _Leverage: LiveShapeGeometry memo_
  - _Requirements: R1.5, R2.3, R2.4_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: GroupShape.Generator, exclusive with IsLive, box from placements recomputed by both setters, placements memoized per instance, box of the children without visible sources | Restrictions: Normal and live groups unchanged | _Leverage: LiveShapeGeometry memo | _Requirements: R1.5, R2.3, R2.4 | Success: Box tests pass in either initializer order | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Turn placements into shapes
  - Files: `src/PressToShape.Core/Generators/GeneratorCopies.cs`, `tests/PressToShape.Core.Tests/GeneratorCopiesTests.cs`
  - Plain shapes of one copy for each source type: rectangle, ellipse, path, text, group, live shape; stretch, flip, stroke factor, opacity and color rules
  - _Leverage: ShapeMirroring, LiveShapeGeometry, ShapeConversion_
  - _Requirements: R2.2, R2.3, R4.2, R4.8, R5.2_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Plain shapes of one copy for each source type: rectangle, ellipse, path, text, group, live shape; stretch, flip, stroke factor, opacity and color rules | Restrictions: Share sub-paths, never copy nodes; text ignores stretch and flip; groups with a rotated shape ignore stretch | _Leverage: ShapeMirroring, LiveShapeGeometry, ShapeConversion | _Requirements: R2.2, R2.3, R4.2, R4.8, R5.2 | Success: Each source type tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Handle generators in the shape tree
  - Files: `src/PressToShape.Core/Documents/ShapeTree.cs`, `src/PressToShape.Core/Documents/DocumentValidation.cs`, `tests/PressToShape.Core.Tests/GeneratorTreeTests.cs`
  - A generator is one leaf, Translate moves the origin, hit test uses the copies (box without visible sources, sources when entered), validation of allowed sources
  - _Leverage: ShapeTree live shape branches_
  - _Requirements: R1.2, R1.7, R2.1, R2.4_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: A generator is one leaf, Translate moves the origin, hit test uses the copies (box without visible sources, sources when entered), validation of allowed sources | Restrictions: Move the hit test into its own file if ShapeTree passes 400 lines | _Leverage: ShapeTree live shape branches | _Requirements: R1.2, R1.7, R2.1, R2.4 | Success: Hit, leaves, translate and validation tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Add the generator document operations
  - Files: `src/PressToShape.Core/Documents/GeneratorOperations.cs`, `src/PressToShape.Core/History/HistoryStepType.cs`, `tests/PressToShape.Core.Tests/GeneratorOperationsTests.cs`
  - Make (place, order, default grid with 1.2 spacing), Add, Remove, SetSettings, Shuffle and the new history step types
  - _Leverage: LiveShapeOperations, PathShapeOperations operand rules_
  - _Requirements: R1.1-R1.4, R2.5, R2.6, R4.7_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Make (place, order, default grid with 1.2 spacing), Add, Remove, SetSettings, Shuffle and the new history step types | Restrictions: Never change the input; check before acting | _Leverage: LiveShapeOperations, PathShapeOperations operand rules | _Requirements: R1.1-R1.4, R2.5, R2.6, R4.7 | Success: Each operation and refusal tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Add Expand and Release
  - Files: `src/PressToShape.Core/Documents/GeneratorOperations.Expand.cs`, `tests/PressToShape.Core.Tests/GeneratorExpandTests.cs`
  - Expand to a normal group with new ids and opacity multiplied in; Release to the unchanged sources
  - _Leverage: GeneratorCopies, ShapeTree.Reidentify_
  - _Requirements: R7.1-R7.3_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Expand to a normal group with new ids and opacity multiplied in; Release to the unchanged sources | Restrictions: Keep the generator id for the group | _Leverage: GeneratorCopies, ShapeTree.Reidentify | _Requirements: R7.1-R7.3 | Success: Expanded shapes equal the drawn copies | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Save and load generators
  - Files: `src/PressToShape.Core/IO/ProjectFile.Generator.cs`, `src/PressToShape.Core/IO/ProjectFileDtos.cs`, `tests/PressToShape.Core.Tests/ProjectFileGeneratorTests.cs`
  - Write only non-default settings; validate on load with the limits of the design; hook into ProjectFile.cs
  - _Leverage: ProjectFile group code_
  - _Requirements: R8.1-R8.3_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Write only non-default settings; validate on load with the limits of the design; hook into ProjectFile.cs | Restrictions: Old files and normal groups are written as before | _Leverage: ProjectFile group code | _Requirements: R8.1-R8.3 | Success: Round trip and every corrupt case tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. Export generators as SVG
  - Files: `src/PressToShape.Core/IO/SvgExport.cs`, `tests/PressToShape.Core.Tests/SvgExportGeneratorTests.cs`
  - A g element with the generator opacity and one plain element per copy shape
  - _Leverage: SvgExport_
  - _Requirements: R8.4_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: A g element with the generator opacity and one plain element per copy shape | Restrictions: No use elements; no source elements | _Leverage: SvgExport | _Requirements: R8.4 | Success: Output tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Transform generators
  - Files: `src/PressToShape.App/Workspace/SelectionTransforms.cs`, `src/PressToShape.Core/Documents/ArrangeOperations.cs`, `tests/PressToShape.App.Tests/GeneratorTransformTests.cs`
  - Move, rotate and proportional resize change sources and layout frame and length settings together; flip toggles Mirrored
  - _Leverage: SelectionTransforms point text rule_
  - _Requirements: R1.5, R1.6_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Move, rotate and proportional resize change sources and layout frame and length settings together; flip toggles Mirrored | Restrictions: Put generator math in a new partial file if needed | _Leverage: SelectionTransforms point text rule | _Requirements: R1.5, R1.6 | Success: Result after each transform equals the transformed result before | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Draw generators on the canvas
  - Files: `src/PressToShape.App/Workspace/CanvasScene.cs`, `tests/PressToShape.App.Tests/CanvasSceneGeneratorTests.cs`
  - Draw copies, reuse screen geometry of equal paths, show faded copies and sources when entered, use LiveShapeResults for large live sources
  - _Leverage: CanvasScene live branch_
  - _Requirements: R1.7, R2.1, R2.2, R3.6_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Draw copies, reuse screen geometry of equal paths, show faded copies and sources when entered, use LiveShapeResults for large live sources | Restrictions: No geometry rules in the control | _Leverage: CanvasScene live branch | _Requirements: R1.7, R2.1, R2.2, R3.6 | Success: Scene order and entered view tested | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Fade a generator as a whole
  - Files: `src/PressToShape.App/Controls/DocumentCanvasControl.cs`, `src/PressToShape.App/Workspace/ScreenShape.cs`, `tests/PressToShape.App.Tests/GeneratorCanvasTests.cs`
  - Composite the copies of a generator with opacity below 1 in one layer; check PushOpacity in a headless render test and use a Skia layer draw operation if it applies per shape
  - _Leverage: DocumentCanvasControl drawing_
  - _Requirements: R1.8_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Composite the copies of a generator with opacity below 1 in one layer; check PushOpacity in a headless render test and use a Skia layer draw operation if it applies per shape | Restrictions: Headless test collection attribute; no new package | _Leverage: DocumentCanvasControl drawing | _Requirements: R1.8 | Success: Overlapping copies show no darker overlap in the test | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 14. Add the generator editor
  - Files: `src/PressToShape.App/Workspace/GeneratorEditor.cs`, `src/PressToShape.App/Workspace/HistoryStepNames.cs`, `tests/PressToShape.App.Tests/GeneratorEditorTests.cs`
  - Can-run properties, one history step per command, selection, limit and failure messages, injectable seed, preview and commit for drags; translate the step names
  - _Leverage: LiveShapeEditor_
  - _Requirements: R1.1, R1.3, R3.7, R3.8, R6.3, R6.5, R7_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Can-run properties, one history step per command, selection, limit and failure messages, injectable seed, preview and commit for drags; translate the step names | Restrictions: Add new texts to de.po | _Leverage: LiveShapeEditor | _Requirements: R1.1, R1.3, R3.7, R3.8, R6.3, R6.5, R7 | Success: Command, undo and message tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 15. Add the generator menus
  - Files: `src/PressToShape.App/ViewModels/Editor/GeneratorMenuCommands.cs`, `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs`, `tests/PressToShape.App.Tests/GeneratorMenuTests.cs`
  - Commands, the top-level Generator menu on desktop and the submenu in the tablet overflow, with their view models and translations
  - _Leverage: LiveShapeMenuCommands, MenuBarViewModel, OverflowMenuViewModel_
  - _Requirements: R9.1-R9.3_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Commands, the top-level Generator menu on desktop and the submenu in the tablet overflow, with their view models and translations | Restrictions: Unique Alt mnemonics | _Leverage: LiveShapeMenuCommands, MenuBarViewModel, OverflowMenuViewModel | _Requirements: R9.1-R9.3 | Success: Menu and translation tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 16. Show generators in the layers panel
  - Files: `src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs`, `src/PressToShape.App/Workspace/ObjectEditor.cs`, `tests/PressToShape.App.Tests/GeneratorLayersTests.cs`
  - Generator row type, name and icon; refuse drops into it; Ungroup disabled; appearance commands offer opacity only
  - _Leverage: Live shape handling in both classes_
  - _Requirements: R1.5, R1.8, R2.5_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Generator row type, name and icon; refuse drops into it; Ungroup disabled; appearance commands offer opacity only | Restrictions: No drag and drop into generators | _Leverage: Live shape handling in both classes | _Requirements: R1.5, R1.8, R2.5 | Success: Tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 17. Add the generator panel view model
  - Files: `src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs`, `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs`, `tests/PressToShape.App.Tests/GeneratorPanelViewModelTests.cs`
  - Layout, source pick, variation, shuffle and opacity settings, only those of the current layout, one step per value change or drag; hide fill and stroke of a generator
  - _Leverage: NumberFieldViewModel, GeneratorEditor_
  - _Requirements: R1.8, R2.7, R3, R4, R6.1, R6.4, R6.5_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Layout, source pick, variation, shuffle and opacity settings, only those of the current layout, one step per value change or drag; hide fill and stroke of a generator | Restrictions: No Avalonia.Controls types | _Leverage: NumberFieldViewModel, GeneratorEditor | _Requirements: R1.8, R2.7, R3, R4, R6.1, R6.4, R6.5 | Success: Settings and undo tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 18. Add the generator color list view model
  - Files: `src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs`, `src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs`, `tests/PressToShape.App.Tests/GeneratorColorsViewModelTests.cs`
  - Add, change, remove, reorder, copy from document palette, target and mode
  - _Leverage: ColorFieldViewModel, PaletteViewModel_
  - _Requirements: R5.1-R5.5_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Add, change, remove, reorder, copy from document palette, target and mode | Restrictions: At most 64 colors | _Leverage: ColorFieldViewModel, PaletteViewModel | _Requirements: R5.1-R5.5 | Success: Tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 19. Add the generator panel view
  - Files: `src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml`, `src/PressToShape.App/Views/Editor/PropertiesView.axaml`, `src/PressToShape.App/Styles/Theme.axaml`
  - Panel with sections Layout, Sources, Variation, Colors and Shuffle, touch sizes on tablet, translated texts and accessible names
  - _Leverage: PropertiesView, TouchSizes_
  - _Requirements: R6.1, R6.4, R9.2, R9.3_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Panel with sections Layout, Sources, Variation, Colors and Shuffle, touch sizes on tablet, translated texts and accessible names | Restrictions: No hardcoded colors or sizes | _Leverage: PropertiesView, TouchSizes | _Requirements: R6.1, R6.4, R9.2, R9.3 | Success: Builds without warnings, translation tests pass, shown on desktop | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 20. Add the layout handle geometry
  - Files: `src/PressToShape.App/Workspace/GeneratorHandles.cs`, `tests/PressToShape.App.Tests/GeneratorHandlesTests.cs`
  - Pure positions, hit areas and drag values for grid spacing and count, circle radii and scatter size in the layout frame
  - _Leverage: RadiusHandles_
  - _Requirements: R6.2, R6.4_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Pure positions, hit areas and drag values for grid spacing and count, circle radii and scatter size in the layout frame | Restrictions: Pure, document units | _Leverage: RadiusHandles | _Requirements: R6.2, R6.4 | Success: Positions and drags tested with rotation and mirroring | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 21. Drag the layout handles
  - Files: `src/PressToShape.App/Workspace/CanvasInteraction.Generator.cs`, `src/PressToShape.App/Workspace/SelectionOverlay.cs`, `tests/PressToShape.App.Tests/GeneratorDragTests.cs`
  - Select tool hit test before resize handles, preview during drag, one step on release
  - _Leverage: CanvasInteraction.Radius_
  - _Requirements: R6.2, R6.3_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Select tool hit test before resize handles, preview during drag, one step on release | Restrictions: Touch grab size as for radius handles | _Leverage: CanvasInteraction.Radius | _Requirements: R6.2, R6.3 | Success: Drag tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 22. Draw the layout handles
  - Files: `src/PressToShape.App/Controls/DocumentCanvasControl.Generator.cs`, `src/PressToShape.App/Styles/Theme.axaml`, `src/PressToShape.App/Views/Editor/CanvasAreaView.axaml`
  - Draw the handles from the overlay with theme brushes in light and dark
  - _Leverage: DocumentCanvasControl.Live_
  - _Requirements: R6.2, R9.2_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Draw the handles from the overlay with theme brushes in light and dark | Restrictions: Theme resources only | _Leverage: DocumentCanvasControl.Live | _Requirements: R6.2, R9.2 | Success: Handles visible and draggable on desktop | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 23. Add the benchmark
  - Files: `tests/PressToShape.Benchmarks/GeneratorBenchmarks.cs`
  - Measure layout and scene building for 500 and 2000 copies and 10,000 shapes
  - _Leverage: LiveShapeBenchmarks_
  - _Requirements: R3.7, R3.8_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Measure layout and scene building for 500 and 2000 copies and 10,000 shapes | Restrictions: Report the numbers honestly; if a performance requirement is missed, stop and ask the owner | _Leverage: LiveShapeBenchmarks | _Requirements: R3.7, R3.8 | Success: Results reported against the performance requirements | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 24. Docs, code index and desktop check
  - Files: `docs/feature-gap.md`, `docs/index/ (generated)`, `.spec-workflow/steering/tech.md`
  - Update the feature gap, add the tech decision through the steering approval, regenerate the index, run build, test and format check, check on the desktop including drag smoothness and SVG export
  - _Leverage: .claude/rules/code-index.md_
  - _Requirements: all_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Update the feature gap, add the tech decision through the steering approval, regenerate the index, run build, test and format check, check on the desktop including drag smoothness and SVG export | Restrictions: Do not commit unless asked; report what was not checked | _Leverage: .claude/rules/code-index.md | _Requirements: all | Success: Clean build, tests and format; check results reported | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [ ] 25. Tablet check
  - Files: `.spec-workflow/specs/generators/device-report.md`
  - Check over adb: menu, panel, handles by touch, performance with many copies; write the report
  - _Leverage: .spec-workflow/specs/settings-window/device-report.md_
  - _Requirements: R9.2_
  - _Prompt: Implement the task for spec generators, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Check over adb: menu, panel, handles by touch, performance with many copies; write the report | Restrictions: Real device only; leave open while the tablet is not available | _Leverage: .spec-workflow/specs/settings-window/device-report.md | _Requirements: R9.2 | Success: Report written, problems fixed or listed | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
