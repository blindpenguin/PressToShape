# SideBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/SideBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.SideBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.SideBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28)
- `T:PressToShape.App.ViewModels.Tablet.SideBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/SideBarView.axaml:1)

## Bindings

- line 13: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsVisible` (verified)
- line 14: UserControl.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsEnabled` (verified)
- line 28: StackPanel.IsVisible = Binding `ShowNode` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowNode` (verified)
- line 29: Button.Classes.selected = Binding `IsCorner` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsCorner` (verified)
- line 29: Button.Command = Binding `MakeCornerCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MakeCornerCommand` (verified), command
- line 32: Button.Classes.selected = Binding `IsSmooth` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsSmooth` (verified)
- line 32: Button.Command = Binding `MakeSmoothCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MakeSmoothCommand` (verified), command
- line 35: Button.Classes.selected = Binding `IsSymmetric` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.IsSymmetric` (verified)
- line 35: Button.Command = Binding `MakeSymmetricCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MakeSymmetricCommand` (verified), command
- line 39: Button.Command = Binding `StraightenCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.StraightenCommand` (verified), command
- line 42: Button.Command = Binding `CurveCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.CurveCommand` (verified), command
- line 45: Button.IsEnabled = Binding `CanMerge` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.CanMerge` (verified)
- line 50: Button.Command = Binding `MergeAtFirstCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MergeAtFirstCommand` (verified), command
- line 52: Button.Command = Binding `MergeInMiddleCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MergeInMiddleCommand` (verified), command
- line 54: Button.Command = Binding `MergeAtLastCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MergeAtLastCommand` (verified), command
- line 60: Button.Command = Binding `DeleteNodesCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.DeleteNodesCommand` (verified), command
- line 66: StackPanel.IsVisible = Binding `ShowBrush` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowBrush` (verified)
- line 67: tablet:BarNumberView.DataContext = Binding `BrushWidth` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.BrushWidth` (verified)
- line 67: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 68: tablet:BarNumberView.DataContext = Binding `Smoothing` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.Smoothing` (verified)
- line 68: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowBrush` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowBrush, which is not modelled, source $parent[UserControl]
- line 72: StackPanel.IsVisible = Binding `ShowText` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowText` (verified)
- line 73: tablet:BarNumberView.DataContext = Binding `FontSize` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.FontSize` (verified)
- line 73: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowText` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowText, which is not modelled, source $parent[UserControl]
- line 74: StackPanel.DataContext = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties, which is not modelled, source $parent[UserControl]
- line 75: ToggleButton.IsChecked = Binding `IsBold` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsBold` (verified)
- line 79: ToggleButton.IsChecked = Binding `IsItalic` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsItalic` (verified)
- line 83: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 83: ToggleButton.IsChecked = Binding `IsAlignedLeft` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedLeft` (verified)
- line 87: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 87: ToggleButton.IsChecked = Binding `IsAlignedCenter` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedCenter` (verified)
- line 91: ToggleButton.Command = Binding `SetTextAlignmentCommand` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignmentCommand` (verified), command
- line 91: ToggleButton.IsChecked = Binding `IsAlignedRight` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.IsAlignedRight` (verified)
- line 98: StackPanel.IsVisible = Binding `ShowSketch` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.ShowSketch` (verified)
- line 99: tablet:BarNumberView.DataContext = Binding `SketchSize` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.SketchSize` (verified)
- line 100: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).Properties.ShowSketchSize` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).Properties.ShowSketchSize, which is not modelled, source $parent[UserControl]
- line 103: tablet:BarNumberView.DataContext = Binding `StrokeWidth` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.StrokeWidth` (verified)
- line 103: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowStrokeWidth` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowStrokeWidth, which is not modelled, source $parent[UserControl]
- line 104: tablet:BarNumberView.DataContext = Binding `Opacity` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.Opacity` (verified)
- line 104: tablet:BarNumberView.IsVisible = Binding `$parent[UserControl].((vm:SideBarViewModel)DataContext).ShowOpacity` -> unresolved: at the start the path has an attached property or cast ((vm:SideBarViewModel)DataContext).ShowOpacity, which is not modelled, source $parent[UserControl]
- line 106: Button.Command = Binding `MoreCommand` -> `P:PressToShape.App.ViewModels.Tablet.SideBarViewModel.MoreCommand` (verified), command

## Resource references

- line 30: PathIcon.Data = StaticResource `CornerNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/CornerNodeIcon` (verified)
- line 30: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 30: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 33: PathIcon.Data = StaticResource `SmoothNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/SmoothNodeIcon` (verified)
- line 33: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 33: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 36: PathIcon.Data = StaticResource `SymmetricNodeIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/SymmetricNodeIcon` (verified)
- line 36: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 36: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 40: PathIcon.Data = StaticResource `StraightSegmentIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/StraightSegmentIcon` (verified)
- line 40: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 40: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 43: PathIcon.Data = StaticResource `CurvedSegmentIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/CurvedSegmentIcon` (verified)
- line 43: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 43: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 46: PathIcon.Data = StaticResource `MergeNodesIcon` -> `R:src/PressToShape.App/Styles/Icons.axaml#/ResourceDictionary/MergeNodesIcon` (verified)
- line 46: PathIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 46: PathIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 61: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 61: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 77: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 77: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 81: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 81: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 85: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 85: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 89: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 89: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 93: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 93: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 107: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 107: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Event handlers

- line 50: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 52: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 54: Button.Click = `OnMergeChosen` -> `M:PressToShape.App.Views.Tablet.SideBarView.OnMergeChosen(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
