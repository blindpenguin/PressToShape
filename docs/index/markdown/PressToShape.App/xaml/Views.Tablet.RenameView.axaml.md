# RenameView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/RenameView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.RenameView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.RenameViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:47 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:47)
- `T:PressToShape.App.ViewModels.Tablet.RenameViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/RenameView.axaml:1)

## Bindings

- line 16: NameBox.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.RenameViewModel.Name` (verified)
- line 18: KeyBinding.Command = Binding `ConfirmCommand` -> `P:PressToShape.App.ViewModels.Tablet.RenameViewModel.ConfirmCommand` (verified), command
- line 23: Button.Command = Binding `ConfirmCommand` -> `P:PressToShape.App.ViewModels.Tablet.RenameViewModel.ConfirmCommand` (verified), command
- line 25: Button.Command = Binding `CancelCommand` -> `P:PressToShape.App.ViewModels.Tablet.RenameViewModel.CancelCommand` (verified), command

## Resource references

- line 11: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 11: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 12: Border.CornerRadius = StaticResource `ControlCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlCornerRadius` (verified)
- line 12: Border.Width = DynamicResource `RenameDialogWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RenameDialogWidth` (verified)
- line 15: NameBox.MinHeight = DynamicResource `FieldHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FieldHeight` (verified)
- line 22: Button.MinHeight = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
- line 24: Button.MinHeight = DynamicResource `ToolbarButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarButtonSize` (verified)
