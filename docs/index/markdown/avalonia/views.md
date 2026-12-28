# Views and view models

Links come from `x:DataType`, DataContext bindings and assignments, and the ViewLocator convention. `inferred` links are not proven, the reason is given.

## Views

### GradientStopBar

`T:PressToShape.App.Controls.GradientStopBar` at src/PressToShape.App/Controls/GradientStopBar.cs:18. No XAML file.
The stops of a gradient on a bar. A press on a stop selects it and drags it, a press elsewhere adds one. With the keyboard: left and right move the selected stop (with Shift by 10 percent), up and down select, Insert adds and Delete removes. The data context is a PressToShape.App.ViewModels.Editor.GradientViewModel.

- view model `GradientViewModel` (`T:PressToShape.App.ViewModels.Editor.GradientViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/GradientStopBarTests.cs:29); 1 commands, 3 test classes

### RingMenuControl

`T:PressToShape.App.Controls.RingMenuControl` at src/PressToShape.App/Controls/RingMenuControl.cs:23. No XAML file.
The ring context menu. It fills the canvas area (so a press beside the ring is caught here and closes it), and draws the wedges, their icons and the center around the point where the ring was opened. It draws what PressToShape.App.ViewModels.Editor.RingMenuViewModel holds and forwards pointer and key input to it; PressToShape.App.Workspace.RingGeometry does the math. The colors and sizes come from the theme (see the styles of the classes ringWedge, ringIcon, ringCenter and ringCenterText).

- view model `RingMenuViewModel` (`T:PressToShape.App.ViewModels.Editor.RingMenuViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:120 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:120); 0 commands, 8 test classes

### AboutWindow

`T:PressToShape.App.Views.Desktop.AboutWindow` at src/PressToShape.App/Views/Desktop/AboutWindow.axaml.cs:6. XAML: `src/PressToShape.App/Views/Desktop/AboutWindow.axaml`, 6 bindings.
_(no documentation)_

- view model `AboutViewModel` (`T:PressToShape.App.ViewModels.Desktop.AboutViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaAboutDialogs.cs:28); 3 commands, 2 test classes
- view model `AboutViewModel` (`T:PressToShape.App.ViewModels.Desktop.AboutViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/AboutWindow.axaml:1); 3 commands, 2 test classes
- view model `AboutViewModel` (`T:PressToShape.App.ViewModels.Desktop.AboutViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/AboutWindowTests.cs:22); 3 commands, 2 test classes

### CrashReportWindow

`T:PressToShape.App.Views.Desktop.CrashReportWindow` at src/PressToShape.App/Views/Desktop/CrashReportWindow.axaml.cs:7. XAML: `src/PressToShape.App/Views/Desktop/CrashReportWindow.axaml`, 1 bindings.
_(no documentation)_

- view model `CrashReportViewModel` (`T:PressToShape.App.ViewModels.Editor.CrashReportViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaCrashDialogs.cs:28); 4 commands, 2 test classes
- view model `CrashReportViewModel` (`T:PressToShape.App.ViewModels.Editor.CrashReportViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/CrashReportWindow.axaml:1); 4 commands, 2 test classes
- view model `CrashReportViewModel` (`T:PressToShape.App.ViewModels.Editor.CrashReportViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CrashReportViewTests.cs:21); 4 commands, 2 test classes

### DesktopShellView

`T:PressToShape.App.Views.Desktop.DesktopShellView` at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml.cs:12. XAML: `src/PressToShape.App/Views/Desktop/DesktopShellView.axaml`, 25 bindings.
_(no documentation)_

- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:1); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DesktopShellFocusTests.cs:25); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DesktopShellHelpKeyTests.cs:21); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DesktopShellKeyBindingTests.cs:22); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DesktopShellPanelTests.cs:22); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DesktopShellRulerKeyTests.cs:18); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/LiveShapeCanvasTests.cs:26); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/OffArtboardDrawingTests.cs:40); 7 commands, 45 test classes

### DocumentSettingsWindow

`T:PressToShape.App.Views.Desktop.DocumentSettingsWindow` at src/PressToShape.App/Views/Desktop/DocumentSettingsWindow.axaml.cs:7. XAML: `src/PressToShape.App/Views/Desktop/DocumentSettingsWindow.axaml`, 0 bindings.
_(no documentation)_

- view model `DocumentSettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaDocumentSettingsDialogs.cs:22); 3 commands, 3 test classes
- view model `DocumentSettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/DocumentSettingsWindow.axaml:1); 3 commands, 3 test classes

### ExportWindow

`T:PressToShape.App.Views.Desktop.ExportWindow` at src/PressToShape.App/Views/Desktop/ExportWindow.axaml.cs:7. XAML: `src/PressToShape.App/Views/Desktop/ExportWindow.axaml`, 0 bindings.
_(no documentation)_

- view model `ExportViewModel` (`T:PressToShape.App.ViewModels.Editor.ExportViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaExportDialogs.cs:23); 3 commands, 2 test classes
- view model `ExportViewModel` (`T:PressToShape.App.ViewModels.Editor.ExportViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/ExportWindow.axaml:1); 3 commands, 2 test classes

### MenuBarView

