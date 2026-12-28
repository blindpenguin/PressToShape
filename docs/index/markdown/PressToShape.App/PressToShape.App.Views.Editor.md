# PressToShape.App.Views.Editor

Project: PressToShape.App

## CanvasAreaView (class)

`public partial class CanvasAreaView : UserControl`

Source: `src/PressToShape.App/Views/Editor/CanvasAreaView.Drop.cs:10-39`

_(no documentation)_

**Members**

- `internal RulerControl HorizontalRuler` _(generated)_ - _(no documentation)_
- `internal RulerControl VerticalRuler` _(generated)_ - _(no documentation)_
- `internal Panel Viewport` _(generated)_ - _(no documentation)_
- `internal TextEditorControl TextEditor` _(generated)_ - _(no documentation)_
- `internal RingMenuControl RingMenu` _(generated)_ - _(no documentation)_
- `internal ScrollBar VerticalBar` _(generated)_ - _(no documentation)_
- `internal ScrollBar HorizontalBar` _(generated)_ - _(no documentation)_
- `public CanvasAreaView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `internal void FocusCanvas()` - Puts the keyboard focus on the canvas, or into the text that is being edited on it.
- `protected void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_

## CanvasCursors (class)

`internal static class CanvasCursors`

Source: `src/PressToShape.App/Views/Editor/CanvasCursors.cs:17-83`

The pointer shapes of the canvas. Avalonia has no standard rotate, open hand, closed hand or magnifier, so the cursors come from pre-drawn images (Assets/Cursors, made from Lucide icons by tools/PressToShape.CursorImages) in the size that fits the screen scale. The plain arrow stays the system cursor. If an image cannot be loaded or the platform rejects it, a standard cursor is used instead.

**Members**

- `public Cursor For(CanvasCursorType type, double scale)` - The cursor for a type on a screen with this scale (1.0 is 100%). Created on first use and then reused.

## CanvasFocus (class)

`internal static class CanvasFocus`

Source: `src/PressToShape.App/Views/Editor/CanvasFocus.cs:13-30`

Gives the keyboard focus back to the canvas after a panel is done with it, so that the tool keys, the arrow keys, Delete and Escape act on the drawing again. Does nothing where there is no canvas, as in a view shown on its own.

**Members**

- `public void Restore(Visual from)` - _(no documentation)_
- `public void RestoreAfterFlyout(Control button)` - The same after a flyout of button closed. It waits until the flyout has handed the focus back, and leaves the focus alone if something else has taken it.

## CanvasSettingsPageView (class)

`public partial class CanvasSettingsPageView : UserControl`

Source: `src/PressToShape.App/Views/Editor/CanvasSettingsPageView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public CanvasSettingsPageView()` - _(no documentation)_
- `internal TextBox GridSpacingBox` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ColorEditorView (class)

`public partial class ColorEditorView : UserControl`

Source: `src/PressToShape.App/Views/Editor/ColorEditorView.axaml.cs:17-108`

The color area with its tabs and the hex field: the part that every place that edits a color shares. The swatch tab shows PressToShape.App.Views.Editor.ColorEditorView.Swatches. Without swatches to show (null) there is no such tab.

**Members**

- `internal ColorView Picker` _(generated)_ - _(no documentation)_
- `internal TextBlock NoSwatches` _(generated)_ - _(no documentation)_
- `internal HexColorBox HexBox` _(generated)_ - _(no documentation)_
- `public StyledProperty<string> LabelProperty` - _(no documentation)_
- `public StyledProperty<IReadOnlyList<Color>?> SwatchesProperty` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `public ColorEditorView()` - _(no documentation)_
- `public EventHandler<Color>? ColorChanged` - _(no documentation)_
- `public EventHandler<Color>? Chosen` - Raised when the user confirmed a color with Enter.
- `public Color Color { get; set; }` - _(no documentation)_
- `public string Label { get; set; }` - The accessible name of the color view.
- `public IReadOnlyList<Color>? Swatches { get; set; }` - _(no documentation)_
- `public void Commit()` - Takes a color that is typed in the hex field and not yet confirmed.
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_
- `protected void OnLoaded(RoutedEventArgs e)` - _(no documentation)_

## ColorPickerView (class)

`public partial class ColorPickerView : UserControl`

Source: `src/PressToShape.App/Views/Editor/ColorPickerView.axaml.cs:15-107`

The content of a fill or stroke picker flyout. The host calls PressToShape.App.Views.Editor.ColorPickerView.Open and PressToShape.App.Views.Editor.ColorPickerView.Close with the flyout and hides it on PressToShape.App.Views.Editor.ColorPickerView.CloseRequested. Every decision is in PressToShape.App.ViewModels.Editor.PropertiesViewModel and its color fields.

