# Value converters

Classes that implement `IValueConverter` or `IMultiValueConverter`. Uses are the XAML bindings that name the converter.

## CheckableToggleTypeConverter

`T:PressToShape.App.Views.Desktop.CheckableToggleTypeConverter` at src/PressToShape.App/Views/Desktop/CheckableToggleTypeConverter.cs:9, implements `IValueConverter`.
Maps the view model flag IsCheckable to a radio toggle for menu items. Other items show no toggle.

- used at src/PressToShape.App/Views/Desktop/MenuBarView.axaml:38

## GestureTextConverter

`T:PressToShape.App.Views.Desktop.GestureTextConverter` at src/PressToShape.App/Views/Desktop/GestureTextConverter.cs:9, implements `IValueConverter`.
Turns a shortcut text such as "Ctrl+Shift+S" into a Avalonia.Input.KeyGesture so the menu can display it.

- used at src/PressToShape.App/Views/Desktop/MenuBarView.axaml:37

## CoreColorBrushConverter

`T:PressToShape.App.Views.Editor.CoreColorBrushConverter` at src/PressToShape.App/Views/Editor/CoreColorConverter.cs:27, implements `IValueConverter`.
Turns the Core color of a shape into a brush, for swatches. It does not convert back.

- used at src/PressToShape.App/Views/Editor/ColorPickerView.axaml:30
- used at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:127
- used at src/PressToShape.App/Views/Editor/GradientView.axaml:54
- used at src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:41
- used at src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:66
- used at src/PressToShape.App/Views/Editor/PropertiesView.axaml:377

## CoreColorConverter

`T:PressToShape.App.Views.Editor.CoreColorConverter` at src/PressToShape.App/Views/Editor/CoreColorConverter.cs:11, implements `IValueConverter`.
Turns the Core color of a shape into an Avalonia color and back. Alpha is kept.

not used

## ObjectIndentConverter

`T:PressToShape.App.Views.Editor.ObjectIndentConverter` at src/PressToShape.App/Views/Editor/ObjectIndentConverter.cs:8, implements `IValueConverter`.
Turns the depth of a row of the object list into the width of the empty space in front of it. The view sets PressToShape.App.Views.Editor.ObjectIndentConverter.Indent from the theme.

- used at src/PressToShape.App/Views/Editor/LayersView.axaml:146

## PaintBrushConverter

`T:PressToShape.App.Views.Editor.PaintBrushConverter` at src/PressToShape.App/Views/Editor/PaintBrushConverter.cs:10, implements `IValueConverter`.
The brush of a swatch for a color or a gradient.

- used at src/PressToShape.App/Views/Editor/PropertiesView.axaml:225
- used at src/PressToShape.App/Views/Editor/PropertiesView.axaml:246
- used at src/PressToShape.App/Views/Editor/PropertiesView.axaml:267
- used at src/PressToShape.App/Views/Editor/SwatchesView.axaml:54
- used at src/PressToShape.App/Views/Editor/SwatchesView.axaml:73
- used at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:119
- used at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:138
- used at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:157
- used at src/PressToShape.App/Views/Tablet/FloatingBarView.axaml:177
- used at src/PressToShape.App/Views/Tablet/TabletColorSwatchView.axaml:30
- used at src/PressToShape.App/Views/Tablet/TabletColorSwatchView.axaml:36

## PngToBitmapConverter

`T:PressToShape.App.Views.Tablet.PngToBitmapConverter` at src/PressToShape.App/Views/Tablet/PngToBitmapConverter.cs:10, implements `IValueConverter`.
A thumbnail as the view model holds it, PNG bytes, as a picture. Bytes that are no picture give none.

- used at src/PressToShape.App/Views/Tablet/GalleryView.axaml:70
