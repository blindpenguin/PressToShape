# PressToShape.App.Views.Tablet

Project: PressToShape.App

## ActionsPanelView (class)

`public partial class ActionsPanelView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/ActionsPanelView.axaml.cs:9-38`

The actions panel. The only thing it does itself is to scroll back to the top when it is opened or another tab is chosen.

**Members**

- `internal ScrollViewer Scroller` _(generated)_ - _(no documentation)_
- `public ActionsPanelView()` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## BarNumberView (class)

`public partial class BarNumberView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/BarNumberView.axaml.cs:16-78`

A number of the settings bar. Avalonia.Controls.Control.Tag is its translated name, shown in the popup and on holding. The code-behind only forwards the drag of the slider and attaches the behavior of the number fields to the popup.

**Members**

- `internal UserControl Root` _(generated)_ - _(no documentation)_
- `internal Button ValueButton` _(generated)_ - _(no documentation)_
- `internal StackPanel Popup` _(generated)_ - _(no documentation)_
- `public StyledProperty<MaterialIconKind> IconProperty` - _(no documentation)_
- `internal Slider ValueSlider` _(generated)_ - _(no documentation)_
- `public BarNumberView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `public MaterialIconKind Icon { get; set; }` - What the bar shows in place of the name.
- `public void CloseFlyout()` - Closes the popup. A running drag ends.

## FavoriteToolsView (class)

`public partial class FavoriteToolsView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/FavoriteToolsView.axaml.cs:14-37`

The favorite tools over the left side of the tablet canvas. The code-behind fades the buttons that a press or drag on the canvas comes near: only the view knows where they are.

**Members**

- `public FavoriteToolsView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `internal void FadeNear((double X, double Y)? position, Visual area)` - Fades each button that is at most one button width away from position, given in the coordinates of area, and shows all others. Without a position all buttons show.

## GalleryView (class)

`public partial class GalleryView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/GalleryView.axaml.cs:12-61`

The gallery of the tablet layout. The code-behind has view-only jobs: the "⋮" button opens the menu that a long press opens too, the release that ends a long press does not open the drawing, and in select mode a tap ticks a tile, which then has no menu.

**Members**

- `internal Button SelectAllButton` _(generated)_ - _(no documentation)_
- `internal Button DeleteButton` _(generated)_ - _(no documentation)_
- `internal Button CancelButton` _(generated)_ - _(no documentation)_
- `public GalleryView()` - _(no documentation)_
- `internal Button SelectButton` _(generated)_ - _(no documentation)_
- `internal Button NewButton` _(generated)_ - _(no documentation)_
- `internal Button ImportButton` _(generated)_ - _(no documentation)_
- `internal TextBlock SelectionCount` _(generated)_ - _(no documentation)_
- `internal TextBlock EmptyText` _(generated)_ - _(no documentation)_
- `internal ScrollViewer Scroller` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ModifierButtonsView (class)

`public partial class ModifierButtonsView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/ModifierButtonsView.axaml.cs:8-34`

The Shift and Alt buttons of the tablet layout.

**Members**

- `public ModifierButtonsView()` - _(no documentation)_
- `internal Border ShiftButton` _(generated)_ - _(no documentation)_
- `internal Border AltButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## PngToBitmapConverter (class)

`internal sealed class PngToBitmapConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Tablet/PngToBitmapConverter.cs:10-34`

A thumbnail as the view model holds it, PNG bytes, as a picture. Bytes that are no picture give none.

**Members**

- `public PngToBitmapConverter Instance` - _(no documentation)_
- `public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## RenameView (class)

`public partial class RenameView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/RenameView.axaml.cs:6-9`

The dialog for the new name of a drawing.

**Members**

- `public RenameView()` - _(no documentation)_
- `internal TextBox NameBox` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## SettingsBarView (class)

`public partial class SettingsBarView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/SettingsBarView.axaml.cs:15-58`

The settings bar of the tablet, under the app bar. The code-behind closes every popup when the bar is about something else. Every decision is in PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.

**Members**

- `internal StackPanel Items` _(generated)_ - _(no documentation)_
- `public SettingsBarView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `internal HoldName Names { get; }` - Holding a button of the bar shows its name.
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_

## TabletNewDocumentView (class)

`public partial class TabletNewDocumentView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/TabletNewDocumentView.axaml.cs:6-12`

The new document dialog for the tablet layout.

**Members**

- `public TabletNewDocumentView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## TabletPanelView (class)

`public partial class TabletPanelView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/TabletPanelView.axaml.cs:10-74`

The tabbed panel of the tablet layout, with an icon for each tab. All state is in the inspector view model.

**Members**

- `public TabletPanelView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_

## TabletSettingsView (class)

`public partial class TabletSettingsView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/TabletSettingsView.axaml.cs:6-12`

The settings for the tablet layout: the category list, then the page of a category.

**Members**

- `public TabletSettingsView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## TabletShellView (class)

