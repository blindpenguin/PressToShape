# NewDocumentView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/NewDocumentView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.NewDocumentView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/NewDocumentViewHeadlessTests.cs:34)
- `T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/NewDocumentView.axaml:1)

## Bindings

- line 16: OpenColumn.IsVisible = Binding `OffersFiles` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OffersFiles` (verified)
- line 21: Button.Command = Binding `OpenFileCommand` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OpenFileCommand` (verified), command
- line 24: TextBlock.IsVisible = Binding `HasNoRecent` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.HasNoRecent` (verified)
- line 25: ItemsControl.IsVisible = Binding `HasRecent` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.HasRecent` (verified)
- line 25: ItemsControl.ItemsSource = Binding `RecentEntries` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.RecentEntries` (verified)
- line 30: Button.Command = Binding `$parent[UserControl].((vm:NewDocumentViewModel)DataContext).OpenRecentCommand` -> unresolved: at the start the path has an attached property or cast ((vm:NewDocumentViewModel)DataContext).OpenRecentCommand, which is not modelled, source $parent[UserControl]
- line 31: Button.CommandParameter = Binding `Path` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentRecentEntry.Path` (verified)
- line 32: Button.ToolTip.Tip = Binding `Path` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentRecentEntry.Path` (verified)
- line 33: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentRecentEntry.Name` (verified)
- line 41: Border.IsVisible = Binding `OffersFiles` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OffersFiles` (verified)
- line 48: ListBox.ItemsSource = Binding `Groups` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Groups` (verified)
- line 48: ListBox.SelectedItem = Binding `SelectedGroup` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SelectedGroup` (verified)
- line 57: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentPresetGroupViewModel.Name` (verified)
- line 62: PresetList.ItemsSource = Binding `SelectedGroup.Presets` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentPresetGroupViewModel.Presets` (verified)
- line 68: Setter.IsSelected = Binding `IsSelected` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel.IsSelected` (verified)
- line 74: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel.Name` (verified)
- line 75: TextBlock.Text = Binding `SizeText` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel.SizeText` (verified)
- line 86: TextBox.Text = Binding `WidthText` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.WidthText` (verified)
- line 88: TextBlock.IsVisible = Binding `HasWidthError` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.HasWidthError` (verified)
- line 88: TextBlock.Text = Binding `WidthError` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.WidthError` (verified)
- line 93: TextBox.Text = Binding `HeightText` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.HeightText` (verified)
- line 95: TextBlock.IsVisible = Binding `HasHeightError` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.HasHeightError` (verified)
- line 95: TextBlock.Text = Binding `HeightError` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.HeightError` (verified)
- line 99: ComboBox.ItemsSource = Binding `UnitNames` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.UnitNames` (verified)
- line 100: ComboBox.SelectedIndex = Binding `SelectedUnitIndex` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SelectedUnitIndex` (verified)
- line 106: Button.Classes.selected = Binding `IsPortrait` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.IsPortrait` (verified)
- line 107: Button.Command = Binding `SetOrientationCommand` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SetOrientationCommand` (verified), command
- line 108: Button.Classes.selected = Binding `IsLandscape` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.IsLandscape` (verified)
- line 109: Button.Command = Binding `SetOrientationCommand` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SetOrientationCommand` (verified), command
- line 118: Button.Command = Binding `CreateCommand` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.CreateCommand` (verified), command
- line 119: Button.Command = Binding `CancelCommand` -> `P:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.CancelCommand` (verified), command

## Resource references

- line 16: OpenColumn.Width = DynamicResource `NewDocumentOpenColumnWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/NewDocumentOpenColumnWidth` (verified)
- line 17: StackPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 17: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 41: Border.Background = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 44: StackPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 44: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 85: TextBox.Width = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 88: TextBlock.MaxWidth = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 92: TextBox.Width = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 95: TextBlock.MaxWidth = DynamicResource `SettingsFieldWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsFieldWidth` (verified)
- line 99: ComboBox.Width = DynamicResource `NewDocumentUnitWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/NewDocumentUnitWidth` (verified)
- line 115: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 116: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 116: Border.Padding = DynamicResource `PanelPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelPadding` (verified)
- line 117: StackPanel.Spacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)

## Styles

- line 67: `ListBoxItem`, sets IsSelected

## Templates

- line 28: DataTemplate for `vm:NewDocumentRecentEntry` (`T:PressToShape.App.ViewModels.Editor.NewDocumentRecentEntry`)
- line 56: DataTemplate for `vm:NewDocumentPresetGroupViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentPresetGroupViewModel`)
- line 72: DataTemplate for `vm:NewDocumentPresetViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel`)

## Event handlers

- line 63: PresetList.DoubleTapped = `OnPresetDoubleTapped` -> `M:PressToShape.App.Views.Editor.NewDocumentView.OnPresetDoubleTapped(System.Object,Avalonia.Input.TappedEventArgs)` (verified)
- line 63: PresetList.SelectionChanged = `OnPresetSelectionChanged` -> `M:PressToShape.App.Views.Editor.NewDocumentView.OnPresetSelectionChanged(System.Object,Avalonia.Controls.SelectionChangedEventArgs)` (verified)
