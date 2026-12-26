# FloatingBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/FloatingBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.FloatingBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:29 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:29)
- `T:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:1)

## Bindings

- line 14: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsVisible` (verified)
- line 28: StackPanel.IsVisible = Binding `ShowNode` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowNode` (verified)
- line 29: Button.Classes.selected = Binding `IsCorner` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsCorner` (verified)
- line 29: Button.Command = Binding `MakeCornerCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MakeCornerCommand` (verified), command
- line 30: Button.Classes.selected = Binding `IsSmooth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsSmooth` (verified)
- line 30: Button.Command = Binding `MakeSmoothCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MakeSmoothCommand` (verified), command
- line 31: Button.Classes.selected = Binding `IsSymmetric` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsSymmetric` (verified)
- line 31: Button.Command = Binding `MakeSymmetricCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MakeSymmetricCommand` (verified), command
- line 33: Button.Command = Binding `StraightenCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.StraightenCommand` (verified), command
- line 34: Button.Command = Binding `CurveCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.CurveCommand` (verified), command
- line 35: Button.Command = Binding `DeleteNodesCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.DeleteNodesCommand` (verified), command
- line 41: StackPanel.IsVisible = Binding `ShowBrush` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowBrush` (verified)
- line 42: tablet:BarNumberView.DataContext = Binding `BrushWidth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.BrushWidth` (verified)
- line 42: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 43: tablet:BarNumberView.DataContext = Binding `Smoothing` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.Smoothing` (verified)
- line 43: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 47: StackPanel.IsVisible = Binding `ShowText` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowText` (verified)
- line 48: tablet:BarNumberView.DataContext = Binding `FontSize` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.FontSize` (verified)
- line 48: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowText` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowText, which is not modelled, source $parent[UserControl]
- line 49: StackPanel.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 50: ToggleButton.IsChecked = Binding `IsBold` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsBold` (verified)
- line 54: ToggleButton.IsChecked = Binding `IsItalic` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsItalic` (verified)
- line 58: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 58: ToggleButton.IsChecked = Binding `IsAlignedLeft` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedLeft` (verified)
- line 62: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 62: ToggleButton.IsChecked = Binding `IsAlignedCenter` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedCenter` (verified)
- line 66: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 66: ToggleButton.IsChecked = Binding `IsAlignedRight` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedRight` (verified)
- line 74: StackPanel.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 75: FillButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowFill` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowFill, which is not modelled, source $parent[UserControl]
- line 76: FillButton.IsEnabled = Binding `Fill.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 85: Border.IsVisible = Binding `Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 86: Border.Background = Binding `Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 88: Border.IsVisible = Binding `!Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 89: TextBlock.IsVisible = Binding `Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 94: StrokeButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 95: StrokeButton.IsEnabled = Binding `Stroke.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 104: Border.IsVisible = Binding `Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 105: Border.Background = Binding `Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 107: Border.IsVisible = Binding `!Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 108: TextBlock.IsVisible = Binding `Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 113: BrushButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 114: BrushButton.IsEnabled = Binding `BrushColor.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 123: Border.IsVisible = Binding `BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 124: Border.Background = Binding `BrushColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 126: Border.IsVisible = Binding `!BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 127: TextBlock.IsVisible = Binding `BrushColor.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 134: tablet:BarNumberView.DataContext = Binding `StrokeWidth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.StrokeWidth` (verified)
- line 134: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 135: tablet:BarNumberView.DataContext = Binding `Opacity` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.Opacity` (verified)
- line 135: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowOpacity` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowOpacity, which is not modelled, source $parent[UserControl]
- line 137: Button.Command = Binding `MoreCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MoreCommand` (verified), command

## Resource references

- line 20: Setter.Width = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 21: Setter.Height = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 36: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 36: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 52: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 52: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 56: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 56: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 60: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 60: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 64: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 64: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 68: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 68: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 85: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 88: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 104: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 107: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 123: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 126: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)

## Styles

- line 19: `Border.swatch`, sets Height, Width, uses BarSwatchSize

## Event handlers

- line 78: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 78: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 79: FillPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 97: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 97: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 98: StrokePicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 116: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 116: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 117: BrushPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
