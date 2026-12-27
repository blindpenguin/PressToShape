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
- line 35: Button.IsEnabled = Binding `CanMerge` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.CanMerge` (verified)
- line 39: Button.Command = Binding `MergeAtFirstCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MergeAtFirstCommand` (verified), command
- line 41: Button.Command = Binding `MergeInMiddleCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MergeInMiddleCommand` (verified), command
- line 43: Button.Command = Binding `MergeAtLastCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MergeAtLastCommand` (verified), command
- line 49: Button.Command = Binding `DeleteNodesCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.DeleteNodesCommand` (verified), command
- line 55: StackPanel.IsVisible = Binding `ShowBrush` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowBrush` (verified)
- line 56: tablet:BarNumberView.DataContext = Binding `BrushWidth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.BrushWidth` (verified)
- line 56: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 57: tablet:BarNumberView.DataContext = Binding `Smoothing` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.Smoothing` (verified)
- line 57: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 61: StackPanel.IsVisible = Binding `ShowText` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowText` (verified)
- line 62: tablet:BarNumberView.DataContext = Binding `FontSize` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.FontSize` (verified)
- line 62: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowText` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowText, which is not modelled, source $parent[UserControl]
- line 63: StackPanel.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 64: ToggleButton.IsChecked = Binding `IsBold` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsBold` (verified)
- line 68: ToggleButton.IsChecked = Binding `IsItalic` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsItalic` (verified)
- line 72: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 72: ToggleButton.IsChecked = Binding `IsAlignedLeft` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedLeft` (verified)
- line 76: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 76: ToggleButton.IsChecked = Binding `IsAlignedCenter` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedCenter` (verified)
- line 80: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 80: ToggleButton.IsChecked = Binding `IsAlignedRight` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedRight` (verified)
- line 88: StackPanel.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 89: FillButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowFill` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowFill, which is not modelled, source $parent[UserControl]
- line 90: FillButton.IsEnabled = Binding `Fill.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 99: Border.IsVisible = Binding `Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 100: Border.Background = Binding `Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 102: Border.IsVisible = Binding `!Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 103: TextBlock.IsVisible = Binding `Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 108: StrokeButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 109: StrokeButton.IsEnabled = Binding `Stroke.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 118: Border.IsVisible = Binding `Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 119: Border.Background = Binding `Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 121: Border.IsVisible = Binding `!Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 122: TextBlock.IsVisible = Binding `Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 127: BrushButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 128: BrushButton.IsEnabled = Binding `BrushColor.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 137: Border.IsVisible = Binding `BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 138: Border.Background = Binding `BrushColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 140: Border.IsVisible = Binding `!BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 141: TextBlock.IsVisible = Binding `BrushColor.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 148: tablet:BarNumberView.DataContext = Binding `StrokeWidth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.StrokeWidth` (verified)
- line 148: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 149: tablet:BarNumberView.DataContext = Binding `Opacity` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.Opacity` (verified)
- line 149: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowOpacity` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowOpacity, which is not modelled, source $parent[UserControl]
- line 151: Button.Command = Binding `MoreCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MoreCommand` (verified), command

## Resource references

- line 20: Setter.Width = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 21: Setter.Height = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 50: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 50: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 66: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 66: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 70: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 70: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 74: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 74: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 78: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 78: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 82: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 82: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 99: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 102: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 118: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 121: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 137: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 140: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)

## Styles

- line 19: `Border.swatch`, sets Height, Width, uses BarSwatchSize

## Event handlers

- line 39: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 41: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 43: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 92: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 92: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 93: FillPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 111: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 111: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 112: StrokePicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 130: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 130: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 131: BrushPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
