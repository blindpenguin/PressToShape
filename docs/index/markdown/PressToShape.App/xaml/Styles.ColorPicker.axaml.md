# ColorPicker.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Styles/ColorPicker.axaml`. Root: `Styles`.
No `x:Class`.

## Resource references

- line 4: Setter.Foreground = DynamicResource `TextSecondaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextSecondaryBrush@Light` (verified)
- line 5: Setter.FontSize = DynamicResource `UiFontSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/UiFontSize` (verified)
- line 10: Setter.MinHeight = DynamicResource `SwatchButtonMinSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonMinSize` (verified)
- line 11: Setter.MinWidth = DynamicResource `SwatchButtonMinSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SwatchButtonMinSize` (verified)
- line 15: Setter.Width = DynamicResource `SmallSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SmallSwatchSize` (verified)
- line 16: Setter.Height = DynamicResource `SmallSwatchSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SmallSwatchSize` (verified)
- line 19: Setter.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)

## Styles

- line 3: `TextBlock.label`, sets FontSize, Foreground, VerticalAlignment, uses TextSecondaryBrush, UiFontSize
- line 8: `Button.swatchButton`, sets Background, MinHeight, MinWidth, Padding, uses SwatchButtonMinSize
- line 14: `Border.smallSwatch`, sets BorderBrush, BorderThickness, CornerRadius, Height, Width, uses BorderStrongBrush, SmallSwatchSize
