# TabletPanelView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/TabletPanelView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.TabletPanelView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:299)
- `T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:320)
- `T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel` (verified): DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:30 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:30)
- `T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:1)

## Bindings

- line 9: UserControl.IsVisible = Binding `IsShown` -> `P:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.IsShown` (verified)
- line 10: UserControl.Classes.preparing = Binding `IsPreparing` -> `P:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.IsPreparing` (verified)
- line 28: TextBlock.Text = Binding `Title` -> `P:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.Title` (verified)
- line 30: ContentControl.Content = Binding `Inspector.Properties` -> `P:PressToShape.App.ViewModels.Editor.InspectorViewModel.Properties` (verified)
- line 30: ContentControl.IsVisible = Binding `ShowsProperties` -> `P:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.ShowsProperties` (verified)
- line 31: ContentControl.Content = Binding `Inspector.Layers` -> `P:PressToShape.App.ViewModels.Editor.InspectorViewModel.Layers` (verified)
- line 31: ContentControl.IsVisible = Binding `ShowsLayers` -> `P:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.ShowsLayers` (verified)
- line 32: ContentControl.Content = Binding `Inspector.History` -> `P:PressToShape.App.ViewModels.Editor.InspectorViewModel.History` (verified)
- line 32: ContentControl.IsVisible = Binding `ShowsHistory` -> `P:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.ShowsHistory` (verified)

## Resource references

- line 11: UserControl.Width = DynamicResource `TabletPanelWidth` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TabletPanelWidth` (verified)
- line 26: TextBlock.FontSize = DynamicResource `SectionHeaderFontSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SectionHeaderFontSize` (verified)
- line 27: TextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)

## Styles

- line 14: `UserControl.preparing`, sets IsHitTestVisible, Opacity
