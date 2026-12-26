# PalettesSettingsPageView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.PalettesSettingsPageView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/PalettesSettingsPageViewTests.cs:26)
- `T:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:1)

## Bindings

- line 24: ImportButton.Command = Binding `ImportCommand` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.ImportCommand` (verified), command
- line 26: PaletteList.ItemsSource = Binding `Items` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.Items` (verified)
- line 26: PaletteList.SelectedItem = Binding `Selected` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.Selected` (verified)
- line 31: TextBlock.Text = Binding `Name` -> `P:PressToShape.App.ViewModels.Editor.PaletteItem.Name` (verified)
- line 32: materialIcons:MaterialIcon.IsVisible = Binding `IsDefault` -> `P:PressToShape.App.ViewModels.Editor.PaletteItem.IsDefault` (verified)
- line 35: ItemsControl.ItemsSource = Binding `Colors` -> `P:PressToShape.App.ViewModels.Editor.PaletteItem.Colors` (verified)
- line 42: Border.Background = Binding `.` -> unresolved: x:DataType coreShapes:Color, converter x:Static local:CoreColorBrushConverter.Instance
- line 52: DefaultButton.Command = Binding `SetDefaultCommand` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.SetDefaultCommand` (verified), command
- line 53: RenameButton.Command = Binding `RenameCommand` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.RenameCommand` (verified), command
- line 54: DuplicateButton.Command = Binding `DuplicateCommand` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.DuplicateCommand` (verified), command
- line 55: DeleteButton.Command = Binding `DeleteCommand` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.DeleteCommand` (verified), command
- line 58: ColorList.ItemsSource = Binding `Selected.Colors` -> `P:PressToShape.App.ViewModels.Editor.PaletteItem.Colors` (verified)
- line 58: ColorList.SelectedIndex = Binding `SelectedColorIndex` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.SelectedColorIndex` (verified)
- line 66: Border.Background = Binding `.` -> unresolved: x:DataType coreShapes:Color, converter x:Static local:CoreColorBrushConverter.Instance
- line 73: AddColorButton.IsEnabled = Binding `CanAddColor` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.CanAddColor` (verified)
- line 83: ChangeColorButton.IsEnabled = Binding `CanChangeColor` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.CanChangeColor` (verified)
- line 93: RemoveColorButton.Command = Binding `RemoveColorCommand` -> `P:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.RemoveColorCommand` (verified), command

## Resource references

- line 20: StackPanel.Margin = DynamicResource `SettingsPagePadding` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsPagePadding` (verified)
- line 20: StackPanel.Spacing = DynamicResource `SettingsRowSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SettingsRowSpacing` (verified)
- line 33: materialIcons:MaterialIcon.Height = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 33: materialIcons:MaterialIcon.Width = DynamicResource `PanelIconSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelIconSize` (verified)
- line 41: Border.Height = DynamicResource `PaletteStripSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PaletteStripSwatchSize` (verified)
- line 41: Border.Width = DynamicResource `PaletteStripSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PaletteStripSwatchSize` (verified)
- line 51: WrapPanel.ItemSpacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)
- line 51: WrapPanel.LineSpacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)
- line 65: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)
- line 72: WrapPanel.ItemSpacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)
- line 72: WrapPanel.LineSpacing = DynamicResource `PanelSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelSpacing` (verified)

## Templates

- line 28: DataTemplate for `vm:PaletteItem` (`T:PressToShape.App.ViewModels.Editor.PaletteItem`)
- line 40: DataTemplate for `coreShapes:Color` (`T:PressToShape.Core.Shapes.Color`)
- line 64: DataTemplate for `coreShapes:Color` (`T:PressToShape.Core.Shapes.Color`)

## Event handlers

- line 75: Flyout.Opened = `OnAddColorOpened` -> `M:PressToShape.App.Views.Editor.PalettesSettingsPageView.OnAddColorOpened(System.Object,System.EventArgs)` (verified)
- line 78: AddOkButton.Click = `OnAddColorClick` -> `M:PressToShape.App.Views.Editor.PalettesSettingsPageView.OnAddColorClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 85: Flyout.Opened = `OnChangeColorOpened` -> `M:PressToShape.App.Views.Editor.PalettesSettingsPageView.OnChangeColorOpened(System.Object,System.EventArgs)` (verified)
- line 88: ChangeOkButton.Click = `OnChangeColorClick` -> `M:PressToShape.App.Views.Editor.PalettesSettingsPageView.OnChangeColorClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 96: Button.Click = `OnRestoreDefaultsClick` -> `M:PressToShape.App.Views.Editor.PalettesSettingsPageView.OnRestoreDefaultsClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
