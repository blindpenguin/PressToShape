# ColorPickerView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/ColorPickerView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.ColorPickerView`.

## View model links

- `T:PressToShape.App.ViewModels.Editor.PropertiesViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/SwatchesView.axaml:47 (src/PressToShape.App/Views/Editor/SwatchesView.axaml:47)
- `T:PressToShape.App.ViewModels.Editor.PropertiesViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Editor/SwatchesView.axaml:66 (src/PressToShape.App/Views/Editor/SwatchesView.axaml:66)
- `T:PressToShape.App.ViewModels.Editor.PropertiesViewModel` (verified): x:DataType (src/PressToShape.App/Views/Editor/ColorPickerView.axaml:1)

## Bindings

- line 17: Picker.AutomationProperties.Name = Binding `$parent[local:ColorPickerView].Label` -> `P:PressToShape.App.Views.Editor.ColorPickerView.Label` (verified), source $parent[local:ColorPickerView]
- line 18: HexBox.Color = Binding `#Picker.Color` -> `P:Avalonia.Controls.ColorView.Color` (verified), source ElementName=Picker
- line 20: NoneButton.IsVisible = Binding `$parent[local:ColorPickerView].ShowNone` -> `P:PressToShape.App.Views.Editor.ColorPickerView.ShowNone` (verified), source $parent[local:ColorPickerView]
- line 25: ItemsControl.ItemsSource = Binding `RecentColors` -> `P:PressToShape.App.ViewModels.Editor.PropertiesViewModel.RecentColors` (verified)
- line 33: Border.Background = Binding `.` -> unresolved: x:DataType coreShapes:Color, converter x:Static local:CoreColorBrushConverter.Instance

## Resource references

- line 32: Border.Background = DynamicResource `CheckerboardBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/CheckerboardBrush@Light` (verified)

## Templates

- line 30: DataTemplate for `coreShapes:Color` (`T:PressToShape.Core.Shapes.Color`)

## Event handlers

- line 17: Picker.ColorChanged = `OnColorChanged` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnColorChanged(System.Object,Avalonia.Controls.ColorChangedEventArgs)` (verified)
- line 20: NoneButton.Click = `OnNoneClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnNoneClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 21: Button.Click = `OnAddToPaletteClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnAddToPaletteClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 22: Button.Click = `OnPickClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnPickClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
- line 31: Button.Click = `OnRecentClick` -> `M:PressToShape.App.Views.Editor.ColorPickerView.OnRecentClick(System.Object,Avalonia.Interactivity.RoutedEventArgs)` (verified)
