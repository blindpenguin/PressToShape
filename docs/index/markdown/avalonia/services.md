# Services

Types that other types take as constructor parameters, and where they are provided.

## Injected types

### ActionsPanelViewModel (class)

`T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`. The actions panel of the tablet layout, opened by the "..." button: six tabs with headings and buttons that run the commands of the desktop menus. There is no Open and Save (the drawings are kept in the gallery), no Quit (an Android app is left with the Back button) and no list of recent files (their references do not survive a restart). The tab that was used last is kept while the app runs.

- used by: `TabletToolbarViewModel`
- created at `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:65)

### ActionsSectionDefinition (class)

`T:PressToShape.App.ViewModels.Tablet.ActionsSectionDefinition`. What one heading of a tab holds. The title is looked up with the localizer each time, so it follows the language.

- used by: `ActionsSectionViewModel`
- created at `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:102), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:107), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:113), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:117), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:123), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:129), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:135), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:140), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:150), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:159), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:52), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:60), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:61), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:64), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:74), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:80), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:84), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:90), `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:94)

### ActionsSectionViewModel (class)

`T:PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`. A heading of a tab with its buttons.

- used by: `ActionViewModel`
- created at `ActionsTabViewModel.ActionsTabViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:27)

### ActionsTabViewModel (class)

`T:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel`. One tab of the actions panel: its title and its headings with their buttons.

- used by: `ActionViewModel`, `ActionsSectionViewModel`
- created at `ActionsPanelViewModel.ActionsPanelViewModel` (src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:46)

### AlignPreferences (class)

`T:PressToShape.App.Workspace.AlignPreferences`. What the Align commands align to, kept in the settings file. It is a user setting, not part of the document. The stored value is untrusted: a missing, damaged or unknown value gives PressToShape.App.Workspace.AlignTarget.Selection and leaves the file alone. A real change is saved at once and raises PressToShape.App.Workspace.AlignPreferences.Changed.

- used by: `AlignTargetViewModel`, `EditorState`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `AlignPreferences.InMemory` (src/PressToShape.App/Workspace/AlignPreferences.cs:66)

### Appearance (class)

`T:PressToShape.Core.Shapes.Appearance`. How a shape looks: fill, stroke (flat color or gradient) and opacity. Values are validated on creation and on with.

- used by: `BrushStrokeState`
- created at `ProjectFile.TryReadAppearance` (src/PressToShape.Core/IO/ProjectFile.cs:467), `Appearance.Default` (src/PressToShape.Core/Shapes/Appearance.cs:17), `WidthStrokeBenchmarks._appearance` (tests/PressToShape.Benchmarks/WidthStrokeBenchmarks.cs:14)

### AutosavePreferences (class)

`T:PressToShape.App.Workspace.AutosavePreferences`. The autosave switch, kept in the settings file. The stored value is untrusted: a missing or damaged value means on. A real change is saved at once and raises PressToShape.App.Workspace.AutosavePreferences.Changed.

- used by: `AutosaveController`, `SettingsViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:66)

### Bounds (class)

`T:PressToShape.Core.Geometry.Bounds`. An axis-aligned rectangle in document units. Origin is the artboard's top-left corner, y grows downward.

- used by: `NearSegment`, `SmartBox`, `SmartSize`, `SvgImportResult`
- created at `PaintBrushes.Create` (src/PressToShape.App/Controls/PaintBrushes.cs:21), `CanvasInteraction.SnappedDrawPoint` (src/PressToShape.App/Workspace/CanvasInteraction.SmartGuides.cs:108), `CanvasInteraction.SnappedDrawPoint` (src/PressToShape.App/Workspace/CanvasInteraction.SmartGuides.cs:109), `CanvasInteraction.SnappedMove` (src/PressToShape.App/Workspace/CanvasInteraction.Snapping.cs:190), `CanvasInteraction.SnappedMove` (src/PressToShape.App/Workspace/CanvasInteraction.Snapping.cs:193), `CanvasInteraction.SnappedHandle` (src/PressToShape.App/Workspace/CanvasInteraction.Snapping.cs:282), `CanvasInteraction.ResizedBox` (src/PressToShape.App/Workspace/CanvasInteraction.Snapping.cs:314), `CanvasScene.Overlap` (src/PressToShape.App/Workspace/CanvasScene.Mask.cs:125), `GradientHandles.BoxOf` (src/PressToShape.App/Workspace/GradientHandles.cs:49), `GradientHandles.BoxOf` (src/PressToShape.App/Workspace/GradientHandles.cs:52), `SelectionAlignment.SelectionBounds` (src/PressToShape.App/Workspace/SelectionAlignment.cs:25), `SelectionAlignment.SelectionBounds` (src/PressToShape.App/Workspace/SelectionAlignment.cs:32), `SelectionBounds.Union` (src/PressToShape.App/Workspace/SelectionBounds.cs:34), `SelectionEditor.AlignSelection` (src/PressToShape.App/Workspace/SelectionEditor.Transform.cs:47), `AreaCut.Box` (src/PressToShape.Core/Cutting/AreaCut.cs:163), `GeneratorCopies.BoundsOf` (src/PressToShape.Core/Generators/GeneratorCopies.cs:125), `Bezier.ExtremaBounds` (src/PressToShape.Core/Geometry/Bezier.cs:60), `SvgReading.Cropped` (src/PressToShape.Core/IO/Svg/SvgReading.Images.cs:141), `SvgReading.Cropped` (src/PressToShape.Core/IO/Svg/SvgReading.Images.cs:166), `SvgReading.Image` (src/PressToShape.Core/IO/Svg/SvgReading.Images.cs:87), `SvgReading.Image` (src/PressToShape.Core/IO/Svg/SvgReading.Images.cs:90), `SvgReading.Rectangle` (src/PressToShape.Core/IO/Svg/SvgReading.Shapes.cs:30), `SvgReading.Ellipse` (src/PressToShape.Core/IO/Svg/SvgReading.Shapes.cs:74), `SvgReading.Placed` (src/PressToShape.Core/IO/Svg/SvgReading.Shapes.cs:87), `SvgReading.Placed` (src/PressToShape.Core/IO/Svg/SvgReading.Text.cs:198), `SvgReading.ReadRoot` (src/PressToShape.Core/IO/Svg/SvgReading.cs:108), `SvgReading.ViewBox` (src/PressToShape.Core/IO/Svg/SvgReading.cs:389), `SvgReading.Around` (src/PressToShape.Core/IO/Svg/SvgReading.cs:416), `SvgReading.Around` (src/PressToShape.Core/IO/Svg/SvgReading.cs:421), `SvgExport.WriteFillOrStroke` (src/PressToShape.Core/IO/SvgExport.Gradient.cs:21), `MaskGeometry.DrawnArea` (src/PressToShape.Core/Masking/MaskGeometry.cs:45), `MirrorGeometry.BoundsOf` (src/PressToShape.Core/Mirroring/MirrorGeometry.cs:78), `GroupShape.BoxOfGroup` (src/PressToShape.Core/Shapes/GroupShape.cs:189), `GroupShape.BoxOfMask` (src/PressToShape.Core/Shapes/GroupShape.cs:238), `GroupShape.UnionOfBounds` (src/PressToShape.Core/Shapes/GroupShape.cs:256), `LiveShapeGradients.Turned` (src/PressToShape.Core/Shapes/LiveShapeGradients.cs:35), `LiveShapeGradients.Turned` (src/PressToShape.Core/Shapes/LiveShapeGradients.cs:36), `PathShape.TightBounds` (src/PressToShape.Core/Shapes/PathShape.cs:290), `Shape.Bounds` (src/PressToShape.Core/Shapes/Shape.cs:135), `Shape.RotatedBounds` (src/PressToShape.Core/Shapes/Shape.cs:160)

### BrushOptions (class)

`T:PressToShape.Core.Brush.BrushOptions`. How a brush stroke is built.

- used by: `BrushPreview`
- created at `CanvasInteraction.BrushOptions` (src/PressToShape.App/Workspace/CanvasInteraction.Brush.cs:38), `CanvasInteraction.StartExtension` (src/PressToShape.App/Workspace/CanvasInteraction.BrushExtend.cs:112), `CutTool.SmoothSlice` (src/PressToShape.Core/Cutting/CutTool.cs:58)

### BrushPreferences (class)

`T:PressToShape.App.Workspace.BrushPreferences`. The settings of the Brush tool, kept in the settings file. The stored values are untrusted: a missing, damaged or invalid value gives the default for that value. A number that is set outside its range is brought into it. Every real change is saved at once and raises PressToShape.App.Workspace.BrushPreferences.Changed.

- used by: `EditorState`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `BrushPreferences.InMemory` (src/PressToShape.App/Workspace/BrushPreferences.cs:44)

### BrushPreviewPiece (class)

`T:PressToShape.Core.Brush.BrushPreviewPiece`. A part of the preview of a stroke: a smoothed line, with a width factor at every point when the width changes.

- used by: `BrushStrokeState`
- created at `BrushPreview.Rebuild` (src/PressToShape.Core/Brush/BrushPreview.cs:133), `BrushPreview.Piece` (src/PressToShape.Core/Brush/BrushPreview.cs:216), `BrushPreview.End` (src/PressToShape.Core/Brush/BrushPreview.cs:58)

### CanvasAreaViewModel (class)

`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`. What the canvas shows for the Brush and the eraser: the ring at the pointer and the ends of the line it can carry on.

- used by: `CountSteppersViewModel`, `GeneratorBarViewModel`, `SettingsBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:101), `ShapeOperationBenchmarks.Setup` (tests/PressToShape.Benchmarks/ShapeOperationBenchmarks.cs:46)

### Color (class)

`T:PressToShape.Core.Shapes.Color`. An sRGB color with 8 bits per channel. Alpha 255 is fully opaque.

- used by: `GradientStop`, `PencilBrush`, `SolidPaint`
- created at `HexColorBox.ShowColor` (src/PressToShape.App/Controls/HexColorBox.cs:84), `PictureSampler.ColorAt` (src/PressToShape.App/Services/PictureSampler.cs:41), `CoreColorConverter.ToCore` (src/PressToShape.App/Views/Editor/CoreColorConverter.cs:17), `HexColor.TryParse` (src/PressToShape.App/Workspace/HexColor.cs:26), `SketchPreferences.SketchPreferences` (src/PressToShape.App/Workspace/SketchPreferences.cs:41), `AreaCut.Tip` (src/PressToShape.Core/Cutting/AreaCut.cs:90), `GeneratorColors.Blend` (src/PressToShape.Core/Generators/GeneratorColors.cs:37), `PaletteFile.ParseHex` (src/PressToShape.Core/IO/PaletteFile.cs:158), `ProjectFile.TryParseColor` (src/PressToShape.Core/IO/ProjectFile.cs:764), `SvgColor.Function` (src/PressToShape.Core/IO/Svg/SvgColor.cs:106), `SvgColor.Function` (src/PressToShape.Core/IO/Svg/SvgColor.cs:118), `SvgColor.Parse` (src/PressToShape.Core/IO/Svg/SvgColor.cs:53), `SvgColor.Hex` (src/PressToShape.Core/IO/Svg/SvgColor.cs:74), `SvgReading.White` (src/PressToShape.Core/IO/Svg/SvgReading.Masks.cs:104), `SvgReading.Paint` (src/PressToShape.Core/IO/Svg/SvgReading.Paint.cs:108), `SvgReading.Gradient` (src/PressToShape.Core/IO/Svg/SvgReading.Paint.cs:143), `Writing.Inverted` (src/PressToShape.Core/IO/SvgExport.Mask.cs:183), `Color.FromRgb` (src/PressToShape.Core/Shapes/Color.cs:11), `GradientGeometry.ColorOfStops` (src/PressToShape.Core/Shapes/GradientGeometry.cs:98)

### ColorFieldViewModel (class)

`T:PressToShape.App.ViewModels.Editor.ColorFieldViewModel`. A color of the Properties tab (fill or stroke). While the color picker is open the user's changes are previewed on the canvas (PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Update) and the whole edit becomes one undo step when the picker closes (PressToShape.App.ViewModels.Editor.ColorFieldViewModel.EndEdit). "None" and a color chosen elsewhere take effect at once as one step.

- used by: `GeneratorColorViewModel`, `PaletteViewModel`
- created at `GeneratorColorsViewModel.CreateItem` (src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs:116), `GradientViewModel.GradientViewModel` (src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs:45), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:101), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:119), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:129), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:97)

