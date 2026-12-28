# BarNumberView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/BarNumberView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.BarNumberView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:104 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:104)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:109 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:109)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:113 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:113)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:114 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:114)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:67 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:67)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:68 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:68)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:73 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:73)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:99 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:99)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/BarNumberView.axaml:1)

## Bindings

- line 11: ValueButton.AutomationProperties.Name = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 11: ValueButton.ToolTip.Tip = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 15: TextBlock.Text = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 16: ValueSlider.Maximum = Binding `Maximum` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Maximum` (verified)
- line 16: ValueSlider.Minimum = Binding `Minimum` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Minimum` (verified)
- line 17: ValueSlider.Value = Binding `SliderValue` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.SliderValue` (verified)
- line 18: ValueSlider.AutomationProperties.Name = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 19: TextBox.IsEnabled = Binding `Field.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 19: TextBox.Tag = Binding `Field` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Field` (verified)
- line 19: TextBox.Text = Binding `Field.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 20: TextBox.AutomationProperties.Name = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 25: materialIcons:MaterialIcon.Kind = Binding `$parent[tablet:BarNumberView].Icon` -> `P:PressToShape.App.Views.Tablet.BarNumberView.Icon` (verified), source $parent[tablet:BarNumberView]
- line 26: TextBlock.Text = Binding `Display` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Display` (verified)

## Resource references

- line 16: ValueSlider.Width = DynamicResource `BarSliderWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSliderWidth` (verified)
- line 25: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 25: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
