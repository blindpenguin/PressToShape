# SwatchesView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/SwatchesView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.SwatchesView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.SwatchesViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/SwatchesViewTests.cs:23)
- `T:PressToShape.App.ViewModels.Editor.SwatchesViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/ToolboxView.axaml:33 (src/PressToShape.App/Views/Editor/ToolboxView.axaml:33)
- `T:PressToShape.App.ViewModels.Editor.SwatchesViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/SwatchesView.axaml:1)

## Bindings

- line 43: StrokeSquare.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.IsEnabled` (verified)
- line 48: StrokePicker.DataContext = Binding `Properties` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.Properties` (verified)
- line 54: StrokePaint.BorderBrush = Binding `Properties.Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 54: StrokePaint.IsVisible = Binding `Properties.Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 55: TextBlock.IsVisible = Binding `Properties.Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 59: Border.IsVisible = Binding `Properties.Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 62: FillSquare.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.IsEnabled` (verified)
- line 67: FillPicker.DataContext = Binding `Properties` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.Properties` (verified)
- line 72: FillPaint.Background = Binding `Properties.Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 72: FillPaint.IsVisible = Binding `Properties.Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 73: TextBlock.IsVisible = Binding `Properties.Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 79: Button.Command = Binding `SwapColorsCommand` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.SwapColorsCommand` (verified), command
- line 85: Button.Command = Binding `ResetColorsCommand` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.ResetColorsCommand` (verified), command

## Resource references

- line 16: Setter.MinWidth = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 17: Setter.MinHeight = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 18: Setter.Width = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 19: Setter.Height = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 22: Setter.Width = DynamicResource `SwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchSize` (verified)
- line 23: Setter.Height = DynamicResource `SwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchSize` (verified)
- line 41: Grid.Height = DynamicResource `SwatchAreaHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchAreaHeight` (verified)
- line 41: Grid.Width = DynamicResource `SwatchAreaWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchAreaWidth` (verified)
- line 42: Grid.Margin = DynamicResource `SwatchAreaMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchAreaMargin` (verified)
- line 52: Border.Background = DynamicResource `ToolColumnBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Light` (verified)
- line 53: StrokePaint.BorderThickness = DynamicResource `SwatchRingThickness` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchRingThickness` (verified)
- line 57: Border.BorderBrush = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 58: Border.BorderBrush = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 58: Border.Margin = DynamicResource `SwatchRingThickness` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchRingThickness` (verified)
- line 71: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 74: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 81: materialIcons:MaterialIcon.Height = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)
- line 81: materialIcons:MaterialIcon.Width = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)
- line 87: materialIcons:MaterialIcon.Height = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)
- line 87: materialIcons:MaterialIcon.Width = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)

## Styles

- line 15: `Button.swatchAction`, sets Height, MinHeight, MinWidth, Width, uses SwatchButtonSize
- line 21: `Button.swatchSquare`, sets Background, BorderThickness, Height, HorizontalContentAlignment, MinHeight, MinWidth, Padding, VerticalContentAlignment, Width, uses SwatchSize
- line 32: `Button.swatchSquare:disabled`, sets Opacity
- line 35: `Button.swatchSquare Border`, sets CornerRadius

## Event handlers

- line 46: Flyout.Closed = `OnStrokeFlyoutClosed` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnStrokeFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 46: Flyout.Opened = `OnStrokeFlyoutOpened` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnStrokeFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 48: StrokePicker.CloseRequested = `OnStrokeCloseRequested` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnStrokeCloseRequested(System.Object,System.EventArgs)` (verified)
- line 65: Flyout.Closed = `OnFillFlyoutClosed` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnFillFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 65: Flyout.Opened = `OnFillFlyoutOpened` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnFillFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 67: FillPicker.CloseRequested = `OnFillCloseRequested` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnFillCloseRequested(System.Object,System.EventArgs)` (verified)
