# ToolMenuView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/ToolMenuView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.ToolMenuView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:51 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:51)
- `T:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/ToolMenuView.axaml:1)

## Bindings

- line 10: UserControl.IsVisible = Binding `IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.IsOpen` (verified)
- line 37: SearchBox.Text = Binding `SearchText` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.SearchText` (verified)
- line 41: EditButton.Command = Binding `ToggleEditCommand` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ToggleEditCommand` (verified), command
- line 43: TextBlock.IsVisible = Binding `!IsEditing` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.IsEditing` (verified)
- line 44: TextBlock.IsVisible = Binding `IsEditing` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.IsEditing` (verified)
- line 48: Panel.IsVisible = Binding `IsEditing` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.IsEditing` (verified)
- line 49: TextBlock.IsVisible = Binding `!IsFull` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.IsFull` (verified)
- line 50: FullMessage.IsVisible = Binding `IsFull` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.IsFull` (verified)
- line 58: NoMatch.IsVisible = Binding `HasNoMatch` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.HasNoMatch` (verified)
- line 59: ItemsControl.ItemsSource = Binding `Groups` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.Groups` (verified)
- line 63: TextBlock.Text = Binding `Title` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuSection.Title` (verified)
- line 64: ItemsControl.ItemsSource = Binding `Entries` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuSection.Entries` (verified)
- line 72: Button.Classes.active = Binding `Tool.IsActive` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.IsActive` (verified)
- line 73: Button.Command = Binding `$parent[UserControl].((vm:ToolMenuViewModel)DataContext).PickCommand` -> unresolved: at the start the path has an attached property or cast ((vm:ToolMenuViewModel)DataContext).PickCommand, which is not modelled, source $parent[UserControl]
- line 74: Button.AutomationProperties.Name = Binding `Tool.Name` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Name` (verified)
- line 74: Button.CommandParameter = Binding `` -> unresolved: x:DataType vm:ToolMenuEntry
- line 77: materialIcons:MaterialIcon.Kind = Binding `Tool.Icon` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Icon` (verified)
- line 79: TextBlock.Text = Binding `Tool.Name` -> `P:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Name` (verified)
- line 82: materialIcons:MaterialIcon.IsVisible = Binding `IsPinned` -> `P:PressToShape.App.ViewModels.Tablet.ToolMenuEntry.IsPinned` (verified)

## Resource references

- line 14: Setter.Height = DynamicResource `ToolMenuEntryHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolMenuEntryHeight` (verified)
- line 18: Setter.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 19: Setter.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 25: Setter.Background = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 26: Setter.Foreground = DynamicResource `AppAccentForegroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentForegroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentForegroundBrush@Light` (verified)
- line 31: Border.Padding = DynamicResource `PanelPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelPadding` (verified)
- line 31: Border.Width = DynamicResource `ToolMenuWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolMenuWidth` (verified)
- line 32: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 33: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 34: Border.CornerRadius = StaticResource `ControlCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlCornerRadius` (verified)
- line 50: FullMessage.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 58: NoMatch.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 78: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 78: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 80: TextBlock.FontSize = DynamicResource `UiFontSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/UiFontSize` (verified)
- line 84: materialIcons:MaterialIcon.Height = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 84: materialIcons:MaterialIcon.Width = DynamicResource `RowIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/RowIconSize` (verified)
- line 85: materialIcons:MaterialIcon.Foreground = DynamicResource `FavoriteStarBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteStarBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteStarBrush@Light` (verified)

## Styles

- line 13: `Button.menuTool`, sets Background, BorderThickness, Foreground, Height, HorizontalAlignment, HorizontalContentAlignment, Margin, Padding, VerticalContentAlignment, uses ControlBackgroundBrush, TextPrimaryBrush, ToolMenuEntryHeight
- line 24: `Button.menuTool.active /template/ ContentPresenter#PART_ContentPresenter`, sets Background, Foreground, uses AppAccentBrush, AppAccentForegroundBrush

## Templates

- line 61: DataTemplate for `vm:ToolMenuSection` (`T:PressToShape.App.ViewModels.Tablet.ToolMenuSection`)
- line 71: DataTemplate for `vm:ToolMenuEntry` (`T:PressToShape.App.ViewModels.Tablet.ToolMenuEntry`)
