# FavoriteToolsView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/FavoriteToolsView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.FavoriteToolsView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:37 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:37)
- `T:PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/FavoriteToolsView.axaml:1)

## Bindings

- line 28: ItemsControl.ItemsSource = Binding `Items` -> `P:PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel.Items` (verified)
- line 37: controls:ToolToggleButton.IsChecked = Binding `IsActive` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.IsActive` (verified)
- line 38: controls:ToolToggleButton.Command = Binding `SelectCommand` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.SelectCommand` (verified), command
- line 39: controls:ToolToggleButton.ToolTip.Tip = Binding `ToolTip` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.ToolTip` (verified)
- line 40: controls:ToolToggleButton.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Name` (verified)
- line 41: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Icon` (verified)

## Resource references

- line 13: Setter.Width = DynamicResource `FavoriteButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonSize` (verified)
- line 14: Setter.Height = DynamicResource `FavoriteButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonSize` (verified)
- line 15: Setter.MinWidth = DynamicResource `FavoriteButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonSize` (verified)
- line 16: Setter.MinHeight = DynamicResource `FavoriteButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonSize` (verified)
- line 17: Setter.CornerRadius = DynamicResource `FavoriteButtonCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonCornerRadius` (verified)
- line 18: Setter.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 19: Setter.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 23: Setter.Opacity = DynamicResource `FavoriteFadedOpacity` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteFadedOpacity` (verified)
- line 31: StackPanel.Spacing = DynamicResource `FavoriteSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteSpacing` (verified)
- line 41: materialIcons:MaterialIcon.Height = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)
- line 41: materialIcons:MaterialIcon.Width = DynamicResource `ToolIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolIconSize` (verified)

## Styles

- line 12: `ToggleButton.tool.favorite`, sets Background, BorderBrush, BorderThickness, CornerRadius, Height, MinHeight, MinWidth, Width, uses BorderStrongBrush, FavoriteButtonCornerRadius, FavoriteButtonSize, PanelBackgroundBrush
- line 22: `ToggleButton.tool.favorite.faded`, sets IsHitTestVisible, Opacity, uses FavoriteFadedOpacity

## Templates

- line 35: DataTemplate for `editorVm:ToolItemViewModel` (`T:PressToShape.App.ViewModels.Editor.ToolItemViewModel`)
