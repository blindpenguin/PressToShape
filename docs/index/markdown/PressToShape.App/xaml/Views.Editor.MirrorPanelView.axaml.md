# MirrorPanelView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/MirrorPanelView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.MirrorPanelView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:411 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:411)
- `T:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/MirrorPanelView.axaml:1)

## Bindings

- line 9: controls:CollapsibleSection.IsExpanded = Binding `IsExpanded` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.IsExpanded` (verified)
- line 11: CheckBox.IsChecked = Binding `JoinHalves` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.JoinHalves` (verified)
- line 12: CheckBox.IsChecked = Binding `SecondAxis` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SecondAxis` (verified)
- line 14: TextBox.IsEnabled = Binding `X.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 14: TextBox.Tag = Binding `X` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.X` (verified)
- line 14: TextBox.Text = Binding `X.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 17: TextBox.IsEnabled = Binding `Y.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 17: TextBox.Tag = Binding `Y` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.Y` (verified)
- line 17: TextBox.Text = Binding `Y.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 20: TextBox.IsEnabled = Binding `Angle.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 20: TextBox.Tag = Binding `Angle` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.Angle` (verified)
- line 20: TextBox.Text = Binding `Angle.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 24: Button.Command = Binding `SwapFirstCommand` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SwapFirstCommand` (verified), command
- line 25: Button.Command = Binding `SwapSecondCommand` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SwapSecondCommand` (verified), command
- line 26: Button.IsVisible = Binding `HasSecondAxis` -> `P:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.HasSecondAxis` (verified)
