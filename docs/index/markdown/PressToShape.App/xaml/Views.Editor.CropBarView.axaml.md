# CropBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/CropBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.CropBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.CropBarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/CropControlTests.cs:25)
- `T:PressToShape.App.ViewModels.Editor.CropBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:108 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:108)
- `T:PressToShape.App.ViewModels.Editor.CropBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/CropBarView.axaml:1)

## Bindings

- line 7: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Editor.CropBarViewModel.IsVisible` (verified)
- line 11: Button.Command = Binding `ConfirmCommand` -> `P:PressToShape.App.ViewModels.Editor.CropBarViewModel.ConfirmCommand` (verified), command
- line 12: Button.Command = Binding `CancelCommand` -> `P:PressToShape.App.ViewModels.Editor.CropBarViewModel.CancelCommand` (verified), command
