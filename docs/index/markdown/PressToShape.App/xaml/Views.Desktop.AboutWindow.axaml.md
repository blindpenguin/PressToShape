# AboutWindow.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Desktop/AboutWindow.axaml`. Root: `Window`.
Class: `PressToShape.App.Views.Desktop.AboutWindow`.

## View model links

- `T:PressToShape.App.ViewModels.Desktop.AboutViewModel` (verified): DataContext assignment (src/PressToShape.App/Services/AvaloniaAboutDialogs.cs:28)
- `T:PressToShape.App.ViewModels.Desktop.AboutViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/AboutWindowTests.cs:22)
- `T:PressToShape.App.ViewModels.Desktop.AboutViewModel` (verified): x:DataType (src/PressToShape.App/Views/Desktop/AboutWindow.axaml:1)

## Bindings

- line 19: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Desktop.AboutViewModel.Name` (verified)
- line 21: SelectableTextBlock.Text = Binding `Version` -> `P:PressToShape.App.ViewModels.Desktop.AboutViewModel.Version` (verified)
- line 23: TextBlock.Text = Binding `License` -> `P:PressToShape.App.ViewModels.Desktop.AboutViewModel.License` (verified)
- line 26: HyperlinkButton.Command = Binding `OpenRepositoryCommand` -> `P:PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenRepositoryCommand` (verified), command
- line 27: HyperlinkButton.Command = Binding `OpenManualCommand` -> `P:PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenManualCommand` (verified), command
- line 28: HyperlinkButton.Command = Binding `OpenNoticesCommand` -> `P:PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenNoticesCommand` (verified), command

## Resource references

- line 11: Window.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 20: TextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 22: SelectableTextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 24: TextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)

## Event handlers

- line 30: CloseButton.Click = `OnCloseClick` -> `M:PressToShape.App.Views.Desktop.AboutWindow.OnCloseClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
