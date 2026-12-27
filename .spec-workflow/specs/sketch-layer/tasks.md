# Tasks: sketch layer

## Layer features

- [x] 1. Layer opacity: model, file and SVG
  - File: src/PressToShape.Core/Documents/Layer.cs, LayerOperations.cs
  - File: src/PressToShape.Core/IO/ProjectFile.cs, ProjectFileDtos.cs, SvgExport.cs
  - File: tests/PressToShape.Core.Tests/LayerOpacityTests.cs (new)
  - _Leverage: WriteGroupOpacity, ProjectFile version checks_
  - _Requirements: R10.1, R10.2, R8.1_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Add Layer.Opacity and SetOpacity, save it as format version 5 (1, 2 and 4 still open) and write it to SVG as a group. Follow requirements R10.1, R10.2, R8.1 and design.md. | Restrictions: Default 1; files without it open unchanged. | Success: Tests: round trip, old versions open, newer refused, SVG group only below 1. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 2. Layer opacity on canvas, export and in the Layers panel
  - File: src/PressToShape.App/Workspace/CanvasScene.cs, LayerEditor.cs
  - File: src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, Views/Editor/LayersView.axaml
  - File: tests/PressToShape.App.Tests/LayerOpacityViewModelTests.cs (new)
  - _Leverage: ScreenLayer, RequiresFullOpacityHandling as for masked groups, number field behavior_
  - _Requirements: R10.1, R10.2_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Fade a layer as one picture on canvas and picture export, and add the opacity control for the active layer. Follow requirements R10.1, R10.2 and design.md. | Restrictions: One undo step per change, also for a slider drag. Sizes and colors from Theme.axaml. Translate texts. | Success: View model tests, and a headless test where overlapping shapes of a faded layer do not show through. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 3. Merge down keeps the look; Merge visible
  - File: src/PressToShape.Core/Documents/LayerOperations.cs
  - File: src/PressToShape.App/Workspace/LayerEditor.cs, HistoryStepNames.cs
  - File: tests/PressToShape.Core.Tests/MergeVisibleTests.cs (new)
  - _Leverage: MergeDown, GroupShape (which groups have their own appearance), HistoryStepType_
  - _Requirements: R10.3, R10.4, R10.5, R10.7_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Multiply a faded layer's opacity into its objects on merge, as in the design; add MergeVisible over runs of neighbors. Follow requirements R10.3, R10.4, R10.5, R10.7 and design.md. | Restrictions: Stacking order never changes; hidden and locked layers stay. | Success: Tests: faded upper, faded lower, several runs, no run, one undo step, names. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 4. Merge visible in the Layers panel and Layer menu; manual
  - File: src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, LayerMenuCommands.cs, Views/Editor/LayersView.axaml
  - File: src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs, Translations/de.po
  - File: docs/manual/ (layers page), docs/feature-gap.md
  - _Leverage: MergeDown command wiring_
  - _Requirements: R10.5, R10.7, R9.5_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Offer Merge visible, greyed out when unavailable, and describe opacity and Merge visible. Follow requirements R10.5, R10.7, R9.5 and design.md. | Restrictions: Unique menu mnemonics. Render the screenshots again. | Success: Command tests and translation tests pass; manual updated. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

## Sketch model and painting

