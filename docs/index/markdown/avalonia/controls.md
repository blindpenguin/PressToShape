# Custom controls

Classes that derive from `Avalonia.Controls.Control` and have no XAML file, read from their registration calls.

## CollapsibleSection

`T:PressToShape.App.Controls.CollapsibleSection` at src/PressToShape.App/Controls/CollapsibleSection.cs:12, base `HeaderedContentControl`.
A titled section whose whole header row toggles the content. Used by the inspector panels. The look is defined in Styles/Controls.axaml.

**Properties**

- `IsExpanded` (Styled, `bool`, default true) at line 14

**Events**

none found


## DocumentCanvasControl

`T:PressToShape.App.Controls.DocumentCanvasControl` at src/PressToShape.App/Controls/DocumentCanvasControl.Brush.cs:9, base `Control`.
The filled brush stroke being drawn, and the ring at the pointer of the Brush.

**Properties**

- `BrushCursorBrush` (Styled, `IBrush?`, default not set) at line 17
- `BrushCursorHaloBrush` (Styled, `IBrush?`, default not set) at line 20
- `BrushRing` (Styled, `ScreenBrushRing?`, default not set) at line 14
- `BrushStroke` (Styled, `ScreenBrushStroke?`, default not set) at line 11
- `CropOverlay` (Styled, `CropOverlay?`, default not set) at line 11
- `DimOpacity` (Styled, `double`, default 0.35) at line 106
- `Document` (Styled, `Document?`, default not set) at line 22
- `Draft` (Styled, `ScreenShape?`, default not set) at line 38
- `EnteredGroupId` (Styled, `Guid?`, default not set) at line 102
- `GridBrush` (Styled, `IBrush?`, default not set) at line 118
- `GridSpacing` (Styled, `double`, default 10) at line 114
- `GuideBrush` (Styled, `IBrush?`, default not set) at line 126
- `HandleSize` (Styled, `double`, default SelectionOverlay.HandleSize) at line 98
- `HiddenShapeId` (Styled, `Guid?`, default not set) at line 54
- `ImagePlaceholderBrush` (Styled, `IBrush?`, default not set) at line 15
- `LiveAddBrush` (Styled, `IBrush?`, default not set) at line 70
- `LiveCutBrush` (Styled, `IBrush?`, default not set) at line 74
- `LiveOutlineDash` (Styled, `double`, default 4) at line 86
- `LiveOutlineThickness` (Styled, `double`, default 1) at line 82
- `LiveOutlines` (Styled, `IReadOnlyList<LiveChildOutline>?`, default not set) at line 66
- `LiveResults` (Styled, `LiveShapeResults?`, default not set) at line 62
- `MirrorAxisBrush` (Styled, `IBrush?`, default not set) at line 78
- `NodeOverlay` (Styled, `ScreenNodeOverlay?`, default not set) at line 50
- `OriginX` (Styled, `double`, default not set) at line 30
- `OriginY` (Styled, `double`, default not set) at line 34
- `Overlay` (Styled, `SelectionOverlay?`, default not set) at line 42
- `PenOverlay` (Styled, `ScreenPenOverlay?`, default not set) at line 46
- `RulerGuideActiveBrush` (Styled, `IBrush?`, default not set) at line 146
- `RulerGuideBrush` (Styled, `IBrush?`, default not set) at line 138
- `RulerGuideSelectedBrush` (Styled, `IBrush?`, default not set) at line 142
- `RulerGuides` (Styled, `IReadOnlyList<ScreenRulerGuide>?`, default not set) at line 130
- `SelectionBrush` (Styled, `IBrush?`, default not set) at line 90
- `SelectionHandleFillBrush` (Styled, `IBrush?`, default not set) at line 94
- `ShowGrid` (Styled, `bool`, default not set) at line 110
- `SmartGuideBrush` (Styled, `IBrush?`, default not set) at line 150
- `SmartGuideLabelBackgroundBrush` (Styled, `IBrush?`, default not set) at line 158
- `SmartGuideTextBrush` (Styled, `IBrush?`, default not set) at line 154
- `SmartMarkers` (Styled, `IReadOnlyList<ScreenSmartMarker>?`, default not set) at line 134
- `SnapGuides` (Styled, `IReadOnlyList<ScreenSnapGuide>?`, default not set) at line 122
- `TextMeasurer` (Styled, `ITextMeasurer?`, default not set) at line 58
- `ZoomPercent` (Styled, `double`, default 100) at line 26

**Events**

none found


## GradientStopBar

`T:PressToShape.App.Controls.GradientStopBar` at src/PressToShape.App/Controls/GradientStopBar.cs:18, base `Control`.
The stops of a gradient on a bar. A press on a stop selects it and drags it, a press elsewhere adds one. With the keyboard: left and right move the selected stop (with Shift by 10 percent), up and down select, Insert adds and Delete removes. The data context is a PressToShape.App.ViewModels.Editor.GradientViewModel.

**Properties**

- `Checker` (Styled, `IBrush?`, default not set) at line 26
- `Outline` (Styled, `IBrush?`, default not set) at line 22
- `SelectedOutline` (Styled, `IBrush?`, default not set) at line 24
- `StopSize` (Styled, `double`, default 14) at line 20

**Events**

none found


## HexColorBox

`T:PressToShape.App.Controls.HexColorBox` at src/PressToShape.App/Controls/HexColorBox.cs:17, base `TextBox`.
A text field for a color in hex. It shows PressToShape.App.Controls.HexColorBox.Color, and takes a typed color on Enter or when it is left. An entry that is no color, and Escape, bring back the shown color.

