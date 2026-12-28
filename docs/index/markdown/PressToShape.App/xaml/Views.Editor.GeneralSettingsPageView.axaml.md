# GeneralSettingsPageView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.GeneralSettingsPageView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.GeneralSettingsPageViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml:1)

## Bindings

- line 17: ListBox.ItemsSource = Binding `Settings.Languages` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.Languages` (verified)
- line 17: ListBox.SelectedItem = Binding `Settings.SelectedLanguage` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.SelectedLanguage` (verified)
- line 21: TextBlock.Text = Binding `DisplayName` -> `P:PressToShape.App.Localization.LanguageInfo.DisplayName` (verified)
- line 26: AutosaveSwitch.IsChecked = Binding `Settings.Autosave` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.Autosave` (verified)
- line 26: AutosaveSwitch.IsVisible = Binding `Settings.OffersAutosave` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.OffersAutosave` (verified)
- line 28: FileAssociationSwitch.IsChecked = Binding `Settings.OpenDrawingFiles` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.OpenDrawingFiles` (verified)
- line 28: FileAssociationSwitch.IsVisible = Binding `Settings.OffersFileAssociation` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.OffersFileAssociation` (verified)
- line 30: SvgAssociationSwitch.IsChecked = Binding `Settings.OpenSvgFiles` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.OpenSvgFiles` (verified)
- line 30: SvgAssociationSwitch.IsVisible = Binding `Settings.OffersSvgAssociation` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.OffersSvgAssociation` (verified)
- line 33: Button.Command = Binding `Settings.RestoreDefaultsCommand` -> `P:PressToShape.App.ViewModels.Editor.SettingsViewModel.RestoreDefaultsCommand` (verified), command

## Resource references

- line 12: StackPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 12: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)

## Templates

- line 20: DataTemplate for `loc:LanguageInfo` (`T:PressToShape.App.Localization.LanguageInfo`)