**Members**

- `internal ColorEditorView Editor` _(generated)_ - _(no documentation)_
- `internal Button NoneButton` _(generated)_ - _(no documentation)_
- `public StyledProperty<string> LabelProperty` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `public ColorPickerView()` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised when the flyout must be hidden before the next action.
- `public bool IsStroke { get; set; }` - Whether the picker edits the stroke. Otherwise it edits the fill.
- `public bool IsBrush { get; set; }` - Whether the picker edits the color of the Brush, which the settings bar offers.
- `public bool IsSketch { get; set; }` - Whether the picker edits the color of the sketch tools, which cannot be none.
- `public string Label { get; set; }` - The accessible name of the color view.
- `public void Open()` - The flyout opened: shows the color of the field and begins the edit.
- `public void Close()` - The flyout closed: takes a typed color and ends the edit.

## CoreColorBrushConverter (class)

`internal sealed class CoreColorBrushConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Editor/CoreColorConverter.cs:27-36`

Turns the Core color of a shape into a brush, for swatches. It does not convert back.

**Members**

- `public CoreColorBrushConverter Instance { get; }` - _(no documentation)_
- `public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## CoreColorConverter (class)

`internal sealed class CoreColorConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Editor/CoreColorConverter.cs:11-24`

Turns the Core color of a shape into an Avalonia color and back. Alpha is kept.

**Members**

- `public CoreColorConverter Instance { get; }` - _(no documentation)_
- `public Color ToAvalonia(Color color)` - _(no documentation)_
- `public Color ToCore(Color color)` - _(no documentation)_
- `public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## CountStepperView (class)

`public partial class CountStepperView : UserControl`

Source: `src/PressToShape.App/Views/Editor/CountStepperView.axaml.cs:12-88`

A number with an arrow button on each side, centered on the point it is placed at.

**Members**

- `internal RepeatButton Decrease` _(generated)_ - _(no documentation)_
- `internal RepeatButton Increase` _(generated)_ - _(no documentation)_
- `internal TextBlock Number` _(generated)_ - _(no documentation)_
- `public CountStepperView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `protected void OnPointerPressed(PointerPressedEventArgs e)` - _(no documentation)_
- `protected void OnPointerMoved(PointerEventArgs e)` - _(no documentation)_
- `protected void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_

## CrashReportView (class)

`public partial class CrashReportView : UserControl`

Source: `src/PressToShape.App/Views/Editor/CrashReportView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public CrashReportView()` - _(no documentation)_
- `internal Button CopyButton` _(generated)_ - _(no documentation)_
- `internal Button OpenFolderButton` _(generated)_ - _(no documentation)_
- `internal Button ShareButton` _(generated)_ - _(no documentation)_
- `internal Button CloseButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## CropBarView (class)

`public partial class CropBarView : UserControl`

Source: `src/PressToShape.App/Views/Editor/CropBarView.axaml.cs:7-24`

_(no documentation)_

**Members**

- `public CropBarView()` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## DocumentSettingsView (class)

`public partial class DocumentSettingsView : UserControl`

Source: `src/PressToShape.App/Views/Editor/DocumentSettingsView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public DocumentSettingsView()` - _(no documentation)_
- `internal ItemsControl AnchorGrid` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ExportView (class)

`public partial class ExportView : UserControl`

Source: `src/PressToShape.App/Views/Editor/ExportView.axaml.cs:7-15`

_(no documentation)_

**Members**

- `public ExportView()` - _(no documentation)_
- `internal Image PreviewImage` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## GeneralSettingsPageView (class)

`public partial class GeneralSettingsPageView : UserControl`

Source: `src/PressToShape.App/Views/Editor/GeneralSettingsPageView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public GeneralSettingsPageView()` - _(no documentation)_
- `internal CheckBox AutosaveSwitch` _(generated)_ - _(no documentation)_
- `internal CheckBox FileAssociationSwitch` _(generated)_ - _(no documentation)_
- `internal CheckBox SvgAssociationSwitch` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## GeneratorBarView (class)

`public partial class GeneratorBarView : UserControl`

Source: `src/PressToShape.App/Views/Editor/GeneratorBarView.axaml.cs:8-29`

The floating bar of a generator. It reports its size and keeps its pointer input from the canvas under it.

**Members**

- `public GeneratorBarView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## GeneratorPanelView (class)

`public partial class GeneratorPanelView : UserControl`

Source: `src/PressToShape.App/Views/Editor/GeneratorPanelView.axaml.cs:11-47`

