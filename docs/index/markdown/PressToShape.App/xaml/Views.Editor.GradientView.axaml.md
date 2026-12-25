# GradientView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/GradientView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.GradientView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.GradientViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:303 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:303)
- `T:PressToShape.App.ViewModels.Editor.GradientViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/GradientView.axaml:1)

## Bindings

- line 13: ComboBox.SelectedIndex = Binding `FillTypeIndex` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.FillTypeIndex` (verified)
- line 22: ComboBox.SelectedIndex = Binding `StrokeTypeIndex` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.StrokeTypeIndex` (verified)
- line 33: RadioButton.IsChecked = Binding `IsFillTarget` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsFillTarget` (verified)
- line 34: RadioButton.IsChecked = Binding `IsStrokeTarget` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsStrokeTarget` (verified)
- line 37: Grid.IsVisible = Binding `HasStops` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.HasStops` (verified)
- line 52: Border.Background = Binding `StopColor.Color` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Color` (verified), converter x:Static local:CoreColorBrushConverter.Instance
- line 54: Button.Command = Binding `DeleteStopCommand` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.DeleteStopCommand` (verified), command
- line 61: TextBlock.IsVisible = Binding `HasStops` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.HasStops` (verified)
- line 62: TextBox.IsVisible = Binding `HasStops` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.HasStops` (verified)
- line 63: TextBox.IsEnabled = Binding `Position.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 63: TextBox.Tag = Binding `Position` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.Position` (verified)
- line 63: TextBox.Text = Binding `Position.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)
- line 68: TextBlock.IsVisible = Binding `IsLinear` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsLinear` (verified)
- line 69: TextBox.IsVisible = Binding `IsLinear` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.IsLinear` (verified)
- line 70: TextBox.IsEnabled = Binding `Angle.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.IsEnabled` (verified)
- line 70: TextBox.Tag = Binding `Angle` -> `P:PressToShape.App.ViewModels.Editor.GradientViewModel.Angle` (verified)
- line 70: TextBox.Text = Binding `Angle.Text` -> `P:PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Text` (verified)

## Resource references

- line 38: StopBar.Height = DynamicResource `GradientBarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GradientBarHeight` (verified)
- line 38: StopBar.StopSize = DynamicResource `GradientStopSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/GradientStopSize` (verified)
- line 39: StopBar.Outline = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 39: StopBar.SelectedOutline = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 57: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 57: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Event handlers

- line 44: Flyout.Closed = `OnStopFlyoutClosed` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 44: Flyout.Opened = `OnStopFlyoutOpened` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 47: StopColorView.ColorChanged = `OnStopColorChanged` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopColorChanged(System.Object,Avalonia.Controls.ColorChangedEventArgs)` (verified)
- line 48: Button.Click = `OnStopPickClick` -> `M:PressToShape.App.Views.Editor.GradientView.OnStopPickClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
