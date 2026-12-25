# DesktopShellView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Desktop/DesktopShellView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Desktop.DesktopShellView`.

## View model links

- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/DesktopShellFocusTests.cs:25)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/DesktopShellHelpKeyTests.cs:21)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/DesktopShellKeyBindingTests.cs:23)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/DesktopShellPanelTests.cs:23)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/DesktopShellRulerKeyTests.cs:18)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/LiveShapeCanvasTests.cs:27)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/OffArtboardDrawingTests.cs:41)
- `T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel` (verified): x:DataType (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:1)

## Bindings

- line 15: KeyBinding.Command = Binding `ZoomInCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomInCommand` (verified), command
- line 16: KeyBinding.Command = Binding `ZoomInCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomInCommand` (verified), command
- line 17: KeyBinding.Command = Binding `ZoomOutCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomOutCommand` (verified), command
- line 18: KeyBinding.Command = Binding `ZoomOutCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomOutCommand` (verified), command
- line 19: KeyBinding.Command = Binding `FitArtboardCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.FitArtboardCommand` (verified), command
- line 20: KeyBinding.Command = Binding `FitArtboardCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.FitArtboardCommand` (verified), command
- line 21: KeyBinding.Command = Binding `ActualSizeCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ActualSizeCommand` (verified), command
- line 22: KeyBinding.Command = Binding `ActualSizeCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ActualSizeCommand` (verified), command
- line 23: KeyBinding.Command = Binding `UserManualCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.UserManualCommand` (verified)
- line 24: KeyBinding.Command = Binding `ToggleRulersCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ToggleRulersCommand` (verified), command
- line 25: KeyBinding.Command = Binding `TogglePropertiesCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.TogglePropertiesCommand` (verified), command
- line 26: KeyBinding.Command = Binding `QuitCommand` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.QuitCommand` (verified), command
- line 27: KeyBinding.Command = Binding `NewCommand` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.NewCommand` (verified), command
- line 28: KeyBinding.Command = Binding `OpenCommand` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.OpenCommand` (verified), command
- line 29: KeyBinding.Command = Binding `SaveCommand` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SaveCommand` (verified), command
- line 30: KeyBinding.Command = Binding `SaveAsCommand` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SaveAsCommand` (verified), command
- line 31: KeyBinding.Command = Binding `ExportSvgCommand` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExportSvgCommand` (verified), command
- line 32: KeyBinding.Command = Binding `ConvertShapesToPathsCommand` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ConvertShapesToPathsCommand` (verified), command
- line 39: desktop:MenuBarView.DataContext = Binding `MenuBar` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.MenuBar` (verified)
- line 42: desktop:ToolbarView.DataContext = Binding `Toolbar` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.Toolbar` (verified)
- line 46: Toolbox.DataContext = Binding `Toolbox` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Toolbox` (verified)
- line 48: editor:PropertiesView.DataContext = Binding `Inspector.Properties` -> `P:PressToShape.App.ViewModels.Editor.InspectorViewModel.Properties` (verified)
- line 53: editor:CanvasAreaView.DataContext = Binding `Canvas` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Canvas` (verified)
- line 57: editor:InspectorView.DataContext = Binding `Inspector` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Inspector` (verified)
- line 60: desktop:StatusBarView.DataContext = Binding `StatusBar` -> `P:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.StatusBar` (verified)

## Resource references

- line 35: Grid.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 37: Border.Background = DynamicResource `ToolbarBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Light` (verified)
- line 38: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 51: PropertiesSplitter.Background = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 55: InspectorSplitter.Background = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
