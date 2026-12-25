# ToolbarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Desktop/ToolbarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Desktop.ToolbarView`.

## View model links

- `T:PressToShape.App.ViewModels.Desktop.ToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/ToolbarViewTests.cs:22)
- `T:PressToShape.App.ViewModels.Desktop.ToolbarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:42 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:42)
- `T:PressToShape.App.ViewModels.Desktop.ToolbarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Desktop/ToolbarView.axaml:1)

## Bindings

- line 17: Button.Command = Binding `Command` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Command` (verified)
- line 18: Button.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.IsEnabled` (verified)
- line 19: Button.ToolTip.Tip = Binding `Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 20: Button.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 21: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Icon` (verified)
- line 50: ItemsControl.ItemsSource = Binding `FileActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.FileActions` (verified)
- line 61: ItemsControl.ItemsSource = Binding `HistoryActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.HistoryActions` (verified)
- line 73: ToggleButton.IsChecked = Binding `IsSelectToolActive` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.IsSelectToolActive` (verified)
- line 79: ToggleButton.IsChecked = Binding `IsNodeToolActive` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.IsNodeToolActive` (verified)
- line 89: ComboBox.ItemsSource = Binding `AlignTo.Targets` -> `P:PressToShape.App.ViewModels.Editor.AlignTargetViewModel.Targets` (verified)
- line 89: ComboBox.SelectedItem = Binding `AlignTo.Choice` -> `P:PressToShape.App.ViewModels.Editor.AlignTargetViewModel.Choice` (verified)
- line 93: TextBlock.Text = Binding `Display` -> `P:PressToShape.App.ViewModels.Editor.AlignTargetItem.Display` (verified)
- line 97: ItemsControl.ItemsSource = Binding `HorizontalAlignActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.HorizontalAlignActions` (verified)
- line 108: ItemsControl.ItemsSource = Binding `TransformActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.TransformActions` (verified)
- line 119: ItemsControl.ItemsSource = Binding `VerticalAlignActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.VerticalAlignActions` (verified)
- line 130: ItemsControl.ItemsSource = Binding `OtherActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.OtherActions` (verified)
- line 141: ItemsControl.ItemsSource = Binding `PathActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.PathActions` (verified)
- line 152: ItemsControl.ItemsSource = Binding `GroupActions` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarViewModel.GroupActions` (verified)

## Resource references

- line 38: Setter.Background = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 42: Border.Background = DynamicResource `ToolbarBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Light` (verified)
- line 43: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 45: Border.Height = StaticResource `ToolbarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarHeight` (verified)
- line 47: controls:OverflowToolbar.ButtonSize = StaticResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 50: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 61: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 88: ComboBox.Width = StaticResource `ToolbarComboWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarComboWidth` (verified)
- line 97: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 108: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 119: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 130: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 141: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)
- line 152: ItemsControl.ItemTemplate = StaticResource `ToolbarButtonTemplate` -> `R:src/PressToShape.App/Views/Desktop/ToolbarView.axaml#/UserControl/UserControl.Resources[1]/ToolbarButtonTemplate` (verified)

## Resources defined

- line 15: `ToolbarButtonTemplate` (DataTemplate)

## Styles

- line 27: `StackPanel.group`, sets Orientation, Spacing
- line 32: `StackPanel.overflowed > Border.group-separator`, sets IsVisible
- line 35: `Border.group-separator`, sets Background, Margin, Width, uses BorderSubtleBrush

## Templates

- line 15: DataTemplate `ToolbarButtonTemplate` for `vm:ToolbarButtonViewModel` (`T:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel`)
- line 92: DataTemplate for `editor:AlignTargetItem` (`T:PressToShape.App.ViewModels.Editor.AlignTargetItem`)
