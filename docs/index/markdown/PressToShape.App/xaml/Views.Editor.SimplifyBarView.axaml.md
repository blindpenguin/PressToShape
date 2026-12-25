# SimplifyBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/SimplifyBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.SimplifyBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:107 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:107)
- `T:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/SimplifyBarView.axaml:1)

## Bindings

- line 7: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.IsVisible` (verified)
- line 11: Slider.Value = Binding `Strength` -> `P:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.Strength` (verified)
- line 13: TextBlock.Text = Binding `NodesText` -> `P:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.NodesText` (verified)
- line 14: Button.Command = Binding `ApplyCommand` -> `P:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.ApplyCommand` (verified), command
- line 15: Button.Command = Binding `CancelCommand` -> `P:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.CancelCommand` (verified), command

## Resource references

- line 12: Slider.Width = DynamicResource `SimplifySliderWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SimplifySliderWidth` (verified)
