# CrashReportWindow.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Desktop/CrashReportWindow.axaml`. Root: `Window`.
Class: `PressToShape.App.Views.Desktop.CrashReportWindow`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.CrashReportViewModel` (verified): DataContext assignment (src/PressToShape.App/Services/AvaloniaCrashDialogs.cs:28)
- `T:PressToShape.App.ViewModels.Editor.CrashReportViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/CrashReportViewTests.cs:21)
- `T:PressToShape.App.ViewModels.Editor.CrashReportViewModel` (verified): x:DataType (src/PressToShape.App/Views/Desktop/CrashReportWindow.axaml:1)

## Bindings

- line 16: KeyBinding.Command = Binding `CloseCommand` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CloseCommand` (verified), command

## Resource references

- line 9: Window.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
