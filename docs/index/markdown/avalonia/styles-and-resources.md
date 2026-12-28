# Styles and resources

Only XAML files of this solution are read. Keys that the framework or a theme defines show up as not defined here, and keys that override a framework key show up as never referenced, because the framework uses them without any XAML naming them.

## Files

### src/PressToShape.App/PressToShapeApp.axaml

- 0 resources, 0 styles
- includes `src/PressToShape.App/Styles/Controls.axaml` (StyleInclude avares://PressToShape.App/Styles/Controls.axaml)
- includes `src/PressToShape.App/Styles/Theme.axaml` (ResourceInclude avares://PressToShape.App/Styles/Theme.axaml)

### src/PressToShape.App/Styles/ColorPicker.axaml

- 0 resources, 4 styles
- style `TextBlock.label` at line 3, 3 setters
- style `Button.swatchButton` at line 8, 4 setters
- style `Border.swatch` at line 14, 5 setters
- style `Border.smallSwatch` at line 21, 5 setters

### src/PressToShape.App/Styles/Controls.axaml

- 2 resources, 81 styles
- style `^:pointerover /template/ Border#PART_LayoutRoot` at line 37, 1 setters
- style `^:pointerover` at line 40, 1 setters
- style `^:selected` at line 43, 1 setters
- style `^:selected /template/ Border#PART_SelectedPipe` at line 46, 1 setters
- style `Button.icon` at line 81, 9 setters
- style `Button.icon:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 92, 1 setters
- style `Button.icon:pressed /template/ ContentPresenter#PART_ContentPresenter` at line 95, 1 setters
- style `Button.icon:disabled /template/ ContentPresenter#PART_ContentPresenter` at line 98, 2 setters
- style `ToggleButton.tool` at line 104, 9 setters
- style `ToggleButton.tool:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 115, 1 setters
- style `ToggleButton.tool:checked /template/ ContentPresenter#PART_ContentPresenter` at line 118, 2 setters
- style `ToggleButton.tool:checked:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 122, 1 setters
- style `ToggleButton.tool:disabled /template/ ContentPresenter#PART_ContentPresenter` at line 125, 1 setters
- style `ToggleButton.snap` at line 130, 7 setters
- style `ToggleButton.snap:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 139, 1 setters
- style `ToggleButton.snap:checked /template/ ContentPresenter#PART_ContentPresenter` at line 142, 2 setters
- style `ToggleButton.snap:checked:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 146, 1 setters
- style `Button.choice` at line 151, 2 setters
- style `Button.choice.selected /template/ ContentPresenter#PART_ContentPresenter` at line 155, 2 setters
- style `Button.choice.selected:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 159, 1 setters
- style `ToggleButton.section-toggle` at line 164, 7 setters
- style `ToggleButton.section-toggle /template/ ContentPresenter#PART_ContentPresenter` at line 173, 2 setters
- style `ToggleButton.section-toggle:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 177, 1 setters
- style `ToggleButton.section-toggle:checked /template/ ContentPresenter#PART_ContentPresenter` at line 180, 2 setters
- style `ToggleButton.section-toggle:checked:pointerover /template/ ContentPresenter#PART_ContentPresenter` at line 184, 1 setters
- style `ToggleButton.section-toggle:checked materialIcons|MaterialIcon.collapsed` at line 187, 1 setters
- style `ToggleButton.section-toggle:not(:checked) materialIcons|MaterialIcon.expanded` at line 190, 1 setters
- style `Border.panel` at line 197, 2 setters
- style `TextBlock.section-header` at line 201, 4 setters
- style `TextBlock.secondary` at line 207, 1 setters
- style `Button.dialogButton` at line 211, 3 setters
- style `CheckBox.setting` at line 217, 2 setters
- style `Button.choice` at line 222, 3 setters
- style `Button.choice.selected /template/ ContentPresenter#PART_ContentPresenter` at line 227, 2 setters
- style `Button.choice.selected TextBlock` at line 231, 1 setters
- style `Button.choice TextBlock.size` at line 234, 1 setters
- style `Button.choice.selected TextBlock.size` at line 237, 1 setters
- style `ListBox.tabs ListBoxItem` at line 241, 1 setters
- style `ListBox.presets` at line 244, 2 setters
- style `ListBox.presets TextBlock.size` at line 248, 1 setters
- style `ListBox.presets ListBoxItem:selected TextBlock.size` at line 251, 1 setters
- style `Button.recentFile` at line 254, 1 setters
- style `TextBlock.error` at line 257, 3 setters
- style `TextBlock.unit` at line 264, 3 setters
- style `TextBox.px` at line 270, 1 setters
- style `TextBox.field` at line 277, 8 setters
- style `TextBox.textEditor` at line 292, 6 setters
- style `TextBox.textEditor /template/ Border#PART_BorderElement, TextBox.textEditor:pointerover /template/ Border#PART_BorderElement, TextBox.textEditor:focus /template/ Border#PART_BorderElement` at line 300, 2 setters
- style `Border.textEditorFrame` at line 304, 2 setters
- style `Border.floatingBar` at line 311, 5 setters
- style `Border.floatingBar ToggleButton.tool` at line 318, 2 setters
- style `Border.floatingBar Button.choice, Border.floatingBar Button.barValue` at line 322, 3 setters
- style `Border.barSeparator` at line 327, 3 setters
- style `Border.settingsBar` at line 334, 4 setters
- style `Border.settingsBar Button.choice, Border.settingsBar Button.barValue` at line 340, 6 setters
- style `Border.settingsBar ToggleButton.tool` at line 348, 3 setters
- style `Border.countStepper` at line 354, 4 setters
- style `RepeatButton.countStep` at line 360, 8 setters
- style `RepeatButton.countStep:disabled /template/ ContentPresenter#PART_ContentPresenter` at line 370, 2 setters
- style `TextBlock.countNumber` at line 374, 4 setters
- style `Border.countStepper RepeatButton.decrease` at line 380, 1 setters
- style `Border.countStepper RepeatButton.increase` at line 383, 1 setters
- style `Border.countStepper.vertical RepeatButton.decrease` at line 386, 1 setters
- style `Border.countStepper.vertical RepeatButton.increase` at line 389, 1 setters
- style `Border.countStepper RepeatButton.decrease materialIcons|MaterialIcon` at line 392, 1 setters
- style `Border.countStepper RepeatButton.increase materialIcons|MaterialIcon` at line 395, 1 setters
- style `Border.countStepper.vertical RepeatButton.decrease materialIcons|MaterialIcon` at line 398, 1 setters
- style `Border.countStepper.vertical RepeatButton.increase materialIcons|MaterialIcon` at line 401, 1 setters
- style `RadioButton.anchor` at line 406, 1 setters
- style `.touch Button, .touch ToggleButton, .touch DropDownButton, .touch CheckBox, .touch TextBox, .touch ComboBox, .touch MenuItem, .touch ListBoxItem, .touch TabItem, .touch Slider, .touch RadioButton` at line 414, 1 setters
- style `.touch Button, .touch ToggleButton, .touch DropDownButton` at line 418, 1 setters
- style `.touch RadioButton` at line 421, 1 setters
- style `.touch TextBox.textEditor` at line 424, 1 setters
- style `Path.ringWedge` at line 432, 3 setters
- style `Path.ringWedge.hovered` at line 437, 1 setters
- style `Path.ringWedge.focused` at line 440, 3 setters
- style `Path.ringWedge.unavailable.hovered` at line 445, 1 setters
- style `materialIcons|MaterialIcon.ringIcon` at line 448, 3 setters
- style `materialIcons|MaterialIcon.ringIcon.unavailable` at line 453, 1 setters
- style `Ellipse.ringCenter` at line 456, 3 setters
- style `TextBlock.ringCenterText` at line 461, 4 setters

### src/PressToShape.App/Styles/Icons.axaml

- 6 resources, 0 styles

### src/PressToShape.App/Styles/Theme.axaml

- 194 resources, 0 styles, variants Dark, Light

### src/PressToShape.App/Views/Desktop/MenuBarView.axaml

- 4 resources, 0 styles

### src/PressToShape.App/Views/Desktop/StatusBarView.axaml

- 0 resources, 2 styles
- style `TextBlock.status` at line 14, 3 setters
- style `Button.icon.small` at line 19, 2 setters

### src/PressToShape.App/Views/Desktop/ToolbarView.axaml

- 1 resources, 3 styles
- style `StackPanel.group` at line 27, 2 setters
- style `StackPanel.overflowed > Border.group-separator` at line 32, 1 setters
- style `Border.group-separator` at line 35, 3 setters

### src/PressToShape.App/Views/Editor/ColorEditorView.axaml

- 0 resources, 0 styles
- includes `src/PressToShape.App/Styles/ColorPicker.axaml` (StyleInclude avares://PressToShape.App/Styles/ColorPicker.axaml)

### src/PressToShape.App/Views/Editor/ColorPickerView.axaml

- 0 resources, 0 styles
- includes `src/PressToShape.App/Styles/ColorPicker.axaml` (StyleInclude avares://PressToShape.App/Styles/ColorPicker.axaml)

### src/PressToShape.App/Views/Editor/HistoryView.axaml

- 0 resources, 2 styles
- style `ListBoxItem` at line 13, 2 setters
- style `Grid.redoable` at line 18, 1 setters

### src/PressToShape.App/Views/Editor/InspectorView.axaml

- 0 resources, 1 styles
- style `TabItem` at line 12, 1 setters

### src/PressToShape.App/Views/Editor/LayersView.axaml

- 1 resources, 8 styles
- style `Button.rowButton` at line 19, 2 setters
- style `Border.objectRow` at line 23, 3 setters
- style `Border.objectRow:pointerover` at line 28, 1 setters
- style `Border.objectRow.current` at line 32, 1 setters
- style `Border.objectRow.selected` at line 35, 1 setters
- style `Border.objectRow.activeLayer TextBlock` at line 39, 1 setters
- style `Border.objectRow.drop` at line 42, 1 setters
- style `Border.objectRow.inactive TextBlock` at line 45, 1 setters

### src/PressToShape.App/Views/Editor/NewDocumentView.axaml

- 0 resources, 1 styles
- style `ListBoxItem` at line 67, 1 setters

### src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml

- 0 resources, 0 styles
- includes `src/PressToShape.App/Styles/ColorPicker.axaml` (StyleInclude avares://PressToShape.App/Styles/ColorPicker.axaml)

### src/PressToShape.App/Views/Editor/PropertiesView.axaml

- 0 resources, 0 styles
- includes `src/PressToShape.App/Styles/ColorPicker.axaml` (StyleInclude avares://PressToShape.App/Styles/ColorPicker.axaml)
- includes `src/PressToShape.App/Styles/Icons.axaml` (ResourceInclude avares://PressToShape.App/Styles/Icons.axaml)

### src/PressToShape.App/Views/Editor/SwatchesView.axaml

- 0 resources, 4 styles
- style `Button.swatchAction` at line 15, 4 setters
- style `Button.swatchSquare` at line 21, 9 setters
- style `Button.swatchSquare:disabled` at line 32, 1 setters
- style `Button.swatchSquare > Panel > Border` at line 36, 1 setters

### src/PressToShape.App/Views/Editor/ToolboxView.axaml

- 1 resources, 0 styles

### src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml

- 0 resources, 6 styles
- style `ToggleButton.actionsTab` at line 15, 11 setters
- style `ToggleButton.actionsTab /template/ ContentPresenter#PART_ContentPresenter` at line 28, 3 setters
- style `ToggleButton.actionsTab:checked /template/ ContentPresenter#PART_ContentPresenter` at line 33, 3 setters
- style `Button.action, ToggleButton.action` at line 40, 9 setters
- style `ToggleButton.action:checked /template/ ContentPresenter#PART_ContentPresenter` at line 51, 2 setters
- style `Button.action:disabled /template/ ContentPresenter#PART_ContentPresenter, ToggleButton.action:disabled /template/ ContentPresenter#PART_ContentPresenter` at line 55, 2 setters

### src/PressToShape.App/Views/Tablet/FavoriteToolsView.axaml

- 0 resources, 2 styles
- style `ToggleButton.tool.favorite` at line 12, 8 setters
- style `ToggleButton.tool.favorite.faded` at line 22, 2 setters

### src/PressToShape.App/Views/Tablet/GalleryView.axaml

- 0 resources, 5 styles
- style `Button.galleryAction` at line 14, 3 setters
- style `Button.tile` at line 19, 4 setters
- style `Button.tile /template/ ContentPresenter#PART_ContentPresenter` at line 26, 1 setters
- style `Button.tile.selected /template/ ContentPresenter#PART_ContentPresenter` at line 29, 1 setters
- style `MenuItem` at line 32, 1 setters

### src/PressToShape.App/Views/Tablet/ModifierButtonsView.axaml

- 0 resources, 4 styles
- style `Border.modifier` at line 14, 6 setters
- style `Border.modifier > TextBlock` at line 22, 2 setters
- style `Border.modifier.on` at line 26, 1 setters
- style `Border.modifier.on > TextBlock` at line 29, 1 setters

### src/PressToShape.App/Views/Tablet/SettingsBarView.axaml

- 0 resources, 0 styles
- includes `src/PressToShape.App/Styles/Icons.axaml` (ResourceInclude avares://PressToShape.App/Styles/Icons.axaml)

### src/PressToShape.App/Views/Tablet/TabletPanelView.axaml

- 0 resources, 1 styles
- style `UserControl.preparing` at line 14, 2 setters

### src/PressToShape.App/Views/Tablet/ToolColorsView.axaml

- 0 resources, 4 styles
- includes `src/PressToShape.App/Styles/ColorPicker.axaml` (StyleInclude avares://PressToShape.App/Styles/ColorPicker.axaml)
- style `Button.toolColor` at line 15, 9 setters
- style `Button.toolColor:disabled Panel` at line 26, 1 setters
- style `Border.toolSwatch` at line 30, 5 setters
- style `Border.toolHole` at line 37, 8 setters

### src/PressToShape.App/Views/Tablet/ToolMenuView.axaml

- 0 resources, 2 styles
- style `Button.menuTool` at line 13, 9 setters
- style `Button.menuTool.active /template/ ContentPresenter#PART_ContentPresenter` at line 24, 2 setters

## Include graph from the application file

- src/PressToShape.App/PressToShapeApp.axaml
  - src/PressToShape.App/Styles/Controls.axaml
  - src/PressToShape.App/Styles/Theme.axaml

## Keys referenced but not defined

- `FluentTopLevelMenuItem`, 1 uses
- `{x:Type MenuItem}`, 3 uses

## Keys defined but never referenced

- `{x:Type controls:CollapsibleSection}` (ControlTheme) at src/PressToShape.App/Styles/Controls.axaml:51
- `SystemAccentColor` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:13
- `SystemAccentColorLight1` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:14
- `SystemAccentColorLight2` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:15
- `SystemAccentColorLight3` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:16
- `SystemAccentColorDark1` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:17
- `SystemAccentColorDark2` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:18
- `SystemAccentColorDark3` (Color, Dark) at src/PressToShape.App/Styles/Theme.axaml:19
- `RulerTickBrush` (SolidColorBrush, Dark) at src/PressToShape.App/Styles/Theme.axaml:55
- `RulerTextBrush` (SolidColorBrush, Dark) at src/PressToShape.App/Styles/Theme.axaml:56
- `SystemAccentColor` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:101
- `SystemAccentColorLight1` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:102
- `SystemAccentColorLight2` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:103
- `SystemAccentColorLight3` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:104
- `SystemAccentColorDark1` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:105
- `SystemAccentColorDark2` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:106
- `SystemAccentColorDark3` (Color, Light) at src/PressToShape.App/Styles/Theme.axaml:107
- `RulerTickBrush` (SolidColorBrush, Light) at src/PressToShape.App/Styles/Theme.axaml:143
- `RulerTextBrush` (SolidColorBrush, Light) at src/PressToShape.App/Styles/Theme.axaml:144
- `RowIndentSize` (x:Double) at src/PressToShape.App/Styles/Theme.axaml:258
- `TouchHandleGrabSize` (x:Double) at src/PressToShape.App/Styles/Theme.axaml:266
- `TouchSizes` (ResourceDictionary) at src/PressToShape.App/Styles/Theme.axaml:305
- `GestureTextConverter` (views:GestureTextConverter) at src/PressToShape.App/Views/Desktop/MenuBarView.axaml:12
- `CheckableToggleTypeConverter` (views:CheckableToggleTypeConverter) at src/PressToShape.App/Views/Desktop/MenuBarView.axaml:13
- `IndentConverter` (views:ObjectIndentConverter) at src/PressToShape.App/Views/Editor/LayersView.axaml:14
