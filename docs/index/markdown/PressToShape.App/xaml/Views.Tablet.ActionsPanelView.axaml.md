# ActionsPanelView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.ActionsPanelView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/ActionsPanelViewTests.cs:39)
- `T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:38 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:38)
- `T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml:1)

## Bindings

- line 10: UserControl.IsVisible = Binding `IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.IsOpen` (verified)
- line 67: ItemsControl.ItemsSource = Binding `Tabs` -> `P:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.Tabs` (verified)
- line 75: controls:ToolToggleButton.IsChecked = Binding `IsCurrent` -> `P:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel.IsCurrent` (verified)
- line 76: controls:ToolToggleButton.Command = Binding `$parent[UserControl].((vm:ActionsPanelViewModel)DataContext).SelectTabCommand` -> unresolved: at the start the path has an attached property or cast ((vm:ActionsPanelViewModel)DataContext).SelectTabCommand, which is not modelled, source $parent[UserControl]
- line 77: controls:ToolToggleButton.CommandParameter = Binding `` -> unresolved: x:DataType vm:ActionsTabViewModel
- line 78: controls:ToolToggleButton.AutomationProperties.Name = Binding `Title` -> `P:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel.Title` (verified)
- line 79: TextBlock.Text = Binding `Title` -> `P:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel.Title` (verified)
- line 87: ItemsControl.ItemsSource = Binding `CurrentTab.Sections` -> `P:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel.Sections` (verified)
- line 92: TextBlock.Text = Binding `Title` -> `P:PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel.Title` (verified)
- line 93: ItemsControl.ItemsSource = Binding `Actions` -> `P:PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel.Actions` (verified)
- line 102: Button.Command = Binding `Command` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.Command` (verified), command
- line 102: Button.IsVisible = Binding `!IsCheckable` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.IsCheckable` (verified)
- line 103: Button.AutomationProperties.Name = Binding `AccessibleName` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.AccessibleName` (verified)
- line 104: TextBlock.Text = Binding `Label` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.Label` (verified)
- line 106: controls:ToolToggleButton.IsVisible = Binding `IsCheckable` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.IsCheckable` (verified)
- line 107: controls:ToolToggleButton.Command = Binding `Command` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.Command` (verified), command
- line 107: controls:ToolToggleButton.IsChecked = Binding `IsChecked` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.IsChecked` (verified)
- line 108: controls:ToolToggleButton.AutomationProperties.Name = Binding `AccessibleName` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.AccessibleName` (verified)
- line 109: TextBlock.Text = Binding `Label` -> `P:PressToShape.App.ViewModels.Tablet.ActionViewModel.Label` (verified)

## Resource references

- line 11: UserControl.Width = DynamicResource `ActionsPanelWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsPanelWidth` (verified)
- line 18: Setter.BorderThickness = DynamicResource `ActionsTabLine` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsTabLine` (verified)
- line 21: Setter.MinHeight = DynamicResource `ActionsTabHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsTabHeight` (verified)
- line 31: Setter.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 35: Setter.BorderBrush = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 36: Setter.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 41: Setter.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 42: Setter.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 44: Setter.Margin = DynamicResource `ActionsButtonMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsButtonMargin` (verified)
- line 52: Setter.Background = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 53: Setter.Foreground = DynamicResource `AppAccentForegroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentForegroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentForegroundBrush@Light` (verified)
- line 56: Setter.Background = DynamicResource `ControlBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlBackgroundBrush@Light` (verified)
- line 57: Setter.Foreground = DynamicResource `TextDisabledBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextDisabledBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextDisabledBrush@Light` (verified)
- line 61: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 62: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 63: Border.CornerRadius = DynamicResource `ActionsPanelCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsPanelCornerRadius` (verified)
- line 66: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 87: ItemsControl.Margin = DynamicResource `ActionsContentPadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsContentPadding` (verified)
- line 91: TextBlock.Margin = DynamicResource `ActionsHeadingMargin` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ActionsHeadingMargin` (verified)
- line 92: TextBlock.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)

## Styles

- line 15: `ToggleButton.actionsTab`, sets Background, BorderBrush, BorderThickness, CornerRadius, FontWeight, HorizontalAlignment, HorizontalContentAlignment, MinHeight, Padding, VerticalAlignment, VerticalContentAlignment, uses ActionsTabHeight, ActionsTabLine
- line 28: `ToggleButton.actionsTab /template/ ContentPresenter#PART_ContentPresenter`, sets Background, BorderBrush, Foreground, uses TextSecondaryBrush
- line 33: `ToggleButton.actionsTab:checked /template/ ContentPresenter#PART_ContentPresenter`, sets Background, BorderBrush, Foreground, uses AppAccentBrush, TextPrimaryBrush
- line 40: `Button.action, ToggleButton.action`, sets Background, BorderThickness, Foreground, HorizontalAlignment, HorizontalContentAlignment, Margin, Padding, VerticalAlignment, VerticalContentAlignment, uses ActionsButtonMargin, ControlBackgroundBrush, TextPrimaryBrush
- line 51: `ToggleButton.action:checked /template/ ContentPresenter#PART_ContentPresenter`, sets Background, Foreground, uses AppAccentBrush, AppAccentForegroundBrush
- line 55: `Button.action:disabled /template/ ContentPresenter#PART_ContentPresenter, ToggleButton.action:disabled /template/ ContentPresenter#PART_ContentPresenter`, sets Background, Foreground, uses ControlBackgroundBrush, TextDisabledBrush

## Templates

- line 74: DataTemplate for `vm:ActionsTabViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel`)
- line 89: DataTemplate for `vm:ActionsSectionViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`)
- line 100: DataTemplate for `vm:ActionViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionViewModel`)
