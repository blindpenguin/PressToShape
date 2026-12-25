# RecoveryView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/RecoveryView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.RecoveryView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.RecoveryViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:58 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:58)
- `T:PressToShape.App.ViewModels.Editor.RecoveryViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/RecoveryView.axaml:1)

## Bindings

- line 18: Button.Command = Binding `CloseCommand` -> `P:PressToShape.App.ViewModels.Editor.RecoveryViewModel.CloseCommand` (verified), command
- line 18: Button.IsVisible = Binding `CanClose` -> `P:PressToShape.App.ViewModels.Editor.RecoveryViewModel.CanClose` (verified)
- line 21: ItemsControl.ItemsSource = Binding `Entries` -> `P:PressToShape.App.ViewModels.Editor.RecoveryViewModel.Entries` (verified)
- line 26: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel.Name` (verified)
- line 28: TextBlock.Text = Binding `WrittenAt` -> `P:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel.WrittenAt` (verified)
- line 29: TextBlock.IsVisible = Binding `!IsReadable` -> `P:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel.IsReadable` (verified)
- line 32: Button.IsVisible = Binding `IsReadable` -> `P:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel.IsReadable` (verified)
- line 33: Button.Command = Binding `RestoreCommand` -> `P:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel.RestoreCommand` (verified), command
- line 34: Button.Command = Binding `DiscardCommand` -> `P:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel.DiscardCommand` (verified), command

## Resource references

- line 11: DockPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 27: TextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)

## Templates

- line 23: DataTemplate for `vm:RecoveryEntryViewModel` (`T:PressToShape.App.ViewModels.Editor.RecoveryEntryViewModel`)