`T:PressToShape.App.Views.Desktop.MenuBarView` at src/PressToShape.App/Views/Desktop/MenuBarView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Desktop/MenuBarView.axaml`, 13 bindings.
_(no documentation)_

- view model `MenuBarViewModel` (`T:PressToShape.App.ViewModels.Desktop.MenuBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:39 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:39); 0 commands, 14 test classes
- view model `MenuBarViewModel` (`T:PressToShape.App.ViewModels.Desktop.MenuBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/MenuBarView.axaml:1); 0 commands, 14 test classes

### NewDocumentWindow

`T:PressToShape.App.Views.Desktop.NewDocumentWindow` at src/PressToShape.App/Views/Desktop/NewDocumentWindow.axaml.cs:7. XAML: `src/PressToShape.App/Views/Desktop/NewDocumentWindow.axaml`, 0 bindings.
_(no documentation)_

- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaNewDocumentDialogs.cs:29); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/NewDocumentWindow.axaml:1); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/NewDocumentWindowTests.cs:21); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/NewDocumentWindowTests.cs:37); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/NewDocumentWindowTests.cs:38); 7 commands, 6 test classes

### RecoveryWindow

`T:PressToShape.App.Views.Desktop.RecoveryWindow` at src/PressToShape.App/Views/Desktop/RecoveryWindow.axaml.cs:7. XAML: `src/PressToShape.App/Views/Desktop/RecoveryWindow.axaml`, 0 bindings.
_(no documentation)_

- view model `RecoveryViewModel` (`T:PressToShape.App.ViewModels.Editor.RecoveryViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaRecoveryDialogs.cs:29); 1 commands, 4 test classes
- view model `RecoveryViewModel` (`T:PressToShape.App.ViewModels.Editor.RecoveryViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/RecoveryWindow.axaml:1); 1 commands, 4 test classes
- view model `RecoveryViewModel` (`T:PressToShape.App.ViewModels.Editor.RecoveryViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/RecoveryWindowTests.cs:19); 1 commands, 4 test classes

### SettingsWindow

`T:PressToShape.App.Views.Desktop.SettingsWindow` at src/PressToShape.App/Views/Desktop/SettingsWindow.axaml.cs:7. XAML: `src/PressToShape.App/Views/Desktop/SettingsWindow.axaml`, 0 bindings.
_(no documentation)_

- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaSettingsDialogs.cs:29); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/SettingsWindow.axaml:1); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:81); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:82); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:97); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:98); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:99); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:118); 5 commands, 10 test classes

### StatusBarView

`T:PressToShape.App.Views.Desktop.StatusBarView` at src/PressToShape.App/Views/Desktop/StatusBarView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Desktop/StatusBarView.axaml`, 22 bindings.
_(no documentation)_

- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:60 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:60); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/StatusBarView.axaml:1); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/StatusBarSnapViewTests.cs:23); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:211); 4 commands, 10 test classes

### ToolbarView

`T:PressToShape.App.Views.Desktop.ToolbarView` at src/PressToShape.App/Views/Desktop/ToolbarView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Desktop/ToolbarView.axaml`, 18 bindings.
_(no documentation)_

- view model `ToolbarViewModel` (`T:PressToShape.App.ViewModels.Desktop.ToolbarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:42 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:42); 0 commands, 5 test classes
- view model `ToolbarViewModel` (`T:PressToShape.App.ViewModels.Desktop.ToolbarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Desktop/ToolbarView.axaml:1); 0 commands, 5 test classes
- view model `ToolbarViewModel` (`T:PressToShape.App.ViewModels.Desktop.ToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/ToolbarViewTests.cs:21); 0 commands, 5 test classes

### CanvasAreaView

`T:PressToShape.App.Views.Editor.CanvasAreaView` at src/PressToShape.App/Views/Editor/CanvasAreaView.Drop.cs:10. XAML: `src/PressToShape.App/Views/Editor/CanvasAreaView.axaml`, 61 bindings.
_(no documentation)_

- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:53 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:53); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:1); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:40 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:40); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewBrushTests.cs:92); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewGuideTests.cs:24); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewSnapTests.cs:23); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewSnapTests.cs:85); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewTextFocusTests.cs:29); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CountStepperViewTests.cs:31); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DocumentCanvasControlNodeTests.cs:97); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/GeneratorBarViewTests.cs:35); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/RingMenuControlTests.cs:43); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SimplifyBarTests.cs:64); 1 commands, 55 test classes
- view model `CanvasAreaViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TouchSizesTests.cs:330); 1 commands, 55 test classes

### CanvasSettingsPageView

`T:PressToShape.App.Views.Editor.CanvasSettingsPageView` at src/PressToShape.App/Views/Editor/CanvasSettingsPageView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/CanvasSettingsPageView.axaml`, 7 bindings.
_(no documentation)_

- view model `CanvasSettingsPageViewModel` (`T:PressToShape.App.ViewModels.Editor.CanvasSettingsPageViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/CanvasSettingsPageView.axaml:1); 0 commands, 1 test classes

### ColorEditorView

`T:PressToShape.App.Views.Editor.ColorEditorView` at src/PressToShape.App/Views/Editor/ColorEditorView.axaml.cs:17. XAML: `src/PressToShape.App/Views/Editor/ColorEditorView.axaml`, 2 bindings.
The color area with its tabs and the hex field: the part that every place that edits a color shares. The swatch tab shows PressToShape.App.Views.Editor.ColorEditorView.Swatches. Without swatches to show (null) there is no such tab.

- no view model found

### ColorPickerView

`T:PressToShape.App.Views.Editor.ColorPickerView` at src/PressToShape.App/Views/Editor/ColorPickerView.axaml.cs:15. XAML: `src/PressToShape.App/Views/Editor/ColorPickerView.axaml`, 4 bindings.
The content of a fill or stroke picker flyout. The host calls PressToShape.App.Views.Editor.ColorPickerView.Open and PressToShape.App.Views.Editor.ColorPickerView.Close with the flyout and hides it on PressToShape.App.Views.Editor.ColorPickerView.CloseRequested. Every decision is in PressToShape.App.ViewModels.Editor.PropertiesViewModel and its color fields.

- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/ColorPickerView.axaml:1); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/SwatchesView.axaml:48 (src/PressToShape.App/Views/Editor/SwatchesView.axaml:48); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/SwatchesView.axaml:67 (src/PressToShape.App/Views/Editor/SwatchesView.axaml:67); 25 commands, 44 test classes

### CountStepperView

`T:PressToShape.App.Views.Editor.CountStepperView` at src/PressToShape.App/Views/Editor/CountStepperView.axaml.cs:12. XAML: `src/PressToShape.App/Views/Editor/CountStepperView.axaml`, 11 bindings.
A number with an arrow button on each side, centered on the point it is placed at.

- view model `CountStepperViewModel` (`T:PressToShape.App.ViewModels.Editor.CountStepperViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:112 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:112); 0 commands, 2 test classes
- view model `CountStepperViewModel` (`T:PressToShape.App.ViewModels.Editor.CountStepperViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:113 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:113); 0 commands, 2 test classes
- view model `CountStepperViewModel` (`T:PressToShape.App.ViewModels.Editor.CountStepperViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/CountStepperView.axaml:1); 0 commands, 2 test classes

### CrashReportView

`T:PressToShape.App.Views.Editor.CrashReportView` at src/PressToShape.App/Views/Editor/CrashReportView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/CrashReportView.axaml`, 9 bindings.
_(no documentation)_

- view model `CrashReportViewModel` (`T:PressToShape.App.ViewModels.Editor.CrashReportViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/CrashReportView.axaml:1); 4 commands, 2 test classes
- view model `CrashReportViewModel` (`T:PressToShape.App.ViewModels.Editor.CrashReportViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:89 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:89); 4 commands, 2 test classes

### CropBarView

`T:PressToShape.App.Views.Editor.CropBarView` at src/PressToShape.App/Views/Editor/CropBarView.axaml.cs:7. XAML: `src/PressToShape.App/Views/Editor/CropBarView.axaml`, 3 bindings.
_(no documentation)_

- view model `CropBarViewModel` (`T:PressToShape.App.ViewModels.Editor.CropBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:117 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:117); 2 commands, 2 test classes
- view model `CropBarViewModel` (`T:PressToShape.App.ViewModels.Editor.CropBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/CropBarView.axaml:1); 2 commands, 2 test classes
- view model `CropBarViewModel` (`T:PressToShape.App.ViewModels.Editor.CropBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CropControlTests.cs:25); 2 commands, 2 test classes

### DocumentSettingsView

`T:PressToShape.App.Views.Editor.DocumentSettingsView` at src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml`, 18 bindings.
_(no documentation)_

- view model `DocumentSettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml:1); 3 commands, 3 test classes
- view model `DocumentSettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:80 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:80); 3 commands, 3 test classes
- view model `DocumentSettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DocumentSettingsViewTests.cs:20); 3 commands, 3 test classes

### ExportView

`T:PressToShape.App.Views.Editor.ExportView` at src/PressToShape.App/Views/Editor/ExportView.axaml.cs:7. XAML: `src/PressToShape.App/Views/Editor/ExportView.axaml`, 20 bindings.
_(no documentation)_

- view model `ExportViewModel` (`T:PressToShape.App.ViewModels.Editor.ExportViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/ExportView.axaml:1); 3 commands, 2 test classes
- view model `ExportViewModel` (`T:PressToShape.App.ViewModels.Editor.ExportViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:75 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:75); 3 commands, 2 test classes

### GeneralSettingsPageView

`T:PressToShape.App.Views.Editor.GeneralSettingsPageView` at src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml`, 8 bindings.
_(no documentation)_

- view model `GeneralSettingsPageViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneralSettingsPageViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml:1); 0 commands, 1 test classes

### GeneratorBarView

`T:PressToShape.App.Views.Editor.GeneratorBarView` at src/PressToShape.App/Views/Editor/GeneratorBarView.axaml.cs:8. XAML: `src/PressToShape.App/Views/Editor/GeneratorBarView.axaml`, 17 bindings.
The floating bar of a generator. It reports its size and keeps its pointer input from the canvas under it.

- view model `GeneratorBarViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:114 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:114); 0 commands, 2 test classes
- view model `GeneratorBarViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/GeneratorBarView.axaml:1); 0 commands, 2 test classes

### GeneratorPanelView

`T:PressToShape.App.Views.Editor.GeneratorPanelView` at src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml.cs:11. XAML: `src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml`, 127 bindings.
The settings of a generator in the Properties tab. The code-behind only forwards the pickers of the color list: their open, change and close. The number fields are handled by the Properties view around this one.

- view model `GeneratorPanelViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml:1); 1 commands, 1 test classes
- view model `GeneratorPanelViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:400 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:400); 1 commands, 1 test classes

### GradientView

`T:PressToShape.App.Views.Editor.GradientView` at src/PressToShape.App/Views/Editor/GradientView.axaml.cs:10. XAML: `src/PressToShape.App/Views/Editor/GradientView.axaml`, 18 bindings.
The gradient controls of the Properties tab. The code-behind only forwards the number fields and the stop's color picker.

- view model `GradientViewModel` (`T:PressToShape.App.ViewModels.Editor.GradientViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/GradientView.axaml:1); 1 commands, 3 test classes
- view model `GradientViewModel` (`T:PressToShape.App.ViewModels.Editor.GradientViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:345 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:345); 1 commands, 3 test classes

### HistoryView

`T:PressToShape.App.Views.Editor.HistoryView` at src/PressToShape.App/Views/Editor/HistoryView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/HistoryView.axaml`, 7 bindings.
_(no documentation)_

- view model `HistoryViewModel` (`T:PressToShape.App.ViewModels.Editor.HistoryViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/HistoryView.axaml:1); 0 commands, 5 test classes
- view model `HistoryViewModel` (`T:PressToShape.App.ViewModels.Editor.HistoryViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TouchSizesTests.cs:252); 0 commands, 5 test classes
- view model `HistoryViewModel` (`T:PressToShape.App.ViewModels.Editor.HistoryViewModel`), inferred: ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.HistoryViewModel maps to PressToShape.App.Views.Editor.HistoryView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Editor/InspectorView.axaml:29 (src/PressToShape.App/Views/Editor/InspectorView.axaml:29); 0 commands, 5 test classes
- view model `HistoryViewModel` (`T:PressToShape.App.ViewModels.Editor.HistoryViewModel`), inferred: ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.HistoryViewModel maps to PressToShape.App.Views.Editor.HistoryView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:32 (src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:32); 0 commands, 5 test classes

### InspectorView

`T:PressToShape.App.Views.Editor.InspectorView` at src/PressToShape.App/Views/Editor/InspectorView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/InspectorView.axaml`, 3 bindings.
_(no documentation)_

- view model `InspectorViewModel` (`T:PressToShape.App.ViewModels.Editor.InspectorViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:57 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:57); 0 commands, 25 test classes
- view model `InspectorViewModel` (`T:PressToShape.App.ViewModels.Editor.InspectorViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/InspectorView.axaml:1); 0 commands, 25 test classes
- view model `InspectorViewModel` (`T:PressToShape.App.ViewModels.Editor.InspectorViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/LayersViewTests.cs:143); 0 commands, 25 test classes

