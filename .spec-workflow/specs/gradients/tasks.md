# Tasks Document

- [x] 1. Add the paint model
  - Files: src/PressToShape.Core/Shapes/Paint.cs, GradientPaint.cs; tests/PressToShape.Core.Tests/PaintTests.cs
  - Paint, SolidPaint, LinearGradientPaint, RadialGradientPaint, GradientStop with validation, content equality, implicit conversion from Color and FlatColor
  - _Leverage: Color, Guard_
  - _Requirements: R1.2-R1.4_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Paint, SolidPaint, LinearGradientPaint, RadialGradientPaint, GradientStop with validation, content equality, implicit conversion from Color and FlatColor | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: Color, Guard | _Requirements: R1.2-R1.4 | Success: Validation, equality and focal limit are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 2. Switch Appearance to Paint
  - Files: src/PressToShape.Core/Shapes/Appearance.cs; every place the compiler reports (this task cannot be kept to 3 files); existing tests that compare colors
  - Fill and Stroke become Paint; callers use SolidPaint or FlatColor without any change in behaviour
  - _Leverage: compiler errors_
  - _Requirements: R1.1_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Fill and Stroke become Paint; callers use SolidPaint or FlatColor without any change in behaviour | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: compiler errors | _Requirements: R1.1 | Success: Build is warning-free and all existing tests pass with unchanged expectations; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 3. Add gradient geometry
  - Files: src/PressToShape.Core/Shapes/GradientGeometry.cs; tests/PressToShape.Core.Tests/GradientGeometryTests.cs
  - Resolve, ToFraction, ColorAt and Default, boxes under 1 unit count as 1, bands square to the line
  - _Leverage: Bounds, RotatedBounds math_
  - _Requirements: R1.5, R2.1, R2.5, R3.2, R5.1_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Resolve, ToFraction, ColorAt and Default, boxes under 1 unit count as 1, bands square to the line | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: Bounds, RotatedBounds math | _Requirements: R1.5, R2.1, R2.5, R3.2, R5.1 | Success: Lines, rotation, padding, interpolation and defaults are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 4. Mirror and recolor gradients
  - Files: src/PressToShape.Core/Shapes/ShapeMirroring.cs; src/PressToShape.Core/Generators/GeneratorCopies.cs; tests/PressToShape.Core.Tests/GradientTransformTests.cs
  - Mirroring mirrors gradient geometry (text excluded); a generator list color replaces the paint
  - _Leverage: MirrorX, Painted_
  - _Requirements: R2.1-R2.4_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Mirroring mirrors gradient geometry (text excluded); a generator list color replaces the paint | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: MirrorX, Painted | _Requirements: R2.1-R2.4 | Success: Flip, mirror, generator with and without list colors are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 5. Save and load gradients
  - Files: src/PressToShape.Core/IO/ProjectFile.cs, ProjectFile.Gradient.cs, ProjectFileDtos.cs; tests/PressToShape.Core.Tests/IO/GradientFileTests.cs
  - Entries fillGradient and strokeGradient with validation; files without gradients unchanged
  - _Leverage: ProjectFile.Mask.cs_
  - _Requirements: R7.1-R7.3_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Entries fillGradient and strokeGradient with validation; files without gradients unchanged | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: ProjectFile.Mask.cs | _Requirements: R7.1-R7.3 | Success: Round trip, unchanged output and each invalid case are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 6. Export gradients to SVG
  - Files: src/PressToShape.Core/IO/SvgExport.cs, SvgExport.Gradient.cs, SvgExport.Mask.cs; tests/PressToShape.Core.Tests/IO/GradientSvgTests.cs
  - linearGradient and radialGradient in defs with unique ids, stop opacity, inverted stops for opacity masks
  - _Leverage: Writing counter_
  - _Requirements: R6.1, R7.4_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: linearGradient and radialGradient in defs with unique ids, stop opacity, inverted stops for opacity masks | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: Writing counter | _Requirements: R6.1, R7.4 | Success: Markup is tested for shapes, strokes, text, masks and clip groups; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 7. Draw gradients on the canvas
  - Files: src/PressToShape.App/Controls/PaintBrushes.cs, DocumentCanvasControl.cs, DocumentCanvasControl.Text.cs; src/PressToShape.App/Workspace/ScreenShape.cs, CanvasScene.cs, Controls/DocumentCanvasControl.Live.cs, TextEditorControl.cs; tests/PressToShape.App.Tests/DocumentCanvasControlGradientTests.cs
  - Paint to brush with absolute points, text brush shifted per line, straight lines, live outlines, fallback to flat color on failure
  - _Leverage: DocumentCanvasControlMaskTests render helper_
  - _Requirements: R1.6, R1.7, R2.5_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Paint to brush with absolute points, text brush shifted per line, straight lines, live outlines, fallback to flat color on failure | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: DocumentCanvasControlMaskTests render helper | _Requirements: R1.6, R1.7, R2.5 | Success: Pixel tests for linear, radial with focal, stroke, rotation, two-line text, clip group and opacity mask pass; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 8. Show gradients in swatches and Properties values
  - Files: src/PressToShape.App/Views/Editor/PaintBrushConverter.cs, PropertiesView.axaml; src/PressToShape.App/ViewModels/Editor/ColorFieldViewModel.cs, PropertiesViewModel.cs, ViewModels/Tablet/TabletColorSwatchViewModel.cs; tests/PressToShape.App.Tests/GradientColorFieldTests.cs
  - Fields hold a paint, show Mixed, preview gradients in desktop, toolbox and tablet swatches; a flat color replaces a gradient
  - _Leverage: SelectionValues, ColorFieldViewModel_
  - _Requirements: R3.7, R3.8_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Fields hold a paint, show Mixed, preview gradients in desktop, toolbox and tablet swatches; a flat color replaces a gradient | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: SelectionValues, ColorFieldViewModel | _Requirements: R3.7, R3.8 | Success: Mixed, replace and swatch behaviour are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 9. Add the gradient view model
  - Files: src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs; src/PressToShape.App/Workspace/EditorState.Gradient.cs, HistoryStepNames.cs; src/PressToShape.Core/History/HistoryStepType.cs; tests/PressToShape.App.Tests/GradientViewModelTests.cs
  - Paint type per slot, tool target, stops, selected stop, position, angle, applied to every selected shape or the defaults; history step ChangeGradient
  - _Leverage: PropertiesViewModel preview and commit_
  - _Requirements: R3.1-R3.4, R3.6, R3.7, R4.2, R6.1, R6.2, R8.1_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Paint type per slot, tool target, stops, selected stop, position, angle, applied to every selected shape or the defaults; history step ChangeGradient | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: PropertiesViewModel preview and commit | _Requirements: R3.1-R3.4, R3.6, R3.7, R4.2, R6.1, R6.2, R8.1 | Success: Each command and default behaviour is tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 10. Add the stop bar and gradient section
  - Files: src/PressToShape.App/Controls/GradientStopBar.cs; src/PressToShape.App/Views/Editor/GradientView.axaml, PropertiesView.axaml, Styles/Theme.axaml; src/PressToShape.App/Translations/de.po, tests/PressToShape.App.Tests/GradientStopBarTests.cs
  - Stop bar to add, drag, select and delete stops with keyboard and touch; paint type selector; fill and stroke switch
  - _Leverage: MaskPanelView, docs/index_
  - _Requirements: R3.1, R3.5, R3.6, R8.2_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Stop bar to add, drag, select and delete stops with keyboard and touch; paint type selector; fill and stroke switch | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: MaskPanelView, docs/index | _Requirements: R3.1, R3.5, R3.6, R8.2 | Success: Headless tests for stop editing and limits pass; sizes come from the theme; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 11. Add the Gradient tool
  - Files: src/PressToShape.App/Workspace/Tool.cs, ToolDefinitions.cs, ToolGroups.cs; src/PressToShape.App/Translations/de.po; tests/PressToShape.App.Tests/tool tests
  - Tool Gradient, shortcut G, grouped with the Eyedropper on the tablet, no selection handles while active
  - _Leverage: ToolDefinitions_
  - _Requirements: R4.1_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Tool Gradient, shortcut G, grouped with the Eyedropper on the tablet, no selection handles while active | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: ToolDefinitions | _Requirements: R4.1 | Success: Tool, shortcut, group and hidden handles are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 12. Add gradient handles and drags
  - Files: src/PressToShape.App/Workspace/GradientHandles.cs, CanvasInteraction.Gradient.cs; src/PressToShape.App/Workspace/CanvasInteraction.cs; tests/PressToShape.App.Tests/GradientInteractionTests.cs
  - Handle hit testing, drags, new line on all selected shapes, snapping to the 9 box points, 45 degrees with Shift, Escape, add and delete stops
  - _Leverage: RadiusHandles, CanvasInteraction.Radius_
  - _Requirements: R4.3-R4.9_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Handle hit testing, drags, new line on all selected shapes, snapping to the 9 box points, 45 degrees with Shift, Escape, add and delete stops | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: RadiusHandles, CanvasInteraction.Radius | _Requirements: R4.3-R4.9 | Success: Each drag, snapping, cancel and history step is tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 13. Draw the gradient handles
  - Files: src/PressToShape.App/Controls/DocumentCanvasControl.Gradient.cs; src/PressToShape.App/Views/Editor/CanvasAreaView.axaml, Styles/Theme.axaml; tests/PressToShape.App.Tests/GradientOverlayTests.cs
  - Overlay for every selected shape with touch sizes and cursor
  - _Leverage: radius and node overlays_
  - _Requirements: R4.5-R4.7, R4.10_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Overlay for every selected shape with touch sizes and cursor | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: radius and node overlays | _Requirements: R4.5-R4.7, R4.10 | Success: Overlay positions and sizes are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 14. Pick colors and gradients with the eyedropper
  - Files: src/PressToShape.App/Workspace/CanvasInteraction.cs, EditorState.cs; src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs, Views/Editor/CanvasAreaView.axaml.cs; tests/PressToShape.App.Tests/GradientEyedropperTests.cs
  - Color at point; Ctrl or touch long press takes the whole paint; Shift targets the stroke; touch picks on release; stop color picking
  - _Leverage: LongPressTracker, PickColorAt_
  - _Requirements: R5.1-R5.4_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Color at point; Ctrl or touch long press takes the whole paint; Shift targets the stroke; touch picks on release; stop color picking | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: LongPressTracker, PickColorAt | _Requirements: R5.1-R5.4 | Success: Each variant is tested with fed timestamps; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 15. Measure performance
  - Files: tests/PressToShape.Benchmarks/GradientBenchmarks.cs
  - Redraw and drag with 500 gradient shapes
  - _Leverage: MaskBenchmarks_
  - _Requirements: NFR Performance_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Redraw and drag with 500 gradient shapes | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: MaskBenchmarks | _Requirements: NFR Performance | Success: Result is within 33 ms, or reported to the owner; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 16. Documents and checks
  - Files: docs/feature-gap.md, docs/index/; .spec-workflow/steering/tech.md
  - Update feature gap, add tech decision 23 through the steering approval flow, regenerate the index, build, test, format, manual desktop run, SVG in librsvg, Inkscape and Firefox, tablet if connected
  - _Leverage: tools/PressToShape.CodeIndex_
  - _Requirements: R7.4, R8.3_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Update feature gap, add tech decision 23 through the steering approval flow, regenerate the index, build, test, format, manual desktop run, SVG in librsvg, Inkscape and Firefox, tablet if connected | Restrictions: No new package; Core has no Avalonia; colors and sizes only in Theme.axaml; every new text goes into de.po | _Leverage: tools/PressToShape.CodeIndex | _Requirements: R7.4, R8.3 | Success: All checks pass; what could not be checked is reported; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_

- [x] 17. Turn live shape gradients with rotate and flip
  - Files: src/PressToShape.Core/Shapes/LiveShapeGradients.cs; src/PressToShape.App/Workspace/SelectionTransforms.cs, SelectionTransforms.Quarter.cs; tests
  - A rotated or flipped live shape keeps its gradient turned with it, relative to the box of its computed result (design: Live shapes amendment)
  - _Leverage: LiveShapeGeometry.ComputeNow, GradientGeometry_
  - _Requirements: R2.1_
  - _Prompt: Implement the task for spec gradients, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and Avalonia developer | Task: Turn live shape gradients with rotate and flip | Restrictions: No new package; only live shapes with a gradient compute their result | _Leverage: LiveShapeGeometry.ComputeNow, GradientGeometry | _Requirements: R2.1 | Success: Rotate, quarter turn and flip are tested; build and tests pass | Instructions: set this task to [-] in tasks.md before starting, log it with log-implementation when finished, then set it to [x]_
