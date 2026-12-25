# CountStepperView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/CountStepperView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.CountStepperView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.CountStepperViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:103 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:103)
- `T:PressToShape.App.ViewModels.Editor.CountStepperViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:104 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:104)
- `T:PressToShape.App.ViewModels.Editor.CountStepperViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/CountStepperView.axaml:1)

## Bindings

- line 7: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.IsVisible` (verified)
- line 8: UserControl.Canvas.Left = Binding `X` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.X` (verified)
- line 8: UserControl.Canvas.Top = Binding `Y` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.Y` (verified)
- line 11: Border.Classes.vertical = Binding `IsVertical` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.IsVertical` (verified)
- line 14: Decrease.IsEnabled = Binding `CanDecrease` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.CanDecrease` (verified)
- line 15: Decrease.AutomationProperties.Name = Binding `DecreaseName` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.DecreaseName` (verified)
- line 15: Decrease.ToolTip.Tip = Binding `DecreaseName` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.DecreaseName` (verified)
- line 19: Increase.IsEnabled = Binding `CanIncrease` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.CanIncrease` (verified)
- line 20: Increase.AutomationProperties.Name = Binding `IncreaseName` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.IncreaseName` (verified)
- line 20: Increase.ToolTip.Tip = Binding `IncreaseName` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.IncreaseName` (verified)
- line 23: Number.Text = Binding `Text` -> `P:PressToShape.App.ViewModels.Editor.CountStepperViewModel.Text` (verified)

## Resource references

- line 16: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 16: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 21: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 21: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