`public partial class TabletShellView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/TabletShellView.axaml.cs:26-281`

The root of the tablet layout. The code-behind has view-only jobs that need the platform, the keyboard or the pointer: it hands the Back button to the view model (after closing an open menu of the status bar, which only the view knows about), it closes the side panel when the canvas is touched, it closes the tool menu and the actions panel on a press outside them or on Escape, it fades the favorite tools near a stroke, and it keeps the layout above the on-screen keyboard. Avalonia already keeps the content out from under the system bars, and the keyboard does not resize the view but only reports the area it covers (found on the device), so the bottom margin is set here.

**Members**

- `internal Grid LayoutRoot` _(generated)_ - _(no documentation)_
- `internal TabletToolbarView ToolbarView` _(generated)_ - _(no documentation)_
- `internal Panel SettingsBarCell` _(generated)_ - _(no documentation)_
- `internal CanvasAreaView CanvasArea` _(generated)_ - _(no documentation)_
- `internal ModifierButtonsView ModifiersView` _(generated)_ - _(no documentation)_
- `internal FavoriteToolsView FavoritesView` _(generated)_ - _(no documentation)_
- `internal ToolLauncherView LauncherView` _(generated)_ - _(no documentation)_
- `internal TabletStatusBarView StatusBarView` _(generated)_ - _(no documentation)_
- `internal Border ToolMenuBackdrop` _(generated)_ - _(no documentation)_
- `internal ToolMenuView MenuView` _(generated)_ - _(no documentation)_
- `internal Border ActionsBackdrop` _(generated)_ - _(no documentation)_
- `public TabletShellView()` - _(no documentation)_
- `internal Panel GalleryPanel` _(generated)_ - _(no documentation)_
- `internal Panel CrashPanel` _(generated)_ - _(no documentation)_
- `internal Border DialogScrim` _(generated)_ - _(no documentation)_
- `internal Border PortraitLayer` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `protected void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_

## TabletStatusBarView (class)

`public partial class TabletStatusBarView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/TabletStatusBarView.axaml.cs:11-30`

The status bar of the tablet layout. All behavior is in PressToShape.App.ViewModels.Editor.StatusBarViewModel. The view only knows whether its zoom list is open, so the Back button can close it first: a menu is not part of the view model.

**Members**

- `internal TextBox GridSpacingBox` _(generated)_ - _(no documentation)_
- `internal DropDownButton ZoomButton` _(generated)_ - _(no documentation)_
- `public TabletStatusBarView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `public EventHandler? MenuClosed` - Raised when the zoom list closed, however it was closed.
- `public bool TryCloseMenu()` - Closes the zoom list if it is open.

## TabletToolbarView (class)

`public partial class TabletToolbarView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/TabletToolbarView.axaml.cs:6-9`

The compact toolbar of the tablet layout. All behavior is in PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel.

**Members**

- `public TabletToolbarView()` - _(no documentation)_
- `internal Button GalleryButton` _(generated)_ - _(no documentation)_
- `internal ToolToggleButton ActionsButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ToolColorsView (class)

`public partial class ToolColorsView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/ToolColorsView.axaml.cs:15-70`

The color buttons beside the tool menu button of the tablet. The code-behind opens and closes the color pickers, as the panel does. Which buttons show is decided in PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.

**Members**

- `internal Button FillButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView FillPicker` _(generated)_ - _(no documentation)_
- `internal Button StrokeButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView StrokePicker` _(generated)_ - _(no documentation)_
- `public ToolColorsView()` - _(no documentation)_
- `internal Button BrushButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView BrushPicker` _(generated)_ - _(no documentation)_
- `internal Button SketchButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView SketchBarPicker` _(generated)_ - _(no documentation)_
- `internal HoldName Names { get; }` - Holding a color button shows its name.
- `public void ClosePickers()` - Closes an open color picker.
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_

## ToolLauncherView (class)

`public partial class ToolLauncherView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/ToolLauncherView.axaml.cs:6-12`

The left end of the status bar of the tablet layout: the tool menu button and the color buttons.

**Members**

- `public ToolLauncherView()` - _(no documentation)_
- `internal ToolToggleButton ToolsButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ToolMenuView (class)

`public partial class ToolMenuView : UserControl`

Source: `src/PressToShape.App/Views/Tablet/ToolMenuView.axaml.cs:6-12`

The tool menu of the tablet layout. All behavior is in PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.

**Members**

- `public ToolMenuView()` - _(no documentation)_
- `internal TextBox SearchBox` _(generated)_ - _(no documentation)_
- `internal Button EditButton` _(generated)_ - _(no documentation)_
- `internal TextBlock FullMessage` _(generated)_ - _(no documentation)_
- `internal TextBlock NoMatch` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
