# Tasks Document

- [x] 1. Add width points to sub-paths and the width profile
  - Files: `src/PressToShape.Core/Shapes/WidthPoint.cs`, `src/PressToShape.Core/Shapes/SubPath.cs, DocumentSubPath.cs`, `src/PressToShape.Core/Shapes/WidthProfile.cs`
  - `WidthPoint(Position, Factor)`; init-only `Widths` on both sub-path records, default empty, sorted and validated
  - `WidthProfile`: factor at any arc length, monotone cubic, virtual 100 % points as in design.md
  - Tests in tests/PressToShape.Core.Tests/
  - _Leverage: src/PressToShape.Core/Geometry/Bezier.cs, Flattening; src/PressToShape.Core/Guard.cs_
  - _Requirements: R1.2-R1.5, R1.7, R1.8_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Add the width point data and the interpolation of design.md, with unit tests for open and closed lines, single points and 0 %. Read requirements.md and design.md first. | Restrictions: No UI. No change of behaviour for lines without points. | _Leverage: src/PressToShape.Core/Geometry/Bezier.cs, Flattening; src/PressToShape.Core/Guard.cs | _Requirements: R1.2-R1.5, R1.7, R1.8 | Success: Profile matches R1.3 and R1.4, never goes below 0 or overshoots; tests pass. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Carry widths through path rebuilding, reversal, mirroring and node insert and delete
  - Files: `src/PressToShape.Core/Shapes/PathShape.cs, PathBuffer.cs`, `src/PressToShape.Core/Shapes/PathReversal.cs, ShapeMirroring.cs`, `src/PressToShape.Core/Shapes/PathEditing.cs`
  - `Create`, `Rebuilt`, `ToDocumentSubPaths`, `WithRotationApplied` keep widths
  - Reverse and mirror turn positions round; insert splits by arc length; delete merges in proportion
  - Search every `new DocumentSubPath(` and `new SubPath(` and keep widths where the line survives (node moves, bends, continue, close)
  - _Leverage: src/PressToShape.Core/Shapes/PathNodeEditing*.cs, PathEditing.cs_
  - _Requirements: R5.1-R5.4_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Make every path operation that keeps a line keep its width points, as in the table of design.md, with tests per operation (also combine, break apart, expand, generator and mirror copies). Read requirements.md and design.md first. | Restrictions: Do not handle mirror join, booleans, live shapes or Simplify here. | _Leverage: src/PressToShape.Core/Shapes/PathNodeEditing*.cs, PathEditing.cs | _Requirements: R5.1-R5.4 | Success: Each operation of R5.3 has a passing test. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. Edit width points and apply presets in Core
  - Files: `src/PressToShape.Core/Shapes/WidthEditing.cs`, `src/PressToShape.Core/Shapes/WidthReduction.cs`, `src/PressToShape.Core/Shapes/WidthPresets.cs`
  - Add, set, move, delete, clear; factor clamped to 0..10, at most 1,000 per sub-path
  - Reduction: add the worst point until the error is below 0.05
  - Presets with the values of design.md, including Nib
  - _Leverage: src/PressToShape.Core/Shapes/WidthProfile.cs_
  - _Requirements: R2.4, R3.1-R3.4_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Implement width editing, reduction and presets with tests. Read requirements.md and design.md first. | Restrictions: Presets create ordinary points and replace existing ones. | _Leverage: src/PressToShape.Core/Shapes/WidthProfile.cs | _Requirements: R2.4, R3.1-R3.4 | Success: Preset values match design.md; reduction error is within 0.05. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Outline strokes with varying width
  - Files: `src/PressToShape.Core/PathOperations/StrokeOutliner.cs`, `src/PressToShape.Core/PathOperations/StrokeOutliner.Pieces.cs`
  - Half width per vertex for segments, joins, caps and dash cuts
  - Public `Pieces(...)` (unmerged); `Outline(...)` unites and fits as before
  - Sample finely enough that a width change stays within 0.1 units
  - _Leverage: StrokeOutliner, WidthProfile, BooleanEngine.Union_
  - _Requirements: R6.3, R6.5_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Generalize the stroke outliner to widths per vertex, with tests for joins, caps, dashes, closed lines and Stroke to Path. Read requirements.md and design.md first. | Restrictions: Output for lines without points must not change (existing tests stay green). | _Leverage: StrokeOutliner, WidthProfile, BooleanEngine.Union | _Requirements: R6.3, R6.5 | Success: Varying outline is correct in tests; Stroke to Path gives it. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. Hit test with the drawn width and cache the pieces
  - Files: `src/PressToShape.Core/PathOperations/WidthStrokeGeometry.cs`, `src/PressToShape.Core/Shapes/PathShape.Geometry.cs`
  - Pieces cached per shape instance (`ConditionalWeakTable`)
  - `Contains` uses the local width
  - A benchmark-style test for a drag on 100 nodes
  - _Leverage: src/PressToShape.Core/Shapes/LiveShapeGeometry.cs (memo pattern)_
  - _Requirements: R6.4_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add the cached stroke pieces and use the drawn width in hit tests. Read requirements.md and design.md first. | Restrictions: Hit testing of lines without points unchanged. | _Leverage: src/PressToShape.Core/Shapes/LiveShapeGeometry.cs (memo pattern) | _Requirements: R6.4 | Success: A click inside a swell hits; benchmark stays well inside one frame. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Save and load width points
  - Files: `src/PressToShape.Core/IO/ProjectFileDtos.cs`, `src/PressToShape.Core/IO/ProjectFile.Path.cs`
  - Optional `widths` array on the sub-path DTO; format version stays 4
  - Invalid data is reported as invalid project data
  - _Leverage: ProjectFile.Path.cs validation_
  - _Requirements: R6.2_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Persist width points with round trip and invalid-data tests. Read requirements.md and design.md first. | Restrictions: Files without widths are byte-compatible. | _Leverage: ProjectFile.Path.cs validation | _Requirements: R6.2 | Success: Round trip and every invalid case tested. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 7. Write varying strokes to SVG
  - Files: `src/PressToShape.Core/IO/SvgExport.cs`, `src/PressToShape.Core/IO/SvgExport.Gradient.cs`
  - Fill element plus filled stroke outline in a group with the opacity
  - Gradient strokes use the shape's box
  - Also inside masks, clip groups, mirrors and generators
  - _Leverage: StrokeOutliner.Outline_
  - _Requirements: R6.1, R6.6_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Export paths with width points as in design.md, with tests. Read requirements.md and design.md first. | Restrictions: SVG of lines without points unchanged. | _Leverage: StrokeOutliner.Outline | _Requirements: R6.1, R6.6 | Success: Tests show correct elements, gradient box and opacity. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 8. Draw varying strokes on the canvas and in raster and PDF exports
  - Files: `src/PressToShape.App/Workspace/ScreenShape.cs`, `src/PressToShape.App/Workspace/CanvasScene.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.cs`
  - `ScreenShape.StrokePieces`, scaled from the cached pieces
  - Drawn as one non-zero geometry filled with the stroke paint
  - _Leverage: DocumentCanvasControl.Brush.cs (piece drawing), WidthStrokeGeometry_
  - _Requirements: R6.1, R6.3, R6.6_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Draw the pieces wherever the scene draws a path stroke, with scene tests. Read requirements.md and design.md first. | Restrictions: Lines without points use the existing pen path. | _Leverage: DocumentCanvasControl.Brush.cs (piece drawing), WidthStrokeGeometry | _Requirements: R6.1, R6.3, R6.6 | Success: Canvas and PNG/PDF export show the widths; overlaps are not darker. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 9. Transfer widths through mirror join, boolean operations, live shapes and Simplify
  - Files: `src/PressToShape.Core/Shapes/WidthTransfer.cs`, `src/PressToShape.Core/Mirroring/AxisJoin.cs, PathOperations/PathSimplifier.cs`, `src/PressToShape.Core/Documents/PathShapeOperations.cs, Shapes/LiveShapeGeometry.cs`
  - Nearest-place transfer; 100 % point one stroke width into new stretches (booleans and live shapes)
  - _Leverage: Bezier.NearestParameter_
  - _Requirements: R5.5, R5.6_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# geometry developer | Task: Carry width points onto rebuilt geometry as in design.md, with tests. Read requirements.md and design.md first. | Restrictions: Do not change the geometry results themselves. | _Leverage: Bezier.NearestParameter | _Requirements: R5.5, R5.6 | Success: Surviving parts keep widths, new edges are plain. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 10. Add the Width tool and its editor state
  - Files: `src/PressToShape.App/Workspace/Tool.cs, ToolDefinitions.cs, ToolGroups.cs`, `src/PressToShape.App/Workspace/EditorState.Width.cs`, `src/PressToShape.App/Workspace/HistoryStepNames.cs`
  - Tool `W` after Node, in the tablet Pen group; selected width point state
  - History step names; translations; `docs/manual/shortcuts.md`
  - _Leverage: EditorState.Nodes.cs_
  - _Requirements: R2.1, R2.7_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# MVVM developer | Task: Register the Width tool and add the state and history steps. Read requirements.md and design.md first. | Restrictions: Do not add the drag behaviour yet. | _Leverage: EditorState.Nodes.cs | _Requirements: R2.1, R2.7 | Success: Tool selectable with W on both layouts; translation and shortcut tests pass. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 11. Drag width points on the canvas
  - Files: `src/PressToShape.App/Workspace/CanvasInteraction.Width.cs`, `src/PressToShape.App/Workspace/WidthHandles.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.cs`
  - Create on drag, change width (relative), move along the line, Delete, Escape, one undo step
  - Rectangle and ellipse convert; a shape without stroke gets one (design.md)
  - Touch-sized hit areas, minimum handle distance
  - _Leverage: CanvasInteraction.Gradient.cs, NodeDrags.cs_
  - _Requirements: R2.2-R2.4, R2.6-R2.8_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Implement the tool gestures with interaction tests. Read requirements.md and design.md first. | Restrictions: Work inside entered groups like the node tools; no snapping. | _Leverage: CanvasInteraction.Gradient.cs, NodeDrags.cs | _Requirements: R2.2-R2.4, R2.6-R2.8 | Success: All gestures tested including escape and undo. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 12. Draw the width points and handles
  - Files: `src/PressToShape.App/Workspace/CanvasScene.Width.cs`, `src/PressToShape.App/Controls/DocumentCanvasControl.Width.cs`, `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs and view binding`
  - Points and two handles of the selected lines; sizes and colors from `Theme.axaml`
  - _Leverage: DocumentCanvasControl.Gradient.cs_
  - _Requirements: R2.2-R2.4, R2.8_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Show the width overlay in both layouts with tests. Read requirements.md and design.md first. | Restrictions: No hardcoded colors or sizes. | _Leverage: DocumentCanvasControl.Gradient.cs | _Requirements: R2.2-R2.4, R2.8 | Success: Overlay follows zoom, rotation and drags. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 13. Add the Width section to the Properties panel
  - Files: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Width.cs`, `src/PressToShape.App/Views/Editor/PropertiesView.axaml`, `src/PressToShape.App/Workspace/PropertiesSections.cs`
  - Percent field, delete, preset buttons, nib angle (45 degrees); presets on all selected lines in one step
  - German translations
  - _Leverage: PropertiesViewModel.StrokeStyle.cs_
  - _Requirements: R2.5, R3.1-R3.5_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Add the panel section with view model and headless tests. Read requirements.md and design.md first. | Restrictions: Every text translated; touch sizes on the tablet. | _Leverage: PropertiesViewModel.StrokeStyle.cs | _Requirements: R2.5, R3.1-R3.5 | Success: Fields and presets work on both layouts. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 14. Carry widths with Copy and Paste Appearance
  - Files: `src/PressToShape.App/Workspace/ShapeClipboard.cs`, `src/PressToShape.App/Workspace/AppearanceEditor.cs`
  - Profile by share of length; rules of design.md
  - _Leverage: AppearanceEditor paste_
  - _Requirements: R5.7_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Copy and paste the width profile, with tests. Read requirements.md and design.md first. | Restrictions: One undo step. | _Leverage: AppearanceEditor paste | _Requirements: R5.7 | Success: All three source cases of design.md tested. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 15. Make the Brush produce width points
  - Files: `src/PressToShape.Core/Brush/BrushStrokes.cs, BrushStrokes.Filled.cs`, `src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs`, `src/PressToShape.App/Workspace/CanvasScene.Brush.cs`
  - Pressure and taper become reduced width points; stroke color (else fill color), no fill
  - Click makes a dot; closes only with taper off; preview from `StrokeOutliner.Pieces`
  - Keep `Dot`, remove the rest of the filled outline
  - _Leverage: BrushStrokes.Line, Center, WidthReduction_
  - _Requirements: R4.2-R4.8_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Replace both brush paths by one as in design.md and update the brush tests. Read requirements.md and design.md first. | Restrictions: Smoothing and reflections in mirrors keep working. | _Leverage: BrushStrokes.Line, Center, WidthReduction | _Requirements: R4.2-R4.8 | Success: Pen pressure gives editable points within 5 %. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 16. Remove the Brush mode setting
  - Files: `src/PressToShape.App/Workspace/BrushPreferences.cs, BrushModeType.cs`, `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel*.cs (brush section)`, `src/PressToShape.App/Views/Editor/PropertiesView.axaml`
  - Delete the mode and its setting; show all brush settings at once; remove obsolete translations
  - _Leverage: existing brush section_
  - _Requirements: R4.1, R4.9_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Remove the Line / Filled outline choice. Read requirements.md and design.md first. | Restrictions: An old settings file with a mode must still load. | _Leverage: existing brush section | _Requirements: R4.1, R4.9 | Success: No mode in UI or code; tests pass. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 17. Device check, manual, screenshots and index
  - Files: `docs/manual/`, `docs/feature-gap.md, tools/PressToShape.Screenshots/Shots.cs`, `.spec-workflow/specs/variable-width-strokes/device-check.md, docs/index/`
  - Manual pages (drawing, shortcuts, limitations), screenshots regenerated, index regenerated
  - Check on the real tablet over adb; report what only the owner can check (pen)
  - `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`
  - _Leverage: earlier device-check.md files_
  - _Requirements: all_
  - _Prompt: Implement the task for spec variable-width-strokes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Developer | Task: Verify on desktop and tablet, document the feature. Read requirements.md and design.md first. | Restrictions: Never use an emulator; describe only what works. | _Leverage: earlier device-check.md files | _Requirements: all | Success: Docs current, checks green, report written. | Instructions: set this task to [-] in tasks.md before starting, log with log-implementation (with artifacts) when done, then set it to [x]._
