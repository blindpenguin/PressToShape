# Application

## Application class

### PressToShapeApp

`T:PressToShape.App.PressToShapeApp` in src/PressToShape.App/PressToShapeApp.axaml.cs.

- `Initialize` at line 23: creates `JsonFileSettingsStore` (line 26), `Localizer` (line 27), `EmbeddedCatalogSource` (line 28)
- `OnFrameworkInitializationCompleted` at line 36: creates `LocalRecoveryStore` (line 43)

### HeadlessUiApp

`T:PressToShape.App.Tests.HeadlessUiApp` in tests/PressToShape.App.Tests/HeadlessUi.cs.

- `Initialize` at line 21: creates `ViewLocator` (line 26)

## View locator convention

- ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name

## Explicit data templates

- `vm:ToolbarButtonViewModel` at src/PressToShape.App/Views/Desktop/ToolbarView.axaml:15
- `editor:AlignTargetItem` at src/PressToShape.App/Views/Desktop/ToolbarView.axaml:92
- `loc:LanguageInfo` at src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml:20
- `vm:GeneratorBarChoiceViewModel` at src/PressToShape.App/Views/Editor/GeneratorBarView.axaml:19
- `vm:GeneratorBarActionViewModel` at src/PressToShape.App/Views/Editor/GeneratorBarView.axaml:28
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:23
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:74
- `vm:GeneratorVariationViewModel` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:101
- `vm:GeneratorColorViewModel` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:126
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:159
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:168
- `vm:GeneratorVariationViewModel` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:183
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:210
- `vm:ChoiceItem` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:219
- `vm:HistoryItemViewModel` at src/PressToShape.App/Views/Editor/HistoryView.axaml:33
- `vm:ObjectRowViewModel` at src/PressToShape.App/Views/Editor/LayersView.axaml:91
- `vm:NewDocumentRecentEntry` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml:28
- `vm:NewDocumentPresetGroupViewModel` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml:56
- `vm:NewDocumentPresetViewModel` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml:72
- `vm:FontFamilyItem` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:151
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:243
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:283
- `coreShapes:Color` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:335
- `vm:AlignTargetItem` at src/PressToShape.App/Views/Editor/PropertiesView.axaml:469
- `vm:RecoveryEntryViewModel` at src/PressToShape.App/Views/Editor/RecoveryView.axaml:23
- `vm:SettingsCategoryViewModel` at src/PressToShape.App/Views/Editor/SettingsView.axaml:20
- `vm:ToolItemViewModel` at src/PressToShape.App/Views/Editor/ToolboxView.axaml:15
- `vm:MessageDialogButtonViewModel` at src/PressToShape.App/Views/MessageDialogView.axaml:22
- `vm:SettingsCategoryViewModel` at src/PressToShape.App/Views/Tablet/TabletSettingsView.axaml:30
- `vm:ToolGroupViewModel` at src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:29
- `editorVm:ToolItemViewModel` at src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:56
- `vm:PanelButtonViewModel` at src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml:85

## Content hosts

XAML places that show a view model through a content control, so the view is chosen at run time. These links are `inferred`.

- src/PressToShape.App/Views/Editor/InspectorView.axaml:26 shows `LayersViewModel` as `LayersView` (inferred)
- src/PressToShape.App/Views/Editor/InspectorView.axaml:29 shows `PlaceholderPanelViewModel` as `PlaceholderPanelView` (inferred)
- src/PressToShape.App/Views/Editor/InspectorView.axaml:32 shows `HistoryViewModel` as `HistoryView` (inferred)

## Navigation

no navigation service found: the index has no data about navigation, so nothing is claimed about how views are switched.
