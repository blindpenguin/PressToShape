# ModifierButtonsView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/ModifierButtonsView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.ModifierButtonsView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:33 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:33)
- `T:PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/ModifierButtonsView.axaml:1)

## Bindings

- line 9: UserControl.IsVisible = Binding `IsVisible` -> `P:PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel.IsVisible` (verified)
- line 36: ShiftButton.Classes.on = Binding `IsShiftOn` -> `P:PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel.IsShiftOn` (verified)
- line 39: AltButton.Classes.on = Binding `IsAltOn` -> `P:PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel.IsAltOn` (verified)

## Resource references

- line 15: Setter.Width = DynamicResource `FavoriteButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonSize` (verified)
- line 16: Setter.Height = DynamicResource `FavoriteButtonSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonSize` (verified)
- line 17: Setter.CornerRadius = DynamicResource `FavoriteButtonCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteButtonCornerRadius` (verified)
- line 18: Setter.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 19: Setter.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 27: Setter.Background = DynamicResource `AppAccentBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentBrush@Light` (verified)
- line 30: Setter.Foreground = DynamicResource `AppAccentForegroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentForegroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/AppAccentForegroundBrush@Light` (verified)
- line 35: StackPanel.Spacing = DynamicResource `FavoriteSpacing` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/FavoriteSpacing` (verified)

## Styles

- line 14: `Border.modifier`, sets Background, BorderBrush, BorderThickness, CornerRadius, Height, Width, uses BorderStrongBrush, FavoriteButtonCornerRadius, FavoriteButtonSize, PanelBackgroundBrush
- line 22: `Border.modifier > TextBlock`, sets HorizontalAlignment, VerticalAlignment
- line 26: `Border.modifier.on`, sets Background, uses AppAccentBrush
- line 29: `Border.modifier.on > TextBlock`, sets Foreground, uses AppAccentForegroundBrush
