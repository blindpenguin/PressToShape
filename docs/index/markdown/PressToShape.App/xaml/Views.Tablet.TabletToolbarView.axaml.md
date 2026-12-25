# TabletToolbarView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.TabletToolbarView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:103)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:119)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:133)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:216)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:237)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:261)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:71)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:757)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:84)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:21 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:21)
- `T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml:1)

## Bindings

- line 19: GalleryButton.Command = Binding `GalleryButton.Command` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Command` (verified)
- line 20: GalleryButton.AutomationProperties.Name = Binding `GalleryButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 20: GalleryButton.ToolTip.Tip = Binding `GalleryButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 21: materialIcons:MaterialIcon.Kind = Binding `GalleryButton.Icon` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Icon` (verified)
- line 29: TextBlock.Text = Binding `DocumentTitle` -> `P:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel.DocumentTitle` (verified)
- line 33: Button.Command = Binding `UndoButton.Command` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Command` (verified)
- line 33: Button.IsEnabled = Binding `UndoButton.IsEnabled` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.IsEnabled` (verified)
- line 34: Button.AutomationProperties.Name = Binding `UndoButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 34: Button.ToolTip.Tip = Binding `UndoButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 35: materialIcons:MaterialIcon.Kind = Binding `UndoButton.Icon` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Icon` (verified)
- line 37: Button.Command = Binding `RedoButton.Command` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Command` (verified)
- line 37: Button.IsEnabled = Binding `RedoButton.IsEnabled` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.IsEnabled` (verified)
- line 38: Button.AutomationProperties.Name = Binding `RedoButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 38: Button.ToolTip.Tip = Binding `RedoButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 39: materialIcons:MaterialIcon.Kind = Binding `RedoButton.Icon` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Icon` (verified)
- line 43: Button.Command = Binding `DuplicateButton.Command` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Command` (verified)
- line 43: Button.IsEnabled = Binding `DuplicateButton.IsEnabled` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.IsEnabled` (verified)
- line 44: Button.AutomationProperties.Name = Binding `DuplicateButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 44: Button.ToolTip.Tip = Binding `DuplicateButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 45: materialIcons:MaterialIcon.Kind = Binding `DuplicateButton.Icon` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Icon` (verified)
- line 47: Button.Command = Binding `DeleteButton.Command` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Command` (verified)
- line 47: Button.IsEnabled = Binding `DeleteButton.IsEnabled` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.IsEnabled` (verified)
- line 48: Button.AutomationProperties.Name = Binding `DeleteButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 48: Button.ToolTip.Tip = Binding `DeleteButton.Name` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Name` (verified)
- line 49: materialIcons:MaterialIcon.Kind = Binding `DeleteButton.Icon` -> `P:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel.Icon` (verified)
- line 55: ItemsControl.ItemsSource = Binding `PanelButtons` -> `P:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel.PanelButtons` (verified)
- line 63: controls:ToolToggleButton.Command = Binding `ToggleCommand` -> `P:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel.ToggleCommand` (verified), command
- line 63: controls:ToolToggleButton.IsChecked = Binding `IsActive` -> `P:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel.IsActive` (verified)
- line 64: controls:ToolToggleButton.AutomationProperties.Name = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel.Name` (verified)
- line 64: controls:ToolToggleButton.ToolTip.Tip = Binding `Name` -> `P:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel.Name` (verified)
- line 65: materialIcons:MaterialIcon.Kind = Binding `Icon` -> `P:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel.Icon` (verified)
- line 73: ActionsButton.Command = Binding `Actions.ToggleCommand` -> `P:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.ToggleCommand` (verified), command
- line 73: ActionsButton.IsChecked = Binding `Actions.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.IsOpen` (verified)

## Resource references

- line 13: Border.Background = DynamicResource `ToolbarBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarBackgroundBrush@Light` (verified)
- line 14: Border.BorderBrush = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 15: Border.MinHeight = DynamicResource `ToolbarHeight` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ToolbarHeight` (verified)
- line 21: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 21: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 26: TextBlock.FontSize = DynamicResource `SectionHeaderFontSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SectionHeaderFontSize` (verified)
- line 28: TextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
- line 35: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 35: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 39: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 39: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 45: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 45: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 49: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 49: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 52: Border.Background = DynamicResource `BorderSubtleBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderSubtleBrush@Light` (verified)
- line 65: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 65: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 75: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 75: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)

## Templates

- line 62: DataTemplate for `vm:PanelButtonViewModel` (`T:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel`)
