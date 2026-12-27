# TabletShellView.axaml (XAML)

Project: PressToShape.App. File: `src/PressToShape.App/Views/Tablet/TabletShellView.axaml`. Root: `UserControl`.
Class: `PressToShape.App.Views.Tablet.TabletShellView`.

## View model links

- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (src/PressToShape.App/AppLayout.cs:138)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewSnapTests.cs:101)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/FloatingBarViewTests.cs:27)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/NewDocumentDialogHostTests.cs:163)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:80)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:168)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:184)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:202)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:458)
- `T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel` (verified): x:DataType (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:1)

## Bindings

- line 21: ToolbarView.DataContext = Binding `Toolbar` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.Toolbar` (verified)
- line 24: tablet:TabletToolColumnView.DataContext = Binding `Column` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.Column` (verified)
- line 28: CanvasArea.DataContext = Binding `Canvas` -> `P:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Canvas` (verified)
- line 29: tablet:FloatingBarView.DataContext = Binding `FloatingBar` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.FloatingBar` (verified)
- line 30: tablet:TabletPanelView.DataContext = Binding `Panel` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.Panel` (verified)
- line 35: StatusBarView.DataContext = Binding `StatusBar` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.StatusBar` (verified)
- line 38: ActionsBackdrop.IsVisible = Binding `Actions.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.IsOpen` (verified)
- line 40: tablet:ActionsPanelView.DataContext = Binding `Actions` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.Actions` (verified)
- line 43: GalleryPanel.IsVisible = Binding `Gallery.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.GalleryViewModel.IsOpen` (verified)
- line 44: tablet:GalleryView.DataContext = Binding `Gallery` -> `P:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.Gallery` (verified)
- line 47: Panel.IsVisible = Binding `Gallery.RenameHost.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.IsOpen` (verified)
- line 48: tablet:RenameView.DataContext = Binding `Gallery.RenameHost.Current` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current` (verified)
- line 52: Panel.IsVisible = Binding `SettingsHost.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.IsOpen` (verified)
- line 53: tablet:TabletSettingsView.DataContext = Binding `SettingsHost.Current` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current` (verified)
- line 57: Panel.IsVisible = Binding `NewDocumentHost.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.IsOpen` (verified)
- line 58: tablet:TabletNewDocumentView.DataContext = Binding `NewDocumentHost.Current` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current` (verified)
- line 62: Panel.IsVisible = Binding `ExportHost.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.IsOpen` (verified)
- line 63: editor:ExportView.DataContext = Binding `ExportHost.Current` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current` (verified)
- line 67: Panel.IsVisible = Binding `DocumentSettingsHost.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.IsOpen` (verified)
- line 68: editor:DocumentSettingsView.DataContext = Binding `DocumentSettingsHost.Current` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current` (verified)
- line 72: CrashPanel.IsVisible = Binding `CrashHost.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.IsOpen` (verified)
- line 77: editor:CrashReportView.DataContext = Binding `CrashHost.Current` -> `P:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current` (verified)
- line 83: DialogScrim.IsVisible = Binding `Dialogs.IsOpen` -> `P:PressToShape.App.ViewModels.Tablet.MessageDialogHost.IsOpen` (verified)
- line 92: TextBlock.Text = Binding `Dialogs.Current.Title` -> `P:PressToShape.App.ViewModels.MessageDialogViewModel.Title` (verified)
- line 93: views:MessageDialogView.DataContext = Binding `Dialogs.Current` -> `P:PressToShape.App.ViewModels.Tablet.MessageDialogHost.Current` (verified)

## Resource references

- line 16: Panel.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 47: Panel.Background = DynamicResource `ScrimBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ScrimBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ScrimBrush@Light` (verified)
- line 62: Panel.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 67: Panel.Background = DynamicResource `WindowBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/WindowBackgroundBrush@Light` (verified)
- line 72: CrashPanel.Background = DynamicResource `ScrimBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ScrimBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ScrimBrush@Light` (verified)
- line 74: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 75: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 76: Border.CornerRadius = StaticResource `ControlCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlCornerRadius` (verified)
- line 83: DialogScrim.Background = DynamicResource `ScrimBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ScrimBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ScrimBrush@Light` (verified)
- line 85: Border.Background = DynamicResource `PanelBackgroundBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/PanelBackgroundBrush@Light` (verified)
- line 86: Border.BorderBrush = DynamicResource `BorderStrongBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/BorderStrongBrush@Light` (verified)
- line 87: Border.CornerRadius = StaticResource `ControlCornerRadius` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/ControlCornerRadius` (verified)
- line 90: TextBlock.FontSize = DynamicResource `SectionHeaderFontSize` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/SectionHeaderFontSize` (verified)
- line 91: TextBlock.Foreground = DynamicResource `TextPrimaryBrush` -> `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Dark`, `R:src/PressToShape.App/Styles/Theme.axaml#/ResourceDictionary/TextPrimaryBrush@Light` (verified)
