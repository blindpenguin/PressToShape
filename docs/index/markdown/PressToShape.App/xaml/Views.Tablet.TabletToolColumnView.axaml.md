# TabletToolColumnView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.TabletToolColumnView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:709)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:725)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:741)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:757)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:802)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:820)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:859)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:876)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:892)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:906)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:937)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:961)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:24 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:24)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:1)

## Bindings

- line 19: controls:ToolToggleButton.IsChecked = Binding `IsActive` -> `P:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel.IsActive` (verified)
- line 20: controls:ToolToggleButton.Command = Binding `SelectCurrentCommand` -> `P:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel.SelectCurrentCommand` (verified), command
- line 21: controls:ToolToggleButton.ToolTip.Tip = Binding `ToolTip` -> `P:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel.ToolTip` (verified)
- line 22: controls:ToolToggleButton.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel.Name` (verified)
- line 24: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel.Icon` (verified)
- line 27: Path.IsVisible = Binding `IsGroup` -> `P:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel.IsGroup` (verified)
- line 43: local:ToolColorsView.DataContext = Binding `Colors` -> `P:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel.Colors` (verified)
- line 46: ItemsControl.ItemsSource = Binding `VisibleGroups` -> `P:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel.VisibleGroups` (verified)

## Resource references

- line 23: controls:ToolToggleButton.Margin = DynamicResource `ToolButtonMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolButtonMargin` (verified)
- line 24: materialIcons:MaterialIcon.Height = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)
- line 24: materialIcons:MaterialIcon.Width = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)
- line 29: Path.Height = DynamicResource `ToolGroupMarkSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolGroupMarkSize` (verified)
- line 29: Path.Width = DynamicResource `ToolGroupMarkSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolGroupMarkSize` (verified)
- line 31: Path.Fill = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 37: Border.Background = DynamicResource `ToolColumnBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Light` (verified)
- line 38: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 40: Border.Padding = DynamicResource `ToolColumnPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnPadding` (verified)
- line 46: ItemsControl.ItemTemplate = StaticResource `ToolGroupTemplate` -> `R:src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml#/UserControl/UserControl.Resources[1]/ToolGroupTemplate` (verified)

## Resources defined

- line 15: `ToolGroupTemplate` (DataTemplate)

## Templates

- line 15: DataTemplate `ToolGroupTemplate` for `vm:ToolGroupViewModel` (`T:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel`)