### CountSteppersViewModel (class)

`T:PressToShape.App.ViewModels.Editor.CountSteppersViewModel`. The count steppers of the one selected generator (Select tool). A click is one history step. A held arrow previews every repeat and records one step on release.

- used by: `CountStepperViewModel`
- created at `CanvasAreaViewModel.CanvasAreaViewModel` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs:57)

### CrashReportDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.CrashReportDialogHost`. Shows the crash message inside the layout. It is closed by Close or the Back button (dismiss).

- used by: `OverlayCrashDialogs`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:122), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:54)

### CrashReportFacts (class)

`T:PressToShape.App.Services.CrashReportFacts`. What a report says about the app and the device. The home folder is only used to take it out of the text.

- used by: `CrashReportStore`
- created at `CrashReporting.CreateStore` (src/PressToShape.App/Services/CrashReporting.cs:30)

### CrashServices (class)

`T:PressToShape.App.Services.CrashServices`. What the message about a crash needs from the outside.

- used by: `FileServices`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:137), `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:53)

### Cubic (class)

`T:PressToShape.Core.Geometry.Cubic`. A cubic bezier segment in document units: from P0 to P3, shaped by two handle points. A line is a cubic whose handle points lie on its end points.

- used by: `NearSegment`
- created at `CubicFitter.FitRun` (src/PressToShape.Core/Brush/CubicFitter.cs:120), `CubicFitter.Generate` (src/PressToShape.Core/Brush/CubicFitter.cs:211), `Bezier.Split` (src/PressToShape.Core/Geometry/Bezier.cs:35), `AxisSplit.Cut` (src/PressToShape.Core/Mirroring/AxisSplit.cs:66), `CurveFitting.Curve` (src/PressToShape.Core/PathOperations/CurveFitting.cs:124), `CurveFitting.Curve` (src/PressToShape.Core/PathOperations/CurveFitting.cs:130), `PathShape.BuildSegments` (src/PressToShape.Core/Shapes/PathShape.cs:308)

### CutPreferences (class)

`T:PressToShape.App.Workspace.CutPreferences`. The settings of the eraser and the knife, kept in the settings file. The stored values are untrusted: a missing or invalid value gives the default for that value. Every real change raises PressToShape.App.Workspace.CutPreferences.Changed.

- used by: `EditorState`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `EditorState.EditorState` (src/PressToShape.App/Workspace/EditorState.cs:34)

### CutTool (class)

`T:PressToShape.Core.Cutting.CutTool`. What a cut is made with, in document units. Immutable by convention: the lists are not changed.

- used by: `Run`
- created at `CutTool.Erase` (src/PressToShape.Core/Cutting/CutTool.cs:39), `CutTool.Slice` (src/PressToShape.Core/Cutting/CutTool.cs:47), `CutTool.Break` (src/PressToShape.Core/Cutting/CutTool.cs:70), `CutTool.With` (src/PressToShape.Core/Cutting/CutTool.cs:74)

### Document (class)

`T:PressToShape.Core.Documents.Document`. A drawing: an artboard and a stack of layers. Immutable: every edit method returns a new document and leaves this one unchanged. Unchanged layers are shared between the two. A document always has at least one layer.

- used by: `CutResult`, `DocumentHistory`, `EditorState`, `ExportViewModel`, `PathOperationResult`, `ProjectFileResult`, `RecoveryContent`
- created at `Document.Create` (src/PressToShape.Core/Documents/Document.cs:70)

### DocumentNode (class)

`T:PressToShape.Core.Shapes.DocumentNode`. A point of a path in document units, in the frame of the path before its rotation. Used to build and edit a PressToShape.Core.Shapes.PathShape, which stores its nodes as fractions of its box (PressToShape.Core.Shapes.PathNode).

- used by: `Piece`
- created at `NodeBuilder.ToNode` (src/PressToShape.App/Services/GlyphOutlines.cs:124), `PenDrawing.Drag` (src/PressToShape.App/Workspace/PenDrawing.cs:113), `PenDrawing.Drag` (src/PressToShape.App/Workspace/PenDrawing.cs:117), `PenDrawing.PreviewShape` (src/PressToShape.App/Workspace/PenDrawing.cs:49), `PenDrawing.Press` (src/PressToShape.App/Workspace/PenDrawing.cs:88), `BrushStrokes.Dot` (src/PressToShape.Core/Brush/BrushStrokes.cs:102), `BrushStrokes.Dot` (src/PressToShape.Core/Brush/BrushStrokes.cs:103), `BrushStrokes.Dot` (src/PressToShape.Core/Brush/BrushStrokes.cs:104), `BrushStrokes.Dot` (src/PressToShape.Core/Brush/BrushStrokes.cs:105), `BrushStrokes.LinePreview` (src/PressToShape.Core/Brush/BrushStrokes.cs:81), `CubicFitter.Build` (src/PressToShape.Core/Brush/CubicFitter.cs:87), `PathExtension.Close` (src/PressToShape.Core/Brush/PathExtension.Combine.cs:60), `PathExtension.Append` (src/PressToShape.Core/Brush/PathExtension.Combine.cs:95), `PathExtension.Trim` (src/PressToShape.Core/Brush/PathExtension.cs:107), `PathExtension.Trim` (src/PressToShape.Core/Brush/PathExtension.cs:110), `PathExtension.Reversed` (src/PressToShape.Core/Brush/PathExtension.cs:191), `AreaCut.Ring` (src/PressToShape.Core/Cutting/AreaCut.cs:110), `AreaCut.Polyline` (src/PressToShape.Core/Cutting/AreaCut.cs:99), `Run.Skip` (src/PressToShape.Core/Cutting/CutOperations.cs:307), `CutPaths.FromSegments` (src/PressToShape.Core/Cutting/CutPaths.cs:19), `CutPaths.FromSegments` (src/PressToShape.Core/Cutting/CutPaths.cs:21), `SvgReading.Node` (src/PressToShape.Core/IO/Svg/SvgReading.Shapes.cs:151), `SvgReading.Node` (src/PressToShape.Core/IO/Svg/SvgReading.Shapes.cs:153), `AxisJoin.Loop` (src/PressToShape.Core/Mirroring/AxisJoin.cs:165), `AxisJoin.Reflected` (src/PressToShape.Core/Mirroring/AxisJoin.cs:174), `AxisJoin.Seam` (src/PressToShape.Core/Mirroring/AxisJoin.cs:192), `AxisSplit.Cut` (src/PressToShape.Core/Mirroring/AxisSplit.cs:100), `AxisSplit.Cut` (src/PressToShape.Core/Mirroring/AxisSplit.cs:112), `AxisSplit.Cut` (src/PressToShape.Core/Mirroring/AxisSplit.cs:113), `AxisSplit.Joint` (src/PressToShape.Core/Mirroring/AxisSplit.cs:277), `AxisSplit.OnAxisExactly` (src/PressToShape.Core/Mirroring/AxisSplit.cs:59), `AxisSplit.Cut` (src/PressToShape.Core/Mirroring/AxisSplit.cs:96), `AxisSplit.Cut` (src/PressToShape.Core/Mirroring/AxisSplit.cs:97), `CurveFitting.Build` (src/PressToShape.Core/PathOperations/CurveFitting.cs:103), `CurveFitting.Build` (src/PressToShape.Core/PathOperations/CurveFitting.cs:104), `CurveFitting.Lines` (src/PressToShape.Core/PathOperations/CurveFitting.cs:134), `StrokeOutliner.Straightened` (src/PressToShape.Core/PathOperations/StrokeOutliner.cs:281), `PathEditing.Continue` (src/PressToShape.Core/Shapes/PathEditing.cs:115), `PathEditing.WithOut` (src/PressToShape.Core/Shapes/PathEditing.cs:168), `PathEditing.WithOut` (src/PressToShape.Core/Shapes/PathEditing.cs:169), `PathEditing.WithIn` (src/PressToShape.Core/Shapes/PathEditing.cs:173), `PathEditing.WithIn` (src/PressToShape.Core/Shapes/PathEditing.cs:174), `PathEditing.Fitted` (src/PressToShape.Core/Shapes/PathEditing.cs:178), `PathEditing.InsertNode` (src/PressToShape.Core/Shapes/PathEditing.cs:41), `PathEditing.InsertNode` (src/PressToShape.Core/Shapes/PathEditing.cs:48), `PathMerge.InFrameOf` (src/PressToShape.Core/Shapes/PathMerge.Ends.cs:163), `PathMerge.Merged` (src/PressToShape.Core/Shapes/PathMerge.cs:142), `PathMerge.Merged` (src/PressToShape.Core/Shapes/PathMerge.cs:151), `PathNodeEditing.CurveSegment` (src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:104), `PathNodeEditing.CurveSegment` (src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:105), `PathNodeEditing.BendSegment` (src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:51), `PathNodeEditing.BendSegment` (src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:52), `PathNodeEditing.StraightenSegment` (src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:75), `PathNodeEditing.StraightenSegment` (src/PressToShape.Core/Shapes/PathNodeEditing.Segments.cs:78), `PathNodeEditing.SetNodeType` (src/PressToShape.Core/Shapes/PathNodeEditing.Types.cs:41), `PathNodeEditing.WithType` (src/PressToShape.Core/Shapes/PathNodeEditing.Types.cs:49), `PathNodeEditing.Aligned` (src/PressToShape.Core/Shapes/PathNodeEditing.Types.cs:81), `PathNodeEditing.MoveHandle` (src/PressToShape.Core/Shapes/PathNodeEditing.cs:120), `PathNodeEditing.MoveNodes` (src/PressToShape.Core/Shapes/PathNodeEditing.cs:35), `PathNodeEditing.MoveHandle` (src/PressToShape.Core/Shapes/PathNodeEditing.cs:88), `PathReversal.Swapped` (src/PressToShape.Core/Shapes/PathReversal.cs:55), `PathShape.WithRotationApplied` (src/PressToShape.Core/Shapes/PathShape.cs:236), `PathShape.ToDocumentNodes` (src/PressToShape.Core/Shapes/PathShape.cs:259), `ShapeConversion.FromRectangle` (src/PressToShape.Core/Shapes/ShapeConversion.cs:35), `ShapeConversion.FromRectangle` (src/PressToShape.Core/Shapes/ShapeConversion.cs:39), `ShapeConversion.FromRectangle` (src/PressToShape.Core/Shapes/ShapeConversion.cs:44), `ShapeConversion.FromEllipse` (src/PressToShape.Core/Shapes/ShapeConversion.cs:64), `ShapeConversion.FromEllipse` (src/PressToShape.Core/Shapes/ShapeConversion.cs:65), `ShapeConversion.FromEllipse` (src/PressToShape.Core/Shapes/ShapeConversion.cs:66), `ShapeConversion.FromEllipse` (src/PressToShape.Core/Shapes/ShapeConversion.cs:67), `LiveShapeBenchmarks.Nodes` (tests/PressToShape.Benchmarks/LiveShapeBenchmarks.cs:84), `MaskBenchmarks.Star` (tests/PressToShape.Benchmarks/MaskBenchmarks.cs:90), `MirrorBenchmarks.Setup` (tests/PressToShape.Benchmarks/MirrorBenchmarks.cs:33), `PathOperationBenchmarks.Wavy` (tests/PressToShape.Benchmarks/PathOperationBenchmarks.cs:61), `WidthStrokeBenchmarks.Setup` (tests/PressToShape.Benchmarks/WidthStrokeBenchmarks.cs:25)

### DocumentPreset (class)

`T:PressToShape.App.Workspace.DocumentPreset`. A predefined document size in px. The name is the English text, translated when it is shown.

- used by: `NewDocumentPresetViewModel`
- created at `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:19), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:20), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:21), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:22), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:23), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:24), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:25), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:26), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:27), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:28), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:29), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:30), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:31), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:32), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:33), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:34), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:35), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:39), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:40), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:41), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:45), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:46), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:47), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:51), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:52)

### DocumentSession (class)

`T:PressToShape.App.Workspace.DocumentSession`. Which file the open document belongs to and whether it has unsaved changes. Documents are immutable, so "unsaved" means: the editor's document is no longer the instance that was last saved or opened. A change that is changed back still counts as unsaved.

- used by: `AutosaveController`, `DocumentFileService`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:56)

### DocumentSettingsDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.DocumentSettingsDialogHost`. Shows the Document Settings dialog inside the layout. It is closed by Apply, Cancel or the Back button (dismiss).

