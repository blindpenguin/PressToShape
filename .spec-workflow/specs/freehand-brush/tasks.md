# Tasks Document

- [x] 1. Smoothing, fitting and the line stroke in Core
  - Files: `Core/Brush/StrokeSmoothing.cs`, `CubicFitter.cs`, `BrushStrokes.cs` (with `BrushSample`), tests
  - _Requirements: R2.3, R2.4, R4.1-R4.3_
  - _Leverage: `Bezier`, `PointMath`, `DocumentSubPath`_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Geometry developer. Task: smooth samples with kept corners, fit cubics and build the line-mode sub-path with the closing rule, as in design.md. Restrictions: no Avalonia, no new packages, never throw for degenerate input. Success: tests cover tolerance, node count, corners, closing and degenerate movements. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._

- [x] 2. Filled outline in Core
  - Files: `Core/Brush/BrushStrokes.Filled.cs` (with `BrushOptions`), tests
  - _Requirements: R3.3-R3.9_
  - _Leverage: Clipper2 as in `BooleanEngine`, `CubicFitter`_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Geometry developer. Task: build the radii (pressure, taper, dot), merge the hulls of neighbouring circles and fit the contours. Restrictions: no new packages; at most 5,000 resampled points. Success: tests cover width, taper, pressure, dot, filled crossing, open loop, and 2,000 samples under 500 ms. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._

- [x] 3. Brush tool, preferences and history step
  - Files: `Workspace/Tool.cs`, `ToolDefinitions.cs`, `ToolGroups.cs`, `PropertiesSections.cs`, `Workspace/BrushPreferences.cs`, `Settings/AppSettings.cs`, `HistoryStepType`, `HistoryStepNames`, `de.po`, tests
  - _Requirements: R1.1, R1.2, R1.4, R5.3, R5.4_
  - _Leverage: `SnapPreferences`, `ISettingsStore`_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer. Task: register the tool with key B next to the Pen in both layouts, add the persisted brush preferences with the width steps and the history step. Restrictions: stored values are untrusted; follow the existing preferences pattern. Success: tests cover order, key, defaults, limits, persistence, damaged values and width steps. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._

- [x] 4. Drawing with the brush
  - Files: `Workspace/CanvasInteraction.Brush.cs`, `CanvasInteraction.cs`, `EditorState.cs`, `ViewModels/Editor/CanvasAreaViewModel.cs`, tests
  - _Requirements: R1.3, R1.5-R1.9, R2.1, R2.2, R2.4, R3.1, R3.2, R3.8_
  - _Leverage: `BeginDrag`/`EndDrag`, `WithDrawnShape`, `DefaultAppearance`_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Interaction developer. Task: record samples with pressure during the drag and add one unselected path on release; Escape and a second finger drop it. Restrictions: no snapping; no document change before the release. Success: tests cover both modes, one undo step, interruption, mirror, hidden layer. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._

- [x] 5. Preview, brush ring and pen pressure
  - Files: `Controls/DocumentCanvasControl.Brush.cs`, `Views/Editor/CanvasAreaView.axaml(.cs)`, `Workspace/CanvasCursorType.cs`, `CursorImages.cs`, `Styles/Theme.axaml`, headless tests
  - _Requirements: R1.3, R3.5, R3.6, R6_
  - _Leverage: `CanvasScene`, `CanvasCursors`_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer. Task: draw the stroke while dragging and the ring at the pointer, pass pen pressure and intermediate points. Restrictions: pressure only from pen pointers; colors from the theme. Success: headless tests show preview and ring render and pressure arrives. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._

- [x] 6. Tool options and bracket keys
  - Files: `ViewModels/Editor/PropertiesViewModel.Brush.cs`, `Views/Editor/PropertiesView.axaml`, `CanvasAreaView.axaml.cs` / `DesktopShellView.axaml.cs`, `de.po`, tests
  - _Requirements: R5.1, R5.2_
  - _Leverage: `CollapsibleSection`, `NumberFieldViewModel`_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer. Task: add the Brush section for desktop and tablet and the [ and ] keys matched by typed character. Restrictions: all texts translated; keys must not act while typing in a field. Success: tests cover visibility per mode, editing, and key handling. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._

- [x] 7. Documentation and final checks
  - Files: `docs/manual/` (tool page or section, shortcuts), `tools/PressToShape.Screenshots`, `docs/manual/samples/`, `docs/index/`
  - _Requirements: all_
  - _Leverage: user-manual rule_
  - _Prompt: Implement the task for spec freehand-brush, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer. Task: update the manual and screenshots, regenerate the code index, run build, tests, format checks and try the brush in the desktop app. Restrictions: describe only what works; report unchecked tablet points honestly. Success: all checks pass and the owner gets a list of tablet checks. Set the task to [-] in tasks.md before starting, log it with log-implementation, then mark it [x]._
