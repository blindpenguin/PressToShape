# ExportView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/ExportView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.ExportView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.ExportViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:75 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:75)
- `T:PressToShape.App.ViewModels.Editor.ExportViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/ExportView.axaml:1)

## Bindings

- line 14: Border.IsVisible = Binding `Picture` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.Picture` (verified), converter x:Static ObjectConverters.IsNotNull
- line 15: PreviewImage.Source = Binding `Picture` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.Picture` (verified)
- line 24: ComboBox.ItemsSource = Binding `Formats` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.Formats` (verified)
- line 24: ComboBox.SelectedIndex = Binding `FormatIndex` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.FormatIndex` (verified)
- line 27: StackPanel.IsVisible = Binding `ShowsSize` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.ShowsSize` (verified)
- line 31: TextBox.Text = Binding `WidthText` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.WidthText` (verified)
- line 36: TextBox.Text = Binding `HeightText` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.HeightText` (verified)
- line 41: Button.Command = Binding `UseFactorCommand` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.UseFactorCommand` (verified), command
- line 42: Button.Command = Binding `UseFactorCommand` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.UseFactorCommand` (verified), command
- line 43: Button.Command = Binding `UseFactorCommand` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.UseFactorCommand` (verified), command
- line 47: StackPanel.IsVisible = Binding `ShowsQuality` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.ShowsQuality` (verified)
- line 50: TextBlock.Text = Binding `QualityText` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.QualityText` (verified)
- line 53: Slider.Value = Binding `Quality` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.Quality` (verified)
- line 56: CheckBox.IsChecked = Binding `Transparent` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.Transparent` (verified)
- line 56: CheckBox.IsVisible = Binding `ShowsTransparent` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.ShowsTransparent` (verified)
- line 57: CheckBox.IsChecked = Binding `IncludeSketches` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.IncludeSketches` (verified)
- line 57: CheckBox.IsVisible = Binding `ShowsIncludeSketches` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.ShowsIncludeSketches` (verified)
- line 59: TextBlock.Text = Binding `StatusText` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.StatusText` (verified)
- line 66: Button.Command = Binding `ExportCommand` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.ExportCommand` (verified), command
- line 67: Button.Command = Binding `CancelCommand` -> `P:PressToShape.App.ViewModels.Editor.ExportViewModel.CancelCommand` (verified), command

## Resource references

- line 9: Grid.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 12: Panel.Height = DynamicResource `ExportPreviewSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ExportPreviewSize` (verified)
- line 12: Panel.Width = DynamicResource `ExportPreviewSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ExportPreviewSize` (verified)
- line 13: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 15: PreviewImage.MaxWidth = DynamicResource `ExportPreviewSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ExportPreviewSize` (verified)
- line 16: PreviewImage.MaxHeight = DynamicResource `ExportPreviewSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ExportPreviewSize` (verified)
- line 21: StackPanel.Margin = DynamicResource `ExportOptionsMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ExportOptionsMargin` (verified)
- line 21: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 22: StackPanel.Width = DynamicResource `ExportOptionsWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ExportOptionsWidth` (verified)
- line 27: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 28: Grid.ColumnSpacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)
- line 63: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 64: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 64: Border.Padding = DynamicResource `PanelPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelPadding` (verified)
- line 65: StackPanel.Spacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)

## Event handlers

- line 31: TextBox.LostFocus = `OnSizeLostFocus` -> `M:PressToShape.App.Views.Editor.ExportView.OnSizeLostFocus(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 36: TextBox.LostFocus = `OnSizeLostFocus` -> `M:PressToShape.App.Views.Editor.ExportView.OnSizeLostFocus(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)

## Findings

- The converter 'x:Static ObjectConverters.IsNotNull' at line 13 could not be resolved to a class of this solution.