- used by: `OverlayDocumentSettingsDialogs`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:121), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:58)

### DrawingEntry (class)

`T:PressToShape.App.Services.DrawingEntry`. What the library knows about a drawing without reading it.

- used by: `GalleryItemViewModel`
- created at `LocalDrawingLibrary.Entry` (src/PressToShape.App/Services/LocalDrawingLibrary.cs:204), `GalleryViewModel.ItemOf` (src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs:362)

### EditMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.EditMenuCommands`. What the clipboard, delete and selection items of the Edit menu do. Undo and Redo are passed on their own.

- used by: `ActionsPanelViewModel`, `MenuBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:163)

### EditorShellViewModel (class)

`T:PressToShape.App.ViewModels.Editor.EditorShellViewModel`. Autosave and recovery of the shell.

- used by: `TabletToolbarViewModel`
- created at `DesktopShellViewModel.DesktopShellViewModel` (src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs:19), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:50)

### EditorState (class)

`T:PressToShape.App.Workspace.EditorState`. Which line the next brush stroke can carry on.

- used by: `AppearanceEditor`, `AutosaveController`, `CanvasAreaViewModel`, `CanvasInteraction`, `CommandRunner`, `CountSteppersViewModel`, `CropBarViewModel`, `DocumentFileService`, `DocumentSession`, `DrawingSaver`, `FavoriteToolsViewModel`, `GeneratorBarViewModel`, `GeneratorColorsViewModel`, `GeneratorEditor`, `GeneratorPanelViewModel`, `GradientViewModel`, `HistoryViewModel`, `ImageImport`, `InspectorViewModel`, `LayerEditor`, `LayersViewModel`, `LiveShapeEditor`, `MaskEditor`, `MaskPanelViewModel`, `MenuBarViewModel`, `MirrorEditor`, `MirrorPanelViewModel`, `ModifierButtonsViewModel`, `NodeEditor`, `ObjectEditor`, `PaletteFileService`, `PaletteViewModel`, `PathEditor`, `PlacementBarViewModel`, `PropertiesViewModel`, `SelectionEditor`, `SettingsBarViewModel`, `SimplifySession`, `SketchInteraction`, `SketchReferenceEditor`, `StatusBarViewModel`, `StoredPaletteActions`, `ToolMenuViewModel`, `ToolbarViewModel`, `ToolboxViewModel`, `ZoomViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `GradientBenchmarks.Setup` (tests/PressToShape.Benchmarks/GradientBenchmarks.cs:54), `ShapeOperationBenchmarks.Setup` (tests/PressToShape.Benchmarks/ShapeOperationBenchmarks.cs:45)

### ExportDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.ExportDialogHost`. Shows the export dialog inside the layout. It is closed by Export, Cancel or the Back button (dismiss).

- used by: `OverlayExportDialogs`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:120), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:57)

### ExportServices (class)

`T:PressToShape.App.Services.ExportServices`. What export needs besides the file services: its dialog, the exporter and the settings for the last choices.

- used by: `DocumentFileService`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:61)

### FileMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.FileMenuCommands`. What the File menu items do. OpenRecent creates the command for one entry of the recent list.

- used by: `ActionsPanelViewModel`, `MenuBarViewModel`, `ToolbarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:154)

### FileServices (class)

`T:PressToShape.App.Services.FileServices`. What the file actions need from the outside: settings, files, file pickers and message dialogs.

- used by: `DesktopShellViewModel`, `EditorShellViewModel`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:124), `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:40)

### FloatingSketch (class)

`T:PressToShape.Core.Sketching.FloatingSketch`. A picture that floats over a sketch until it is placed: cut out with the lasso, pasted or imported. The box is in document units and is turned around its center by Rotation degrees, clockwise, as the box of a shape.

- used by: `Placement`, `SketchPreview`
- created at `ImageImport.ImportAsync` (src/PressToShape.App/Workspace/ImageImport.cs:106), `SketchReferenceEditor.Float` (src/PressToShape.App/Workspace/SketchReferenceEditor.cs:100), `SketchSelection.Cut` (src/PressToShape.Core/Sketching/SketchSelection.cs:83)

### Found (class)

`T:PressToShape.Core.Documents.ShapeTree.Found`. Where a shape was found: the layer, the enclosing groups from the outermost to the innermost, and the shape.

- used by: `Operand`
- created at `ShapeTree.Find` (src/PressToShape.Core/Documents/ShapeTree.cs:63)

### GalleryViewModel (class)

`T:PressToShape.App.ViewModels.Tablet.GalleryViewModel`. The gallery of the tablet layout: the drawings of the library, the last changed first, with New, Import and what can be done with a drawing. Opening and creating are done by the shell.

- used by: `ModifierButtonsViewModel`
- created at `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:81)

### GeneratorBarPreferences (class)

`T:PressToShape.App.Workspace.GeneratorBarPreferences`. Whether the floating bar of a generator is shown, kept in the settings file. The stored value is untrusted: a missing or damaged value gives the default. A change is saved at once and raises PressToShape.App.Workspace.GeneratorBarPreferences.Changed.

- used by: `ActionsPanelViewModel`, `CanvasAreaViewModel`, `GeneratorBarViewModel`, `MenuBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:99)

### GeneratorEditor (class)

`T:PressToShape.App.Workspace.GeneratorEditor`. The commands on generators (see PressToShape.Core.Shapes.GroupShape.Generator) for the selection, and the changes of their settings. Each success is one history step. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing. A drag of a setting shows every value with PressToShape.App.Workspace.GeneratorEditor.Preview and records one step with PressToShape.App.Workspace.GeneratorEditor.Commit.

- used by: `CanvasAreaViewModel`, `GeneratorBarViewModel`, `GeneratorColorsViewModel`, `GeneratorPanelViewModel`, `InspectorViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:89)

### GeneratorMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.GeneratorMenuCommands`. What the items of the Generator menu do. A command is disabled while it cannot run.

- used by: `ActionsPanelViewModel`, `MenuBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:189), `GeneratorMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/GeneratorMenuCommands.cs:21)

### GroupShape (class)

`T:PressToShape.Core.Shapes.GroupShape`. A group of shapes that is selected, moved and styled as one. Children keep their own document coordinates, so a group has no transform. Its box is the union of the rotated bounds of its children, always upright (PressToShape.Core.Shapes.Shape.Rotation is 0), and follows PressToShape.Core.Shapes.GroupShape.Children by itself. Do not set the box or the rotation of a group: change its children. Do not set the appearance of a normal group either (a live group has its own, see PressToShape.Core.Shapes.GroupShape.IsLive). Immutable: change it with with.

- used by: `Run`, `ShapeLocation`
- created at `ContainerOperations.Expand` (src/PressToShape.Core/Documents/ContainerOperations.cs:141), `GeneratorOperations.Expand` (src/PressToShape.Core/Documents/GeneratorOperations.Expand.cs:29), `GeneratorOperations.Make` (src/PressToShape.Core/Documents/GeneratorOperations.cs:50), `GroupOperations.Group` (src/PressToShape.Core/Documents/GroupOperations.cs:48), `LiveShapeOperations.Make` (src/PressToShape.Core/Documents/LiveShapeOperations.cs:57), `MaskOperations.Make` (src/PressToShape.Core/Documents/MaskOperations.cs:31), `MirrorOperations.Make` (src/PressToShape.Core/Documents/MirrorOperations.cs:33), `PathShapeOperations.Stroked` (src/PressToShape.Core/Documents/PathShapeOperations.StrokeToPath.cs:110), `PathShapeOperations.ReplaceInPlace` (src/PressToShape.Core/Documents/PathShapeOperations.cs:269), `ShapeTree.RemoveIn` (src/PressToShape.Core/Documents/ShapeTree.cs:276), `ProjectFile.BuildGenerator` (src/PressToShape.Core/IO/ProjectFile.Generator.cs:90), `ProjectFile.BuildMask` (src/PressToShape.Core/IO/ProjectFile.Mask.cs:51), `ProjectFile.BuildMirror` (src/PressToShape.Core/IO/ProjectFile.Mirror.cs:51), `ProjectFile.BuildGroup` (src/PressToShape.Core/IO/ProjectFile.cs:414), `SvgReading.Wrapped` (src/PressToShape.Core/IO/Svg/SvgReading.Masks.cs:63), `SvgReading.MaskShape` (src/PressToShape.Core/IO/Svg/SvgReading.Masks.cs:98), `SvgReading.ReadLayer` (src/PressToShape.Core/IO/Svg/SvgReading.cs:142), `SvgReading.Group` (src/PressToShape.Core/IO/Svg/SvgReading.cs:250), `GeneratorBenchmarks.Setup` (tests/PressToShape.Benchmarks/GeneratorBenchmarks.cs:33), `GeneratorBenchmarks.Setup` (tests/PressToShape.Benchmarks/GeneratorBenchmarks.cs:42), `LiveShapeBenchmarks.NewShape` (tests/PressToShape.Benchmarks/LiveShapeBenchmarks.cs:61), `MaskBenchmarks.Setup` (tests/PressToShape.Benchmarks/MaskBenchmarks.cs:49), `MirrorBenchmarks.Setup` (tests/PressToShape.Benchmarks/MirrorBenchmarks.cs:37)

### HelpMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.HelpMenuCommands`. What the Help menu items do. A layout without them leaves the items disabled.

- used by: `MenuBarViewModel`
- created at `DesktopShellViewModel.CreateHelpCommands` (src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs:69)

### HelpServices (class)

`T:PressToShape.App.Services.HelpServices`. What the Help menu needs from the outside: the browser and the About dialog.

- used by: `DesktopShellViewModel`
- created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:63)

### IAboutDialogs (interface)

`T:PressToShape.App.Services.IAboutDialogs`. Shows the About dialog.

