# ColorPickerView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/ColorPickerView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.ColorPickerView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.PropertiesViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/SwatchesView.axaml:48 (src/PressToShape.App/Views/Editor/SwatchesView.axaml:48)
- `T:PressToShape.App.ViewModels.Editor.PropertiesViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/SwatchesView.axaml:67 (src/PressToShape.App/Views/Editor/SwatchesView.axaml:67)
- `T:PressToShape.App.ViewModels.Editor.PropertiesViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/ColorPickerView.axaml:1)

## Bindings

- line 15: Editor.Label = Binding `$parent[local:ColorPickerView].Label` -> `P:PressToShape.App.Views.Editor.ColorPickerView.Label` (verified), source $parent[local:ColorPickerView]
- line 15: Editor.Swatches = Binding `Palette.Swatches` -> `P:PressToShape.App.ViewModels.Editor.PaletteViewModel.Swatches` (verified)
- line 22: ItemsControl.ItemsSource = Binding `RecentColors` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.RecentColors` (verified)
- line 30: Border.Background = Binding `.` -> unresolved: x:DataType coreShapes:Color, converter x:Static local:CoreColorBrushConverter.Instance

## Resource references

- line 29: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)

## Templates

- line 27: DataTemplate for `coreShapes:Color` (`T:PressToShape.Core.Shapes.Color`)

## Event handlers

- line 17: NoneButton.Click = `OnNoneClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnNoneClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 18: Button.Click = `OnAddToPaletteClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnAddToPaletteClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 19: Button.Click = `OnPickClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnPickClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 28: Button.Click = `OnRecentClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnRecentClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
