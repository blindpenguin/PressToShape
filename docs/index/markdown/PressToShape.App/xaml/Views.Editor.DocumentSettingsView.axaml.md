# DocumentSettingsView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.DocumentSettingsView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/DocumentSettingsViewTests.cs:20)
- `T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:67 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:67)
- `T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml:1)

## Bindings

- line 15: TextBox.Text = Binding `WidthText` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.WidthText` (verified)
- line 17: TextBlock.IsVisible = Binding `HasWidthError` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.HasWidthError` (verified)
- line 17: TextBlock.Text = Binding `WidthError` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.WidthError` (verified)
- line 22: TextBox.Text = Binding `HeightText` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.HeightText` (verified)
- line 24: TextBlock.IsVisible = Binding `HasHeightError` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.HasHeightError` (verified)
- line 24: TextBlock.Text = Binding `HeightError` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.HeightError` (verified)
- line 29: ComboBox.ItemsSource = Binding `UnitNames` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.UnitNames` (verified)
- line 29: ComboBox.SelectedIndex = Binding `SelectedUnitIndex` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.SelectedUnitIndex` (verified)
- line 35: Button.Classes.selected = Binding `IsPortrait` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.IsPortrait` (verified)
- line 36: Button.Command = Binding `SetOrientationCommand` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.SetOrientationCommand` (verified), command
- line 37: Button.Classes.selected = Binding `IsLandscape` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.IsLandscape` (verified)
- line 38: Button.Command = Binding `SetOrientationCommand` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.SetOrientationCommand` (verified), command
- line 43: AnchorGrid.ItemsSource = Binding `Anchors` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.Anchors` (verified)
- line 51: RadioButton.IsChecked = Binding `IsSelected` -> `P:PressToShape.App.ViewModels.Editor.DocumentAnchorViewModel.IsSelected` (verified)
- line 52: RadioButton.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.DocumentAnchorViewModel.Name` (verified)
- line 52: RadioButton.ToolTip.Tip = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.DocumentAnchorViewModel.Name` (verified)
- line 62: Button.Command = Binding `ApplyCommand` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.ApplyCommand` (verified), command
- line 63: Button.Command = Binding `CancelCommand` -> `P:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.CancelCommand` (verified), command

## Resource references

- line 9: StackPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 9: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 12: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 15: TextBox.Width = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 18: TextBlock.MaxWidth = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 22: TextBox.Width = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 25: TextBlock.MaxWidth = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 29: ComboBox.Width = DynamicResource `NewDocumentUnitWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/NewDocumentUnitWidth` (verified)
- line 59: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 60: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 60: Border.Padding = DynamicResource `PanelPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelPadding` (verified)
- line 61: StackPanel.Spacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)

## Templates

- line 50: DataTemplate for `vm:DocumentAnchorViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentAnchorViewModel`)