- used by: `HelpServices`
- implemented by `AvaloniaAboutDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:63)

### IAppLauncher (interface)

`T:PressToShape.App.Services.IAppLauncher`. Starts the app again, for a further drawing that gets a window of its own.

- used by: `FileServices`
- implemented by `ProcessAppLauncher`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:54), `ProcessAppLauncher.ProcessAppLauncher` (src/PressToShape.App/Services/ProcessAppLauncher.cs:13)

### IAppShutdown (interface)

`T:PressToShape.App.Services.IAppShutdown`. Lets view models close the application without referencing Avalonia types.

- used by: `DesktopShellViewModel`, `MenuBarViewModel`, `TabletShellViewModel`
- implemented by `DelegateAppShutdown`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:138)
- implemented by `DesktopAppShutdown`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:60)

### ICamera (interface)

`T:PressToShape.App.Services.ICamera`. Takes a photo with the camera app of the device.

- used by: `FileServices`
- implemented by `HeadCamera`, created at `PressToShapeApp.OnFrameworkInitializationCompleted` (src/PressToShape.App/PressToShapeApp.axaml.cs:85)

### ICatalogSource (interface)

`T:PressToShape.App.Localization.ICatalogSource`. Finds the translation catalog of a language. English has no catalog, because the source text is English.

- used by: `Localizer`
- implemented by `EmbeddedCatalogSource`, created at `EmbeddedCatalogSource.EmbeddedCatalogSource` (src/PressToShape.App/Localization/EmbeddedCatalogSource.cs:19), `PressToShapeApp.Initialize` (src/PressToShape.App/PressToShapeApp.axaml.cs:67)
- implemented by `NoCatalogSource`, created at `LocalizationHost.Localizer` (src/PressToShape.App/Localization/LocalizationHost.cs:14)

### ICrashDialogs (interface)

`T:PressToShape.App.Services.ICrashDialogs`. Tells the user that the app ended unexpectedly.

- used by: `CrashServices`
- implemented by `AvaloniaCrashDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:53)
- implemented by `OverlayCrashDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:137)

### ICrashReportStore (interface)

`T:PressToShape.App.Services.ICrashReportStore`. The crash reports on this device. Nothing here throws: reporting an error must not cause another.

- used by: `CrashReporter`, `CrashServices`
- implemented by `CrashReportStore`, created at `CrashReporting.CreateStore` (src/PressToShape.App/Services/CrashReporting.cs:28)

### IDocumentExporter (interface)

`T:PressToShape.App.Services.IDocumentExporter`. Turns a document into the bytes of an exported file. Call it on the UI thread.

- used by: `ExportServices`, `ExportViewModel`, `FileServices`, `GalleryViewModel`
- implemented by `DocumentExporter`, created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:61), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:83)

### IDocumentSettingsDialogs (interface)

`T:PressToShape.App.Services.IDocumentSettingsDialogs`. Shows the Document Settings dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.

- used by: `FileServices`
- implemented by `AvaloniaDocumentSettingsDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:50)
- implemented by `OverlayDocumentSettingsDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:133)

### IDrawingLibrary (interface)

`T:PressToShape.App.Services.IDrawingLibrary`. The drawings that the app keeps itself, for the gallery. A drawing is a project file with a name and a thumbnail. Every write replaces a file only once the new content is complete. The content is untrusted. Safe to use from any thread.

- used by: `DrawingSaver`, `GalleryViewModel`, `TabletShellViewModel`
- implemented by `LocalDrawingLibrary`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:138)

### IExportDialogs (interface)

`T:PressToShape.App.Services.IExportDialogs`. Shows the export dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.

- used by: `ExportServices`, `FileServices`
- implemented by `AvaloniaExportDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:47)
- implemented by `OverlayExportDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:132)

### IFileAssociation (interface)

`T:PressToShape.App.Services.IFileAssociation`. The registration that opens drawings with this app on a double-click, for the current user only.

- used by: `FileServices`, `SettingsViewModel`
- implemented by `LinuxFileAssociation`, created at `AppLayout.CreateFileAssociation` (src/PressToShape.App/AppLayout.cs:82)

### IFileDialogs (interface)

`T:PressToShape.App.Services.IFileDialogs`. The file pickers. Each returns a local file path, or null if the user cancelled.

- used by: `DocumentFileService`, `FileServices`, `GalleryViewModel`, `PaletteFileService`, `PaletteSettingsServices`
- implemented by `AvaloniaFileDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:127), `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:43)

### IFileStore (interface)

`T:PressToShape.App.Services.IFileStore`. Reads and writes whole files. Lets the file actions be tested without a real file system, and lets a platform without file paths supply its own storage.

- used by: `DocumentFileService`, `FileServices`, `GalleryViewModel`, `PaletteFileService`, `PaletteSettingsServices`
- implemented by `LocalFileStore`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:42)
- implemented by `StorageFileStore`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:126)

### IFontCatalog (interface)

`T:PressToShape.App.Services.IFontCatalog`. The font families the user can choose for a text. A small interface of ours, so the Properties view model needs no fonts in tests.

- used by: `FileServices`, `InspectorViewModel`, `PropertiesViewModel`
- implemented by `AvaloniaFontCatalog`, created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:151)

### IIncomingQueue (interface)

`T:PressToShape.App.Services.IIncomingQueue`1`. What the platform hands to the app, for example files shared by another app. It waits here until the layout takes it.

- used by: `TabletShellViewModel`
- implemented by `IncomingQueue`, created at `PressToShapeApp._incoming` (src/PressToShape.App/PressToShapeApp.axaml.cs:28), `PressToShapeApp._incomingDrawings` (src/PressToShape.App/PressToShapeApp.axaml.cs:29)

### ILocalizer (interface)

`T:PressToShape.App.Localization.ILocalizer`. Translates user-visible texts. The English source text is the message id.

- used by: `AboutViewModel`, `ActionViewModel`, `ActionsPanelViewModel`, `ActionsSectionViewModel`, `ActionsTabViewModel`, `AlignTargetViewModel`, `AutosaveController`, `AvaloniaFileDialogs`, `AvaloniaMessageDialogs`, `AvaloniaSystemClipboard`, `CanvasAreaViewModel`, `CommandRunner`, `CountSteppersViewModel`, `CrashReportViewModel`, `CropBarViewModel`, `DesktopShellViewModel`, `DocumentAnchorViewModel`, `DocumentFileService`, `DocumentSettingsViewModel`, `DrawingSaver`, `EditorShellViewModel`, `ExportViewModel`, `GalleryItemViewModel`, `GalleryViewModel`, `GeneratorBarViewModel`, `GeneratorColorsViewModel`, `GeneratorEditor`, `GeneratorPanelViewModel`, `GeneratorVariationViewModel`, `GradientViewModel`, `HistoryItemViewModel`, `HistoryViewModel`, `ImageImport`, `InspectorViewModel`, `LanguagePreference`, `LayerEditor`, `LayersViewModel`, `LinkOpener`, `LiveShapeEditor`, `LocalizedTextObservable`, `LocalizedViewModel`, `MaskEditor`, `MaskPanelViewModel`, `MenuBarViewModel`, `MenuItemViewModel`, `MirrorEditor`, `MirrorPanelViewModel`, `NewDocumentPresetGroupViewModel`, `NewDocumentPresetViewModel`, `NewDocumentViewModel`, `NumberFieldViewModel`, `OverlayMessageDialogs`, `PaletteFileService`, `PaletteLibrary`, `PalettesSettingsPageViewModel`, `PanelButtonViewModel`, `PathEditor`, `PlacementBarViewModel`, `PropertiesViewModel`, `RecoveryViewModel`, `RingMenuViewModel`, `RingSlotViewModel`, `SettingsCategoryViewModel`, `SettingsViewModel`, `SimplifyBarViewModel`, `StatusBarViewModel`, `StoredPaletteActions`, `SvgLoader`, `TabletPanelViewModel`, `TabletShellViewModel`, `TabletToolbarViewModel`, `ToolItemViewModel`, `ToolMenuViewModel`, `ToolbarButtonViewModel`, `ToolbarViewModel`, `ToolboxViewModel`, `ZoomViewModel`
- implemented by `Localizer`, created at `LocalizationHost.Localizer` (src/PressToShape.App/Localization/LocalizationHost.cs:14), `PressToShapeApp.Initialize` (src/PressToShape.App/PressToShapeApp.axaml.cs:66)

### IMessageDialogs (interface)

`T:PressToShape.App.Services.IMessageDialogs`. The questions and messages shown to the user. The texts are translated by the caller.

- used by: `AutosaveController`, `CommandRunner`, `DocumentFileService`, `DrawingSaver`, `FileServices`, `GalleryViewModel`, `GeneratorEditor`, `ImageImport`, `LayerEditor`, `LinkOpener`, `LiveShapeEditor`, `MaskEditor`, `MirrorEditor`, `PaletteFileService`, `PaletteSettingsServices`, `PathEditor`, `PenQuestion`, `StoredPaletteActions`
- implemented by `AvaloniaMessageDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:44)
- implemented by `OverlayMessageDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:128)

### INewDocumentDialogs (interface)

`T:PressToShape.App.Services.INewDocumentDialogs`. Shows the new document dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.

- used by: `DocumentFileService`, `FileServices`
- implemented by `AvaloniaNewDocumentDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:46)
- implemented by `OverlayNewDocumentDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:131)

### IOrphanedCopy (interface)

`T:PressToShape.App.Services.IOrphanedCopy`. A copy left behind by an instance that no longer runs.

- used by: `RecoveryCandidate`, `UnreadableCopy`
- implemented by `Orphan`, created at `LocalRecoveryStore.ClaimOrphans` (src/PressToShape.App/Services/LocalRecoveryStore.cs:58)

### IPaletteStore (interface)

`T:PressToShape.App.Settings.IPaletteStore`. Loads and saves the stored palettes.

- used by: `DocumentFileService`, `FileServices`, `GalleryViewModel`, `PaletteLibrary`, `PaletteSettingsServices`, `StoredPaletteActions`
- implemented by `JsonPaletteStore`, created at `PressToShapeApp.PressToShapeApp` (src/PressToShape.App/PressToShapeApp.axaml.cs:36)

### IPictureImporter (interface)

`T:PressToShape.App.Services.IPictureImporter`. Turns the content of a file into a picture as a drawing stores it.

- used by: `FileServices`, `GalleryViewModel`, `ImageImport`, `SvgLoader`
- implemented by `PictureImporter`, created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:93), `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:94), `GalleryViewModel.GalleryViewModel` (src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs:70), `TabletShellViewModel.AttachIncoming` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.Images.cs:49), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:84), `DocumentFileService.DocumentFileService` (src/PressToShape.App/Workspace/DocumentFileService.cs:70)

### IProcessRunner (interface)

`T:PressToShape.App.Services.IProcessRunner`. Runs a tool of the system to its end.

- used by: `LinuxFileAssociation`
- implemented by `ProcessRunner`, created at `AppLayout.CreateFileAssociation` (src/PressToShape.App/AppLayout.cs:84)

### IRecoveryDialogs (interface)

`T:PressToShape.App.Services.IRecoveryDialogs`. Shows the recovery dialog.

- used by: `FileServices`
- implemented by `AvaloniaRecoveryDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:49)

### IRecoverySlot (interface)

`T:PressToShape.App.Services.IRecoverySlot`. The recovery copy of one instance. Disposing it releases the hold and keeps the copy. Safe to use from any thread.

- used by: `AutosaveController`
- implemented by `Slot`, created at `LocalRecoveryStore.CreateSlot` (src/PressToShape.App/Services/LocalRecoveryStore.cs:29)

### IRecoveryStore (interface)

`T:PressToShape.App.Services.IRecoveryStore`. Where the recovery copies are kept. Lets autosave be tested without a real file system.

- used by: `FileServices`, `TabletShellViewModel`
- implemented by `LocalRecoveryStore`, created at `PressToShapeApp.OnFrameworkInitializationCompleted` (src/PressToShape.App/PressToShapeApp.axaml.cs:82)

### ISettingsDialogs (interface)

`T:PressToShape.App.Services.ISettingsDialogs`. Shows the settings window: a modal window on the desktop, an overlay inside the layout where there are no windows.

- used by: `FileServices`
- implemented by `AvaloniaSettingsDialogs`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:45)
- implemented by `OverlaySettingsDialogs`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:130)

### ISettingsStore (interface)

`T:PressToShape.App.Settings.ISettingsStore`. Loads and saves PressToShape.App.Settings.AppSettings. Neither operation throws.

- used by: `AlignPreferences`, `AutosavePreferences`, `BrushPreferences`, `CutPreferences`, `DocumentSettingsViewModel`, `ExportServices`, `ExportViewModel`, `FileServices`, `GeneratorBarPreferences`, `LanguagePreference`, `PanelPreferences`, `PenPreferences`, `PressToShapeApp`, `RecentFiles`, `SketchPreferences`, `SnapPreferences`, `ToolFavorites`
- implemented by `JsonFileSettingsStore`, created at `PressToShapeApp.Initialize` (src/PressToShape.App/PressToShapeApp.axaml.cs:65)
- implemented by `NoStore`, created at `AlignPreferences.InMemory` (src/PressToShape.App/Workspace/AlignPreferences.cs:66)
- implemented by `NoStore`, created at `BrushPreferences.InMemory` (src/PressToShape.App/Workspace/BrushPreferences.cs:44)
- implemented by `NoStore`, created at `SnapPreferences.InMemory` (src/PressToShape.App/Workspace/SnapPreferences.cs:67)

### ISystemClipboard (interface)

`T:PressToShape.App.Services.ISystemClipboard`. The clipboard of the system, as far as images and SVG texts need it. Copied objects stay in the app (PressToShape.App.Workspace.ShapeClipboard). The system clipboard only gets a marker then, so that a picture copied before does not count as the newest any more.

- used by: `CrashReportViewModel`, `FileServices`
- implemented by `AvaloniaSystemClipboard`, created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:134), `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:51)

### ITextMeasurer (interface)

`T:PressToShape.Core.Shapes.ITextMeasurer`. Measures and wraps a text. The model has no text engine, so the app implements this with its own and tests use a fake. Point text is not wrapped. Area text wraps at the width of its box.

- used by: `AutosaveController`, `CanvasAreaViewModel`, `CanvasInteraction`, `DocumentExporter`, `DrawingSaver`, `FileServices`, `InspectorViewModel`, `PropertiesViewModel`, `SvgImportOptions`, `SvgLoader`, `Writing`
- implemented by `AvaloniaTextMeasurer`, created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:52), `GalleryViewModel.GalleryViewModel` (src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs:72), `DocumentFileService.DocumentFileService` (src/PressToShape.App/Workspace/DocumentFileService.cs:70)

### ITextOutliner (interface)

`T:PressToShape.Core.Shapes.ITextOutliner`. Turns a text into the closed contours of its glyphs. The app implements this with its font engine, tests use a fake.

- used by: `FileServices`, `PathEditor`
- implemented by `AvaloniaTextOutliner`, created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:53)

### IUriLauncher (interface)

`T:PressToShape.App.Services.IUriLauncher`. Opens an address in the system's browser.

- used by: `CrashReportViewModel`, `CrashServices`, `HelpServices`, `LinkOpener`
- implemented by `AvaloniaUriLauncher`, created at `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:53), `AppLayout.Choose` (src/PressToShape.App/AppLayout.cs:63)