The settings of a generator in the Properties tab. The code-behind only forwards the pickers of the color list: their open, change and close. The number fields are handled by the Properties view around this one.

**Members**

- `public GeneratorPanelView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## GradientView (class)

`public partial class GradientView : UserControl`

Source: `src/PressToShape.App/Views/Editor/GradientView.axaml.cs:10-45`

The gradient controls of the Properties tab. The code-behind only forwards the number fields and the stop's color picker.

**Members**

- `internal GradientStopBar StopBar` _(generated)_ - _(no documentation)_
- `public GradientView()` - _(no documentation)_
- `internal Button StopColorButton` _(generated)_ - _(no documentation)_
- `internal ColorView StopColorView` _(generated)_ - _(no documentation)_
- `internal HexColorBox StopHexBox` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## HistoryView (class)

`public partial class HistoryView : UserControl`

Source: `src/PressToShape.App/Views/Editor/HistoryView.axaml.cs:5-20`

_(no documentation)_

**Members**

- `public HistoryView()` - _(no documentation)_
- `internal ListBox StepList` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## InspectorView (class)

`public partial class InspectorView : UserControl`

Source: `src/PressToShape.App/Views/Editor/InspectorView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public InspectorView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## LayersView (class)

`public partial class LayersView : UserControl`

Source: `src/PressToShape.App/Views/Editor/LayersView.axaml.cs:18-240`

The Layers tab. The view only turns pointer input into calls of the view model: a press selects, a double-tap renames, and a drag (after a long press for a finger) drops an object above another one of the same group or onto a layer, or a layer above another layer.

**Members**

- `internal Slider LayerOpacitySlider` _(generated)_ - _(no documentation)_
- `internal Slider ReferenceOpacitySlider` _(generated)_ - _(no documentation)_
- `internal ItemsControl RowList` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
- `public LayersView()` - _(no documentation)_
- `protected void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_

## MaskPanelView (class)

`public partial class MaskPanelView : UserControl`

Source: `src/PressToShape.App/Views/Editor/MaskPanelView.axaml.cs:6-9`

The settings of a mask group in the Properties tab.

**Members**

- `public MaskPanelView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## MirrorPanelView (class)

`public partial class MirrorPanelView : UserControl`

Source: `src/PressToShape.App/Views/Editor/MirrorPanelView.axaml.cs:6-9`

The settings of a mirror in the Properties tab. The number fields are handled by the Properties view around this one.

**Members**

- `public MirrorPanelView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## NewDocumentView (class)

`public partial class NewDocumentView : UserControl`

Source: `src/PressToShape.App/Views/Editor/NewDocumentView.axaml.cs:9-33`

_(no documentation)_

**Members**

- `public NewDocumentView()` - _(no documentation)_
- `internal ScrollViewer OpenColumn` _(generated)_ - _(no documentation)_
- `internal ListBox PresetList` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ObjectIndentConverter (class)

`internal sealed class ObjectIndentConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Editor/ObjectIndentConverter.cs:8-18`

Turns the depth of a row of the object list into the width of the empty space in front of it. The view sets PressToShape.App.Views.Editor.ObjectIndentConverter.Indent from the theme.

**Members**

- `public double Indent { get; set; }` - The width for one level, in device-independent pixels.
- `public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## PaintBrushConverter (class)

`internal sealed class PaintBrushConverter : IValueConverter`

Source: `src/PressToShape.App/Views/Editor/PaintBrushConverter.cs:10-17`

The brush of a swatch for a color or a gradient.

**Members**

- `public PaintBrushConverter Instance { get; }` - _(no documentation)_
- `public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_
- `public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)` - _(no documentation)_

## PalettesSettingsPageView (class)

`public partial class PalettesSettingsPageView : UserControl`

Source: `src/PressToShape.App/Views/Editor/PalettesSettingsPageView.axaml.cs:10-46`

The Palettes page of the settings. The code-behind only hands colors between the color editors and the view model.

**Members**

- `internal Button ImportButton` _(generated)_ - _(no documentation)_
- `public PalettesSettingsPageView()` - _(no documentation)_
- `internal ListBox PaletteList` _(generated)_ - _(no documentation)_
- `internal Button DefaultButton` _(generated)_ - _(no documentation)_
- `internal Button RenameButton` _(generated)_ - _(no documentation)_
- `internal Button DuplicateButton` _(generated)_ - _(no documentation)_
- `internal Button DeleteButton` _(generated)_ - _(no documentation)_
- `internal ListBox ColorList` _(generated)_ - _(no documentation)_
- `internal Button AddColorButton` _(generated)_ - _(no documentation)_
- `internal ColorEditorView AddEditor` _(generated)_ - _(no documentation)_
- `internal Button AddOkButton` _(generated)_ - _(no documentation)_
- `internal Button ChangeColorButton` _(generated)_ - _(no documentation)_
- `internal ColorEditorView ChangeEditor` _(generated)_ - _(no documentation)_
- `internal Button ChangeOkButton` _(generated)_ - _(no documentation)_
- `internal Button RemoveColorButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## PlacementBarView (class)

