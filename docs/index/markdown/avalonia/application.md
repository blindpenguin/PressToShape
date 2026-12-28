# Application

## Application class

### PressToShapeApp

`T:PressToShape.App.PressToShapeApp` in src/PressToShape.App/PressToShapeApp.axaml.cs.

- `Initialize` at line 62: creates `JsonFileSettingsStore` (line 65), `Localizer` (line 66), `EmbeddedCatalogSource` (line 67)
- `OnFrameworkInitializationCompleted` at line 75: creates `LocalRecoveryStore` (line 82), `ResumeHooks` (line 83), `HeadCamera` (line 85)

### HeadlessUiApp

`T:PressToShape.App.Tests.HeadlessUiApp` in tests/PressToShape.App.Tests/HeadlessUi.cs.

- `Initialize` at line 20: creates `ViewLocator` (line 25)

## View locator convention

- ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name

## Explicit data templates

- `vm:ToolbarButtonViewModel` at src/PressToShape.App/Views/Desktop/ToolbarView.axaml:15
- `editor:AlignTargetItem` at src/PressToShape.App/Views/Desktop/ToolbarView.axaml:92
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/ColorPickerView.axaml:27
- `vm:DocumentAnchorViewModel` at src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml:50
- `loc:LanguageInfo` at src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml:20
- `vm:GeneratorBarChoiceViewModel` at src/PressToShape.App/Views/Editor/GeneratorBarView.axaml:19
- `vm:GeneratorBarActionViewModel` at src/PressToShape.App/Views/Editor/GeneratorBarView.axaml:28
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:23
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:66
- `vm:GeneratorVariationViewModel` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:89
- `vm:GeneratorColorViewModel` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:114
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:152
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:161
- `vm:GeneratorVariationViewModel` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:176
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:201
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:210
- `vm:HistoryItemViewModel` at src/PressToShape.App/Views/Editor/HistoryView.axaml:33
- `vm:ObjectRowViewModel` at src/PressToShape.App/Views/Editor/LayersView.axaml:136
- `vm:NewDocumentRecentEntry` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml:28
- `vm:NewDocumentPresetGroupViewModel` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml:56
- `vm:NewDocumentPresetViewModel` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml:72
- `vm:PaletteItem` at src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:28
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:40
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:64
- `vm:FontFamilyItem` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:121
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:377
- `vm:AlignTargetItem` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:581
- `vm:RecoveryEntryViewModel` at src/PressToShape.App/Views/Editor/RecoveryView.axaml:23
- `vm:SettingsCategoryViewModel` at src/PressToShape.App/Views/Editor/SettingsView.axaml:20
- `vm:ToolItemViewModel` at src/PressToShape.App/Views/Editor/ToolboxView.axaml:15
- `vm:MessageDialogButtonViewModel` at src/PressToShape.App/Views/MessageDialogView.axaml:25
- `vm:ActionsTabViewModel` at src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml:74
- `vm:ActionsSectionViewModel` at src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml:89
- `vm:ActionViewModel` at src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml:100
- `editorVm:ToolItemViewModel` at src/PressToShape.App/Views/Tablet/FavoriteToolsView.axaml:35
- `vm:GalleryItemViewModel` at src/PressToShape.App/Views/Tablet/GalleryView.axaml:55
- `vm:SettingsCategoryViewModel` at src/PressToShape.App/Views/Tablet/TabletSettingsView.axaml:30
- `vm:PanelButtonViewModel` at src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml:62
- `vm:ToolMenuSection` at src/PressToShape.App/Views/Tablet/ToolMenuView.axaml:61
- `vm:ToolMenuEntry` at src/PressToShape.App/Views/Tablet/ToolMenuView.axaml:71

## Content hosts

XAML places that show a view model through a content control, so the view is chosen at run time. These links are `inferred`.

- src/PressToShape.App/Views/Editor/InspectorView.axaml:26 shows `LayersViewModel` as `LayersView` (inferred)
- src/PressToShape.App/Views/Editor/InspectorView.axaml:29 shows `HistoryViewModel` as `HistoryView` (inferred)
- src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:30 shows `PropertiesViewModel` as `PropertiesView` (inferred)
- src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:31 shows `LayersViewModel` as `LayersView` (inferred)
- src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:32 shows `HistoryViewModel` as `HistoryView` (inferred)

## Navigation

no navigation service found: the index has no data about navigation, so nothing is claimed about how views are switched.
