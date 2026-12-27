# BarNumberView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/BarNumberView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.BarNumberView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:148 (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:148)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:149 (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:149)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:56 (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:56)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:57 (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:57)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:62 (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:62)
- `T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/BarNumberView.axaml:1)

## Bindings

- line 9: ValueButton.AutomationProperties.Name = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 13: TextBlock.Text = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 14: ValueSlider.Maximum = Binding `Maximum` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Maximum` (verified)
- line 14: ValueSlider.Minimum = Binding `Minimum` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Minimum` (verified)
- line 15: ValueSlider.Value = Binding `SliderValue` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.SliderValue` (verified)
- line 16: ValueSlider.AutomationProperties.Name = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 17: TextBox.IsEnabled = Binding `Field.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 17: TextBox.Tag = Binding `Field` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Field` (verified)
- line 17: TextBox.Text = Binding `Field.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 18: TextBox.AutomationProperties.Name = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 23: TextBlock.Text = Binding `#Root.Tag` -> `P:Avalonia.Controls.Control.Tag` (verified), source ElementName=Root
- line 24: TextBlock.Text = Binding `Display` -> `P:PressToShape.App.ViewModels.Tablet.BarNumberViewModel.Display` (verified)

## Resource references

- line 14: ValueSlider.Width = DynamicResource `BarSliderWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSliderWidth` (verified)
