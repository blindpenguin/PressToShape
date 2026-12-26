# SwatchesView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/SwatchesView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.SwatchesView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.SwatchesViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/SwatchesViewTests.cs:23)
- `T:PressToShape.App.ViewModels.Editor.SwatchesViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/ToolboxView.axaml:33 (src/PressToShape.App/Views/Editor/ToolboxView.axaml:33)
- `T:PressToShape.App.ViewModels.Editor.SwatchesViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/SwatchesView.axaml:1)

## Bindings

- line 44: StrokeSquare.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.IsEnabled` (verified)
- line 49: StrokePicker.DataContext = Binding `Properties` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.Properties` (verified)
- line 55: StrokePaint.BorderBrush = Binding `Properties.Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 55: StrokePaint.IsVisible = Binding `Properties.Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 56: TextBlock.IsVisible = Binding `Properties.Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 60: Border.IsVisible = Binding `Properties.Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 63: FillSquare.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.IsEnabled` (verified)
- line 68: FillPicker.DataContext = Binding `Properties` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.Properties` (verified)
- line 73: FillPaint.Background = Binding `Properties.Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 73: FillPaint.IsVisible = Binding `Properties.Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 74: TextBlock.IsVisible = Binding `Properties.Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 80: Button.Command = Binding `SwapColorsCommand` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.SwapColorsCommand` (verified), command
- line 86: Button.Command = Binding `ResetColorsCommand` -> `P:PressToShape.App.ViewModels.Editor.SwatchesViewModel.ResetColorsCommand` (verified), command

## Resource references

- line 16: Setter.MinWidth = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 17: Setter.MinHeight = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 18: Setter.Width = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 19: Setter.Height = DynamicResource `SwatchButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonSize` (verified)
- line 22: Setter.Width = DynamicResource `SwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchSize` (verified)
- line 23: Setter.Height = DynamicResource `SwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchSize` (verified)
- line 42: Grid.Height = DynamicResource `SwatchAreaHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchAreaHeight` (verified)
- line 42: Grid.Width = DynamicResource `SwatchAreaWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchAreaWidth` (verified)
- line 43: Grid.Margin = DynamicResource `SwatchAreaMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchAreaMargin` (verified)
- line 53: Border.Background = DynamicResource `ToolColumnBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolColumnBackgroundBrush@Light` (verified)
- line 54: StrokePaint.BorderThickness = DynamicResource `SwatchRingThickness` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchRingThickness` (verified)
- line 58: Border.BorderBrush = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 59: Border.BorderBrush = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 59: Border.Margin = DynamicResource `SwatchRingThickness` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchRingThickness` (verified)
- line 72: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 75: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 82: materialIcons:MaterialIcon.Height = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)
- line 82: materialIcons:MaterialIcon.Width = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)
- line 88: materialIcons:MaterialIcon.Height = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)
- line 88: materialIcons:MaterialIcon.Width = DynamicResource `SwatchIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchIconSize` (verified)

## Styles

- line 15: `Button.swatchAction`, sets Height, MinHeight, MinWidth, Width, uses SwatchButtonSize
- line 21: `Button.swatchSquare`, sets Background, BorderThickness, Height, HorizontalContentAlignment, MinHeight, MinWidth, Padding, VerticalContentAlignment, Width, uses SwatchSize
- line 32: `Button.swatchSquare:disabled`, sets Opacity
- line 36: `Button.swatchSquare > Panel > Border`, sets CornerRadius

## Event handlers

- line 47: Flyout.Closed = `OnStrokeFlyoutClosed` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnStrokeFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 47: Flyout.Opened = `OnStrokeFlyoutOpened` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnStrokeFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 49: StrokePicker.CloseRequested = `OnStrokeCloseRequested` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnStrokeCloseRequested(System.Object,System.EventArgs)` (verified)
- line 66: Flyout.Closed = `OnFillFlyoutClosed` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnFillFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 66: Flyout.Opened = `OnFillFlyoutOpened` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnFillFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 68: FillPicker.CloseRequested = `OnFillCloseRequested` -> `M:PressToShape.App.Views.Editor.SwatchesView.OnFillCloseRequested(System.Object,System.EventArgs)` (verified)