- [x] 5. Sketch raster and layer content
  - File: src/PressToShape.Core/PressToShape.Core.csproj, Sketching/SketchRaster.cs (new)
  - File: src/PressToShape.Core/Documents/Layer.cs, DocumentValidation.cs, Document.cs
  - File: tests/PressToShape.Core.Tests/SketchRasterTests.cs (new), PressToShape.Core.Tests.csproj
  - _Leverage: PictureData immutability pattern, ResizeArtboard_
  - _Requirements: R1.4, R9.3, R9.4_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Add SkiaSharp (and Linux natives for tests), immutable 128 px tiles, SketchContent on Layer, the no-shapes rule and moving on artboard resize. Follow requirements R1.4, R9.3, R9.4 and design.md. | Restrictions: No versions on PackageReference. No Avalonia in Core. | Success: Tests: sharing of unchanged tiles, scale above 4096, shapes rejected, resize moves without loss. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 6. Sketch session, pencil and eraser
  - File: src/PressToShape.Core/Sketching/SketchSession.cs, PencilBrush.cs, EraserBrush.cs (new)
  - File: tests/PressToShape.Core.Tests/SketchBrushTests.cs (new)
  - _Leverage: the test app in the scratchpad (grain shader, dab spacing and opacity)_
  - _Requirements: R3.1-R3.4, R9.3_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Paint on copied tiles and commit a new raster; port the accepted pencil. Follow requirements R3.1-R3.4, R9.3 and design.md. | Restrictions: Cut off at the artboard. Deterministic grain. | Success: Tests: darker when repeated and with pressure, even without pressure, eraser clears, touched tiles only. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 7. Flood fill
  - File: src/PressToShape.Core/Sketching/FloodFill.cs (new)
  - File: tests/PressToShape.Core.Tests/FloodFillTests.cs (new)
  - _Leverage: SketchSession_
  - _Requirements: R4.1-R4.4_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Scanline fill as in the design: tapped color, walls 1 px wider, grown 2 px under the lines. Follow requirements R4.1-R4.4 and design.md. | Restrictions: No gap closing beyond the grain rule. | Success: Tests: closed outline, grain holes, gap leaks, recolor, artboard edge, no seam. A full 4096 page is timed in the benchmarks or a printed test timing. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 8. Lasso cut, place and composite
  - File: src/PressToShape.Core/Sketching/SketchSelection.cs, SketchComposite.cs (new)
  - File: tests/PressToShape.Core.Tests/SketchSelectionTests.cs (new)
  - _Leverage: SketchSession, SKPath, SKMatrix_
  - _Requirements: R5.1, R5.2, R5.4, R6.1, R1.6_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Cut a path into a floating picture, place it transformed, and composite two rasters with opacity. Follow requirements R5.1, R5.2, R5.4, R6.1, R1.6 and design.md. | Restrictions: A part that is not transformed must not blur. | Success: Tests: cut and put back is identical, move, scale, rotate, outside discarded, composite. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 9. Undo memory budget
  - File: src/PressToShape.Core/History/DocumentHistory.cs
  - File: tests/PressToShape.Core.Tests/DocumentHistoryBudgetTests.cs (new)
  - _Leverage: MaxSteps trimming_
  - _Requirements: R8.2_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Drop oldest steps when sketch tiles across all steps exceed 256 MB, each tile counted once. Follow requirements R8.2 and design.md. | Restrictions: The last step is always kept. No change for drawings without sketches. | Success: Tests with a small injected budget. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 10. Sketch layer operations
  - File: src/PressToShape.Core/Documents/LayerOperations.cs
  - File: tests/PressToShape.Core.Tests/SketchLayerOperationTests.cs (new)
  - _Leverage: SketchComposite, Duplicate_
  - _Requirements: R1.5-R1.7, R10.4, R10.6_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Duplicate, merge down and Merge visible for sketch layers, with the reference to keep passed in. Follow requirements R1.5-R1.7, R10.4, R10.6 and design.md. | Restrictions: Sketch and vector layers never merge. | Success: Tests: mixed types refused, references, runs broken by type. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 11. Save and open sketches
  - File: src/PressToShape.Core/IO/ProjectFile.Sketch.cs (new), ProjectFile.Container.cs, ProjectFileDtos.cs
  - File: src/PressToShape.App/Workspace/DocumentFileService.cs, DrawingSaver.cs, RecoveryFile.cs (refuse too large, message on open)
  - File: tests/PressToShape.Core.Tests/ProjectFileSketchTests.cs (new)
  - _Leverage: picture entries, size limits, missing-picture reporting_
  - _Requirements: R8.1, R7.1_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Tiles as deflated entries with cached bytes, file and sketch limits 512 MB, 40,000 entries, the reference picture; refuse saving over a limit, message for damaged sketches. Follow requirements R8.1, R7.1 and design.md. | Restrictions: Entry names are compared, never used as paths; declared sizes are not trusted. | Success: Tests: round trip, damaged tile, limits, autosave bytes stable. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 12. SVG export of sketches
  - File: src/PressToShape.Core/IO/SvgExport.Sketch.cs (new), SvgExport.cs
  - File: tests/PressToShape.Core.Tests/SvgSketchTests.cs (new)
  - _Leverage: SvgExport.Image_
  - _Requirements: R8.3, R7.5_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: With sketches included, write visible sketch layers as PNG images in their place with their opacity. Follow requirements R8.3, R7.5 and design.md. | Restrictions: Never the reference. | Success: Tests: off by default, order, opacity, hidden layers. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

