# PressToShape.App.Views

Project: PressToShape.App

## MainWindow (class)

`public partial class MainWindow : Window`

Source: `src/PressToShape.App/Views/MainWindow.Placement.cs:14-113`

_(no documentation)_

**Members**

- `public MainWindow()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnClosed(EventArgs e)` - _(no documentation)_
- `internal void RememberPlacement(ISettingsStore settings)` - Opens the window where it was the last time, and stores where it is when it closes. Call it before the window is shown.

## MessageDialogView (class)

`public partial class MessageDialogView : UserControl`

Source: `src/PressToShape.App/Views/MessageDialogView.axaml.cs:7-23`

The message and the buttons of a message dialog. Shown in a window on the desktop and over the layout on a platform without windows.

**Members**

- `public MessageDialogView()` - _(no documentation)_
- `internal TextBox Input` _(generated)_ - _(no documentation)_
- `protected void OnLoaded(RoutedEventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## MessageDialogWindow (class)

`public partial class MessageDialogWindow : Window`

Source: `src/PressToShape.App/Views/MessageDialogWindow.axaml.cs:8-57`

_(no documentation)_

**Members**

- `public MessageDialogWindow()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `protected void OnClosed(EventArgs e)` - _(no documentation)_
