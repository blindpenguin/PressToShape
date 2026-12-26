# CrashReportView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/CrashReportView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.CrashReportView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.CrashReportViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:76 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:76)
- `T:PressToShape.App.ViewModels.Editor.CrashReportViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/CrashReportView.axaml:1)

## Bindings

- line 15: TextBlock.Text = Binding `Status` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.Status` (verified)
- line 16: TextBlock.IsVisible = Binding `Status` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.Status` (verified), converter x:Static ObjectConverters.IsNotNull
- line 18: CopyButton.Command = Binding `CopyCommand` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CopyCommand` (verified), command
- line 18: CopyButton.IsVisible = Binding `CanCopy` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CanCopy` (verified)
- line 19: OpenFolderButton.Command = Binding `OpenFolderCommand` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.OpenFolderCommand` (verified), command
- line 19: OpenFolderButton.IsVisible = Binding `CanOpenFolder` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CanOpenFolder` (verified)
- line 20: ShareButton.Command = Binding `ShareCommand` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.ShareCommand` (verified), command
- line 20: ShareButton.IsVisible = Binding `CanShare` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CanShare` (verified)
- line 21: CloseButton.Command = Binding `CloseCommand` -> `P:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CloseCommand` (verified), command

## Resource references

- line 11: StackPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)

## Findings

- The converter 'x:Static ObjectConverters.IsNotNull' at line 15 could not be resolved to a class of this solution.