### LayersView

`T:PressToShape.App.Views.Editor.LayersView` at src/PressToShape.App/Views/Editor/LayersView.axaml.cs:18. XAML: `src/PressToShape.App/Views/Editor/LayersView.axaml`, 59 bindings.
The Layers tab. The view only turns pointer input into calls of the view model: a press selects, a double-tap renames, and a drag (after a long press for a finger) drops an object above another one of the same group or onto a layer, or a layer above another layer.

- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/LayersView.axaml:1); 11 commands, 16 test classes
- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/LayerOpacityRenderTests.cs:38); 11 commands, 16 test classes
- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/LayersViewLayerTests.cs:35); 11 commands, 16 test classes
- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/LayersViewTests.cs:33); 11 commands, 16 test classes
- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TouchSizesTests.cs:247); 11 commands, 16 test classes
- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), inferred: ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.LayersViewModel maps to PressToShape.App.Views.Editor.LayersView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Editor/InspectorView.axaml:26 (src/PressToShape.App/Views/Editor/InspectorView.axaml:26); 11 commands, 16 test classes
- view model `LayersViewModel` (`T:PressToShape.App.ViewModels.Editor.LayersViewModel`), inferred: ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.LayersViewModel maps to PressToShape.App.Views.Editor.LayersView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:31 (src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:31); 11 commands, 16 test classes

### MaskPanelView

`T:PressToShape.App.Views.Editor.MaskPanelView` at src/PressToShape.App/Views/Editor/MaskPanelView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Editor/MaskPanelView.axaml`, 5 bindings.
The settings of a mask group in the Properties tab.

- view model `MaskPanelViewModel` (`T:PressToShape.App.ViewModels.Editor.MaskPanelViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/MaskPanelView.axaml:1); 0 commands, 2 test classes
- view model `MaskPanelViewModel` (`T:PressToShape.App.ViewModels.Editor.MaskPanelViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:404 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:404); 0 commands, 2 test classes

### MirrorPanelView

`T:PressToShape.App.Views.Editor.MirrorPanelView` at src/PressToShape.App/Views/Editor/MirrorPanelView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Editor/MirrorPanelView.axaml`, 15 bindings.
The settings of a mirror in the Properties tab. The number fields are handled by the Properties view around this one.

- view model `MirrorPanelViewModel` (`T:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/MirrorPanelView.axaml:1); 2 commands, 1 test classes
- view model `MirrorPanelViewModel` (`T:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/PropertiesView.axaml:402 (src/PressToShape.App/Views/Editor/PropertiesView.axaml:402); 2 commands, 1 test classes

### NewDocumentView

`T:PressToShape.App.Views.Editor.NewDocumentView` at src/PressToShape.App/Views/Editor/NewDocumentView.axaml.cs:9. XAML: `src/PressToShape.App/Views/Editor/NewDocumentView.axaml`, 31 bindings.
_(no documentation)_

- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/NewDocumentView.axaml:1); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/NewDocumentViewHeadlessTests.cs:34); 7 commands, 6 test classes

### PalettesSettingsPageView

`T:PressToShape.App.Views.Editor.PalettesSettingsPageView` at src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml.cs:10. XAML: `src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml`, 17 bindings.
The Palettes page of the settings. The code-behind only hands colors between the color editors and the view model.

- view model `PalettesSettingsPageViewModel` (`T:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml:1); 6 commands, 2 test classes
- view model `PalettesSettingsPageViewModel` (`T:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PalettesSettingsPageViewTests.cs:26); 6 commands, 2 test classes

### PlacementBarView

`T:PressToShape.App.Views.Editor.PlacementBarView` at src/PressToShape.App/Views/Editor/PlacementBarView.axaml.cs:7. XAML: `src/PressToShape.App/Views/Editor/PlacementBarView.axaml`, 4 bindings.
_(no documentation)_

- view model `PlacementBarViewModel` (`T:PressToShape.App.ViewModels.Editor.PlacementBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:118 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:118); 3 commands, 0 test classes
- view model `PlacementBarViewModel` (`T:PressToShape.App.ViewModels.Editor.PlacementBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/PlacementBarView.axaml:1); 3 commands, 0 test classes

