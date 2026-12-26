# ColorEditorView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Editor/ColorEditorView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Editor.ColorEditorView`.

## Bindings

- line 15: Picker.AutomationProperties.Name = Binding `$parent[local:ColorEditorView].Label` -> `P:PressToShape.App.Views.Editor.ColorEditorView.Label` (verified), source $parent[local:ColorEditorView]
- line 20: HexBox.Color = Binding `#Picker.Color` -> `P:Avalonia.Controls.ColorView.Color` (verified), source ElementName=Picker