### IUserFiles (interface)

`T:PressToShape.App.Services.IUserFiles`. Plain file access in the user's folders. Failures are thrown.

- used by: `LinuxFileAssociation`
- implemented by `LocalUserFiles`, created at `AppLayout.CreateFileAssociation` (src/PressToShape.App/AppLayout.cs:83)

### ImageCrop (class)

`T:PressToShape.Core.Shapes.ImageCrop`. The part of a picture that an image shows, as fractions of the picture: the left and the top edge of the picture are 0, the right and the bottom edge are 1. The fractions are of the stored picture, so a flipped image shows the same part mirrored.

- used by: `CropSession`, `ScreenImage`
- created at `CanvasInteraction.ShowCropDrag` (src/PressToShape.App/Workspace/CanvasInteraction.Crop.cs:87), `ProjectFile.BuildImage` (src/PressToShape.Core/IO/ProjectFile.Image.cs:53), `SvgReading.Cropped` (src/PressToShape.Core/IO/Svg/SvgReading.Images.cs:158), `ImageCrop.Full` (src/PressToShape.Core/Shapes/ImageCrop.cs:24)

### ImageImport (class)

`T:PressToShape.App.Workspace.ImageImport`. Puts pictures into the drawing, from wherever they come: each becomes an image on the active layer, all of them as one history step, and they are selected. An SVG among them adds its layers above the active one instead, at its own coordinates, in the same step. What cannot be imported is named in one message and leaves the drawing as it was. While it runs, the editor state counts it as a drag in progress, which keeps other edits from running.

- used by: `StatusBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:94)

### InspectorViewModel (class)

`T:PressToShape.App.ViewModels.Editor.InspectorViewModel`. State of the inspector: the selected tab and the view models of its tabs.

- used by: `TabletPanelViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:151)

### Layer (class)

`T:PressToShape.Core.Documents.Layer`. A named group of shapes that can be hidden or locked. Immutable: change it with with. Records compare PressToShape.Core.Documents.Layer.Shapes by reference, not by content.

- used by: `ShapeLocation`
- created at `LayerEditor.Add` (src/PressToShape.App/Workspace/LayerEditor.cs:84), `LayerEditor.AddSketch` (src/PressToShape.App/Workspace/LayerEditor.cs:97), `Document.Create` (src/PressToShape.Core/Documents/Document.cs:70), `ProjectFile.Build` (src/PressToShape.Core/IO/ProjectFile.cs:219), `SvgImportResult.ToDocument` (src/PressToShape.Core/IO/Svg/SvgImportResult.cs:67), `SvgReading.AddLoose` (src/PressToShape.Core/IO/Svg/SvgReading.cs:124), `SvgReading.ReadLayer` (src/PressToShape.Core/IO/Svg/SvgReading.cs:146)

### LayerEditor (class)

`T:PressToShape.App.Workspace.LayerEditor`. Edits of the layers: add, delete, rename, reorder, fade, duplicate, merge, and moving the selected objects to another layer. Each change of the document is one history step. A command that would change nothing records no step, and its Can... property is false. The commands without a layer id work on the active layer.

- used by: `InspectorViewModel`, `LayerMenuCommands`, `LayersViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:92), `LayersViewModel.LayersViewModel` (src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs:44)

### LayerMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.LayerMenuCommands`. What the items of the Layer menu do. Each command runs a PressToShape.App.Workspace.LayerEditor command and is disabled while that would change nothing. Call PressToShape.App.ViewModels.Editor.LayerMenuCommands.NotifyCanExecuteChanged when the document, the active layer or the selection changed.

- used by: `ActionsPanelViewModel`, `MenuBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:206)

### LayersViewModel (class)

`T:PressToShape.App.ViewModels.Editor.LayersViewModel`. State of the Layers tab: the layers of the document as header rows, and below each layer its shapes and groups as a tree, topmost first. PressToShape.App.ViewModels.Editor.LayersViewModel.Rows is the flat list that the view shows: the rows whose groups and layer are expanded. The list follows the document. When only names, flags or the selection changed, the existing rows are updated, so the list is not rebuilt under the user's click, and which groups are open survives undo and redo as far as the groups still exist.

- used by: `ObjectRowViewModel`
- created at `InspectorViewModel.InspectorViewModel` (src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs:30)

### LinkOpener (class)

`T:PressToShape.App.Services.LinkOpener`. Opens a web address, and shows it in a message when that fails, so it can be copied.

- used by: `AboutViewModel`
- created at `DesktopShellViewModel.CreateHelpCommands` (src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs:67)

### LiveShapeEditor (class)

`T:PressToShape.App.Workspace.LiveShapeEditor`. The commands on live shapes (see PressToShape.Core.Shapes.GroupShape.IsLive) for the selection: make one, add to it, take children out, expand it into a path, release it into its children and change the mode of a child. Each success is one history step and sets the selection. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing.

- used by: `InspectorViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:88)

### LiveShapeMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.LiveShapeMenuCommands`. What the items of the Live Shape submenu do. A command is disabled while it cannot run.

- used by: `ActionsPanelViewModel`, `MenuBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:176), `LiveShapeMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/LiveShapeMenuCommands.cs:26)

### MaskEditor (class)

`T:PressToShape.App.Workspace.MaskEditor`. The commands on mask groups (see PressToShape.Core.Shapes.GroupShape.Mask) for the selection, and the changes of their settings. Each success is one history step. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing.

- used by: `InspectorViewModel`, `MaskPanelViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:91)

### MaskMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.MaskMenuCommands`. What the items of the Mask menu do. A command is disabled while it cannot run.

- used by: `ActionsPanelViewModel`, `InspectorViewModel`, `MenuBarViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:143), `MaskMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/MaskMenuCommands.cs:21)

### MenuItemViewModel (class)

`T:PressToShape.App.ViewModels.Desktop.MenuItemViewModel`. One entry of the menu bar. The header is translated and refreshes when the language changes. A leaf item without a command is disabled. A submenu is always enabled so it can be opened and its (possibly disabled) items inspected. A separator is rendered with the header "-".

- used by: `ActionViewModel`
- created at `MenuItemViewModel.Fixed` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:102), `MenuItemViewModel.Separator` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:105), `MenuItemViewModel.Toggle` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:112), `MenuItemViewModel.Checkable` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:119), `MenuItemViewModel.Item` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:88), `MenuItemViewModel.Submenu` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:91), `MenuItemViewModel.Submenu` (src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:98)

### MessageDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.MessageDialogHost`. Shows message dialogs inside the layout, for a platform without windows. The layout shows PressToShape.App.ViewModels.Tablet.MessageDialogHost.Current over everything else while it is not null. Only one dialog is shown at a time: a second request waits until the first is closed.

- used by: `GalleryViewModel`, `OverlayMessageDialogs`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:117)

### MirrorEditor (class)

`T:PressToShape.App.Workspace.MirrorEditor`. The commands on mirrors (see PressToShape.Core.Shapes.GroupShape.Mirror) for the selection, and the changes of their settings. Each success is one history step. A command that cannot run has its Can... property false, a command that fails tells the user and changes nothing.

- used by: `InspectorViewModel`, `MirrorPanelViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:90)

### MirrorMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.MirrorMenuCommands`. What the items of the Mirror menu do. A command is disabled while it cannot run.

- used by: `ActionsPanelViewModel`, `MenuBarViewModel`, `ToolbarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:196), `MirrorMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/MirrorMenuCommands.cs:23)

### Mixed (class)

`T:PressToShape.App.Workspace.Mixed`1`. A value that is the same for every selected shape, or marked as mixed when the shapes differ.

- used by: `SelectionValues`
- created at `Mixed.Of` (src/PressToShape.App/Workspace/SelectionValues.cs:31), `Mixed.Of` (src/PressToShape.App/Workspace/SelectionValues.cs:35)

### ModifierState (class)

`T:PressToShape.App.Workspace.ModifierState`. What the on-screen Shift and Alt buttons say. A button is on while a finger rests on it. A short tap locks it until the next canvas action ends, or until it is tapped again.

- used by: `EditorState`
- created at `EditorState.EditorState` (src/PressToShape.App/Workspace/EditorState.cs:35)

### NewDocumentDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.NewDocumentDialogHost`. Shows the new document dialog inside the layout. It is closed by Create, Open, Cancel or the Back button (dismiss).

- used by: `OverlayNewDocumentDialogs`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:119), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:56)

### NumberFieldViewModel (class)

`T:PressToShape.App.ViewModels.Editor.NumberFieldViewModel`. A number text box of the Properties tab. The text is typed by the user and applied with PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Commit (Enter or leaving the box). Invalid text is never applied: the previous value comes back. Numbers are shown and parsed with the language's culture; a dot is accepted as the decimal separator in every language.

- used by: `BarNumberViewModel`, `GeneratorVariationViewModel`
- created at `GeneratorPanelViewModel.Field` (src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs:230), `GeneratorPanelViewModel.CountField` (src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs:237), `GradientViewModel.GradientViewModel` (src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs:49), `GradientViewModel.GradientViewModel` (src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs:50), `LayersViewModel.LayersViewModel` (src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs:47), `LayersViewModel.LayersViewModel` (src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs:48), `MirrorPanelViewModel.Field` (src/PressToShape.App/ViewModels/Editor/MirrorPanelViewModel.cs:96), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:114), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:115), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:116), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:117), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:118), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:125), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:126), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:127), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:74), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:75), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:76), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:77), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:78), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:79), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:80), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:81), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:82), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:84), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:85), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:86), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:87), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:88), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:90), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:91), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:92), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:94), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:95), `StatusBarViewModel.StatusBarViewModel` (src/PressToShape.App/ViewModels/Editor/StatusBarViewModel.cs:32)

### ObjectEditor (class)

`T:PressToShape.App.Workspace.ObjectEditor`. Edits of the structure of the drawing: group and ungroup, arrange, lock and hide single objects, and names. Each change of the document is one history step. A command that would change nothing records no step, and its Can... property is false.

- used by: `InspectorViewModel`, `LayersViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:86), `InspectorViewModel.InspectorViewModel` (src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs:30), `PropertiesViewModel.PropertiesViewModel` (src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.cs:70)

### ObjectMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.ObjectMenuCommands`. What the Group, Arrange, Lock, Hide, Transform and Align items of the Object menu do. A command is disabled while it would change nothing, and while a drag, a text edit or a background computation is in progress (the transform and align commands).

- used by: `ActionsPanelViewModel`, `InspectorViewModel`, `MenuBarViewModel`, `PropertiesViewModel`, `ToolbarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:118), `ObjectMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/ObjectMenuCommands.cs:41)

### Outline (class)

`T:PressToShape.Core.PathOperations.Outline`. The outline of one operand of a boolean operation: its sub-paths in document coordinates, with the rotation already applied, and the fill rule that tells what is inside. An open sub-path counts as closed by a straight line. Plain geometry, no shape or document.

- used by: `Operand`
- created at `AreaCut.Ring` (src/PressToShape.Core/Cutting/AreaCut.cs:109), `AreaCut.Parts` (src/PressToShape.Core/Cutting/AreaCut.cs:138), `AreaCut.Pieces` (src/PressToShape.Core/Cutting/AreaCut.cs:169), `AreaCut.Cut` (src/PressToShape.Core/Cutting/AreaCut.cs:42), `PathShapeOperations.Stroked` (src/PressToShape.Core/Documents/PathShapeOperations.StrokeToPath.cs:100), `PathShapeOperations.Operands` (src/PressToShape.Core/Documents/PathShapeOperations.cs:202), `LiveShapeGeometry.OutlineOf` (src/PressToShape.Core/Shapes/LiveShapeGeometry.cs:194), `LiveShapeBenchmarks.Wavy` (tests/PressToShape.Benchmarks/LiveShapeBenchmarks.cs:64), `PathOperationBenchmarks.Wavy` (tests/PressToShape.Benchmarks/PathOperationBenchmarks.cs:64)

### Paint (class)

