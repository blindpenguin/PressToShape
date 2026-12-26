# PressToShape.App.Views.Desktop

Project: PressToShape.App

## AboutWindow (class)

`public partial class AboutWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/AboutWindow.axaml.cs:6-14`

_(no documentation)_

**Members**

- `public AboutWindow()` - _(no documentation)_
- `internal Button CloseButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## CheckableToggleTypeConverter (class)

`internal sealed class CheckableToggleTypeConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Desktop/CheckableToggleTypeConverter.cs:9-16`

Maps the view model flag IsCheckable to a radio toggle for menu items. Other items show no toggle.

**Members**

- `public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## CrashReportWindow (class)

`public partial class CrashReportWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/CrashReportWindow.axaml.cs:7-44`

_(no documentation)_

**Members**

- `public CrashReportWindow()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_

## DesktopShellView (class)

`public partial class DesktopShellView : UserControl`

Source: `src/PressToShape.App/Views/Desktop/DesktopShellView.axaml.cs:12-232`

_(no documentation)_

**Members**

- `internal Grid ContentGrid` _(generated)_ - _(no documentation)_
- `internal ToolboxView Toolbox` _(generated)_ - _(no documentation)_
- `internal Border PropertiesPanel` _(generated)_ - _(no documentation)_
- `internal GridSplitter PropertiesSplitter` _(generated)_ - _(no documentation)_
- `internal GridSplitter InspectorSplitter` _(generated)_ - _(no documentation)_
- `public DesktopShellView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnLoaded(RoutedEventArgs e)` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - Single-key tool shortcuts. The view only decides whether the key press is meant for the shell (no modifiers, no text field focused). The view model decides which tool it selects.

## DocumentSettingsWindow (class)

`public partial class DocumentSettingsWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/DocumentSettingsWindow.axaml.cs:7-45`

_(no documentation)_

**Members**

- `public DocumentSettingsWindow()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_

## ExportWindow (class)

`public partial class ExportWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/ExportWindow.axaml.cs:7-45`

_(no documentation)_

**Members**

- `public ExportWindow()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_

## GestureTextConverter (class)

`internal sealed class GestureTextConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Desktop/GestureTextConverter.cs:9-48`

Turns a shortcut text such as "Ctrl+Shift+S" into a Avalonia.Input.KeyGesture so the menu can display it.

**Members**

- `public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## MenuBarView (class)

`public partial class MenuBarView : UserControl`

Source: `src/PressToShape.App/Views/Desktop/MenuBarView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public MenuBarView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## NewDocumentWindow (class)

`public partial class NewDocumentWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/NewDocumentWindow.axaml.cs:7-45`

_(no documentation)_

**Members**

- `public NewDocumentWindow()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_

## RecoveryWindow (class)

`public partial class RecoveryWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/RecoveryWindow.axaml.cs:7-54`

_(no documentation)_

**Members**

- `public RecoveryWindow()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_

## SettingsWindow (class)

`public partial class SettingsWindow : Window`

Source: `src/PressToShape.App/Views/Desktop/SettingsWindow.axaml.cs:7-45`

_(no documentation)_

**Members**

- `public SettingsWindow()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_

## StatusBarView (class)

`public partial class StatusBarView : UserControl`

Source: `src/PressToShape.App/Views/Desktop/StatusBarView.axaml.cs:6-13`

_(no documentation)_

**Members**

- `public StatusBarView()` - _(no documentation)_
- `internal TextBox GridSpacingBox` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ToolbarView (class)

`public partial class ToolbarView : UserControl`

Source: `src/PressToShape.App/Views/Desktop/ToolbarView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public ToolbarView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
