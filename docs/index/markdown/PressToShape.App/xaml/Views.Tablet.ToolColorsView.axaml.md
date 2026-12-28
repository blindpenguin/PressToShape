# ToolColorsView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/ToolColorsView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.ToolColorsView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:43 (src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:43)
- `T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/ToolColorsView.axaml:1)

## Bindings

- line 11: UserControl.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.IsEnabled` (verified)
- line 50: StackPanel.DataContext = Binding `$parent[UserControl].((vm:SettingsBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:SettingsBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 51: FillButton.IsVisible = Binding `$parent[UserControl].((vm:SettingsBarViewModel)DataContext).ShowFillColor` -> unresolved: at the start the path has an attached property or cast ((vm:SettingsBarViewModel)DataContext).ShowFillColor, which is not modelled, source $parent[UserControl]
- line 52: FillButton.IsEnabled = Binding `Fill.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 59: Border.IsVisible = Binding `Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 60: Border.Background = Binding `Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 62: Border.IsVisible = Binding `!Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 63: TextBlock.IsVisible = Binding `Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 68: StrokeButton.IsVisible = Binding `$parent[UserControl].((vm:SettingsBarViewModel)DataContext).ShowStrokeColor` -> unresolved: at the start the path has an attached property or cast ((vm:SettingsBarViewModel)DataContext).ShowStrokeColor, which is not modelled, source $parent[UserControl]
- line 69: StrokeButton.IsEnabled = Binding `Stroke.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 76: Border.IsVisible = Binding `Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 77: Border.Background = Binding `Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 79: Border.IsVisible = Binding `!Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 81: TextBlock.IsVisible = Binding `Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 85: BrushButton.IsVisible = Binding `$parent[UserControl].((vm:SettingsBarViewModel)DataContext).ShowBrushColor` -> unresolved: at the start the path has an attached property or cast ((vm:SettingsBarViewModel)DataContext).ShowBrushColor, which is not modelled, source $parent[UserControl]
- line 86: BrushButton.IsEnabled = Binding `BrushColor.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 93: Border.IsVisible = Binding `BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 94: Border.Background = Binding `BrushColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 96: Border.IsVisible = Binding `!BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 101: SketchButton.IsVisible = Binding `$parent[UserControl].((vm:SettingsBarViewModel)DataContext).ShowSketchColor` -> unresolved: at the start the path has an attached property or cast ((vm:SettingsBarViewModel)DataContext).ShowSketchColor, which is not modelled, source $parent[UserControl]
- line 110: Border.Background = Binding `SketchColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance

## Resource references

- line 16: Setter.Width = DynamicResource `TouchTargetSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TouchTargetSize` (verified)
- line 17: Setter.Height = DynamicResource `TouchTargetSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TouchTargetSize` (verified)
- line 18: Setter.MinWidth = DynamicResource `TouchTargetSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TouchTargetSize` (verified)
- line 19: Setter.MinHeight = DynamicResource `TouchTargetSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TouchTargetSize` (verified)
- line 31: Setter.Width = DynamicResource `ToolColorSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColorSize` (verified)
- line 32: Setter.Height = DynamicResource `ToolColorSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColorSize` (verified)
- line 35: Setter.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 38: Setter.Width = DynamicResource `ToolColorHoleSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColorHoleSize` (verified)
- line 39: Setter.Height = DynamicResource `ToolColorHoleSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColorHoleSize` (verified)
- line 44: Setter.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 45: Setter.Background = DynamicResource `ToolColumnBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Light` (verified)
- line 59: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 76: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 93: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 109: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)

## Styles

- line 15: `Button.toolColor`, sets Background, BorderThickness, Height, HorizontalContentAlignment, MinHeight, MinWidth, Padding, VerticalContentAlignment, Width, uses TouchTargetSize
- line 26: `Button.toolColor:disabled Panel`, sets Opacity
- line 30: `Border.toolSwatch`, sets BorderBrush, BorderThickness, CornerRadius, Height, Width, uses BorderStrongBrush, ToolColorSize
- line 37: `Border.toolHole`, sets Background, BorderBrush, BorderThickness, CornerRadius, Height, HorizontalAlignment, VerticalAlignment, Width, uses BorderStrongBrush, ToolColorHoleSize, ToolColumnBackgroundBrush

## Event handlers

- line 54: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 54: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 55: FillPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 71: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 71: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 72: StrokePicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 88: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 88: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 89: BrushPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 104: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 104: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 105: SketchBarPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.ToolColorsView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