`T:PressToShape.Core.Shapes.Paint`. What fills or strokes a shape: a flat color (PressToShape.Core.Shapes.SolidPaint) or a gradient (PressToShape.Core.Shapes.GradientPaint). No paint is null. Paints are immutable and compare by content.

- used by: `ScreenShape`
- created at no creation site found

### PaletteMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.PaletteMenuCommands`. What the items of the palette menu do. A command is disabled while it cannot run.

- used by: `InspectorViewModel`, `PaletteViewModel`, `PropertiesViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:152), `PaletteMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/PaletteMenuCommands.cs:19)

### PaletteSettingsServices (class)

`T:PressToShape.App.ViewModels.Editor.PaletteSettingsServices`. What the Palettes page of the settings needs from the outside.

- used by: `PalettesSettingsPageViewModel`, `SettingsViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:50)

### PanelPreferences (class)

`T:PressToShape.App.Workspace.PanelPreferences`. Whether the Properties panel of the desktop layout is shown and how wide the user wants it, kept in the settings file. The stored values are untrusted: a missing or damaged value gives the default and a width outside the limits gives the nearest limit, without touching the file. Every real change is saved at once and raises PressToShape.App.Workspace.PanelPreferences.Changed.

- used by: `MenuBarViewModel`
- created at `DesktopShellViewModel.DesktopShellViewModel` (src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs:24)

### PathEditor (class)

`T:PressToShape.App.Workspace.PathEditor`. The path operations on the selection: the boolean operations, Combine and Break Apart. Each success is one history step and the new shapes become the selection. A result that is empty or an operation that fails changes nothing and tells the user why. A command that cannot run has its Can... property false.

- used by: `StatusBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:87)

### PathMenuCommands (class)

`T:PressToShape.App.ViewModels.Editor.PathMenuCommands`. What the items of the Path menu do. A command is disabled while it cannot run. ConvertToPath, ReverseDirection, ConvertTextToPath, StrokeToPath, Simplify and the three merges are optional: a caller without them gets disabled items.

- used by: `ActionsPanelViewModel`, `InspectorViewModel`, `MenuBarViewModel`, `PropertiesViewModel`, `ToolbarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:103), `PathMenuCommands.CreateDisabled` (src/PressToShape.App/ViewModels/Editor/PathMenuCommands.cs:32)

### PathShape (class)

`T:PressToShape.Core.Shapes.PathShape`. A path of line and cubic bezier segments made of one or more sub-paths, each open or closed. The box (PressToShape.Core.Shapes.Shape.X, PressToShape.Core.Shapes.Shape.Y, PressToShape.Core.Shapes.Shape.Width, PressToShape.Core.Shapes.Shape.Height) is the tight bounds of all the curves, and the nodes are stored as fractions of that box (see PressToShape.Core.Shapes.PathNode), so changing the box with with moves, resizes and (with the rotation) turns the whole path, like any other shape. Build one from document coordinates with PressToShape.Core.Shapes.PathShape.Create. A node or a segment is addressed by one flat index that counts across the sub-paths, the first sub-path first (see PressToShape.Core.Shapes.PathShape.Locate). Immutable: change it with with.

- used by: `LiveResult`, `MergePath`, `NodeTarget`, `PathBuffer`
- created at `ProjectFile.BuildPath` (src/PressToShape.Core/IO/ProjectFile.Path.cs:101), `PathShape.Create` (src/PressToShape.Core/Shapes/PathShape.cs:94)

### PenPreferences (class)

`T:PressToShape.App.Workspace.PenPreferences`. The switch "Draw with the pen only", kept in the settings file. A missing or damaged value means it was never decided: it is off, and the app asks at the first pen touch.

- used by: `EditorState`, `PenQuestion`, `SettingsViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `PenPreferences.InMemory` (src/PressToShape.App/Workspace/PenPreferences.cs:32)

### PictureData (class)

`T:PressToShape.Core.Images.PictureData`. An encoded picture as a drawing holds it. Immutable and shared by reference, so copies of an image and undo steps cost nothing. Two instances with the same bytes are equal. Only the header is checked here: decoding is the app's work, and it can still fail.

- used by: `PictureImportResult`, `ScreenImage`
- created at `PictureData.TryCreate` (src/PressToShape.Core/Images/PictureData.cs:66), `PictureData.Missing` (src/PressToShape.Core/Images/PictureData.cs:74)

### PictureHeader (class)

`T:PressToShape.Core.Images.PictureHeader`. What the start of a picture file says about the picture.

- used by: `PictureData`
- created at `PictureMetadata.Header` (src/PressToShape.Core/Images/PictureMetadata.cs:44)

### PresetGroup (class)

`T:PressToShape.App.Workspace.PresetGroup`. A titled group of presets. The name is the English text, translated when it is shown.

- used by: `NewDocumentPresetGroupViewModel`
- created at `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:17), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:37), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:43), `DocumentPresets.Groups` (src/PressToShape.App/Workspace/DocumentPresets.cs:49)

### PropertiesViewModel (class)

`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`. The Brush section: the settings of the tool, which never change the document.

- used by: `BarNumberViewModel`, `SettingsBarViewModel`, `SwatchesViewModel`
- created at `InspectorViewModel.InspectorViewModel` (src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs:29)

### RecentFiles (class)

`T:PressToShape.App.Workspace.RecentFiles`. The list of recently used files, most recent first, kept in the settings file. It holds each path once and at most PressToShape.App.Workspace.RecentFiles.MaxCount paths. The stored value is untrusted: anything that is not a list of paths is ignored. A list that does not persist lives in memory only: it starts empty and is never written, because the paths of a platform whose file references do not survive a restart are of no use later, but they are of use while the app runs.

- used by: `DocumentFileService`, `MenuBarViewModel`, `NewDocumentViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:57)

### RecoveryContent (class)

`T:PressToShape.App.Workspace.RecoveryContent`. A parsed recovery copy. A copy without a document is unreadable; its header may still be there.

- used by: `RecoveryCandidate`
- created at `EditorShellViewModel.Load` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Autosave.cs:150), `RecoveryFile.Read` (src/PressToShape.App/Workspace/RecoveryFile.cs:65), `RecoveryFile.Read` (src/PressToShape.App/Workspace/RecoveryFile.cs:75), `RecoveryFile.Read` (src/PressToShape.App/Workspace/RecoveryFile.cs:80), `RecoveryFile.Read` (src/PressToShape.App/Workspace/RecoveryFile.cs:85), `RecoveryFile.Read` (src/PressToShape.App/Workspace/RecoveryFile.cs:86)

### RecoveryHeader (class)

`T:PressToShape.App.Workspace.RecoveryHeader`. What a recovery copy says about its drawing.

- used by: `RecoveryContent`
- created at `AutosaveController.Prepare` (src/PressToShape.App/Workspace/AutosaveController.cs:153), `RecoveryFile.Read` (src/PressToShape.App/Workspace/RecoveryFile.cs:83)

### RenameDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.RenameDialogHost`. Shows the rename dialog inside the layout. It is closed by its buttons or the Back button (dismiss).

- used by: `GalleryViewModel`
- created at `GalleryViewModel.GalleryViewModel` (src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs:69)

### RingMenuViewModel (class)

`T:PressToShape.App.ViewModels.Editor.RingMenuViewModel`. The state of the ring menu: whether it is open, where, which level of slots it shows, and which slot the pointer or the keyboard is on. The content comes from PressToShape.App.ViewModels.Editor.RingMenuViewModel.Content, so this class knows no commands. It lives as long as the canvas area.

- used by: `CanvasAreaViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:98)

### RingSlotDefinition (class)

`T:PressToShape.App.Workspace.RingSlotDefinition`. One entry of the table that describes a ring menu level: the English name (marked with Localizer.N, translated when shown), the icon, and either a command to run or the entries of a submenu. Exactly one of PressToShape.App.Workspace.RingSlotDefinition.Command and PressToShape.App.Workspace.RingSlotDefinition.Children is set.

- used by: `RingSlotViewModel`
- created at `RingSlotDefinition.WithCommand` (src/PressToShape.App/Workspace/RingSlotDefinition.cs:38), `RingSlotDefinition.WithChildren` (src/PressToShape.App/Workspace/RingSlotDefinition.cs:51)

### ScreenImage (class)

`T:PressToShape.App.Workspace.ScreenImage`. The picture that fills the box of an image.

- used by: `ScreenShape`
- created at `CanvasScene.BuildShape` (src/PressToShape.App/Workspace/CanvasScene.cs:208)

### ScreenLayer (class)

`T:PressToShape.App.Workspace.ScreenLayer`. Shapes that follow each other with the same layer are drawn together and then faded as a whole, for the copies of a generator and for a faded layer of the document.

- used by: `ScreenShape`
- created at `CanvasScene.AddCopies` (src/PressToShape.App/Workspace/CanvasScene.Generator.cs:49), `CanvasScene.AddMirrored` (src/PressToShape.App/Workspace/CanvasScene.Generator.cs:97), `CanvasScene.Build` (src/PressToShape.App/Workspace/CanvasScene.cs:81)

### ScreenMask (class)

`T:PressToShape.App.Workspace.ScreenMask`. A mask group to compose: content and mask are drawn apart and then combined.

- used by: `ScreenShape`
- created at `CanvasScene.AddMasked` (src/PressToShape.App/Workspace/CanvasScene.Mask.cs:90)

### ScreenPath (class)

`T:PressToShape.App.Workspace.ScreenPath`. The outline of a path ready to draw: every node is already in screen pixels, relative to the top left corner of the PressToShape.App.Workspace.ScreenShape that holds it. A segment is a curve if the node it starts at has an out handle or the node it ends at has an in handle, otherwise a line.

- used by: `ScreenShape`
- created at `CanvasScene.BuildPath` (src/PressToShape.App/Workspace/CanvasScene.cs:250)

### ScreenPoint (class)

`T:PressToShape.App.Workspace.ScreenPoint`. A point in screen pixels.

- used by: `ScreenCopyHandle`, `ScreenCopyMarker`, `ScreenGeneratorHandle`, `ScreenGradientHandle`, `ScreenHandle`, `ScreenLabel`, `ScreenLine`, `ScreenMirrorHandle`, `ScreenRadiusHandle`, `ScreenWidthPoint`
- created at `CanvasAreaViewModel.WithGeneratorHint` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Generator.cs:139), `CanvasAreaViewModel.WithGeneratorHint` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Generator.cs:150), `CanvasAreaViewModel.WithGeneratorHint` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Generator.cs:155), `CanvasAreaViewModel.WithMirrorHint` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Mirror.cs:29), `CanvasAreaViewModel.SketchOverlay` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs:158), `CanvasScene.BuildWidthPoints` (src/PressToShape.App/Workspace/CanvasScene.Width.cs:36), `CropOverlay.Build` (src/PressToShape.App/Workspace/CropOverlay.cs:24), `ScreenPolygon.FromBox` (src/PressToShape.App/Workspace/ScreenPolygon.cs:22), `SelectionOverlay.Build` (src/PressToShape.App/Workspace/SelectionOverlay.cs:144), `SelectionOverlay.BuildGradients` (src/PressToShape.App/Workspace/SelectionOverlay.cs:171), `SelectionOverlay.BuildGradients` (src/PressToShape.App/Workspace/SelectionOverlay.cs:183), `SelectionOverlay.BuildSelection` (src/PressToShape.App/Workspace/SelectionOverlay.cs:255), `SelectionOverlay.BuildRadiusHandles` (src/PressToShape.App/Workspace/SelectionOverlay.cs:332)

### ScreenPolygon (class)

`T:PressToShape.App.Workspace.ScreenPolygon`. A closed shape of straight lines in screen pixels, for example the turned outline of a shape. Always four points here.

- used by: `CropOverlay`, `SelectionOverlay`
- created at `CanvasAreaViewModel.SketchOverlay` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs:159), `ScreenPolygon.FromBox` (src/PressToShape.App/Workspace/ScreenPolygon.cs:27)

### ScreenShape (class)

`T:PressToShape.App.Workspace.ScreenShape`. A shape ready to draw: position, size and stroke width are already in screen pixels. PressToShape.App.Workspace.ScreenShape.Stroke is null when nothing should be stroked, which includes a stroke width of zero.

- used by: `CropOverlay`, `LiveChildOutline`
- created at `CanvasScene.AddMasked` (src/PressToShape.App/Workspace/CanvasScene.Mask.cs:79), `CanvasScene.BuildShape` (src/PressToShape.App/Workspace/CanvasScene.cs:191), `CanvasScene.BuildSketch` (src/PressToShape.App/Workspace/CanvasScene.cs:93)

### ScreenSketch (class)

`T:PressToShape.App.Workspace.ScreenSketch`. The pixels of a sketch layer on the screen.

- used by: `Operation`
- created at `CanvasScene.BuildSketch` (src/PressToShape.App/Workspace/CanvasScene.cs:95)

### ScreenText (class)

`T:PressToShape.App.Workspace.ScreenText`. A text ready to draw: its lines and the font, with sizes already in screen pixels.

- used by: `ScreenShape`
- created at `CanvasScene.BuildText` (src/PressToShape.App/Workspace/CanvasScene.cs:221)

### SelectionEditor (class)

`T:PressToShape.App.Workspace.SelectionEditor`. Edits that work on the selected shapes and do not need the mouse: select all, deselect, copy, cut, paste, duplicate (and, in the same class, nudging and property edits). Every change of the document is one history step.

- used by: `CanvasAreaViewModel`, `InspectorViewModel`, `PropertiesViewModel`
- created at `CanvasAreaViewModel.CanvasAreaViewModel` (src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.cs:55), `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:84), `InspectorViewModel.InspectorViewModel` (src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs:29), `ShapeOperationBenchmarks.Setup` (tests/PressToShape.Benchmarks/ShapeOperationBenchmarks.cs:47)

