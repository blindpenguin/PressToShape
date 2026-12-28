# ToolVariantsView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/ToolVariantsView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.ToolVariantsView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:771)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:787)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:860)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/ToolVariantsView.axaml:1)

## Bindings

- line 10: UserControl.IsVisible = Binding `HasVariants` -> `P:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel.HasVariants` (verified)
- line 17: ItemsControl.ItemsSource = Binding `Variants` -> `P:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel.Variants` (verified)
- line 21: controls:ToolToggleButton.IsChecked = Binding `IsActive` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.IsActive` (verified)
- line 22: controls:ToolToggleButton.Command = Binding `SelectCommand` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.SelectCommand` (verified), command
- line 23: controls:ToolToggleButton.ToolTip.Tip = Binding `ToolTip` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.ToolTip` (verified)
- line 24: controls:ToolToggleButton.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Name` (verified)
- line 26: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Icon` (verified)

## Resource references

- line 13: Border.Padding = DynamicResource `ToolVariantsPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolVariantsPadding` (verified)
- line 13: Border.Width = DynamicResource `ToolVariantsWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolVariantsWidth` (verified)
- line 14: Border.Background = DynamicResource `ToolColumnBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Light` (verified)
- line 15: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 25: controls:ToolToggleButton.Margin = DynamicResource `ToolButtonMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolButtonMargin` (verified)
- line 26: materialIcons:MaterialIcon.Height = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)
- line 26: materialIcons:MaterialIcon.Width = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)

## Templates

- line 19: DataTemplate for `editorVm:ToolItemViewModel` (`T:PressToShape.App.ViewModels.Editor.ToolItemViewModel`)