### PropertiesView

`T:PressToShape.App.Views.Editor.PropertiesView` at src/PressToShape.App/Views/Editor/PropertiesView.axaml.cs:17. XAML: `src/PressToShape.App/Views/Editor/PropertiesView.axaml`, 258 bindings.
The Properties tab. The code-behind only forwards: the number fields (shared with the contextual bar of the tablet layout), the pickers' open and close (see PressToShape.App.Views.Editor.ColorPickerView), the palette swatches (with the Shift state), and the opacity slider's drag. Every decision is in PressToShape.App.ViewModels.Editor.PropertiesViewModel.

- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:48 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:48); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/PropertiesView.axaml:1); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewColorTests.cs:29); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewCornersTests.cs:34); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewMaskButtonTests.cs:24); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewNodeTests.cs:29); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewNodeTests.cs:192); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewPaletteMenuTests.cs:23); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewPathOperationsTests.cs:26); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewPathTests.cs:25); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewTextTests.cs:43); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewTextTests.cs:198); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesViewTransformTests.cs:42); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/PropertiesWidthTests.cs:103); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TouchSizesTests.cs:162); 25 commands, 44 test classes
- view model `PropertiesViewModel` (`T:PressToShape.App.ViewModels.Editor.PropertiesViewModel`), inferred: ViewLocator (registered in Application.DataTemplates at src/PressToShape.App/PressToShapeApp.axaml:10) picks views by name: 'ViewModel' is replaced by 'View' in the full type name, so PressToShape.App.ViewModels.Editor.PropertiesViewModel maps to PressToShape.App.Views.Editor.PropertiesView. Evidence: ContentControl Content binding at src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:30 (src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:30); 25 commands, 44 test classes

### RecoveryView

`T:PressToShape.App.Views.Editor.RecoveryView` at src/PressToShape.App/Views/Editor/RecoveryView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/RecoveryView.axaml`, 9 bindings.
_(no documentation)_

- view model `RecoveryViewModel` (`T:PressToShape.App.ViewModels.Editor.RecoveryViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/RecoveryView.axaml:1); 1 commands, 4 test classes

### SettingsView

`T:PressToShape.App.Views.Editor.SettingsView` at src/PressToShape.App/Views/Editor/SettingsView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Editor/SettingsView.axaml`, 8 bindings.
The settings with the category list at the side. Used in the desktop window.

- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/SettingsView.axaml:1); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:55); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:69); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:94); 5 commands, 10 test classes

### SimplifyBarView

`T:PressToShape.App.Views.Editor.SimplifyBarView` at src/PressToShape.App/Views/Editor/SimplifyBarView.axaml.cs:7. XAML: `src/PressToShape.App/Views/Editor/SimplifyBarView.axaml`, 5 bindings.
_(no documentation)_

- view model `SimplifyBarViewModel` (`T:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:116 (src/PressToShape.App/Views/Editor/CanvasAreaView.axaml:116); 2 commands, 1 test classes
- view model `SimplifyBarViewModel` (`T:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/SimplifyBarView.axaml:1); 2 commands, 1 test classes

### SnappingSettingsPageView

`T:PressToShape.App.Views.Editor.SnappingSettingsPageView` at src/PressToShape.App/Views/Editor/SnappingSettingsPageView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/SnappingSettingsPageView.axaml`, 5 bindings.
_(no documentation)_

- view model `SnappingSettingsPageViewModel` (`T:PressToShape.App.ViewModels.Editor.SnappingSettingsPageViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/SnappingSettingsPageView.axaml:1); 0 commands, 1 test classes

### SwatchesView

`T:PressToShape.App.Views.Editor.SwatchesView` at src/PressToShape.App/Views/Editor/SwatchesView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Editor/SwatchesView.axaml`, 13 bindings.
The fill and stroke swatches with the swap and reset buttons. Used by the desktop tool column.

- view model `SwatchesViewModel` (`T:PressToShape.App.ViewModels.Editor.SwatchesViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/SwatchesView.axaml:1); 2 commands, 2 test classes
- view model `SwatchesViewModel` (`T:PressToShape.App.ViewModels.Editor.SwatchesViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Editor/ToolboxView.axaml:33 (src/PressToShape.App/Views/Editor/ToolboxView.axaml:33); 2 commands, 2 test classes
- view model `SwatchesViewModel` (`T:PressToShape.App.ViewModels.Editor.SwatchesViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SwatchesViewTests.cs:23); 2 commands, 2 test classes

### ToolboxView

`T:PressToShape.App.Views.Editor.ToolboxView` at src/PressToShape.App/Views/Editor/ToolboxView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Editor/ToolboxView.axaml`, 7 bindings.
_(no documentation)_

- view model `ToolboxViewModel` (`T:PressToShape.App.ViewModels.Editor.ToolboxViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:46 (src/PressToShape.App/Views/Desktop/DesktopShellView.axaml:46); 1 commands, 7 test classes
- view model `ToolboxViewModel` (`T:PressToShape.App.ViewModels.Editor.ToolboxViewModel`), verified: x:DataType (src/PressToShape.App/Views/Editor/ToolboxView.axaml:1); 1 commands, 7 test classes
- view model `ToolboxViewModel` (`T:PressToShape.App.ViewModels.Editor.ToolboxViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TouchSizesTests.cs:70); 1 commands, 7 test classes

### MainWindow

`T:PressToShape.App.Views.MainWindow` at src/PressToShape.App/Views/MainWindow.Placement.cs:14. XAML: `src/PressToShape.App/Views/MainWindow.axaml`, 1 bindings.
_(no documentation)_

- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (src/PressToShape.App/AppLayout.cs:58); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: x:DataType (src/PressToShape.App/Views/MainWindow.axaml:1); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/ColorEditorViewTests.cs:27); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/ColorPickerPopupTests.cs:23); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/MainWindowCloseTests.cs:21); 7 commands, 45 test classes
- view model `DesktopShellViewModel` (`T:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/StartDialogTests.cs:108); 7 commands, 45 test classes

### MessageDialogView

`T:PressToShape.App.Views.MessageDialogView` at src/PressToShape.App/Views/MessageDialogView.axaml.cs:7. XAML: `src/PressToShape.App/Views/MessageDialogView.axaml`, 9 bindings.
The message and the buttons of a message dialog. Shown in a window on the desktop and over the layout on a platform without windows.

- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: x:DataType (src/PressToShape.App/Views/MessageDialogView.axaml:1); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:105 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:105); 0 commands, 9 test classes

### MessageDialogWindow

`T:PressToShape.App.Views.MessageDialogWindow` at src/PressToShape.App/Views/MessageDialogWindow.axaml.cs:8. XAML: `src/PressToShape.App/Views/MessageDialogWindow.axaml`, 1 bindings.
_(no documentation)_

- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (src/PressToShape.App/Services/AvaloniaMessageDialogs.cs:90); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: x:DataType (src/PressToShape.App/Views/MessageDialogWindow.axaml:1); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:35); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:36); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:51); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:52); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:53); 0 commands, 9 test classes
- view model `MessageDialogViewModel` (`T:PressToShape.App.ViewModels.MessageDialogViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:66); 0 commands, 9 test classes

### ActionsPanelView

`T:PressToShape.App.Views.Tablet.ActionsPanelView` at src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml.cs:9. XAML: `src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml`, 19 bindings.
The actions panel. The only thing it does itself is to scroll back to the top when it is opened or another tab is chosen.

- view model `ActionsPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml:1); 2 commands, 10 test classes
- view model `ActionsPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:51 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:51); 2 commands, 10 test classes
- view model `ActionsPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/ActionsPanelViewTests.cs:39); 2 commands, 10 test classes

### BarNumberView

`T:PressToShape.App.Views.Tablet.BarNumberView` at src/PressToShape.App/Views/Tablet/BarNumberView.axaml.cs:16. XAML: `src/PressToShape.App/Views/Tablet/BarNumberView.axaml`, 13 bindings.
A number of the settings bar. Avalonia.Controls.Control.Tag is its translated name, shown in the popup and on holding. The code-behind only forwards the drag of the slider and attaches the behavior of the number fields to the popup.

- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/BarNumberView.axaml:1); 0 commands, 1 test classes
- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:67 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:67); 0 commands, 1 test classes
- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:68 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:68); 0 commands, 1 test classes
- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:73 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:73); 0 commands, 1 test classes
- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:99 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:99); 0 commands, 1 test classes
- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:103 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:103); 0 commands, 1 test classes
- view model `BarNumberViewModel` (`T:PressToShape.App.ViewModels.Tablet.BarNumberViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:104 (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:104); 0 commands, 1 test classes