**Properties**

- `Color` (Styled, `Color`, default not set) at line 19

**Events**

none found


## OverflowToolbar

`T:PressToShape.App.Controls.OverflowToolbar` at src/PressToShape.App/Controls/OverflowToolbar.cs:21, base `Panel`.
A row of control groups. Groups that do not fit move, as whole controls, from the end of the row into the flyout of a "…" button, and back when there is room again. Because the same controls move, their commands and states stay. A moved group gets the style class PressToShape.App.Controls.OverflowToolbar.OverflowedClass.

**Properties**

- `ButtonSize` (Styled, `double`, default 32) at line 27
- `MoreLabel` (Styled, `string?`, default not set) at line 29
- `Spacing` (Styled, `double`, default not set) at line 25

**Events**

none found


## PictureControl

`T:PressToShape.App.Controls.PictureControl` at src/PressToShape.App/Controls/PictureControl.cs:10, base `Control`.
A drawing without anything of the editor, scaled. It is not shown: it is drawn onto a page of an exported file.

**Properties**

none found

**Events**

none found


## RingMenuControl

`T:PressToShape.App.Controls.RingMenuControl` at src/PressToShape.App/Controls/RingMenuControl.cs:23, base `Panel`.
The ring context menu. It fills the canvas area (so a press beside the ring is caught here and closes it), and draws the wedges, their icons and the center around the point where the ring was opened. It draws what PressToShape.App.ViewModels.Editor.RingMenuViewModel holds and forwards pointer and key input to it; PressToShape.App.Workspace.RingGeometry does the math. The colors and sizes come from the theme (see the styles of the classes ringWedge, ringIcon, ringCenter and ringCenterText).

**Properties**

- `InnerRadius` (Styled, `double`, default 34) at line 25
- `OuterRadius` (Styled, `double`, default 110) at line 28

**Events**

none found


## RulerControl

`T:PressToShape.App.Controls.RulerControl` at src/PressToShape.App/Controls/RulerControl.cs:14, base `Control`.
A horizontal or vertical ruler. It asks PressToShape.App.Workspace.RulerTicks for the ticks of the current zoom and origin and draws them with the theme brushes. It does not know about documents or the canvas.

**Properties**

- `Orientation` (Styled, `Orientation`, default Orientation.Horizontal) at line 16
- `OriginPx` (Styled, `double`, default not set) at line 24
- `ZoomPercent` (Styled, `double`, default 100) at line 20

**Events**

none found


## StrokeStyleIcon

`T:PressToShape.App.Controls.StrokeStyleIcon` at src/PressToShape.App/Controls/StrokeStyleIcon.cs:12, base `Control`.
Pictures a stroke cap as the end of a thick line, a stroke join as its corner, or a dash style as a line. Without a value it shows a short dash, for shapes that differ. All measures are parts of the control's size.

**Properties**

- `Foreground` (Styled, `IBrush?`, default not set) at line 16
- `Guide` (Styled, `IBrush?`, default not set) at line 18
- `Value` (Styled, `object?`, default not set) at line 14

**Events**

none found


## TextEditorControl

`T:PressToShape.App.Controls.TextEditorControl` at src/PressToShape.App/Controls/TextEditorControl.cs:21, base `Canvas`.
The editor of a text on the canvas: a borderless Avalonia.Controls.TextBox at the place of the text, with its font and its rotation, so the user types where the text is. It brings the caret, the selection, the clipboard, the input method and the on-screen keyboard. The control only shows what the view model gives it and reports the content and the end of the editing: it decides nothing about the document.

**Properties**

- `CommitCommand` (Styled, `ICommand?`, default not set) at line 36
- `EditedText` (Styled, `string`, default string.Empty) at line 28
- `FallbackForeground` (Styled, `IBrush?`, default not set) at line 40
- `LineHeight` (Styled, `double`, default double.NaN) at line 32
- `Shape` (Styled, `ScreenShape?`, default not set) at line 24

**Events**

none found


## ToolGroupButton

`T:PressToShape.App.Controls.ToolGroupButton` at src/PressToShape.App/Controls/ToolGroupButton.cs:16, base `ToolToggleButton`.
The button of a tool group in the tablet tool column. A tap selects the current tool of the group (see PressToShape.App.Controls.ToolToggleButton). Holding the pointer down for a while runs PressToShape.App.Controls.ToolGroupButton.LongPressCommand (which opens the flyout of the group), and the click that follows the release is then swallowed, so a long press never also selects the tool. The decision is made by PressToShape.App.Workspace.LongPressTracker; this control only passes it pointer events and the time. It looks like a plain toggle button, so the tool styles apply to it.

**Properties**

- `LongPressCommand` (Styled, `ICommand?`, default not set) at line 20

**Events**

none found


## ToolToggleButton

`T:PressToShape.App.Controls.ToolToggleButton` at src/PressToShape.App/Controls/ToolToggleButton.cs:12, base `ToggleButton`.
A toggle button for something whose state lives in a view model: a tool in the tool column, or the icon that shows whether a panel is open. Its checked state comes only from the binding. A tap runs the command and does not flip the button by itself, so tapping the active tool again keeps it active (a plain toggle button would show it as off while the tool is still the active one, and would also lose its binding). It looks like a plain toggle button, so the tool styles apply.

**Properties**

none found

**Events**

none found