### SettingsBarViewModel (class)

`T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`. The settings bar of the tablet: the few settings that fit what is selected or which tool is active. Values and rules are those of the PressToShape.App.ViewModels.Editor.PropertiesViewModel and the PressToShape.App.Workspace.NodeEditor; this class only decides what is shown.

- used by: `ToolMenuViewModel`
- created at `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:61)

### SettingsDialogHost (class)

`T:PressToShape.App.ViewModels.Tablet.SettingsDialogHost`. Shows the settings inside the layout. They are closed by OK, by Cancel or by dismiss.

- used by: `OverlaySettingsDialogs`, `TabletShellViewModel`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:118), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:55)

### SettingsViewModel (class)

`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`. The content of the settings window: a copy of the user settings that the user edits, and the rules for applying it. Nothing reaches PressToShape.App.Workspace.SnapPreferences or the language before PressToShape.App.ViewModels.Editor.SettingsViewModel.Apply (the window has OK and Cancel). The categories, the navigation and the commands are in the other part of this class.

- used by: `CanvasSettingsPageViewModel`, `GeneralSettingsPageViewModel`, `SnappingSettingsPageViewModel`
- created at `EditorShellViewModel.OpenSettingsAsync` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Settings.cs:30)

### Shape (class)

`T:PressToShape.Core.Shapes.Shape`. A drawable shape with a position, a size and an appearance. Immutable: change it with with. Values are validated on creation and on with.

- used by: `Found`, `Node`, `ShapeLocation`
- created at no creation site found

### SimplifySession (class)

`T:PressToShape.App.Workspace.SimplifySession`. Simplify while its bar is open: the paths of the selection are tried out at a strength and shown on the canvas. The document only changes with PressToShape.App.Workspace.SimplifySession.ApplyAsync. A change of the document, the selection or the tool closes the session.

- used by: `CanvasAreaViewModel`, `SimplifyBarViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:100)

### SketchImages (class)

`T:PressToShape.App.Controls.SketchImages`. The images of the sketch tiles a canvas shows, so that a tile is copied and uploaded once. Only the tiles of the drawing as it is keep an image. Undo holds many more tiles, and an image and a texture for each of them would take several times their memory.

- used by: `Operation`
- created at `DocumentCanvasControl._sketchImages` (src/PressToShape.App/Controls/DocumentCanvasControl.cs:476)

### SketchPicture (class)

`T:PressToShape.Core.Sketching.SketchPicture`. Pixels that are not on a raster: red, green, blue and alpha row by row, the colors multiplied by the alpha. Immutable.

- used by: `FloatingSketch`, `ScreenFloating`
- created at `SketchReferenceEditor.Empty` (src/PressToShape.App/Workspace/SketchReferenceEditor.cs:15), `SketchPicture.TryDecode` (src/PressToShape.Core/Sketching/SketchPicture.cs:45), `SketchSelection.Cut` (src/PressToShape.Core/Sketching/SketchSelection.cs:84)

### SketchPreferences (class)

`T:PressToShape.App.Workspace.SketchPreferences`. The color of the sketch tools and the sizes of pencil and eraser, kept in the settings file. The stored values are untrusted: a missing or invalid value gives the default for that value. Every real change raises PressToShape.App.Workspace.SketchPreferences.Changed.

- used by: `EditorState`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `EditorState.EditorState` (src/PressToShape.App/Workspace/EditorState.cs:33)

### SketchRaster (class)

`T:PressToShape.Core.Sketching.SketchRaster`. The pixels of a sketch layer, as tiles that exist only where something is drawn. Immutable. Pixel (0, 0) of the tile at (0, 0) lies at PressToShape.Core.Sketching.SketchRaster.Left, PressToShape.Core.Sketching.SketchRaster.Top in the document.

- used by: `Placement`, `ScreenSketch`, `SketchPreview`, `SketchSession`
- created at `SketchRaster.ForArtboard` (src/PressToShape.Core/Sketching/SketchRaster.cs:48), `SketchRaster.Create` (src/PressToShape.Core/Sketching/SketchRaster.cs:53)

### SketchSession (class)

`T:PressToShape.Core.Sketching.SketchSession`. Painting on a raster. A tile is copied into a bitmap the first time it is touched, and PressToShape.Core.Sketching.SketchSession.Commit returns a new raster; the raster it was opened on stays as it is. Nothing is painted outside the artboard.

- used by: `EraserBrush`, `PencilBrush`, `SketchStroke`
- created at `EditorState.Placed` (src/PressToShape.App/Workspace/EditorState.Placement.cs:181), `SketchInteraction.Fill` (src/PressToShape.App/Workspace/SketchInteraction.cs:119), `SketchInteraction.Cut` (src/PressToShape.App/Workspace/SketchInteraction.cs:140), `SketchInteraction.Paint` (src/PressToShape.App/Workspace/SketchInteraction.cs:160)

### SnapCandidate (class)

`T:PressToShape.App.Workspace.SnapCandidate`. A snap that a smart guide offers on one axis: move the dragged box by Offset and show the Markers. PressToShape.App.Workspace.Snapper compares it with the other snaps of that axis.

- used by: `AxisSnap`
- created at `SmartSnap.EqualSize` (src/PressToShape.App/Workspace/SmartSnap.cs:126), `SmartSnap.Add` (src/PressToShape.App/Workspace/SmartSnap.cs:142)

### SnapPreferences (class)

`T:PressToShape.App.Workspace.SnapPreferences`. The grid, snapping and ruler switches and the grid spacing, kept in the settings file. They are user settings, not part of the document. The stored values are untrusted: a missing, damaged or invalid value gives the default for that value. A setter that gets an invalid spacing keeps the old one. Every real change is saved at once and raises PressToShape.App.Workspace.SnapPreferences.Changed.

- used by: `EditorState`, `SettingsViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:55), `SnapPreferences.InMemory` (src/PressToShape.App/Workspace/SnapPreferences.cs:67)

### StorageFileRegistry (class)

`T:PressToShape.App.Services.StorageFileRegistry`. Remembers the files that the platform's file picker returned, and hands out a text reference for each. The rest of the app works with file paths as text, but the Android picker gives no path, only a handle. A reference looks like storage:<id>/<file name>, so code that shows "the name after the last slash" shows the real file name. References only live as long as the app runs.

- used by: `AvaloniaFileDialogs`, `StorageFileStore`
- created at `AppLayout.CreateTabletShell` (src/PressToShape.App/AppLayout.cs:116)

### StrokeDash (class)

`T:PressToShape.Core.Shapes.StrokeDash`. How a stroke is broken into dashes. All lengths are multiples of the stroke width, so a pattern grows with the line. Immutable and compared by value; the default is a solid line.

- used by: `ScreenShape`
- created at `StrokeDash.Dashed` (src/PressToShape.Core/Shapes/StrokeDash.cs:27), `StrokeDash.Dotted` (src/PressToShape.Core/Shapes/StrokeDash.cs:29), `StrokeDash.DashDot` (src/PressToShape.Core/Shapes/StrokeDash.cs:31), `StrokeDash.Custom` (src/PressToShape.Core/Shapes/StrokeDash.cs:43)

### SvgImportOptions (class)

`T:PressToShape.Core.IO.Svg.SvgImportOptions`. _(no documentation)_

- used by: `SvgReading`
- created at `SvgLoader.ReadAsync` (src/PressToShape.App/Workspace/SvgLoader.cs:39)

### SvgLoader (class)

`T:PressToShape.App.Workspace.SvgLoader`. Reads SVG files and texts for opening, importing and pasting, off the calling context, and words what the user is told about them.

- used by: `DocumentFileService`, `GalleryViewModel`, `ImageImport`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:93), `GalleryViewModel.GalleryViewModel` (src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs:72), `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:84), `DocumentFileService.DocumentFileService` (src/PressToShape.App/Workspace/DocumentFileService.cs:70)

### SvgMatrix (class)

`T:PressToShape.Core.IO.Svg.SvgMatrix`. A transform as SVG writes it: x' = A x + C y + E and y' = B x + D y + F.

- used by: `SvgScope`
- created at `SvgMatrix.Translate` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:10), `SvgMatrix.Scale` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:12), `SvgMatrix.Rotate` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:17), `SvgMatrix.Times` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:39), `SvgMatrix.Parse` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:67), `SvgMatrix.Parse` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:74), `SvgMatrix.Parse` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:75), `SvgMatrix.Identity` (src/PressToShape.Core/IO/Svg/SvgMatrix.cs:8), `SvgReading.Fit` (src/PressToShape.Core/IO/Svg/SvgReading.cs:408)

### SvgStyle (class)

`T:PressToShape.Core.IO.Svg.SvgStyle`. The values of the style properties that hold for one element.

- used by: `SvgScope`
- created at `SvgStyle.Empty` (src/PressToShape.Core/IO/Svg/SvgStyles.cs:24), `SvgStyle.Child` (src/PressToShape.Core/IO/Svg/SvgStyles.cs:44)

### SwatchesViewModel (class)

`T:PressToShape.App.ViewModels.Editor.SwatchesViewModel`. The fill and stroke squares of the tool column. They show and change what the Appearance section of the Properties panel does (the selection, or the next shapes when nothing is selected) through the PressToShape.App.ViewModels.Editor.PropertiesViewModel, so there is one source of truth.

- used by: `ToolboxViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:153)

### TabletPanelViewModel (class)

`T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`. The panel of the tablet layout, which floats over the canvas and shows one of the inspector's tabs (Properties, Layers or History) while it is open. A toolbar icon toggles it. The shown tab is kept in PressToShape.App.ViewModels.Editor.InspectorViewModel.SelectedTab, as on the desktop.

- used by: `PanelButtonViewModel`, `SettingsBarViewModel`, `TabletToolbarViewModel`
- created at `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:60)

### TextShape (class)

`T:PressToShape.Core.Shapes.TextShape`. A text with one font setting for the whole object. Point text (PressToShape.Core.Shapes.TextShape.IsArea false) grows with its content and its box is the measured extent, which the app writes after each measure. Area text wraps at the width of its box. The model does not measure or wrap, see ITextMeasurer.

- used by: `TextEditSession`
- created at `TextDefaults.NewText` (src/PressToShape.App/Workspace/TextDefaults.cs:40), `ProjectFile.BuildText` (src/PressToShape.Core/IO/ProjectFile.Text.cs:33), `SvgReading.Placed` (src/PressToShape.Core/IO/Svg/SvgReading.Text.cs:151)

### ToolDefinition (class)

`T:PressToShape.App.Workspace.ToolDefinition`. Display data for one tool: name, optional single-key shortcut, icon, and the layers it works on.