### GalleryView

`T:PressToShape.App.Views.Tablet.GalleryView` at src/PressToShape.App/Views/Tablet/GalleryView.axaml.cs:11. XAML: `src/PressToShape.App/Views/Tablet/GalleryView.axaml`, 13 bindings.
The gallery of the tablet layout. The code-behind has view-only jobs: the "⋮" button opens the menu that a long press opens too, and the release that ends a long press does not open the drawing.

- view model `GalleryViewModel` (`T:PressToShape.App.ViewModels.Tablet.GalleryViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/GalleryView.axaml:1); 2 commands, 12 test classes
- view model `GalleryViewModel` (`T:PressToShape.App.ViewModels.Tablet.GalleryViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:56 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:56); 2 commands, 12 test classes
- view model `GalleryViewModel` (`T:PressToShape.App.ViewModels.Tablet.GalleryViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/GalleryViewTests.cs:50); 2 commands, 12 test classes

### RenameView

`T:PressToShape.App.Views.Tablet.RenameView` at src/PressToShape.App/Views/Tablet/RenameView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Tablet/RenameView.axaml`, 4 bindings.
The dialog for the new name of a drawing.

- view model `RenameViewModel` (`T:PressToShape.App.ViewModels.Tablet.RenameViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/RenameView.axaml:1); 2 commands, 1 test classes
- view model `RenameViewModel` (`T:PressToShape.App.ViewModels.Tablet.RenameViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:60 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:60); 2 commands, 1 test classes

### SettingsBarView

`T:PressToShape.App.Views.Tablet.SettingsBarView` at src/PressToShape.App/Views/Tablet/SettingsBarView.axaml.cs:15. XAML: `src/PressToShape.App/Views/Tablet/SettingsBarView.axaml`, 41 bindings.
The settings bar of the tablet, under the app bar. The code-behind closes every popup when the bar is about something else. Every decision is in PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.

- view model `SettingsBarViewModel` (`T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/SettingsBarView.axaml:1); 10 commands, 4 test classes
- view model `SettingsBarViewModel` (`T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:35 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:35); 10 commands, 4 test classes

### TabletNewDocumentView

`T:PressToShape.App.Views.Tablet.TabletNewDocumentView` at src/PressToShape.App/Views/Tablet/TabletNewDocumentView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Tablet/TabletNewDocumentView.axaml`, 0 bindings.
The new document dialog for the tablet layout.

- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletNewDocumentView.axaml:1); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:70 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:70); 7 commands, 6 test classes
- view model `NewDocumentViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/NewDocumentDialogHostTests.cs:142); 7 commands, 6 test classes

