# GeneratorBarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/GeneratorBarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.GeneratorBarView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:103 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:103)
- `T:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/GeneratorBarView.axaml:1)

## Bindings

- line 7: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel.IsVisible` (verified)
- line 8: UserControl.Canvas.Left = Binding `X` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel.X` (verified)
- line 8: UserControl.Canvas.Top = Binding `Y` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel.Y` (verified)
- line 12: ItemsControl.ItemsSource = Binding `Items` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel.Items` (verified)
- line 21: Border.IsVisible = Binding `StartsGroup` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.StartsGroup` (verified)
- line 22: ToggleButton.Command = Binding `Command` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Command` (verified), command
- line 22: ToggleButton.IsChecked = Binding `IsActive` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarChoiceViewModel.IsActive` (verified)
- line 23: ToggleButton.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Name` (verified)
- line 23: ToggleButton.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.IsEnabled` (verified)
- line 23: ToggleButton.ToolTip.Tip = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Name` (verified)
- line 24: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Icon` (verified)
- line 30: Border.IsVisible = Binding `StartsGroup` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.StartsGroup` (verified)
- line 31: Button.Command = Binding `Command` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Command` (verified), command
- line 31: Button.IsEnabled = Binding `IsEnabled` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.IsEnabled` (verified)
- line 32: Button.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Name` (verified)
- line 32: Button.ToolTip.Tip = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Name` (verified)
- line 33: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Icon` (verified)

## Resource references

- line 24: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 24: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 33: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 33: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Templates

- line 19: DataTemplate for `vm:GeneratorBarChoiceViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorBarChoiceViewModel`)
- line 28: DataTemplate for `vm:GeneratorBarActionViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorBarActionViewModel`)