- used by: `ToolItemViewModel`
- created at `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:13), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:14), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:15), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:16), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:17), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:18), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:19), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:20), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:21), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:22), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:23), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:24), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:25), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:26), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:27), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:28), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:29), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:30), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:31), `ToolDefinitions.All` (src/PressToShape.App/Workspace/ToolDefinitions.cs:32)

### ToolFavorites (class)

`T:PressToShape.App.Workspace.ToolFavorites`. The favorite tools of the tablet layout, one set for layers of shapes and one for sketch layers, in the order they were pinned and kept in the settings file. The stored values are untrusted: a missing or damaged value gives the defaults, and entries that are unknown, twice there, of the other layer type or beyond PressToShape.App.Workspace.ToolFavorites.Limit are skipped. An empty list stays empty. Every change is saved at once.

- used by: `FavoriteToolsViewModel`, `ToolMenuViewModel`
- created at `TabletShellViewModel.TabletShellViewModel` (src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.cs:62)

### ToolItemViewModel (class)

`T:PressToShape.App.ViewModels.Editor.ToolItemViewModel`. One button of the tool column.

- used by: `ToolMenuEntry`
- created at `ToolboxViewModel.ToolboxViewModel` (src/PressToShape.App/ViewModels/Editor/ToolboxViewModel.cs:27)

### ToolboxViewModel (class)

`T:PressToShape.App.ViewModels.Editor.ToolboxViewModel`. State of the tool column: tool list, active tool, shortcut lookup, and the color squares below the tools.

- used by: `FavoriteToolsViewModel`, `ToolMenuViewModel`
- created at `EditorShellViewModel.EditorShellViewModel` (src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs:153)

### ViewModelBase (class)

`T:PressToShape.App.ViewModels.ViewModelBase`. _(no documentation)_

- used by: `SettingsCategoryViewModel`
- created at no creation site found

### WidthPointRef (class)

`T:PressToShape.App.Workspace.WidthPointRef`. One width point of a path: the shape, the sub-path and the index of the point on it.

- used by: `WidthHit`, `WidthPointGeometry`
- created at `WidthHandles.LineAt` (src/PressToShape.App/Workspace/WidthHandles.cs:154), `WidthHandles.Of` (src/PressToShape.App/Workspace/WidthHandles.cs:68)

## Container registrations

no container registrations found; services are created by hand in `ActionsPanelViewModel.ActionsPanelViewModel`, `ActionsTabViewModel.ActionsTabViewModel`, `AlignPreferences.InMemory`, `AppLayout.Choose`, `AppLayout.CreateFileAssociation`, `AppLayout.CreateTabletShell`, `Appearance.Default`, `AreaCut.Box`, `AreaCut.Cut`, `AreaCut.Parts`, `AreaCut.Pieces`, `AreaCut.Polyline`, `AreaCut.Ring`, `AreaCut.Tip`, `AutosaveController.Prepare`, `AxisJoin.Loop`, `AxisJoin.Reflected`, `AxisJoin.Seam`, `AxisSplit.Cut`, `AxisSplit.Joint`, `AxisSplit.OnAxisExactly`, `Bezier.ExtremaBounds`, `Bezier.Split`, `BrushPreferences.InMemory`, `BrushPreview.End`, `BrushPreview.Piece`, `BrushPreview.Rebuild`, `BrushStrokes.Dot`, `BrushStrokes.LinePreview`, `CanvasAreaViewModel.CanvasAreaViewModel`, `CanvasAreaViewModel.SketchOverlay`, `CanvasAreaViewModel.WithGeneratorHint`, `CanvasAreaViewModel.WithMirrorHint`, `CanvasInteraction.BrushOptions`, `CanvasInteraction.ResizedBox`, `CanvasInteraction.ShowCropDrag`, `CanvasInteraction.SnappedDrawPoint`, `CanvasInteraction.SnappedHandle`, `CanvasInteraction.SnappedMove`, `CanvasInteraction.StartExtension`, `CanvasScene.AddCopies`, `CanvasScene.AddMasked`, `CanvasScene.AddMirrored`, `CanvasScene.Build`, `CanvasScene.BuildPath`, `CanvasScene.BuildShape`, `CanvasScene.BuildSketch`, `CanvasScene.BuildText`, `CanvasScene.BuildWidthPoints`, `CanvasScene.Overlap`, `Color.FromRgb`, `ContainerOperations.Expand`, `CoreColorConverter.ToCore`, `CrashReporting.CreateStore`, `CropOverlay.Build`, `CubicFitter.Build`, `CubicFitter.FitRun`, `CubicFitter.Generate`, `CurveFitting.Build`, `CurveFitting.Curve`, `CurveFitting.Lines`, `CutPaths.FromSegments`, `CutTool.Break`, `CutTool.Erase`, `CutTool.Slice`, `CutTool.SmoothSlice`, `CutTool.With`, `DesktopShellViewModel.CreateHelpCommands`, `DesktopShellViewModel.DesktopShellViewModel`, `Document.Create`, `DocumentCanvasControl._sketchImages`, `DocumentFileService.DocumentFileService`, `DocumentPresets.Groups`, `EditorShellViewModel.EditorShellViewModel`, `EditorShellViewModel.Load`, `EditorShellViewModel.OpenSettingsAsync`, `EditorState.EditorState`, `EditorState.Placed`, `EmbeddedCatalogSource.EmbeddedCatalogSource`, `GalleryViewModel.GalleryViewModel`, `GalleryViewModel.ItemOf`, `GeneratorBenchmarks.Setup`, `GeneratorColors.Blend`, `GeneratorColorsViewModel.CreateItem`, `GeneratorCopies.BoundsOf`, `GeneratorMenuCommands.CreateDisabled`, `GeneratorOperations.Expand`, `GeneratorOperations.Make`, `GeneratorPanelViewModel.CountField`, `GeneratorPanelViewModel.Field`, `GradientBenchmarks.Setup`, `GradientGeometry.ColorOfStops`, `GradientHandles.BoxOf`, `GradientViewModel.GradientViewModel`, `GroupOperations.Group`, `GroupShape.BoxOfGroup`, `GroupShape.BoxOfMask`, `GroupShape.UnionOfBounds`, `HexColor.TryParse`, `HexColorBox.ShowColor`, `ImageCrop.Full`, `ImageImport.ImportAsync`, `InspectorViewModel.InspectorViewModel`, `LayerEditor.Add`, `LayerEditor.AddSketch`, `LayersViewModel.LayersViewModel`, `LiveShapeBenchmarks.NewShape`, `LiveShapeBenchmarks.Nodes`, `LiveShapeBenchmarks.Wavy`, `LiveShapeGeometry.OutlineOf`, `LiveShapeGradients.Turned`, `LiveShapeMenuCommands.CreateDisabled`, `LiveShapeOperations.Make`, `LocalDrawingLibrary.Entry`, `LocalRecoveryStore.ClaimOrphans`, `LocalRecoveryStore.CreateSlot`, `LocalizationHost.Localizer`, `MaskBenchmarks.Setup`, `MaskBenchmarks.Star`, `MaskGeometry.DrawnArea`, `MaskMenuCommands.CreateDisabled`, `MaskOperations.Make`, `MenuItemViewModel.Checkable`, `MenuItemViewModel.Fixed`, `MenuItemViewModel.Item`, `MenuItemViewModel.Separator`, `MenuItemViewModel.Submenu`, `MenuItemViewModel.Toggle`, `MirrorBenchmarks.Setup`, `MirrorGeometry.BoundsOf`, `MirrorMenuCommands.CreateDisabled`, `MirrorOperations.Make`, `MirrorPanelViewModel.Field`, `Mixed.Of`, `NodeBuilder.ToNode`, `ObjectMenuCommands.CreateDisabled`, `PaintBrushes.Create`, `PaletteFile.ParseHex`, `PaletteMenuCommands.CreateDisabled`, `PathEditing.Continue`, `PathEditing.Fitted`, `PathEditing.InsertNode`, `PathEditing.WithIn`, `PathEditing.WithOut`, `PathExtension.Append`, `PathExtension.Close`, `PathExtension.Reversed`, `PathExtension.Trim`, `PathMenuCommands.CreateDisabled`, `PathMerge.InFrameOf`, `PathMerge.Merged`, `PathNodeEditing.Aligned`, `PathNodeEditing.BendSegment`, `PathNodeEditing.CurveSegment`, `PathNodeEditing.MoveHandle`, `PathNodeEditing.MoveNodes`, `PathNodeEditing.SetNodeType`, `PathNodeEditing.StraightenSegment`, `PathNodeEditing.WithType`, `PathOperationBenchmarks.Wavy`, `PathReversal.Swapped`, `PathShape.BuildSegments`, `PathShape.Create`, `PathShape.TightBounds`, `PathShape.ToDocumentNodes`, `PathShape.WithRotationApplied`, `PathShapeOperations.Operands`, `PathShapeOperations.ReplaceInPlace`, `PathShapeOperations.Stroked`, `PenDrawing.Drag`, `PenDrawing.Press`, `PenDrawing.PreviewShape`, `PenPreferences.InMemory`, `PictureData.Missing`, `PictureData.TryCreate`, `PictureMetadata.Header`, `PictureSampler.ColorAt`, `PressToShapeApp.Initialize`, `PressToShapeApp.OnFrameworkInitializationCompleted`, `PressToShapeApp.PressToShapeApp`, `PressToShapeApp._incoming`, `PressToShapeApp._incomingDrawings`, `ProcessAppLauncher.ProcessAppLauncher`, `ProjectFile.Build`, `ProjectFile.BuildGenerator`, `ProjectFile.BuildGroup`, `ProjectFile.BuildImage`, `ProjectFile.BuildMask`, `ProjectFile.BuildMirror`, `ProjectFile.BuildPath`, `ProjectFile.BuildText`, `ProjectFile.TryParseColor`, `ProjectFile.TryReadAppearance`, `PropertiesViewModel.PropertiesViewModel`, `RecoveryFile.Read`, `RingSlotDefinition.WithChildren`, `RingSlotDefinition.WithCommand`, `Run.Skip`, `ScreenPolygon.FromBox`, `SelectionAlignment.SelectionBounds`, `SelectionBounds.Union`, `SelectionEditor.AlignSelection`, `SelectionOverlay.Build`, `SelectionOverlay.BuildGradients`, `SelectionOverlay.BuildRadiusHandles`, `SelectionOverlay.BuildSelection`, `Shape.Bounds`, `Shape.RotatedBounds`, `ShapeConversion.FromEllipse`, `ShapeConversion.FromRectangle`, `ShapeOperationBenchmarks.Setup`, `ShapeTree.Find`, `ShapeTree.RemoveIn`, `SketchInteraction.Cut`, `SketchInteraction.Fill`, `SketchInteraction.Paint`, `SketchPicture.TryDecode`, `SketchPreferences.SketchPreferences`, `SketchRaster.Create`, `SketchRaster.ForArtboard`, `SketchReferenceEditor.Empty`, `SketchReferenceEditor.Float`, `SketchSelection.Cut`, `SmartSnap.Add`, `SmartSnap.EqualSize`, `SnapPreferences.InMemory`, `StatusBarViewModel.StatusBarViewModel`, `StrokeDash.Custom`, `StrokeDash.DashDot`, `StrokeDash.Dashed`, `StrokeDash.Dotted`, `StrokeOutliner.Straightened`, `SvgColor.Function`, `SvgColor.Hex`, `SvgColor.Parse`, `SvgExport.WriteFillOrStroke`, `SvgImportResult.ToDocument`, `SvgLoader.ReadAsync`, `SvgMatrix.Identity`, `SvgMatrix.Parse`, `SvgMatrix.Rotate`, `SvgMatrix.Scale`, `SvgMatrix.Times`, `SvgMatrix.Translate`, `SvgReading.AddLoose`, `SvgReading.Around`, `SvgReading.Cropped`, `SvgReading.Ellipse`, `SvgReading.Fit`, `SvgReading.Gradient`, `SvgReading.Group`, `SvgReading.Image`, `SvgReading.MaskShape`, `SvgReading.Node`, `SvgReading.Paint`, `SvgReading.Placed`, `SvgReading.ReadLayer`, `SvgReading.ReadRoot`, `SvgReading.Rectangle`, `SvgReading.ViewBox`, `SvgReading.White`, `SvgReading.Wrapped`, `SvgStyle.Child`, `SvgStyle.Empty`, `TabletShellViewModel.AttachIncoming`, `TabletShellViewModel.TabletShellViewModel`, `TextDefaults.NewText`, `ToolDefinitions.All`, `ToolboxViewModel.ToolboxViewModel`, `WidthHandles.LineAt`, `WidthHandles.Of`, `WidthStrokeBenchmarks.Setup`, `WidthStrokeBenchmarks._appearance`, `Writing.Inverted`.