### TabletPanelView

`T:PressToShape.App.Views.Tablet.TabletPanelView` at src/PressToShape.App/Views/Tablet/TabletPanelView.axaml.cs:10. XAML: `src/PressToShape.App/Views/Tablet/TabletPanelView.axaml`, 9 bindings.
The tabbed panel of the tablet layout, with an icon for each tab. All state is in the inspector view model.

- view model `TabletPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletPanelView.axaml:1); 0 commands, 9 test classes
- view model `TabletPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:41 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:41); 0 commands, 9 test classes
- view model `TabletPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:299); 0 commands, 9 test classes
- view model `TabletPanelViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:320); 0 commands, 9 test classes

### TabletSettingsView

`T:PressToShape.App.Views.Tablet.TabletSettingsView` at src/PressToShape.App/Views/Tablet/TabletSettingsView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Tablet/TabletSettingsView.axaml`, 13 bindings.
The settings for the tablet layout: the category list, then the page of a category.

- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletSettingsView.axaml:1); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:65 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:65); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:135); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:157); 5 commands, 10 test classes
- view model `SettingsViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:174); 5 commands, 10 test classes

### TabletShellView

`T:PressToShape.App.Views.Tablet.TabletShellView` at src/PressToShape.App/Views/Tablet/TabletShellView.axaml.cs:21. XAML: `src/PressToShape.App/Views/Tablet/TabletShellView.axaml`, 26 bindings.
The root of the tablet layout. The code-behind has view-only jobs that need the platform, the keyboard or the pointer: it hands the Back button to the view model (after closing an open menu of the status bar, which only the view knows about), it closes the side panel when the canvas is touched, it closes the actions panel on a press outside it or on Escape, and it keeps the layout above the on-screen keyboard. Avalonia already keeps the content out from under the system bars, and the keyboard does not resize the view but only reports the area it covers (found on the device), so the bottom margin is set here.

- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (src/PressToShape.App/AppLayout.cs:138); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:1); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/CanvasAreaViewSnapTests.cs:101); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/NewDocumentDialogHostTests.cs:163); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/SettingsBarViewTests.cs:32); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:80); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:168); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:184); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:202); 1 commands, 25 test classes
- view model `TabletShellViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletShellViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:458); 1 commands, 25 test classes

### TabletStatusBarView

`T:PressToShape.App.Views.Tablet.TabletStatusBarView` at src/PressToShape.App/Views/Tablet/TabletStatusBarView.axaml.cs:11. XAML: `src/PressToShape.App/Views/Tablet/TabletStatusBarView.axaml`, 19 bindings.
The status bar of the tablet layout. All behavior is in PressToShape.App.ViewModels.Editor.StatusBarViewModel. The view only knows whether its zoom list is open, so the Back button can close it first: a menu is not part of the view model.

- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:47 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:47); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletStatusBarView.axaml:1); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/StatusBarSnapViewTests.cs:23); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:103); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:128); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:144); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:162); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:178); 4 commands, 10 test classes
- view model `StatusBarViewModel` (`T:PressToShape.App.ViewModels.Editor.StatusBarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:210); 4 commands, 10 test classes

### TabletToolColumnView

`T:PressToShape.App.Views.Tablet.TabletToolColumnView` at src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml.cs:5. XAML: `src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml`, 8 bindings.
_(no documentation)_

- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:24 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:24); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:1); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:709); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:725); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:741); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:757); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:802); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:820); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:859); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:876); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:892); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:906); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:937); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:961); 0 commands, 3 test classes

### TabletToolbarView

`T:PressToShape.App.Views.Tablet.TabletToolbarView` at src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml`, 33 bindings.
The compact toolbar of the tablet layout. All behavior is in PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel.

- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:21 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:21); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml:1); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:74); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:87); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:106); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:122); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:136); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:219); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:240); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:264); 0 commands, 2 test classes
- view model `TabletToolbarViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:839); 0 commands, 2 test classes

### ToolColorsView

`T:PressToShape.App.Views.Tablet.ToolColorsView` at src/PressToShape.App/Views/Tablet/ToolColorsView.axaml.cs:15. XAML: `src/PressToShape.App/Views/Tablet/ToolColorsView.axaml`, 21 bindings.
The color buttons at the bottom of the tablet tool column. The code-behind opens and closes the color pickers, as the panel does. Which buttons show is decided in PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.

- view model `SettingsBarViewModel` (`T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:43 (src/PressToShape.App/Views/Tablet/TabletToolColumnView.axaml:43); 10 commands, 4 test classes
- view model `SettingsBarViewModel` (`T:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/ToolColorsView.axaml:1); 10 commands, 4 test classes

### ToolVariantsView

`T:PressToShape.App.Views.Tablet.ToolVariantsView` at src/PressToShape.App/Views/Tablet/ToolVariantsView.axaml.cs:6. XAML: `src/PressToShape.App/Views/Tablet/ToolVariantsView.axaml`, 7 bindings.
The column with the tools of the active group, beside the tool column of the tablet.

- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext binding at src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28 (src/PressToShape.App/Views/Tablet/TabletShellView.axaml:28); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: x:DataType (src/PressToShape.App/Views/Tablet/ToolVariantsView.axaml:1); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:771); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:787); 0 commands, 3 test classes
- view model `TabletToolColumnViewModel` (`T:PressToShape.App.ViewModels.Tablet.TabletToolColumnViewModel`), verified: DataContext assignment (tests/PressToShape.App.Tests/TabletViewsTests.cs:860); 0 commands, 3 test classes

## View models without a view

Types that derive from a base class of a linked view model but that no view links to. A view may still create them in code.

