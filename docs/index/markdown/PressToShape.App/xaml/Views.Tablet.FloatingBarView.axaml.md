# FloatingBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/FloatingBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.FloatingBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:29 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:29)
- `T:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:1)

## Bindings

- line 14: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsVisible` (verified)
- line 36: StackPanel.IsVisible = Binding `ShowNode` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowNode` (verified)
- line 37: Button.Classes.selected = Binding `IsCorner` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsCorner` (verified)
- line 37: Button.Command = Binding `MakeCornerCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MakeCornerCommand` (verified), command
- line 40: Button.Classes.selected = Binding `IsSmooth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsSmooth` (verified)
- line 40: Button.Command = Binding `MakeSmoothCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MakeSmoothCommand` (verified), command
- line 43: Button.Classes.selected = Binding `IsSymmetric` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.IsSymmetric` (verified)
- line 43: Button.Command = Binding `MakeSymmetricCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MakeSymmetricCommand` (verified), command
- line 47: Button.Command = Binding `StraightenCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.StraightenCommand` (verified), command
- line 50: Button.Command = Binding `CurveCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.CurveCommand` (verified), command
- line 53: Button.IsEnabled = Binding `CanMerge` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.CanMerge` (verified)
- line 58: Button.Command = Binding `MergeAtFirstCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MergeAtFirstCommand` (verified), command
- line 60: Button.Command = Binding `MergeInMiddleCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MergeInMiddleCommand` (verified), command
- line 62: Button.Command = Binding `MergeAtLastCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MergeAtLastCommand` (verified), command
- line 68: Button.Command = Binding `DeleteNodesCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.DeleteNodesCommand` (verified), command
- line 74: StackPanel.IsVisible = Binding `ShowBrush` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowBrush` (verified)
- line 75: tablet:BarNumberView.DataContext = Binding `BrushWidth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.BrushWidth` (verified)
- line 75: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 76: tablet:BarNumberView.DataContext = Binding `Smoothing` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.Smoothing` (verified)
- line 76: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 80: StackPanel.IsVisible = Binding `ShowText` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowText` (verified)
- line 81: tablet:BarNumberView.DataContext = Binding `FontSize` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.FontSize` (verified)
- line 81: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowText` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowText, which is not modelled, source $parent[UserControl]
- line 82: StackPanel.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 83: ToggleButton.IsChecked = Binding `IsBold` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsBold` (verified)
- line 87: ToggleButton.IsChecked = Binding `IsItalic` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsItalic` (verified)
- line 91: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 91: ToggleButton.IsChecked = Binding `IsAlignedLeft` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedLeft` (verified)
- line 95: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 95: ToggleButton.IsChecked = Binding `IsAlignedCenter` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedCenter` (verified)
- line 99: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 99: ToggleButton.IsChecked = Binding `IsAlignedRight` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedRight` (verified)
- line 107: StackPanel.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 108: FillButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowFill` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowFill, which is not modelled, source $parent[UserControl]
- line 109: FillButton.IsEnabled = Binding `Fill.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 118: Border.IsVisible = Binding `Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 119: Border.Background = Binding `Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 121: Border.IsVisible = Binding `!Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 122: TextBlock.IsVisible = Binding `Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 127: StrokeButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 128: StrokeButton.IsEnabled = Binding `Stroke.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 137: Border.IsVisible = Binding `Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 138: Border.Background = Binding `Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 140: Border.IsVisible = Binding `!Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 141: TextBlock.IsVisible = Binding `Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 146: BrushButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 147: BrushButton.IsEnabled = Binding `BrushColor.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 156: Border.IsVisible = Binding `BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 157: Border.Background = Binding `BrushColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 159: Border.IsVisible = Binding `!BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 160: TextBlock.IsVisible = Binding `BrushColor.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 167: StackPanel.IsVisible = Binding `ShowSketch` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.ShowSketch` (verified)
- line 168: SketchButton.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties.ShowSketchColor` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties.ShowSketchColor, which is not modelled, source $parent[UserControl]
- line 169: SketchButton.DataContext = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 177: Border.Background = Binding `SketchColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 180: tablet:BarNumberView.DataContext = Binding `SketchSize` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.SketchSize` (verified)
- line 181: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).Properties.ShowSketchSize` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).Properties.ShowSketchSize, which is not modelled, source $parent[UserControl]
- line 184: tablet:BarNumberView.DataContext = Binding `StrokeWidth` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.StrokeWidth` (verified)
- line 184: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 185: tablet:BarNumberView.DataContext = Binding `Opacity` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.Opacity` (verified)
- line 185: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:FloatingBarViewModel)DataContext).ShowOpacity` -> unresolved: at the start the path has an attached property or cast ((vm:FloatingBarViewModel)DataContext).ShowOpacity, which is not modelled, source $parent[UserControl]
- line 187: Button.Command = Binding `MoreCommand` -> `P:PressToShape.App.ViewModels.Tablet.FloatingBarViewModel.MoreCommand` (verified), command

## Resource references

- line 28: Setter.Width = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 29: Setter.Height = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 38: PathIcon.Data = StaticResource `CornerNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/CornerNodeIcon` (verified)
- line 38: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 38: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 41: PathIcon.Data = StaticResource `SmoothNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/SmoothNodeIcon` (verified)
- line 41: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 41: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 44: PathIcon.Data = StaticResource `SymmetricNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/SymmetricNodeIcon` (verified)
- line 44: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 44: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 48: PathIcon.Data = StaticResource `StraightSegmentIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/StraightSegmentIcon` (verified)
- line 48: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 48: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 51: PathIcon.Data = StaticResource `CurvedSegmentIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/CurvedSegmentIcon` (verified)
- line 51: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 51: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 54: PathIcon.Data = StaticResource `MergeNodesIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/MergeNodesIcon` (verified)
- line 54: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 54: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 69: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 69: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 85: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 85: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 89: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 89: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 93: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 93: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 97: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 97: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 101: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 101: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 116: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 116: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 118: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 121: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 135: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 135: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 137: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 140: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 154: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 154: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 156: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 159: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 176: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 188: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 188: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Styles

- line 27: `Border.swatch`, sets Height, Width, uses BarSwatchSize

## Event handlers

- line 58: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 60: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 62: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 111: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 111: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 112: FillPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 130: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 130: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 131: StrokePicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 149: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 149: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 150: BrushPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 172: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 172: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 173: SketchBarPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.FloatingBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