`public partial class PlacementBarView : UserControl`

Source: `src/PressToShape.App/Views/Editor/PlacementBarView.axaml.cs:7-24`

_(no documentation)_

**Members**

- `public PlacementBarView()` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## PropertiesView (class)

`public partial class PropertiesView : UserControl`

Source: `src/PressToShape.App/Views/Editor/PropertiesView.axaml.cs:17-184`

The Properties tab. The code-behind only forwards: the number fields (shared with the contextual bar of the tablet layout), the pickers' open and close (see PressToShape.App.Views.Editor.ColorPickerView), the palette swatches (with the Shift state), and the opacity slider's drag. Every decision is in PressToShape.App.ViewModels.Editor.PropertiesViewModel.

**Members**

- `internal CollapsibleSection TextSection` _(generated)_ - _(no documentation)_
- `internal CollapsibleSection BrushSection` _(generated)_ - _(no documentation)_
- `internal CollapsibleSection EraserSection` _(generated)_ - _(no documentation)_
- `internal CollapsibleSection KnifeSection` _(generated)_ - _(no documentation)_
- `internal CollapsibleSection SketchSection` _(generated)_ - _(no documentation)_
- `internal Button SketchSwatchButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView SketchPicker` _(generated)_ - _(no documentation)_
- `public PropertiesView()` - _(no documentation)_
- `internal CollapsibleSection AppearanceSection` _(generated)_ - _(no documentation)_
- `internal Button FillSwatchButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView FillPicker` _(generated)_ - _(no documentation)_
- `internal Button StrokeSwatchButton` _(generated)_ - _(no documentation)_
- `internal ColorPickerView StrokePicker` _(generated)_ - _(no documentation)_
- `internal Button PaletteMenuButton` _(generated)_ - _(no documentation)_
- `internal ItemsControl PaletteStrip` _(generated)_ - _(no documentation)_
- `internal Slider OpacitySlider` _(generated)_ - _(no documentation)_
- `internal CollapsibleSection NodeSection` _(generated)_ - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `internal Button MaskButton` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## RecoveryView (class)

`public partial class RecoveryView : UserControl`

Source: `src/PressToShape.App/Views/Editor/RecoveryView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public RecoveryView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## SettingsView (class)

`public partial class SettingsView : UserControl`

Source: `src/PressToShape.App/Views/Editor/SettingsView.axaml.cs:6-12`

The settings with the category list at the side. Used in the desktop window.

**Members**

- `public SettingsView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## SimplifyBarView (class)

`public partial class SimplifyBarView : UserControl`

Source: `src/PressToShape.App/Views/Editor/SimplifyBarView.axaml.cs:7-24`

_(no documentation)_

**Members**

- `public SimplifyBarView()` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## SnappingSettingsPageView (class)

`public partial class SnappingSettingsPageView : UserControl`

Source: `src/PressToShape.App/Views/Editor/SnappingSettingsPageView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public SnappingSettingsPageView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## SwatchesView (class)

`public partial class SwatchesView : UserControl`

Source: `src/PressToShape.App/Views/Editor/SwatchesView.axaml.cs:6-32`

The fill and stroke swatches with the swap and reset buttons. Used by the desktop tool column.

**Members**

- `public SwatchesView()` - _(no documentation)_
- `internal Button StrokeSquare` _(generated)_ - _(no documentation)_
- `internal ColorPickerView StrokePicker` _(generated)_ - _(no documentation)_
- `internal Border StrokePaint` _(generated)_ - _(no documentation)_
- `internal Button FillSquare` _(generated)_ - _(no documentation)_
- `internal ColorPickerView FillPicker` _(generated)_ - _(no documentation)_
- `internal Border FillPaint` _(generated)_ - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).

## ToolboxView (class)

`public partial class ToolboxView : UserControl`

Source: `src/PressToShape.App/Views/Editor/ToolboxView.axaml.cs:5-11`

_(no documentation)_

**Members**

- `public ToolboxView()` - _(no documentation)_
- `public void InitializeComponent(bool loadXaml = true)` _(generated)_ - Wires up the controls and optionally loads XAML markup and attaches dev tools (if Avalonia.Diagnostics package is referenced).