## Sketching in the app

- [x] 13. Show sketch layers on canvas and export
  - File: src/PressToShape.App/Controls/SketchRenderer.cs (new), DocumentCanvasControl.cs
  - File: src/PressToShape.App/Workspace/CanvasScene.cs, Services/DocumentExporter.cs
  - File: tests/PressToShape.App.Tests/SketchRenderTests.cs (new)
  - _Leverage: PictureBitmaps cache, custom draw via Skia lease_
  - _Requirements: R1.3, R7.3, R8.3, R9.4_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: One cached image per tile, drawn in the layer order with layer opacity; reference below. Follow requirements R1.3, R7.3, R8.3, R9.4 and design.md. | Restrictions: Headless tests use the HeadlessUi collection. Disposed images must not be drawn. | Success: Headless tests: order between shapes, opacity, export without sketches by default. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 14. Add sketch layers; refuse shapes
  - File: src/PressToShape.App/Workspace/LayerEditor.cs, EditorState.cs, ImageImport.cs
  - File: src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, Views/Editor/LayersView.axaml
  - File: tests/PressToShape.App.Tests/SketchLayerTests.cs (new)
  - _Leverage: layer accepts shapes check, message dialogs_
  - _Requirements: R1.1, R1.2, R2.4_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Add-sketch-layer button and mark; paste and every adding command change nothing and say why. Follow requirements R1.1, R1.2, R2.4 and design.md. | Restrictions: Find every command that adds shapes and cover each with a test. Translate texts. | Success: Tests per adding command. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 15. Sketch tools in both tool columns
  - File: src/PressToShape.App/Workspace/Tool.cs, ToolDefinitions.cs, ToolGroups.cs
  - File: src/PressToShape.App/ViewModels/Editor/ToolboxViewModel.cs, ViewModels/Tablet/TabletToolColumnViewModel.cs
  - File: tests/PressToShape.App.Tests/SketchToolColumnTests.cs (new)
  - _Leverage: ToolSelection, shortcuts.md test_
  - _Requirements: R2.1-R2.3, R9.1_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Pencil, eraser, fill, lasso with keys B, E, G, L; columns follow the active layer type and restore the last tool; shapes not selectable. Follow requirements R2.1-R2.3, R9.1 and design.md. | Restrictions: Update docs/manual/shortcuts.md. | Success: Tests for both layouts and keys. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 16. Pencil and eraser input
  - File: src/PressToShape.App/Workspace/SketchInteraction.cs, CanvasInteraction.Sketch.cs (new)
  - File: src/PressToShape.App/Workspace/EditorState.cs
  - File: tests/PressToShape.App.Tests/SketchInteractionTests.cs (new)
  - _Leverage: BrushStrokeState, pressure and intermediate points in CanvasAreaView_
  - _Requirements: R2.5, R3.2, R3.3, R9.2_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Feed strokes into a SketchSession, show them while drawing and record one step. Follow requirements R2.5, R3.2, R3.3, R9.2 and design.md. | Restrictions: Fingers follow Pen only. A second finger cancels the stroke. | Success: Tests: one step per stroke, hidden or locked layer, cancel, mouse medium. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 17. Sketch color and sizes
  - File: src/PressToShape.App/Settings/AppSettings.cs
  - File: src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Sketch.cs (new), Views/Editor/PropertiesView.axaml
  - File: tests/PressToShape.App.Tests/SketchSettingsTests.cs (new)
  - _Leverage: ColorFieldViewModel, BrushPreferences, floating bar_
  - _Requirements: R3.5, R3.6_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Graphite default, color picker, separate sizes, kept in settings; reachable on the tablet. Follow requirements R3.5, R3.6 and design.md. | Restrictions: Shape fill and stroke do not change. | Success: Tests: persistence and independence. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 18. Fill tool
  - File: src/PressToShape.App/Workspace/SketchInteraction.cs
  - File: tests/PressToShape.App.Tests/SketchFillTests.cs (new)
  - _Leverage: FloodFill, message dialogs_
  - _Requirements: R4.1, R4.2_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Tap fills and records a step; out of memory leaves the drawing unchanged with a message. Follow requirements R4.1, R4.2 and design.md. | Restrictions: Do not block input longer than the fill takes. | Success: Tests: fill, undo, locked layer. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 19. Floating placement and lasso
  - File: src/PressToShape.App/Workspace/PlacementSession.cs (new), SketchInteraction.cs
  - File: src/PressToShape.App/Controls/DocumentCanvasControl.cs
  - File: tests/PressToShape.App.Tests/PlacementSessionTests.cs (new)
  - _Leverage: SelectionFrame, HandleLayout, SelectionTransforms, SketchSelection_
  - _Requirements: R5.1-R5.4_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Lasso, then move, scale, rotate, delete; confirm by Enter, tap outside, tool or layer change; Escape cancels. Follow requirements R5.1-R5.4 and design.md. | Restrictions: One undo step per placement. Saving while floating keeps the pixels. | Success: Tests for each way to end, undo, and autosave during a selection. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 20. Paste and import into a sketch
  - File: src/PressToShape.App/Workspace/ImageImport.cs
  - File: src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Paste.cs
  - File: tests/PressToShape.App.Tests/SketchImportTests.cs (new)
  - _Leverage: PictureImporter, PlacementSession_
  - _Requirements: R6.1_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: A picture arrives as a floating selection, fitted into the artboard. Follow requirements R6.1 and design.md. | Restrictions: Same limits and cleaning as imports. Several pictures are placed one after another. | Success: Tests: paste, import, drop, cancel. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 21. Reference image
  - File: src/PressToShape.App/Workspace/SketchReferenceEditor.cs (new), PlacementSession.cs
  - File: src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs, Views/Editor/LayersView.axaml
  - File: tests/PressToShape.App.Tests/SketchReferenceTests.cs (new)
  - _Leverage: ImageImport picking, PlacementSession_
  - _Requirements: R7.1-R7.4, R1.7, R10.6_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Load, place, adjust, fade, replace, remove; ask which reference to keep on merge. Follow requirements R7.1-R7.4, R1.7, R10.6 and design.md. | Restrictions: Cancel in the question merges nothing. | Success: Tests for each action and the merge question. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 22. Include sketches and gallery preview
  - File: src/PressToShape.App/Services/ExportOptions.cs, ViewModels/Editor/ExportViewModel.cs, Views/Editor/ExportView.axaml
  - File: src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Autosave.cs
  - File: tests/PressToShape.App.Tests/SketchExportTests.cs (new)
  - _Leverage: DocumentExporter, thumbnail writing_
  - _Requirements: R8.3, R8.4_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Add the unticked option; thumbnails include sketches without references. Follow requirements R8.3, R8.4 and design.md. | Restrictions: All five formats. | Success: Tests per format and for the thumbnail. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 23. Manual, translations and feature gap
  - File: docs/manual/ (new sketching page), mkdocs.yml, docs/manual/samples/
  - File: tools/PressToShape.Screenshots/Shots.cs
  - File: src/PressToShape.App/Translations/de.po, docs/feature-gap.md
  - _Leverage: user-manual rules_
  - _Requirements: R9.5_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: Describe sketching and render screenshots. Follow requirements R9.5 and design.md. | Restrictions: Describe only what works. | Success: Screenshot tool and manual checks pass. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 24. Device check
  - File: .spec-workflow/specs/sketch-layer/device-report.md (new)
  - _Leverage: the adb notes in memory_
  - _Requirements: R9.1, R9.2_
  - _Prompt: Implement the task for spec sketch-layer, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer (Avalonia, SkiaSharp) | Task: On the tablet: latency after many strokes, fill time of a full page, undo depth after heavy sketching, size of a saved sketch, touch targets. The owner judges pencil feel. Follow requirements R9.1, R9.2 and design.md. | Restrictions: No emulator. Touch only scratch drawings. | Success: Report with measured numbers; what was not checked is named. Build and tests pass without warnings. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._
