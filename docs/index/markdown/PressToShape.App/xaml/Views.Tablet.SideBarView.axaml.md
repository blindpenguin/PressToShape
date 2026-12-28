# SideBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/SideBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.SideBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.SideBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28)
- `T:PressToShape.App.ViewModels.Tablet.SideBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/SideBarView.axaml:1)

## Bindings

- line 14: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsVisible` (verified)
- line 15: UserControl.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsEnabled` (verified)
- line 38: StackPanel.IsVisible = Binding `ShowNode` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowNode` (verified)
- line 39: Button.Classes.selected = Binding `IsCorner` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsCorner` (verified)
- line 39: Button.Command = Binding `MakeCornerCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MakeCornerCommand` (verified), command
- line 42: Button.Classes.selected = Binding `IsSmooth` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsSmooth` (verified)
- line 42: Button.Command = Binding `MakeSmoothCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MakeSmoothCommand` (verified), command
- line 45: Button.Classes.selected = Binding `IsSymmetric` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsSymmetric` (verified)
- line 45: Button.Command = Binding `MakeSymmetricCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MakeSymmetricCommand` (verified), command
- line 49: Button.Command = Binding `StraightenCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.StraightenCommand` (verified), command
- line 52: Button.Command = Binding `CurveCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.CurveCommand` (verified), command
- line 55: Button.IsEnabled = Binding `CanMerge` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.CanMerge` (verified)
- line 60: Button.Command = Binding `MergeAtFirstCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MergeAtFirstCommand` (verified), command
- line 62: Button.Command = Binding `MergeInMiddleCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MergeInMiddleCommand` (verified), command
- line 64: Button.Command = Binding `MergeAtLastCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MergeAtLastCommand` (verified), command
- line 70: Button.Command = Binding `DeleteNodesCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.DeleteNodesCommand` (verified), command
- line 76: StackPanel.IsVisible = Binding `ShowBrush` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowBrush` (verified)
- line 77: tablet:BarNumberView.DataContext = Binding `BrushWidth` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.BrushWidth` (verified)
- line 77: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 78: tablet:BarNumberView.DataContext = Binding `Smoothing` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.Smoothing` (verified)
- line 78: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 82: StackPanel.IsVisible = Binding `ShowText` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowText` (verified)
- line 83: tablet:BarNumberView.DataContext = Binding `FontSize` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.FontSize` (verified)
- line 83: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowText` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowText, which is not modelled, source $parent[UserControl]
- line 84: StackPanel.DataContext = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 85: ToggleButton.IsChecked = Binding `IsBold` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsBold` (verified)
- line 89: ToggleButton.IsChecked = Binding `IsItalic` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsItalic` (verified)
- line 93: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 93: ToggleButton.IsChecked = Binding `IsAlignedLeft` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedLeft` (verified)
- line 97: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 97: ToggleButton.IsChecked = Binding `IsAlignedCenter` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedCenter` (verified)
- line 101: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 101: ToggleButton.IsChecked = Binding `IsAlignedRight` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedRight` (verified)
- line 109: StackPanel.DataContext = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 110: FillButton.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowFill` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowFill, which is not modelled, source $parent[UserControl]
- line 111: FillButton.IsEnabled = Binding `Fill.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 120: Border.IsVisible = Binding `Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 121: Border.Background = Binding `Fill.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 123: Border.IsVisible = Binding `!Fill.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 124: TextBlock.IsVisible = Binding `Fill.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 129: StrokeButton.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 130: StrokeButton.IsEnabled = Binding `Stroke.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 139: Border.IsVisible = Binding `Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 140: Border.Background = Binding `Stroke.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 142: Border.IsVisible = Binding `!Stroke.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 143: TextBlock.IsVisible = Binding `Stroke.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 148: BrushButton.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 149: BrushButton.IsEnabled = Binding `BrushColor.IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsEnabled` (verified)
- line 158: Border.IsVisible = Binding `BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 159: Border.Background = Binding `BrushColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 161: Border.IsVisible = Binding `!BrushColor.HasColor` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.HasColor` (verified)
- line 162: TextBlock.IsVisible = Binding `BrushColor.IsMixed` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.IsMixed` (verified)
- line 169: StackPanel.IsVisible = Binding `ShowSketch` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowSketch` (verified)
- line 170: SketchButton.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties.ShowSketchColor` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties.ShowSketchColor, which is not modelled, source $parent[UserControl]
- line 171: SketchButton.DataContext = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 179: Border.Background = Binding `SketchColor.Paint` -> `P:PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Paint` (verified), converter x:Static editor:PaintBrushConverter.Instance
- line 182: tablet:BarNumberView.DataContext = Binding `SketchSize` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.SketchSize` (verified)
- line 183: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties.ShowSketchSize` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties.ShowSketchSize, which is not modelled, source $parent[UserControl]
- line 186: tablet:BarNumberView.DataContext = Binding `StrokeWidth` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.StrokeWidth` (verified)
- line 186: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowStroke` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowStroke, which is not modelled, source $parent[UserControl]
- line 187: tablet:BarNumberView.DataContext = Binding `Opacity` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.Opacity` (verified)
- line 187: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowOpacity` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowOpacity, which is not modelled, source $parent[UserControl]
- line 189: Button.Command = Binding `MoreCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MoreCommand` (verified), command

## Resource references

- line 29: Setter.Width = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 30: Setter.Height = DynamicResource `BarSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BarSwatchSize` (verified)
- line 40: PathIcon.Data = StaticResource `CornerNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/CornerNodeIcon` (verified)
- line 40: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 40: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 43: PathIcon.Data = StaticResource `SmoothNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/SmoothNodeIcon` (verified)
- line 43: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 43: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 46: PathIcon.Data = StaticResource `SymmetricNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/SymmetricNodeIcon` (verified)
- line 46: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 46: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 50: PathIcon.Data = StaticResource `StraightSegmentIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/StraightSegmentIcon` (verified)
- line 50: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 50: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 53: PathIcon.Data = StaticResource `CurvedSegmentIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/CurvedSegmentIcon` (verified)
- line 53: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 53: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 56: PathIcon.Data = StaticResource `MergeNodesIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/MergeNodesIcon` (verified)
- line 56: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 56: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 71: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 71: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 87: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 87: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 91: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 91: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 95: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 95: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 99: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 99: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 103: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 103: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 118: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 118: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 120: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 123: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 137: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 137: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 139: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 142: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 156: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 156: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 158: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 161: Border.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 178: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 190: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 190: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Styles

- line 28: `Border.swatch`, sets Height, Width, uses BarSwatchSize

## Event handlers

- line 60: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 62: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 64: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 113: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 113: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 114: FillPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 132: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 132: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 133: StrokePicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 151: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 151: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 152: BrushPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
- line 174: Flyout.Closed = `OnColorFlyoutClosed` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutClosed(System.Object,System.EventArgs)` (verified)
- line 174: Flyout.Opened = `OnColorFlyoutOpened` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorFlyoutOpened(System.Object,System.EventArgs)` (verified)
- line 175: SketchBarPicker.CloseRequested = `OnColorCloseRequested` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnColorCloseRequested(System.Object,System.EventArgs)` (verified)
