# ToolLauncherView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/ToolLauncherView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.ToolLauncherView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:712)
- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:735)
- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:759)
- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:43 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:43)
- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/ToolLauncherView.axaml:1)

## Bindings

- line 18: ToolsButton.Command = Binding `ToggleOpenCommand` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ToggleOpenCommand` (verified), command
- line 20: materialIcons:MaterialIcon.Kind = Binding `ActiveIcon` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ActiveIcon` (verified)
- line 22: local:ToolColorsView.DataContext = Binding `Colors` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.Colors` (verified)

## Resource references

- line 13: Border.Background = DynamicResource `ToolbarBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Light` (verified)
- line 14: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 15: Border.Height = DynamicResource `StatusBarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/StatusBarHeight` (verified)
- line 20: materialIcons:MaterialIcon.Height = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)
- line 20: materialIcons:MaterialIcon.Width = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)