- `BareShell` (`T:PressToShape.App.Tests.EditorShellTransformCommandsTests.BareShell`) at tests/PressToShape.App.Tests/EditorShellTransformCommandsTests.cs:15
- `BareShell` (`T:PressToShape.App.Tests.EditorShellViewModelRingTests.BareShell`) at tests/PressToShape.App.Tests/EditorShellViewModelRingTests.cs:18
- `BareShell` (`T:PressToShape.App.Tests.EditorShellViewModelTests.BareShell`) at tests/PressToShape.App.Tests/EditorShellViewModelTests.cs:18
- `BareShell` (`T:PressToShape.App.Tests.OpenSettingsCommandTests.BareShell`) at tests/PressToShape.App.Tests/OpenSettingsCommandTests.cs:12
- `BareShell` (`T:PressToShape.App.Tests.RingMenuControlTests.BareShell`) at tests/PressToShape.App.Tests/RingMenuControlTests.cs:28
- `TestShell` (`T:PressToShape.App.Tests.TestShell`) at tests/PressToShape.App.Tests/TestShell.cs:9
- `MenuItemViewModel` (`T:PressToShape.App.ViewModels.Desktop.MenuItemViewModel`) at src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:15
- `ToolbarButtonViewModel` (`T:PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel`) at src/PressToShape.App/ViewModels/Desktop/ToolbarButtonViewModel.cs:8
- `AlignTargetViewModel` (`T:PressToShape.App.ViewModels.Editor.AlignTargetViewModel`) at src/PressToShape.App/ViewModels/Editor/AlignTargetViewModel.cs:10
- `ColorFieldViewModel` (`T:PressToShape.App.ViewModels.Editor.ColorFieldViewModel`) at src/PressToShape.App/ViewModels/Editor/ColorFieldViewModel.cs:12
- `DocumentAnchorViewModel` (`T:PressToShape.App.ViewModels.Editor.DocumentAnchorViewModel`) at src/PressToShape.App/ViewModels/Editor/DocumentAnchorViewModel.cs:7
- `GeneratorColorsViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel`) at src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs:16
- `GeneratorVariationViewModel` (`T:PressToShape.App.ViewModels.Editor.GeneratorVariationViewModel`) at src/PressToShape.App/ViewModels/Editor/GeneratorVariationViewModel.cs:8
- `HistoryItemViewModel` (`T:PressToShape.App.ViewModels.Editor.HistoryItemViewModel`) at src/PressToShape.App/ViewModels/Editor/HistoryItemViewModel.cs:11
- `NewDocumentPresetGroupViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentPresetGroupViewModel`) at src/PressToShape.App/ViewModels/Editor/NewDocumentPresetViewModels.cs:30
- `NewDocumentPresetViewModel` (`T:PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel`) at src/PressToShape.App/ViewModels/Editor/NewDocumentPresetViewModels.cs:10
- `NumberFieldViewModel` (`T:PressToShape.App.ViewModels.Editor.NumberFieldViewModel`) at src/PressToShape.App/ViewModels/Editor/NumberFieldViewModel.cs:12
- `ObjectRowViewModel` (`T:PressToShape.App.ViewModels.Editor.ObjectRowViewModel`) at src/PressToShape.App/ViewModels/Editor/ObjectRowViewModel.cs:12
- `PaletteViewModel` (`T:PressToShape.App.ViewModels.Editor.PaletteViewModel`) at src/PressToShape.App/ViewModels/Editor/PaletteViewModel.cs:15
- `RingSlotViewModel` (`T:PressToShape.App.ViewModels.Editor.RingSlotViewModel`) at src/PressToShape.App/ViewModels/Editor/RingSlotViewModel.cs:16
- `SettingsCategoryViewModel` (`T:PressToShape.App.ViewModels.Editor.SettingsCategoryViewModel`) at src/PressToShape.App/ViewModels/Editor/SettingsCategoryViewModel.cs:9
- `ToolItemViewModel` (`T:PressToShape.App.ViewModels.Editor.ToolItemViewModel`) at src/PressToShape.App/ViewModels/Editor/ToolItemViewModel.cs:10
- `ZoomViewModel` (`T:PressToShape.App.ViewModels.Editor.ZoomViewModel`) at src/PressToShape.App/ViewModels/Editor/ZoomViewModel.cs:13
- `ActionViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionViewModel`) at src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:66
- `ActionsSectionViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`) at src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:43
- `ActionsTabViewModel` (`T:PressToShape.App.ViewModels.Tablet.ActionsTabViewModel`) at src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:16
- `GalleryItemViewModel` (`T:PressToShape.App.ViewModels.Tablet.GalleryItemViewModel`) at src/PressToShape.App/ViewModels/Tablet/GalleryItemViewModel.cs:11
- `MessageDialogHost` (`T:PressToShape.App.ViewModels.Tablet.MessageDialogHost`) at src/PressToShape.App/ViewModels/Tablet/MessageDialogHost.cs:13
- `OverlayDialogHost` (`T:PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1`) at src/PressToShape.App/ViewModels/Tablet/OverlayDialogHost.cs:13
- `PanelButtonViewModel` (`T:PressToShape.App.ViewModels.Tablet.PanelButtonViewModel`) at src/PressToShape.App/ViewModels/Tablet/PanelButtonViewModel.cs:12
- `ToolGroupViewModel` (`T:PressToShape.App.ViewModels.Tablet.ToolGroupViewModel`) at src/PressToShape.App/ViewModels/Tablet/ToolGroupViewModel.cs:19

## Views without a view model

- `src/PressToShape.App/Views/Editor/ColorEditorView.axaml` (`T:PressToShape.App.Views.Editor.ColorEditorView`)
