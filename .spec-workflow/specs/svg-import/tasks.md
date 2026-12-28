# Tasks Document: SVG import

- [x] 1. Read path data, transforms, colors and lengths
  - Files: src/PressToShape.Core/IO/Svg/SvgPathData.cs, src/PressToShape.Core/IO/Svg/SvgValues.cs (transform, color, length), tests/PressToShape.Core.Tests/SvgValueTests.cs
  - All path commands, relative and absolute, arcs as cubics; bad data stops at the last good command
  - 2 by 3 matrix: parse, multiply, split into move, turn, scale and slant
  - Color names and functions; units at 96 px per inch and percentages
  - _Leverage: Shapes/DocumentSubPath.cs, Shapes/Color.cs, Geometry/Cubic.cs_
  - _Requirements: R1.2, R4.1, R4.7_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for geometry and parsing | Task: Write the path data, transform, color and length readers, see design.md and requirements R1.2, R4.1, R4.7 | Restrictions: No packages; invariant culture; no exceptions for bad input | Success: Tests cover every command, arc flags, matrix splitting with slant and mirror, and bad input. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 2. Read styles and style sheets
  - Files: src/PressToShape.Core/IO/Svg/SvgStyles.cs, tests/PressToShape.Core.Tests/SvgStyleTests.cs
  - Presentation attributes, style attributes and `<style>` rules with type, class and id selectors
  - CSS order of weight and inheritance; other selectors become a note
  - _Leverage: src/PressToShape.Core/IO/Svg/SvgValues.cs_
  - _Requirements: R4.2, R5.1_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for CSS | Task: Resolve the style of an element, see design.md and requirements R4.2, R5.1 | Restrictions: No CSS library; no @import or url() loading | Success: Tests cover weight, inheritance, lists of selectors and ignored rules. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 3. Reader frame: file, limits, page, layers and groups
  - Files: src/PressToShape.Core/IO/Svg/SvgImport.cs, src/PressToShape.Core/IO/Svg/SvgImportResult.cs (result, note, error), tests/PressToShape.Core.Tests/SvgImportTests.cs
  - ReadAsync: gzip, XML without resolver, entity cap, limits, root and page size, Inkscape layers, groups, hidden, locked, opacity
  - Result with notes counted by type; errors instead of exceptions
  - _Leverage: IO/SvgExport.cs, IO/ProjectFileResult.cs, Documents/Layer.cs_
  - _Requirements: R1.2, R1.3, R1.4, R4.6, R5.1, R5.4, R5.5_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for robust file formats | Task: Build the reader frame and its result types, see design.md and requirements R1.2, R1.3, R1.4, R4.6, R5.1, R5.4, R5.5 | Restrictions: Nothing is loaded from files or network; size is checked while unpacking, not after | Success: Hostile files (deep nesting, entity bomb, gzip bomb) give an error; page size from width, height, viewBox or content. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 4. Read shapes, paths, use and nested svg
  - Files: src/PressToShape.Core/IO/Svg/SvgImport.Shapes.cs, tests/PressToShape.Core.Tests/SvgImportShapeTests.cs
  - rect, circle, ellipse, line, polyline, polygon, path, use, switch, nested svg
  - Transforms applied into the geometry; slant dropped and noted for rect and ellipse; paths exact
  - _Leverage: Shapes/RectangleShape.cs, Shapes/PathShape.cs (Create), Shapes/RoundedRectangleGeometry.cs_
  - _Requirements: R4.1, R4.7_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for vector geometry | Task: Turn the SVG elements into shapes by the Mapping Rules of the design, see design.md and requirements R4.1, R4.7 | Restrictions: use never expands into itself and stays within the object limit | Success: Tests cover each element, transforms, uneven corner radii, mirrored and slanted input. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 5. Read fills, strokes and gradients
  - Files: src/PressToShape.Core/IO/Svg/SvgImport.Paint.cs, tests/PressToShape.Core.Tests/SvgImportPaintTests.cs
  - Solid paints with alpha, stroke width, cap, join, dashes, opacity
  - Linear and radial gradients with href, units and gradientTransform as box fractions; spreadMethod noted; patterns noted
  - _Leverage: Shapes/GradientPaint.cs, Shapes/GradientGeometry.cs, Shapes/StrokeDash.cs, IO/SvgExport.Gradient.cs_
  - _Requirements: R4.2, R5.1_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for 2D graphics | Task: Map paint and stroke properties to Appearance, see design.md and requirements R4.2, R5.1 | Restrictions: A transformed gradient must look the same, also on a box that is not square | Success: Tests compare sampled gradient colors before and after; dash presets and long patterns covered. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 6. Read text and pictures
  - Files: src/PressToShape.Core/IO/Svg/SvgImport.Text.cs, src/PressToShape.Core/IO/Svg/SvgImport.Image.cs, tests/PressToShape.Core.Tests/SvgImportTextImageTests.cs
  - text and tspan in the first style, lines as line breaks, anchor and baseline kept with the measurer; mixed styles noted
  - Data URI pictures through the picture function; linked ones noted by name; slant dropped
  - _Leverage: Shapes/TextShape.cs, Shapes/ITextMeasurer.cs, Shapes/ImageShape.cs, IO/SvgExport.Text.cs, IO/SvgExport.Image.cs_
  - _Requirements: R4.3, R4.4, R4.7, R5.1, R5.3_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for text layout | Task: Read text and embedded pictures, see design.md and requirements R4.3, R4.4, R4.7, R5.1, R5.3 | Restrictions: Never read a linked file | Success: Tests use a fake measurer and fake pictures and cover anchors, multiple lines, mixed styles and linked pictures. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 7. Read clip paths and masks
  - Files: src/PressToShape.Core/IO/Svg/SvgImport.Mask.cs, tests/PressToShape.Core.Tests/SvgImportMaskTests.cs
  - clipPath to a clipping mask (several shapes as one path), mask to an opacity mask, filters and markers noted
  - _Leverage: Masking/MaskSettings.cs, IO/SvgExport.Mask.cs_
  - _Requirements: R4.5, R5.1_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for SVG | Task: Read clip paths and masks, see design.md and requirements R4.5, R5.1 | Restrictions: Cycles of references must end | Success: Tests cover clip, mask, nested and self-referencing cases. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 8. Round trip with our export
  - Files: tests/PressToShape.Core.Tests/SvgRoundTripTests.cs, src/PressToShape.Core/IO/Svg/SvgImport.cs (fixes)
  - Export then import every shape type, gradients, dashes, masks, clip groups, text, pictures, generators, mirrors and live shapes; fix what differs
  - _Leverage: IO/SvgExport.cs, existing export tests_
  - _Requirements: R4.8_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Prove that our own exports look the same after import, see design.md and requirements R4.8 | Restrictions: Do not change the export | Success: Geometry and colors match within tolerance. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 9. Load SVG in the App
  - Files: src/PressToShape.App/Workspace/SvgLoader.cs, src/PressToShape.App/Translations/de.po, tests/PressToShape.App.Tests/SvgLoaderTests.cs
  - Runs the reader off the UI thread with the measurer and picture importer; words errors and the one message of notes; tells whether bytes or text are SVG
  - _Leverage: src/PressToShape.App/Services/IPictureImporter.cs, Services/AvaloniaTextMeasurer.cs, Workspace/ProjectFileReasons.cs, Localization_
  - _Requirements: R5.1, R5.2, R5.4, R5.5_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for MVVM | Task: Write the loader that the three uses share, see design.md and requirements R5.1, R5.2, R5.4, R5.5 | Restrictions: All texts translated; no blocking waits | Success: Tests cover messages, plural counts and detection. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 10. Open an SVG on the desktop
  - Files: src/PressToShape.App/Workspace/DocumentFileService.cs, src/PressToShape.App/Services/AvaloniaFileDialogs.cs, tests/PressToShape.App.Tests/SvgOpenTests.cs
  - Open, start file and the New dialog's Open file take .svg and .svgz; new unsaved, not dirty drawing; Save As suggests the SVG's name; no recent entry
  - _Leverage: DocumentFileService.TryOpenFileAsync, DocumentSession, PaletteLibrary.ForNewDrawing_
  - _Requirements: R1.1, R1.5_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for MVVM | Task: Open SVG files as new drawings, see design.md and requirements R1.1, R1.5 | Restrictions: The SVG is never written | Success: Tests cover open, save, close and a refused file. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 11. Import into the open drawing
  - Files: src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Images.cs, src/PressToShape.App/Services/AvaloniaFileDialogs.cs, tests/PressToShape.App.Tests/SvgImportCommandTests.cs
  - The import command takes pictures and SVG; SVG layers go above the active layer in one history step with numbers and fresh names
  - _Leverage: Workspace/ImageImport.cs, Documents/LayerOperations.Insert, ObjectNumbering, Workspace/LayerEditor.cs_
  - _Requirements: R2.1, R2.3, R2.4_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for MVVM | Task: Extend Import for SVG, see design.md and requirements R2.1, R2.3, R2.4 | Restrictions: Artboard size unchanged; a failed import leaves the drawing as it was | Success: Tests cover one undo step, layer order and mixed selections of files. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 12. Rename the command to Import and take dropped SVG
  - Files: src/PressToShape.App/Views (desktop menu and toolbar, tablet actions), src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel (drop), src/PressToShape.App/Translations/de.po
  - 'Import Image…' becomes 'Import…' everywhere; drop accepts SVG and does what Import does
  - _Leverage: Views/Editor/CanvasAreaView.Drop.cs, TranslationConsistencyTests_
  - _Requirements: R2.1, R2.2_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Update the labels and the drop path, see design.md and requirements R2.1, R2.2 | Restrictions: No clashing menu mnemonics; no obsolete translations | Success: Translation and view tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 13. Paste SVG text
  - Files: src/PressToShape.App/Services/ISystemClipboard.cs and AvaloniaSystemClipboard.cs, src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Paste.cs, tests/PressToShape.App.Tests/SvgPasteTests.cs
  - ReadTextAsync; own copy first, then pictures, then SVG text; layers flattened onto the active layer, centered, selected; Paste enabled for SVG text
  - _Leverage: Workspace/SelectionEditor.cs, ShapeClipboard_
  - _Requirements: R3.1, R3.2_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for MVVM | Task: Paste SVG markup, see design.md and requirements R3.1, R3.2 | Restrictions: Other text keeps today's behavior; a sketch or locked layer takes no shapes | Success: Tests cover precedence, centering, one undo step. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 14. Tablet gallery Import and shared drawings
  - Files: src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.cs, tests/PressToShape.App.Tests/SvgGalleryImportTests.cs
  - Gallery Import and received drawings turn SVG into a .p2s drawing named after the file
  - _Leverage: GalleryViewModel.ImportFileAsync, AddSharedDrawingAsync_
  - _Requirements: R1.1, R1.5_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for MVVM | Task: Accept SVG in the gallery, see design.md and requirements R1.1, R1.5 | Restrictions: A drawing too large to save is refused with a message | Success: Tests cover import, shared SVG and errors. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 15. Android: Open with and share
  - Files: src/PressToShape.Android/MainActivity.cs, src/PressToShape.Android/SharedFiles.cs
  - View filter for image/svg+xml; shared SVG files go the drawing way
  - _Leverage: MainActivity.Receive, SharedFiles.ReadDrawing_
  - _Requirements: R1.1_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Android developer | Task: Send SVG files to the gallery, see design.md and requirements R1.1 | Restrictions: Shared pictures behave as before; no emulator | Success: Release build passes. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 16. Linux Open with for SVG
  - Files: src/PressToShape.App/Services/LinuxFileAssociation.cs, src/PressToShape.App/AppLayout.cs or the desktop start, tests/PressToShape.App.Tests/LinuxFileAssociationTests.cs
  - Launcher name and MIME types as parameters; a second NoDisplay launcher for SVG; no default is set
  - _Leverage: Services/LinuxFileAssociation.cs, IFileAssociation_
  - _Requirements: R6.2, R6.3_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer for Linux desktop | Task: Add the SVG registration, see design.md and requirements R6.2, R6.3 | Restrictions: The .p2s files stay byte for byte as before | Success: Tests cover both independently. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 17. Preferences switch for SVG
  - Files: src/PressToShape.App/ViewModels/Editor/SettingsViewModel.cs and its view, src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Settings.cs, src/PressToShape.App/Translations/de.po
  - Second switch, Linux only, off by default, with its own error messages
  - _Leverage: The .p2s switch_
  - _Requirements: R6.1, R6.3_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the switch, see design.md and requirements R6.1, R6.3 | Restrictions: Cancel changes nothing | Success: Settings tests cover on, off and failure. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 18. User manual and screenshots
  - Files: docs/manual/files.md, docs/manual/images.md and limitations.md, docs/manual/images/
  - Describe open, import, paste, what is left out and the Linux switch; render screenshots
  - _Leverage: tools/PressToShape.Screenshots_
  - _Requirements: R1, R2, R3, R5, R6_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Update the manual, see design.md and requirements R1, R2, R3, R5, R6 | Restrictions: Only describe what works | Success: Screenshot tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._

- [x] 19. Index, checks and device test
  - Files: docs/index/, .spec-workflow/specs/svg-import/device-report.md
  - Code index, all tests, format check, Android Release build; on the tablet: Open with, share, gallery Import, a large file
  - _Leverage: Earlier device reports_
  - _Requirements: R1, R5_
  - _Prompt: Implement the task for spec svg-import, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Verify and report, see design.md and requirements R1, R5 | Restrictions: Real tablet only; leave the owner's drawings alone | Success: Report says what was and was not checked. Set the task to [-] in tasks.md before starting, log it with log-implementation, then set it to [x]._
