# GradientView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/GradientView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.GradientView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.GradientViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:362 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:362)
- `T:PressToShape.App.ViewModels.Editor.GradientViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/GradientView.axaml:1)

## Bindings

- line 13: ComboBox.SelectedIndex = Binding `FillTypeIndex` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.FillTypeIndex` (verified)
- line 22: ComboBox.SelectedIndex = Binding `StrokeTypeIndex` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.StrokeTypeIndex` (verified)
- line 33: RadioButton.IsChecked = Binding `IsFillTarget` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsFillTarget` (verified)
- line 34: RadioButton.IsChecked = Binding `IsStrokeTarget` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsStrokeTarget` (verified)
- line 37: Grid.IsVisible = Binding `HasStops` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.HasStops` (verified)
- line 48: StopHexBox.Color = Binding `#StopColorView.Color` -> `P:Avalonia.Controls.ColorView.Color` (verified), source ElementName=StopColorView
- line 54: Border.Background = Binding `StopColor.Color` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Color` (verified), converter x:Static local:CoreColorBrushConverter.Instance
- line 57: Button.Command = Binding `DeleteStopCommand` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.DeleteStopCommand` (verified), command
- line 64: TextBlock.IsVisible = Binding `HasStops` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.HasStops` (verified)
- line 65: TextBox.IsVisible = Binding `HasStops` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.HasStops` (verified)
- line 66: TextBox.IsEnabled = Binding `Position.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 66: TextBox.Tag = Binding `Position` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.Position` (verified)
- line 66: TextBox.Text = Binding `Position.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 71: TextBlock.IsVisible = Binding `IsLinear` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsLinear` (verified)
- line 72: TextBox.IsVisible = Binding `IsLinear` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsLinear` (verified)
- line 73: TextBox.IsEnabled = Binding `Angle.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 73: TextBox.Tag = Binding `Angle` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.Angle` (verified)
- line 73: TextBox.Text = Binding `Angle.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)

## Resource references

- line 38: StopBar.Height = DynamicResource `GradientBarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GradientBarHeight` (verified)
- line 38: StopBar.StopSize = DynamicResource `GradientStopSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GradientStopSize` (verified)
- line 39: StopBar.Checker = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 39: StopBar.Outline = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 39: StopBar.SelectedOutline = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 53: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 60: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 60: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Event handlers

- line 44: Flyout.Closed = `OnStopFlyoutClosed` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 44: Flyout.Opened = `OnStopFlyoutOpened` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 47: StopColorView.ColorChanged = `OnStopColorChanged` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopColorChanged(System.Object,Avalonia.Controls.ColorChangedEventArgs)` (verified)
- line 49: Button.Click = `OnStopPickClick` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopPickClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
