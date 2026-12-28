# PressToShape.App.ViewModels.Editor

Project: PressToShape.App

## AlignTargetItem (record)

`internal sealed record AlignTargetItem : IEquatable<AlignTargetItem>`

Source: `src/PressToShape.App/ViewModels/Editor/AlignTargetItem.cs:6-6`

One entry of the "Align to" dropdown.

**Members**

- `public AlignTargetItem(AlignTarget Target, string Display)` - One entry of the "Align to" dropdown.
- `public string Display { get; init; }` - _(no documentation)_
- `public AlignTarget Target { get; init; }` - _(no documentation)_

## AlignTargetViewModel (class)

`internal sealed class AlignTargetViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/AlignTargetViewModel.cs:10-50`

The "Align to" choice. The Properties view and the desktop toolbar show it, and both follow the same remembered setting.

**Members**

- `public AlignTargetViewModel(AlignPreferences preferences, ILocalizer localizer)` - _(no documentation)_
- `public IReadOnlyList<AlignTargetItem> Targets { get; }` - The entries of the dropdown, with translated names. Rebuilt when the language changes.
- `public AlignTargetItem Choice { get; set; }` - What Align lines the objects up to. Two-way, and the setting is remembered.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.AlignPreferences`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## CanvasAreaViewModel (class)

`internal partial sealed class CanvasAreaViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.Brush.cs:9-148`

What the canvas shows for the Brush and the eraser: the ring at the pointer and the ends of the line it can carry on.

**Members**

- `public ImageImport? Images { get; set; }` - Imports dropped pictures. The shell sets it. Without one nothing can be dropped.
- `public bool IsEditingText { get; }` - Whether a text is being edited on the canvas.
- `public bool ShowGrid { get; }` - Whether the grid is drawn.
- `public bool CanDropPictures { get; }` - _(no documentation)_
- `public IRelayCommand CommitTextEditCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.CommitTextEdit`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.CommitTextEdit.
- `public PenQuestion? PenQuestion { get; set; }` - Asks at the first pen touch. Without one the question is never asked.
- `public ICanvasPressGuard? PressGuard { get; set; }` - May use up a press before the tool gets it. Without one every press reaches the tool.
- `public Guid? EditedTextId { get; }` - The id of the text that is being edited, or null.
- `public double GridSpacing { get; }` - The distance between grid lines in document units.
- `public bool PenOnly { get; }` - Whether fingers leave the drawing alone.
- `public (double X, double Y) ViewCenter { get; }` - The document point in the middle of the canvas area, or of the artboard before the area has a size.
- `public bool SmartGuides { get; }` - Whether the smart guides (labels, equal spacing, equal size, path points) are on.
- `public bool ShowRulers { get; }` - Whether the rulers are shown.
- `public bool ClaimsPress { get; }` - Whether a press now would be used up by PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.PressGuard. The view asks before it takes the focus: taking it ends the typing of a text, which changes the drawing. A pick from the canvas is never claimed.
- `public bool IsBrushTool { get; }` - _(no documentation)_
- `public bool IsWatchingLongPress { get; }` - Whether a press may still become a long press, so the view keeps calling PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.Tick.
- `public bool ShowGuides { get; }` - Whether the ruler guides are drawn, can be moved and are snapped to.
- `public Task DropPicturesAsync(IReadOnlyList<PictureSource> sources, double screenX, double screenY)` - Imports the dropped files centered on the drop point, given in screen pixels of the canvas area.
- `public string EditedText { get; set; }` - The content of the text that is being edited, empty when none is. The editor sets it while the user types. The document does not change until the editing ends (see PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.CommitTextEditCommand), and a point text gets the measured size of its content meanwhile.
- `public IReadOnlyList<ScreenSnapGuide> SnapGuidesOnScreen { get; }` - The guide lines of the current drag in screen pixels. Empty without a snap to an object.
- `public bool TakesFocus(InputPointerType inputType)` - Whether the canvas takes the focus for a press. Not for a press that does nothing else, and not for a finger that leaves a typed text alone: losing the focus ends the typing, which changes the drawing.
- `public bool IsStrokeTool { get; }` - Whether the active tool draws lines, so that a quick second press starts another line and is no double-click.
- `public IReadOnlyList<ScreenRulerGuide> ScreenGuides { get; }` - The ruler guides in screen pixels. Empty while the guides are hidden.
- `public ScreenBrushRing? BrushRing { get; }` - The ring that stands for the pointer of the Brush or the eraser, or null when the pointer is something else.
- `public void Tick()` - Time passed. When a finger or a pen has stayed down long enough without moving, the action the press started is undone and the ring menu opens at the press. The release that follows is no tap.
- `public ScreenBrushEnds? BrushEnds { get; }` - The marks at the ends of the line the next stroke can carry on, or null without one. Not while something is dragged.
- `public IReadOnlyList<ScreenSmartMarker> ScreenMarkers { get; }` - The markers and labels of the smart guides for the current drag, in screen pixels.
- `public ScreenShape? EditedTextShape { get; }` - The text that is being edited, in screen space with its font and its draft content, or null when none is.
- `public CanvasAreaViewModel(EditorState state, SelectionEditor? editor = null, TimeProvider? time = null, RingMenuViewModel? ring = null, ILocalizer? localizer = null, ITextMeasurer? textMeasurer = null, GeneratorEditor? generators = null, GeneratorBarPreferences? bar = null, SimplifySession? simplify = null, HandleLayout handleLayout = Desktop)` - _(no documentation)_
- `public double EditedTextLineHeight { get; }` - The height of a line of the edited text in screen pixels, with its line spacing. NaN when nothing is edited or there is no measurer, which leaves the line height to the editor.
- `public void BeginGuideDrag(GuideOrientation orientation)` - The user pressed a ruler and starts a guide: a horizontal ruler makes a horizontal guide, a vertical ruler a vertical one. The guide follows the pointer until PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.GuidePointerReleased. Positions of the next two calls are in screen pixels relative to the canvas area.
- `public void GuidePointerMoved(double screenX, double screenY)` - The pointer moved during a drag from a ruler. Does nothing without one.
- `public bool StepBrushWidth(bool wider)` - The [ and ] keys: a narrower or wider brush, eraser or knife gap. Does nothing with another tool or during a drag.
- `public double ViewportWidth { get; set; }` - _(no documentation)_
- `public double ViewportHeight { get; set; }` - _(no documentation)_
- `public void GuidePointerReleased(double screenX, double screenY, bool canceled = false)` - The button went up after a drag from a ruler. The guide stays when the pointer is over the canvas, otherwise (on a ruler or outside) it is not made. With canceled (Escape, a lost pointer) nothing is made.
- `public bool IsPointerDown { get; private set; }` - _(no documentation)_
- `public (double X, double Y)? PressPosition { get; private set; }` - _(no documentation)_
- `public void ExpectTopShift(double shift)` - Says that the top edge of the canvas area moved this far down, before its new height arrives.
- `public bool IsAltHeld { get; set; }` - _(no documentation)_
- `public ITextMeasurer? TextMeasurer { get; }` - Lays out the texts the canvas draws, or null when the canvas was made without one (texts are then not drawn).
- `public void BrushMoved(IReadOnlyList<(double X, double Y, double? Pressure)> positions, bool shift = false)` - The pen or mouse of the Brush moved through these positions, in screen pixels, all reported by one event. The shown line is updated once, and the ring goes to the last position.
- `internal LiveShapeResults LiveResults { get; }` - The results of the live shapes, which the canvas draws.
- `public RingMenuViewModel? Ring { get; }` - The ring context menu, or null when the canvas was made without one.
- `public CountSteppersViewModel Steppers { get; }` - The count steppers of a selected generator.
- `public GeneratorBarViewModel? Bar { get; }` - The floating bar of a selected generator, or null when the canvas was made without one.
- `public SimplifyBarViewModel? SimplifyBar { get; }` - _(no documentation)_
- `public CropBarViewModel? CropBar { get; }` - The Confirm and Cancel bar of crop mode. null without a localizer.
- `public PlacementBarViewModel? PlacementBar { get; }` - _(no documentation)_
- `public CropOverlay? CropOverlay { get; }` - The picture and the frame of crop mode, or null.
- `public Document Document { get; }` - The document the canvas draws.
- `public ScreenShape? Draft { get; }` - The shape that is being drawn, in screen space, or null.
- `public BrushStrokeState? BrushStroke { get; }` - The brush stroke being drawn.
- `public CutTrail? CutTrail { get; }` - The trail of the eraser or knife drag in progress.
- `public SketchPreview? SketchPreview { get; }` - _(no documentation)_
- `public SelectionOverlay Overlay { get; }` - Everything the canvas draws for the selection: outlines, frame, handles and the box being dragged.
- `public IReadOnlyList<ScreenWidthPoint> WidthPoints { get; }` - The width points of the selected lines (Width tool only).
- `internal IReadOnlyList<LiveChildOutline> LiveOutlines { get; }` - The group that was entered, or null. The canvas dims everything outside it.
- `public Guid? EnteredGroupId { get; }` - _(no documentation)_
- `public ScreenPenOverlay? PenOverlay { get; }` - The nodes and handles of the path that the Pen is drawing, in screen pixels. null when the Pen is not drawing.
- `public ScreenNodeOverlay? NodeOverlay { get; }` - The nodes and handles of the selected shapes for Direct Select and the Node tool, in screen pixels. null for other tools or when there is nothing to show.
- `public Guid? HiddenShapeId { get; }` - The shape that the canvas leaves out because something else shows it: the path that the Pen is continuing (the draft shows it), or the text that is being edited (the editor shows it). null when none is.
- `public CanvasCursorType CursorType { get; }` - The pointer shape: a closed hand while the view is being dragged, a resize or rotate cursor over or while dragging a handle, otherwise the eyedropper while a pick is active, otherwise the shape of the active tool. The Zoom tool shows the zoom-out magnifier while Alt is held.
- `public double HorizontalScrollMinimum { get; }` - Smallest value of the horizontal scroll bar: minus the furthest the view offset may go.
- `public double HorizontalScrollMaximum { get; }` - Largest value of the horizontal scroll bar: the furthest the view offset may go.
- `public double HorizontalScrollValue { get; set; }` - The horizontal scroll bar's value: the view offset, negated, because the bar's value grows when the view moves right. Setting it moves the view.
- `public double HorizontalScrollViewportSize { get; }` - The visible width, which sets the size of the horizontal thumb.
- `public bool CanScrollHorizontally { get; }` - Whether the view can be moved horizontally at all.
- `public double VerticalScrollMinimum { get; }` - Smallest value of the vertical scroll bar.
- `public double VerticalScrollMaximum { get; }` - Largest value of the vertical scroll bar.
- `public double VerticalScrollValue { get; set; }` - The vertical scroll bar's value, see PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.HorizontalScrollValue.
- `public double VerticalScrollViewportSize { get; }` - The visible height, which sets the size of the vertical thumb.
- `public bool CanScrollVertically { get; }` - Whether the view can be moved vertically at all.
- `public bool IsPanning { get; }` - Whether the view is being dragged right now.
- `public double ZoomPercent { get; }` - _(no documentation)_
- `public double ArtboardWidth { get; }` - _(no documentation)_
- `public double ArtboardHeight { get; }` - _(no documentation)_
- `public double ArtboardScreenWidth { get; }` - _(no documentation)_
- `public double ArtboardScreenHeight { get; }` - _(no documentation)_
- `public double OriginX { get; }` - Horizontal screen position of the artboard's left edge, where the horizontal ruler's zero is. The artboard is centered (also when it is larger than the canvas area) and then moved by the view offset.
- `public double OriginY { get; }` - Vertical screen position of the artboard's top edge. The vertical ruler's zero is here.
- `public double TouchGrabSize { get; set; }` - The size of the area that grabs a selection handle for a finger, in screen pixels. The tablet layout sets it from the theme.
- `public void PointerPressed(double screenX, double screenY, bool alt = false, bool shift = false, InputPointerType inputType = Mouse, bool suspendSnap = false, double? pressure = null, bool isEraser = false)` - The primary button went down. The position is in screen pixels of the canvas area. With the Hand tool this starts dragging the view, with the Zoom tool it zooms one step in (with alt: out) around the position, with the other tools it is handled by the tool. inputType is the device: a finger grabs handles from a larger area.
- `public bool OpenContextMenu(double screenX, double screenY, InputPointerType inputType = Mouse)` - Opens the ring menu at this position, in screen pixels of the canvas area (right-click, long press or the barrel button of a pen). First applies the selection rules of the menu (see PressToShape.App.Workspace.CanvasInteraction.SelectForContextMenu). Does nothing without a ring, with a tool other than Select, or while a drag, a pan, a pick from the canvas or a two-finger gesture is in progress.
- `public void DoubleClick(double screenX, double screenY, bool alt = false, bool shift = false, InputPointerType inputType = Mouse, bool suspendSnap = false)` - The primary button was pressed a second time at this position, in screen pixels of the canvas area. With the Select tool this enters a group or leaves the entered one (see PressToShape.App.Workspace.CanvasInteraction.DoubleClicked). With other tools it acts as a normal press.
- `public void TouchPressed(int id, double screenX, double screenY)` - A finger went down. One finger acts with the active tool like the mouse. A second finger undoes that action (see PressToShape.App.Workspace.CanvasInteraction.Abort) and the two fingers then move and zoom the view. Mouse and pen use PressToShape.App.ViewModels.Editor.CanvasAreaViewModel.PointerPressed. The id only has to be unique from this press to the release.
- `public void TouchMoved(int id, double screenX, double screenY)` - A finger moved.
- `public void TouchReleased(int id, double screenX, double screenY)` - A finger went up.
- `public void TouchCancelled()` - The system took the fingers away, or the pointer capture was lost. All fingers are forgotten and an action of one finger that was not finished is undone. Does nothing if no finger is down, for example after a normal release.
- `public void MiddlePressed(double screenX, double screenY)` - The middle button went down: drags the view with any tool, unless another drag is in progress.
- `public void PointerMoved(double screenX, double screenY, bool shift = false, bool alt = false, bool suspendSnap = false, double? pressure = null)` - The pointer moved. The position is in screen pixels of the canvas area.
- `public bool IsBrushing { get; }` - Whether a stroke of the Brush, pencil, eraser or knife is being drawn, so the view passes on every recorded position.
- `public void PointerReleased(double screenX, double screenY, bool shift = false, bool alt = false, bool suspendSnap = false)` - The button went up. The position is in screen pixels of the canvas area.
- `public void PointerHover(double screenX, double screenY, InputPointerType inputType = Mouse, bool isEraser = false)` - The pointer moved over the canvas without a drag: the handle under it decides the cursor, and the Pen shows its next segment.
- `public void PointerLeft()` - The pointer left the canvas: no handle is hovered any more.
- `public void FinishPen()` - Finishes a path the Pen is drawing, as Enter does. Does nothing without one.
- `public bool KeyPressed(CanvasKey key, bool shift)` - A key went down on the canvas. The arrow keys move the selection by 1 unit, with shift by 10. Escape leaves the entered group, or clears the selection, or ends a pick from the canvas, or cancels the drag of a radius handle. Nothing else happens during a drag.
- `public void Cancel()` - Ends a drag without a result, for example when the pointer capture is lost.
- `public bool Wheel(double deltaX, double deltaY, bool control, bool shift, double screenX, double screenY)` - The wheel (or a touchpad scroll) turned over the canvas. With Ctrl it zooms around the pointer, otherwise it moves the view, Shift moving it horizontally. A positive delta moves the view toward the top or the left.
- `public void DeleteSelection()` - Removes the selected shapes. Does nothing without a selection.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.RingMenuViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorBarPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorEditor`
- Depends on (constructor) `PressToShape.App.Workspace.SelectionEditor`
- Depends on (constructor) `PressToShape.App.Workspace.SimplifySession`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.Tests.CanvasAreaViewModelDoubleTapTests.Fixture`
- Injected into `PressToShape.App.Tests.CanvasAreaViewModelNodeTests.Fixture`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.CountSteppersViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`

## CanvasSettingsPageViewModel (class)

`internal sealed class CanvasSettingsPageViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/CanvasSettingsPageViewModel.cs:4-7`

The page of the settings window for the Canvas category. It only gives its view the values of the PressToShape.App.ViewModels.Editor.SettingsViewModel.

**Members**

- `public CanvasSettingsPageViewModel(SettingsViewModel settings)` - The page of the settings window for the Canvas category. It only gives its view the values of the PressToShape.App.ViewModels.Editor.SettingsViewModel.
- `public SettingsViewModel Settings { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## ChoiceItem (record)

`internal sealed record ChoiceItem : IEquatable<ChoiceItem>`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs:305-305`

One entry of a dropdown of the generator panel.

**Members**

- `public ChoiceItem(object Value, string Display)` - One entry of a dropdown of the generator panel.
- `public string Display { get; init; }` - _(no documentation)_
- `public object Value { get; init; }` - _(no documentation)_

## ColorFieldViewModel (class)

`internal partial sealed class ColorFieldViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/ColorFieldViewModel.cs:12-179`

A color of the Properties tab (fill or stroke). While the color picker is open the user's changes are previewed on the canvas (PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Update) and the whole edit becomes one undo step when the picker closes (PressToShape.App.ViewModels.Editor.ColorFieldViewModel.EndEdit). "None" and a color chosen elsewhere take effect at once as one step.

**Members**

- `public ColorFieldViewModel(Action<Color?> preview, Action commit, Action<Color?> setNow)` - _(no documentation)_
- `public bool HasColor { get; private set; }` - _(no documentation)_
- `public bool IsMixed { get; private set; }` - _(no documentation)_
- `public bool IsNone { get; }` - Whether the shapes all have no color (no fill or no stroke). Never true while the field is disabled.
- `public Color Color { get; private set; }` - _(no documentation)_
- `public Paint? Paint { get; private set; }` - _(no documentation)_
- `public bool IsEnabled { get; private set; }` - _(no documentation)_
- `public bool IsEditing { get; private set; }` - _(no documentation)_
- `public void SetValue(Paint? paint, bool mixed)` - Shows the paint of the shapes; PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Color of a gradient is its first stop. Ignored while the user is editing, so the preview is not overwritten.
- `public void SetEnabled(bool enabled)` - Turns the field on or off.
- `public void BeginEdit()` - The picker opened.
- `public void Update(Color color)` - The user changed the color in the picker. Previews it. Ignored when no edit began or the color is the one shown (a picker also reports the color it was given). To get the shown color on a field without a color, use PressToShape.App.ViewModels.Editor.ColorFieldViewModel.SetColor.
- `public void Choose(Color color)` - The user confirmed a color in the open picker. Unlike PressToShape.App.ViewModels.Editor.ColorFieldViewModel.Update it also takes the color the picker already holds, so that a field without a color, or with mixed colors, gets it.
- `public void EndEdit()` - The picker closed. Records the edit as one step, if the color changed.
- `public void SetNone()` - Removes the color (no fill or no stroke) as one step.
- `public void SetColor(Color color)` - Sets the color as one step. For a color that is chosen without the picker, for example when "none" is switched off.
- `public void ToggleNone()` - The "none" checkbox: removes the color if there is one, otherwise gives the shown color back. One step.

**Relationships**

- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorColorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteViewModel`

## CountStepperViewModel (class)

`internal sealed class CountStepperViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/CountStepperViewModel.cs:6-58`

One count stepper on the canvas. PressToShape.App.ViewModels.Editor.CountSteppersViewModel fills it.

**Members**

- `internal CountStepperViewModel(CountSteppersViewModel owner, bool isVertical)` - _(no documentation)_
- `public bool IsVertical { get; }` - Whether the arrows are above and below the number: up adds, down removes.
- `public bool IsVisible { get; private set; }` - _(no documentation)_
- `public CountType Type { get; private set; }` - _(no documentation)_
- `public double X { get; private set; }` - The center in screen pixels of the canvas area.
- `public double Y { get; private set; }` - _(no documentation)_
- `public string Text { get; private set; }` - _(no documentation)_
- `public bool CanDecrease { get; private set; }` - _(no documentation)_
- `public bool CanIncrease { get; private set; }` - _(no documentation)_
- `public string DecreaseName { get; private set; }` - _(no documentation)_
- `public string IncreaseName { get; private set; }` - _(no documentation)_
- `public void Step(bool increase, bool shift)` - One click of an arrow, or one repeat while it is held.
- `internal void Show(CountStepper stepper, string text, string decreaseName, string increaseName)` - _(no documentation)_
- `internal void Hide()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.CountSteppersViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## CountSteppersViewModel (class)

`internal sealed class CountSteppersViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/CountSteppersViewModel.cs:15-157`

The count steppers of the one selected generator (Select tool). A click is one history step. A held arrow previews every repeat and records one step on release.

**Members**

- `internal CountSteppersViewModel(EditorState state, CanvasAreaViewModel canvas, ILocalizer? localizer)` - _(no documentation)_
- `public CountStepperViewModel Below { get; }` - Columns, or the count of a circle or scatter.
- `public CountStepperViewModel Side { get; }` - The rows of a grid.
- `public bool IsHolding { get; }` - Whether an arrow is held.
- `public void BeginHold()` - An arrow went down. Until PressToShape.App.ViewModels.Editor.CountSteppersViewModel.EndHold the steps are only previewed.
- `public void EndHold()` - The arrow went up: records what was counted as one step. Does nothing without a hold.
- `public bool CancelHold()` - Puts the number back while an arrow is held. Further repeats do nothing until the release.
- `internal void Step(CountType type, int direction, bool shift)` - _(no documentation)_
- `public void Refresh()` - Puts the steppers where the generator is now, or hides them.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Injected into `PressToShape.App.ViewModels.Editor.CountStepperViewModel`

## CrashReportViewModel (class)

`internal partial sealed class CrashReportViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/CrashReportViewModel.cs:11-61`

What the message about a crash offers. A failed action is told in PressToShape.App.ViewModels.Editor.CrashReportViewModel.Status and the message stays.

**Members**

- `public IRelayCommand CloseCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CrashReportViewModel.Close`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CrashReportViewModel.Close.
- `public IAsyncRelayCommand CopyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CrashReportViewModel.CopyAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CrashReportViewModel.CopyAsync.
- `public IAsyncRelayCommand OpenFolderCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CrashReportViewModel.OpenFolderAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CrashReportViewModel.OpenFolderAsync.
- `public IRelayCommand ShareCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CrashReportViewModel.Share`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CrashReportViewModel.Share.
- `public CrashReportViewModel(ILocalizer localizer, string report, string folder, ISystemClipboard? clipboard, IUriLauncher? launcher, Func<string, bool>? share)` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised when the message should close.
- `public bool CanCopy { get; }` - _(no documentation)_
- `public bool CanOpenFolder { get; }` - _(no documentation)_
- `public bool CanShare { get; }` - _(no documentation)_
- `public string? Status { get; private set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.ISystemClipboard`
- Depends on (constructor) `PressToShape.App.Services.IUriLauncher`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## CropBarViewModel (class)

`internal partial sealed class CropBarViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/CropBarViewModel.cs:10-50`

The bar over the canvas in crop mode: Confirm and Cancel.

**Members**

- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CropBarViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CropBarViewModel.Cancel.
- `public IRelayCommand ConfirmCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.CropBarViewModel.Confirm`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.CropBarViewModel.Confirm.
- `public CropBarViewModel(EditorState state, ILocalizer localizer)` - _(no documentation)_
- `public bool IsVisible { get; }` - _(no documentation)_
- `public bool TryCancel()` - Ends crop mode without a change. False if it was not on.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## DocumentAnchorViewModel (class)

`internal partial sealed class DocumentAnchorViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/DocumentAnchorViewModel.cs:7-31`

One of the nine places of the artboard that can stay put when its size changes.

**Members**

- `public DocumentAnchorViewModel(ILocalizer localizer, string name, double x, double y)` - _(no documentation)_
- `public double X { get; }` - _(no documentation)_
- `public double Y { get; }` - _(no documentation)_
- `public string Name { get; }` - _(no documentation)_
- `public bool IsSelected { get; set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## DocumentSettingsViewModel (class)

`internal partial sealed class DocumentSettingsViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/DocumentSettingsViewModel.cs:19-205`

The Document Settings dialog: the artboard size in a unit and the anchor that stays put. A side the user has not typed in keeps the exact size of the document, whatever the unit shows.

**Members**

- `public IRelayCommand ApplyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.Apply`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.Apply.
- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.Cancel.
- `public IRelayCommand<bool> SetOrientationCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.SetOrientation(System.Boolean)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.SetOrientation.
- `public DocumentSettingsViewModel(ILocalizer localizer, ISettingsStore settings, double width, double height)` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised when the dialog should close.
- `public bool IsConfirmed { get; private set; }` - Whether the dialog was closed by Apply.
- `public double Width { get; private set; }` - The wanted width in px. Valid when PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.IsConfirmed.
- `public double Height { get; private set; }` - The wanted height in px. Valid when PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.IsConfirmed.
- `public IReadOnlyList<DocumentAnchorViewModel> Anchors { get; }` - The nine anchors, row by row from the top left.
- `public DocumentAnchorViewModel Anchor { get; }` - _(no documentation)_
- `public IReadOnlyList<string> UnitNames { get; }` - The unit names for the unit box. Units are not translated.
- `public string WidthText { get; set; }` - _(no documentation)_
- `public string HeightText { get; set; }` - _(no documentation)_
- `public int SelectedUnitIndex { get; set; }` - _(no documentation)_
- `public SizeUnit SelectedUnit { get; }` - _(no documentation)_
- `public bool IsLandscape { get; }` - _(no documentation)_
- `public bool IsPortrait { get; }` - _(no documentation)_
- `public string? WidthError { get; }` - _(no documentation)_
- `public string? HeightError { get; }` - _(no documentation)_
- `public bool HasWidthError { get; }` - _(no documentation)_
- `public bool HasHeightError { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## EditMenuCommands (record)

`internal sealed record EditMenuCommands : IEquatable<EditMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/EditMenuCommands.cs:6-16`

What the clipboard, delete and selection items of the Edit menu do. Undo and Redo are passed on their own.

**Members**

- `public EditMenuCommands(ICommand Cut, ICommand Copy, ICommand Paste, ICommand PasteInPlace, ICommand CopyAppearance, ICommand PasteAppearance, ICommand Duplicate, ICommand Delete, ICommand SelectAll, ICommand Deselect)` - What the clipboard, delete and selection items of the Edit menu do. Undo and Redo are passed on their own.
- `public ICommand Cut { get; init; }` - _(no documentation)_
- `public ICommand Copy { get; init; }` - _(no documentation)_
- `public ICommand Paste { get; init; }` - _(no documentation)_
- `public ICommand PasteInPlace { get; init; }` - _(no documentation)_
- `public ICommand CopyAppearance { get; init; }` - _(no documentation)_
- `public ICommand PasteAppearance { get; init; }` - _(no documentation)_
- `public ICommand Duplicate { get; init; }` - _(no documentation)_
- `public ICommand Delete { get; init; }` - _(no documentation)_
- `public ICommand SelectAll { get; init; }` - _(no documentation)_
- `public ICommand Deselect { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## EditorShellViewModel (class)

`internal abstract partial class EditorShellViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.Autosave.cs:14-153`

Autosave and recovery of the shell.

**Members**

- `public MirrorMenuCommands MirrorCommands { get; }` - _(no documentation)_
- `public MaskMenuCommands MaskCommands { get; }` - _(no documentation)_
- `public GeneratorMenuCommands GeneratorCommands { get; }` - _(no documentation)_
- `internal MirrorEditor Mirrors { get; }` - _(no documentation)_
- `internal MaskEditor Masks { get; }` - _(no documentation)_
- `protected Task AnnounceCrashAsync()` - Tells of a crash that has not been told of yet. A failure never blocks the start.
- `public IAsyncRelayCommand AddLiveDifferenceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveDifference`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveDifference.
- `public IAsyncRelayCommand AddLiveExclusionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveExclusion`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveExclusion.
- `public IAsyncRelayCommand AddLiveIntersectionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveIntersection`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveIntersection.
- `public IAsyncRelayCommand AddLiveUnionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveUnion`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddLiveUnion.
- `public IAsyncRelayCommand AddToGeneratorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddToGenerator`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddToGenerator.
- `public IAsyncRelayCommand AddToMaskCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddToMask`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddToMask.
- `public IAsyncRelayCommand AddToMirrorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddToMirror`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AddToMirror.
- `public IRelayCommand AlignBottomCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignBottom`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignBottom.
- `public IRelayCommand AlignCenterCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignCenter`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignCenter.
- `public IRelayCommand AlignLeftCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignLeft`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignLeft.
- `public IRelayCommand AlignMiddleCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignMiddle`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignMiddle.
- `public IRelayCommand AlignRightCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignRight`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignRight.
- `public IRelayCommand AlignTopCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignTop`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.AlignTop.
- `public IAsyncRelayCommand BreakApartPathCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.BreakApartPath`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.BreakApartPath.
- `public IRelayCommand BringForwardCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.BringForward`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.BringForward.
- `public IRelayCommand BringToFrontCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.BringToFront`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.BringToFront.
- `public IAsyncRelayCommand CombinePathsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.CombinePaths`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.CombinePaths.
- `public IRelayCommand ConvertShapesToPathsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ConvertShapesToPaths`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ConvertShapesToPaths.
- `public IRelayCommand ConvertTextToPathCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ConvertTextToPath`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ConvertTextToPath.
- `public IRelayCommand CopyAppearanceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.CopyAppearance`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.CopyAppearance.
- `public IRelayCommand CopyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Copy`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Copy.
- `public IRelayCommand CropImageCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.CropImage`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.CropImage.
- `public IRelayCommand CutCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Cut`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Cut.
- `public IRelayCommand DeleteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Delete`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Delete.
- `public IRelayCommand DeselectCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Deselect`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Deselect.
- `public IAsyncRelayCommand DifferenceShapesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.DifferenceShapes`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.DifferenceShapes.
- `public IRelayCommand DistributeHorizontallyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.DistributeHorizontally`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.DistributeHorizontally.
- `public IRelayCommand DistributeVerticallyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.DistributeVertically`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.DistributeVertically.
- `public IAsyncRelayCommand DocumentSettingsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.DocumentSettingsAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.DocumentSettingsAsync.
- `public IRelayCommand DuplicateCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Duplicate`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Duplicate.
- `public IAsyncRelayCommand ExcludeShapesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExcludeShapes`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExcludeShapes.
- `public IAsyncRelayCommand ExpandGeneratorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExpandGenerator`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExpandGenerator.
- `public IAsyncRelayCommand ExpandLiveShapeCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExpandLiveShape`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExpandLiveShape.
- `public IAsyncRelayCommand ExpandMirrorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExpandMirror`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExpandMirror.
- `public IAsyncRelayCommand ExportCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExportAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExportAsync.
- `public IAsyncRelayCommand ExportPaletteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExportPaletteAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ExportPaletteAsync.
- `public IRelayCommand FlipHorizontalCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.FlipHorizontal`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.FlipHorizontal.
- `public IRelayCommand FlipVerticalCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.FlipVertical`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.FlipVertical.
- `internal GeneratorEditor Generators { get; }` - _(no documentation)_
- `public IRelayCommand GroupCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Group`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Group.
- `public IRelayCommand HideCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Hide`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Hide.
- `public IAsyncRelayCommand ImportImageCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ImportImageAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ImportImageAsync.
- `public IAsyncRelayCommand ImportPaletteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ImportPaletteAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ImportPaletteAsync.
- `public IAsyncRelayCommand IntersectShapesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.IntersectShapes`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.IntersectShapes.
- `public IAsyncRelayCommand<string> LoadPaletteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.LoadPaletteAsync(System.String)`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.LoadPaletteAsync.
- `public IRelayCommand LockCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Lock`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Lock.
- `public IAsyncRelayCommand MakeCenteredMirrorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeCenteredMirror`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeCenteredMirror.
- `public IAsyncRelayCommand MakeClipGroupCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeClipGroup`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeClipGroup.
- `public IAsyncRelayCommand MakeClippingMaskCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeClippingMask`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeClippingMask.
- `public IAsyncRelayCommand MakeGeneratorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeGenerator`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeGenerator.
- `public IAsyncRelayCommand MakeLiveDifferenceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveDifference`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveDifference.
- `public IAsyncRelayCommand MakeLiveExclusionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveExclusion`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveExclusion.
- `public IAsyncRelayCommand MakeLiveIntersectionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveIntersection`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveIntersection.
- `public IAsyncRelayCommand MakeLiveUnionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveUnion`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeLiveUnion.
- `public IAsyncRelayCommand MakeMirrorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeMirror`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeMirror.
- `public IAsyncRelayCommand MakeOpacityMaskCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeOpacityMask`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MakeOpacityMask.
- `public IRelayCommand MergeNodesAtFirstCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MergeNodesAtFirst`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MergeNodesAtFirst.
- `public IRelayCommand MergeNodesAtLastCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MergeNodesAtLast`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MergeNodesAtLast.
- `public IRelayCommand MergeNodesInMiddleCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.MergeNodesInMiddle`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.MergeNodesInMiddle.
- `public IAsyncRelayCommand NewCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.NewAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.NewAsync.
- `public IAsyncRelayCommand OpenCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.OpenAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.OpenAsync.
- `public IAsyncRelayCommand OpenSettingsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.OpenSettingsAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.OpenSettingsAsync.
- `public IRelayCommand PasteAppearanceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.PasteAppearance`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.PasteAppearance.
- `public IAsyncRelayCommand PasteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.PasteAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.PasteAsync.
- `public IAsyncRelayCommand PasteInPlaceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.PasteInPlaceAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.PasteInPlaceAsync.
- `public IRelayCommand RedoCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Redo`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Redo.
- `public IAsyncRelayCommand ReleaseGeneratorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseGenerator`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseGenerator.
- `public IAsyncRelayCommand ReleaseLiveShapeCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseLiveShape`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseLiveShape.
- `public IAsyncRelayCommand ReleaseMaskCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseMask`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseMask.
- `public IAsyncRelayCommand ReleaseMirrorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseMirror`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReleaseMirror.
- `public IAsyncRelayCommand RemoveFromGeneratorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromGenerator`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromGenerator.
- `public IAsyncRelayCommand RemoveFromLiveShapeCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromLiveShape`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromLiveShape.
- `public IAsyncRelayCommand RemoveFromMaskCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromMask`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromMask.
- `public IAsyncRelayCommand RemoveFromMirrorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromMirror`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.RemoveFromMirror.
- `public IRelayCommand ReversePathDirectionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReversePathDirection`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ReversePathDirection.
- `public IRelayCommand RotateClockwiseCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.RotateClockwise`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.RotateClockwise.
- `public IRelayCommand RotateCounterclockwiseCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.RotateCounterclockwise`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.RotateCounterclockwise.
- `public IAsyncRelayCommand SaveAsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SaveAsAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SaveAsAsync.
- `public IAsyncRelayCommand SaveCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SaveAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SaveAsync.
- `public IAsyncRelayCommand SavePaletteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SavePaletteAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SavePaletteAsync.
- `public IRelayCommand SelectAllCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SelectAll`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SelectAll.
- `public IRelayCommand SendBackwardCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SendBackward`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SendBackward.
- `public IRelayCommand SendToBackCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SendToBack`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SendToBack.
- `public IRelayCommand ShowAllCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ShowAll`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ShowAll.
- `public IAsyncRelayCommand ShuffleGeneratorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.ShuffleGenerator`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.ShuffleGenerator.
- `public IAsyncRelayCommand SimplifyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Simplify`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Simplify.
- `public IAsyncRelayCommand StrokeToPathCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.StrokeToPath`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.StrokeToPath.
- `public IAsyncRelayCommand SwapMirrorFirstCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SwapMirrorFirst`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SwapMirrorFirst.
- `public IAsyncRelayCommand SwapMirrorSecondCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.SwapMirrorSecond`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.SwapMirrorSecond.
- `public IRelayCommand UndoCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Undo`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Undo.
- `public IRelayCommand UngroupCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.Ungroup`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.Ungroup.
- `public IAsyncRelayCommand UnionShapesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.UnionShapes`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.UnionShapes.
- `public IRelayCommand UnlockAllCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.EditorShellViewModel.UnlockAll`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.EditorShellViewModel.UnlockAll.
- `public ImageImport Images { get; }` - Puts pictures into the drawing. Paste, drop and the platform hooks use it too.
- `protected bool OffersAutosave { get; }` - Whether the settings have the autosave switch.
- `public Task<bool> ImportImagesAsync(IReadOnlyList<string> paths, (double X, double Y)? center = null)` - Imports the files of these paths. Each path is released when it was read.
- `public Task TryStartAsync()` - Runs the start of the layout, once, when it is shown. A failure is reported to the user and does not escape, because the view calls this from an async void handler. Later calls do nothing.
- `public Task RefreshClipboardAsync()` - Looks at the system clipboard again. The layout calls it when the app comes to the front.
- `internal AutosavePreferences Autosave { get; }` - The autosave switch.
- `public Task AutosaveTickAsync()` - Looks for changes to protect. The view calls this about once a second; no failure escapes.
- `public GeneratorBarPreferences BarPreferences { get; }` - Whether the floating bar of a generator is shown.
- `public StartRequest StartRequest { get; init; }` - What the app was started with. Set before the start runs.
- `private protected EditorShellViewModel(ILocalizer localizer, FileServices services, bool showRulersByDefault = true, HandleLayout handleLayout = Desktop)` - _(no documentation)_
- `protected Task StartAsync()` - Offers waiting recovery copies, then tells of a crash, then opens the drawings the app was started with, and, unless this window has a drawing by then, shows the new document dialog. A dialog that is closed without a choice leaves the blank start document.
- `public void FlushAutosave()` - Writes the recovery copy before returning, for when the system may end the app. No failure escapes.
- `public void ReleaseAutosave()` - Lets go of the recovery copy and keeps it, when this shell is replaced by another one in the same process.
- `public Task<bool> TryConfirmCloseAsync()` - Like PressToShape.App.ViewModels.Editor.EditorShellViewModel.ConfirmCloseAsync, but a failure does not escape: it is reported to the user and closing is not allowed. The view calls this from an async void handler, where an exception would end the app.
- `protected Task<bool> GuardAsync(Func<Task<bool>> flow)` - Runs a flow that may close or leave the app. If it fails, the user gets an error message and the answer is "stay".
- `protected Task ReportFailureAsync()` - _(no documentation)_
- `public EditorState State { get; }` - _(no documentation)_
- `internal ITextMeasurer TextMeasurer { get; }` - Measures texts. The canvas and the SVG export use it, so they all lay a text out the same way.
- `internal ITextOutliner TextOutliner { get; }` - Gives the glyph contours of texts for "Convert Text to Path".
- `public ToolboxViewModel Toolbox { get; }` - _(no documentation)_
- `public SelectionEditor Editor { get; }` - The selection edits (copy, paste, nudge, property changes). One instance, shared by the canvas, the inspector and the menus.
- `public ObjectEditor Objects { get; }` - The edits of the structure: group, arrange, lock, hide, rename. One instance, shared by the menus and the object list.
- `public PathEditor PathEditing { get; }` - The path operations (boolean operations, Combine, Break Apart) on the selection. One instance, shared by the menus.
- `public SimplifySession Simplification { get; }` - _(no documentation)_
- `public LayerEditor LayerEditing { get; }` - The editor for the layers. The Layers panel and the Layer menu share it.
- `public PathMenuCommands PathCommands { get; }` - The commands of the boolean, Combine and Break Apart items of the Path menu.
- `public LiveShapeMenuCommands LiveShapeCommands { get; }` - The commands on live shapes, for the Path menu.
- `internal LiveShapeEditor LiveShapes { get; }` - _(no documentation)_
- `public LayerMenuCommands LayerCommands { get; }` - The commands of the Layer menu.
- `public CanvasAreaViewModel Canvas { get; }` - _(no documentation)_
- `public InspectorViewModel Inspector { get; }` - _(no documentation)_
- `public string DocumentName { get; }` - The file name of the document, or the translated word for "Untitled" while it has none.
- `public bool IsDirty { get; }` - Whether the document has changes that were not saved.
- `public string WindowTitle { get; }` - The window title: an asterisk while there are unsaved changes, the file name (or "Untitled") and the product name.
- `protected RecentFiles Recent { get; }` - The recently used files, for layouts that list them.
- `protected FileMenuCommands FileCommands { get; }` - The commands behind the file items of a menu.
- `protected EditMenuCommands EditCommands { get; }` - The commands behind the edit items of a menu.
- `public ObjectMenuCommands ObjectCommands { get; }` - The commands behind the group, arrange, lock and hide items of a menu.
- `public Task<bool> ConfirmCloseAsync()` - Asks about unsaved changes before the window closes. Returns whether closing may go on.
- `public void FitToWindow()` - Zooms so the artboard fits the canvas area. Does nothing until the canvas has a size.
- `protected Task CreateDocumentAsync()` - What the New command does. A layout that keeps the drawings itself overrides it.
- `private protected DocumentFileService FileService { get; }` - The file actions, for a layout that has its own flows around them.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.FileServices`
- Inherited by `PressToShape.App.Tests.EditorShellTransformCommandsTests.BareShell`
- Inherited by `PressToShape.App.Tests.EditorShellViewModelRingTests.BareShell`
- Inherited by `PressToShape.App.Tests.EditorShellViewModelTests.BareShell`
- Inherited by `PressToShape.App.Tests.OpenSettingsCommandTests.BareShell`
- Inherited by `PressToShape.App.Tests.RingMenuControlTests.BareShell`
- Inherited by `PressToShape.App.Tests.TestShell`
- Inherited by `PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`

## ExportViewModel (class)

`internal partial sealed class ExportViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/ExportViewModel.cs:31-363`

The export dialog: the format, its options and a preview. The size in pixels keeps the proportions of the artboard, with no side larger than PressToShape.App.ViewModels.Editor.ExportViewModel.MaxSide, and is remembered as a multiple of the artboard's size.

**Members**

- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ExportViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ExportViewModel.Cancel.
- `public IRelayCommand ExportCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ExportViewModel.Export`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ExportViewModel.Export.
- `public IRelayCommand<string?> UseFactorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ExportViewModel.UseFactor(System.String)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.ExportViewModel.UseFactor.
- `public int MaxSide` - The largest width or height of a picture in pixels.
- `public int DefaultQuality` - The quality of JPEG and WebP unless another one was chosen.
- `public TimeSpan PreviewDelay` - How long the options have to rest before the preview is made.
- `public ExportViewModel(ILocalizer localizer, ISettingsStore settings, IDocumentExporter exporter, Document document, Func<TimeSpan, CancellationToken, Task>? delay = null)` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised once, when the dialog should close.
- `public bool IsConfirmed { get; private set; }` - Whether the user chose Export.
- `public IReadOnlyList<string> Formats { get; }` - The names of the formats, in the order of PressToShape.App.Services.ExportFormat.
- `public int FormatIndex { get; set; }` - _(no documentation)_
- `public string WidthText { get; set; }` - _(no documentation)_
- `public string HeightText { get; set; }` - _(no documentation)_
- `public bool Transparent { get; set; }` - _(no documentation)_
- `public bool IncludeSketches { get; set; }` - _(no documentation)_
- `public bool ShowsIncludeSketches { get; }` - _(no documentation)_
- `public double Quality { get; set; }` - _(no documentation)_
- `public PreviewState State { get; private set; }` - _(no documentation)_
- `public Bitmap? Picture { get; private set; }` - _(no documentation)_
- `public ExportFormat Format { get; }` - _(no documentation)_
- `public bool ShowsSize { get; }` - _(no documentation)_
- `public bool ShowsTransparent { get; }` - _(no documentation)_
- `public bool ShowsQuality { get; }` - _(no documentation)_
- `public string QualityText { get; }` - _(no documentation)_
- `public bool IsUpdating { get; }` - _(no documentation)_
- `public string StatusText { get; }` - The size of the file, or why there is none yet.
- `public int Width { get; }` - The width of the picture in pixels.
- `public int Height { get; }` - The height of the picture in pixels.
- `public ExportOptions Options { get; }` - What Export would write.
- `internal Task Preview { get; private set; }` - The preview that is being made, for tests.
- `public void Start()` - Makes the first preview; from then on every change of an option makes a new one.
- `public void Stop()` - Stops the preview. Called when the dialog is gone.
- `public void Normalize()` - Shows the sizes that will be used, for example after a value above the limit was typed and the box is left.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IDocumentExporter`
- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Depends on (constructor) `PressToShape.Core.Documents.Document`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## FileMenuCommands (record)

`internal sealed record FileMenuCommands : IEquatable<FileMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/FileMenuCommands.cs:7-15`

What the File menu items do. OpenRecent creates the command for one entry of the recent list.

**Members**

- `public FileMenuCommands(ICommand New, ICommand Open, ICommand Save, ICommand SaveAs, ICommand Export, ICommand DocumentSettings, Func<string, ICommand> OpenRecent, ICommand ImportImage)` - What the File menu items do. OpenRecent creates the command for one entry of the recent list.
- `public ICommand New { get; init; }` - _(no documentation)_
- `public ICommand Open { get; init; }` - _(no documentation)_
- `public ICommand Save { get; init; }` - _(no documentation)_
- `public ICommand SaveAs { get; init; }` - _(no documentation)_
- `public ICommand Export { get; init; }` - _(no documentation)_
- `public ICommand DocumentSettings { get; init; }` - _(no documentation)_
- `public Func<string, ICommand> OpenRecent { get; init; }` - _(no documentation)_
- `public ICommand ImportImage { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Desktop.ToolbarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## FontFamilyItem (record)

`internal sealed record FontFamilyItem : IEquatable<FontFamilyItem>`

Source: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Text.cs:20-20`

A font family in the list of the Properties tab.

**Members**

- `public FontFamilyItem(string Name, bool IsInstalled, string Display)` - A font family in the list of the Properties tab.
- `public string Display { get; init; }` - The text of the list entry.
- `public bool IsInstalled { get; init; }` - Whether the font is on this system. A font of the document that is not is listed too, so it stays visible.
- `public string Name { get; init; }` - The family name as it is saved in the document.

## GeneralSettingsPageViewModel (class)

`internal sealed class GeneralSettingsPageViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/GeneralSettingsPageViewModel.cs:4-7`

The page of the settings window for the General category. It only gives its view the values of the PressToShape.App.ViewModels.Editor.SettingsViewModel.

**Members**

- `public GeneralSettingsPageViewModel(SettingsViewModel settings)` - The page of the settings window for the General category. It only gives its view the values of the PressToShape.App.ViewModels.Editor.SettingsViewModel.
- `public SettingsViewModel Settings { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## GeneratorBarActionViewModel (class)

`internal sealed class GeneratorBarActionViewModel : GeneratorBarItemViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorBarItemViewModel.cs:35-36`

A button that does something.

**Members**

- `public GeneratorBarActionViewModel(string name, MaterialIconKind icon, bool startsGroup, Action run)` - A button that does something.

**Relationships**

- Inherits `PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel`

## GeneratorBarChoiceViewModel (class)

`internal partial sealed class GeneratorBarChoiceViewModel : GeneratorBarItemViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorBarItemViewModel.cs:39-50`

A button that shows whether what it stands for is on.

**Members**

- `public GeneratorBarChoiceViewModel(string name, MaterialIconKind icon, bool startsGroup, Action run)` - A button that shows whether what it stands for is on.
- `public bool IsActive { get; set; }` - _(no documentation)_
- `public void Show(bool active)` - Sets the state and tells the view again, because a click flips the button by itself.

**Relationships**

- Inherits `PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel`

## GeneratorBarItemViewModel (class)

`internal abstract partial class GeneratorBarItemViewModel : ObservableObject`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorBarItemViewModel.cs:9-32`

One button of the floating bar of a generator.

**Members**

- `protected GeneratorBarItemViewModel(string name, MaterialIconKind icon, bool startsGroup, Action run)` - _(no documentation)_
- `public string NameId { get; }` - The English name, translated into PressToShape.App.ViewModels.Editor.GeneratorBarItemViewModel.Name.
- `public string Name { get; set; }` - _(no documentation)_
- `public bool IsEnabled { get; set; }` - _(no documentation)_
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public bool StartsGroup { get; }` - Whether a separator goes before the button.
- `public IRelayCommand Command { get; }` - _(no documentation)_

**Relationships**

- Inherited by `PressToShape.App.ViewModels.Editor.GeneratorBarActionViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.GeneratorBarChoiceViewModel`

## GeneratorBarViewModel (class)

`internal partial sealed class GeneratorBarViewModel : ObservableObject`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorBarViewModel.cs:18-147`

The floating bar next to the selected generator: layout, looks, colors and shuffle. Every click is one history step. It is hidden while something is dragged, while a copy is edited and when switched off.

**Members**

- `public GeneratorBarViewModel(EditorState state, GeneratorEditor editor, GeneratorBarPreferences preferences, CanvasAreaViewModel canvas, ILocalizer? localizer)` - _(no documentation)_
- `public IReadOnlyList<GeneratorBarItemViewModel> Items { get; }` - _(no documentation)_
- `public bool IsVisible { get; private set; }` - _(no documentation)_
- `public double X { get; private set; }` - _(no documentation)_
- `public double Y { get; private set; }` - _(no documentation)_
- `public void SetSize(double width, double height)` - The view reports its size, which the place depends on.
- `public void Refresh()` - Puts the bar where the generator is now with its buttons up to date, or hides it.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorBarPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorEditor`

## GeneratorColorViewModel (record)

`internal sealed record GeneratorColorViewModel : IEquatable<GeneratorColorViewModel>`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs:172-172`

One color of the list of a generator.

**Members**

- `public GeneratorColorViewModel(ColorFieldViewModel Color, IRelayCommand Remove, IRelayCommand MoveUp, IRelayCommand MoveDown)` - One color of the list of a generator.
- `public ColorFieldViewModel Color { get; init; }` - _(no documentation)_
- `public IRelayCommand MoveDown { get; init; }` - _(no documentation)_
- `public IRelayCommand MoveUp { get; init; }` - _(no documentation)_
- `public IRelayCommand Remove { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ColorFieldViewModel`

## GeneratorColorsViewModel (class)

`internal partial sealed class GeneratorColorsViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorColorsViewModel.cs:16-169`

The color list of the selected generator, with what it replaces and how a copy gets its color.

**Members**

- `public IRelayCommand AddCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel.Add`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel.Add.
- `public IRelayCommand CopyPaletteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel.CopyPalette`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel.CopyPalette.
- `public GeneratorColorsViewModel(EditorState state, GeneratorEditor editor, ILocalizer localizer)` - _(no documentation)_
- `public ObservableCollection<GeneratorColorViewModel> Items { get; }` - The colors in order. An entry stays the same object while the list has as many colors, so an open picker stays open.
- `public bool IsEmpty { get; }` - _(no documentation)_
- `public IReadOnlyList<ChoiceItem> Targets { get; }` - _(no documentation)_
- `public IReadOnlyList<ChoiceItem> Modes { get; }` - _(no documentation)_
- `public ChoiceItem? Target { get; set; }` - _(no documentation)_
- `public ChoiceItem? Mode { get; set; }` - _(no documentation)_
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorEditor`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.Tests.GeneratorColorsViewModelTests.Fixture`

## GeneratorMenuCommands (record)

`internal sealed record GeneratorMenuCommands : IEquatable<GeneratorMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorMenuCommands.cs:7-23`

What the items of the Generator menu do. A command is disabled while it cannot run.

**Members**

- `public GeneratorMenuCommands(ICommand Make, ICommand Add, ICommand Remove, ICommand Shuffle, ICommand Expand, ICommand Release)` - What the items of the Generator menu do. A command is disabled while it cannot run.
- `public ICommand Make { get; init; }` - _(no documentation)_
- `public ICommand Add { get; init; }` - _(no documentation)_
- `public ICommand Remove { get; init; }` - _(no documentation)_
- `public ICommand Shuffle { get; init; }` - _(no documentation)_
- `public ICommand Expand { get; init; }` - _(no documentation)_
- `public ICommand Release { get; init; }` - _(no documentation)_
- `public GeneratorMenuCommands Disabled { get; }` - Commands that can never run, for a menu that has no real ones.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## GeneratorPanelViewModel (class)

`internal partial sealed class GeneratorPanelViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorPanelViewModel.cs:18-302`

The settings of the one selected generator in the Properties tab: layout, variation, colors, the advanced settings and shuffle. Every change of a value is one history step.

**Members**

- `public IAsyncRelayCommand ShuffleCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel.Shuffle`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel.Shuffle.
- `public GeneratorPanelViewModel(EditorState state, GeneratorEditor editor, ILocalizer localizer)` - _(no documentation)_
- `public NumberFieldViewModel Columns { get; }` - _(no documentation)_
- `public NumberFieldViewModel Rows { get; }` - _(no documentation)_
- `public NumberFieldViewModel SpacingX { get; }` - _(no documentation)_
- `public NumberFieldViewModel SpacingY { get; }` - _(no documentation)_
- `public NumberFieldViewModel CircleCount { get; }` - _(no documentation)_
- `public NumberFieldViewModel StartRadius { get; }` - _(no documentation)_
- `public NumberFieldViewModel EndRadius { get; }` - _(no documentation)_
- `public NumberFieldViewModel StartAngle { get; }` - _(no documentation)_
- `public NumberFieldViewModel SweepAngle { get; }` - _(no documentation)_
- `public NumberFieldViewModel ScatterCount { get; }` - _(no documentation)_
- `public NumberFieldViewModel AreaWidth { get; }` - _(no documentation)_
- `public NumberFieldViewModel AreaHeight { get; }` - _(no documentation)_
- `public NumberFieldViewModel PositionJitter { get; }` - _(no documentation)_
- `public NumberFieldViewModel FlipShare { get; }` - _(no documentation)_
- `public IReadOnlyList<GeneratorVariationViewModel> Variations { get; }` - The properties that differ between the copies.
- `public GeneratorColorsViewModel Colors { get; }` - _(no documentation)_
- `public bool IsLayoutExpanded { get; set; }` - _(no documentation)_
- `public bool IsVariationExpanded { get; set; }` - _(no documentation)_
- `public bool IsColorsExpanded { get; set; }` - _(no documentation)_
- `public bool IsAdvancedExpanded { get; set; }` - _(no documentation)_
- `public bool IsShown { get; }` - Whether one generator that can be edited is selected.
- `public bool IsGrid { get; }` - _(no documentation)_
- `public bool IsCircle { get; }` - _(no documentation)_
- `public bool IsScatter { get; }` - _(no documentation)_
- `public bool ShowJitter { get; }` - Whether position jitter applies: not to the scatter layout, which is random already.
- `public bool IsLimited { get; }` - Whether the copies were limited, so the user is told.
- `public IReadOnlyList<ChoiceItem> Layouts { get; }` - _(no documentation)_
- `public IReadOnlyList<ChoiceItem> Areas { get; }` - _(no documentation)_
- `public IReadOnlyList<ChoiceItem> SourcePicks { get; }` - _(no documentation)_
- `public IReadOnlyList<ChoiceItem> Progressions { get; }` - _(no documentation)_
- `public ChoiceItem? Layout { get; set; }` - _(no documentation)_
- `public ChoiceItem? Area { get; set; }` - _(no documentation)_
- `public ChoiceItem? SourcePick { get; set; }` - _(no documentation)_
- `public ChoiceItem? ProgressBy { get; set; }` - _(no documentation)_
- `public bool TurnToCenter { get; set; }` - _(no documentation)_
- `public void CommitPendingEdits()` - Applies every number field that the user is still typing in.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorEditor`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.Tests.GeneratorPanelViewModelTests.Fixture`

## GeneratorVariationViewModel (class)

`internal sealed class GeneratorVariationViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/GeneratorVariationViewModel.cs:8-59`

The start value, end value and randomness of one property of a generator.

**Members**

- `public GeneratorVariationViewModel(ILocalizer localizer, string name, string unit, Func<GeneratorSettings, Variation> read, NumberFieldViewModel start, NumberFieldViewModel end, NumberFieldViewModel random)` - _(no documentation)_
- `public string Title { get; }` - The translated name of the property.
- `public string Unit { get; }` - _(no documentation)_
- `public NumberFieldViewModel Start { get; }` - _(no documentation)_
- `public NumberFieldViewModel End { get; }` - _(no documentation)_
- `public NumberFieldViewModel Random { get; }` - _(no documentation)_
- `public string StartName { get; }` - _(no documentation)_
- `public string EndName { get; }` - _(no documentation)_
- `public string RandomName { get; }` - _(no documentation)_
- `public void Show(GeneratorSettings? settings)` - _(no documentation)_
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.NumberFieldViewModel`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## GradientViewModel (class)

`internal partial sealed class GradientViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs:31-397`

The gradient controls of the Properties tab: the type of the fill and of the stroke, and the stops and the angle of the gradient of one of them. Every change goes to all selected shapes, each in its own box, or to the defaults for new shapes without a selection.

**Members**

- `public IRelayCommand DeleteStopCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.GradientViewModel.DeleteStop`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.GradientViewModel.DeleteStop.
- `public GradientViewModel(EditorState state, ILocalizer localizer)` - _(no documentation)_
- `public int FillTypeIndex { get; set; }` - _(no documentation)_
- `public int StrokeTypeIndex { get; set; }` - _(no documentation)_
- `public bool HasStops { get; private set; }` - _(no documentation)_
- `public ImmutableArray<GradientStop> Stops { get; private set; }` - _(no documentation)_
- `public int SelectedStop { get; set; }` - The index of the selected stop.
- `public bool IsLinear { get; private set; }` - _(no documentation)_
- `public bool IsFillTarget { get; set; }` - _(no documentation)_
- `public bool IsStrokeTarget { get; set; }` - _(no documentation)_
- `public ColorFieldViewModel StopColor { get; }` - The color of the selected stop.
- `public NumberFieldViewModel Position { get; }` - The position of the selected stop in percent.
- `public NumberFieldViewModel Angle { get; }` - The angle of a linear gradient in degrees, 0 to the right and clockwise, in the frame of the shape.
- `public void StartStopPick()` - Starts a pick from the canvas for the color of the selected stop.
- `public void SetType(PaintSlot slot, PaintType type)` - Gives the fill or the stroke the type, as one step.
- `public void AddStop(double position)` - Adds a stop with the color the gradient has there, and selects it.
- `public void DeleteStop()` - Removes the selected stop. Two stops always stay.
- `public void MoveStop(int index, double position, bool preview = false)` - Moves a stop to the position and selects it. With preview the change is shown only, until PressToShape.App.ViewModels.Editor.GradientViewModel.Commit.
- `public void Commit()` - Records what was previewed as one step, if something changed.
- `public bool CanAddStop()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## HelpMenuCommands (record)

`internal sealed record HelpMenuCommands : IEquatable<HelpMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/HelpMenuCommands.cs:6-6`

What the Help menu items do. A layout without them leaves the items disabled.

**Members**

- `public HelpMenuCommands(ICommand UserManual, ICommand Shortcuts, ICommand About)` - What the Help menu items do. A layout without them leaves the items disabled.
- `public ICommand About { get; init; }` - _(no documentation)_
- `public ICommand Shortcuts { get; init; }` - _(no documentation)_
- `public ICommand UserManual { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`

## HistoryItemViewModel (class)

`internal partial sealed class HistoryItemViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/HistoryItemViewModel.cs:11-37`

One row of the History tab: the start state (PressToShape.App.ViewModels.Editor.HistoryItemViewModel.Type is null) or a step. The name is translated when it is read, so it follows a language switch.

**Members**

- `public HistoryItemViewModel(ILocalizer localizer, int index, HistoryStepType? type, string messageId)` - _(no documentation)_
- `public int Index { get; }` - The position in the history: 0 is the start state, k is the state after the k-th step.
- `public HistoryStepType? Type { get; }` - The step type, or null for the start row.
- `public string Name { get; }` - The translated name of the row.
- `public bool IsCurrent { get; set; }` - _(no documentation)_
- `public bool IsRedoable { get; set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## HistoryViewModel (class)

`internal sealed class HistoryViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/HistoryViewModel.cs:14-112`

State of the History tab: the start state and one row per step, oldest first. The selected row is the current state, and selecting another row jumps there. The list is rebuilt only when the sequence of steps changed, otherwise the rows are updated in place, so undo and redo do not disturb the list under the user's click.

**Members**

- `public HistoryViewModel(EditorState state, ILocalizer localizer)` - _(no documentation)_
- `public ObservableCollection<HistoryItemViewModel> Items { get; }` - The rows, oldest first. The first row is the start state.
- `public HistoryItemViewModel? SelectedItem { get; set; }` - The row of the current state. Setting another row jumps to its state, which may be refused (while a drag is in progress), and the selection then goes back to the current row. null is ignored: one row is always current.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## ICanvasPressGuard (interface)

`internal interface ICanvasPressGuard`

Source: `src/PressToShape.App/ViewModels/Editor/ICanvasPressGuard.cs:9-16`

Something that may use up a press on the canvas, so that the active tool does nothing with it, for example a panel that floats over the canvas and closes instead.

**Members**

- `public bool Claims(Tool tool)` - Whether a press with this tool is used up now.
- `public void Dismiss()` - Acts on a press that was claimed. Called once for each.

**Relationships**

- Implemented by `PressToShape.App.Tests.CanvasAreaViewModelPenOnlyTests.FakeGuard`
- Implemented by `PressToShape.App.Tests.CanvasAreaViewModelPressGuardTests.FakeGuard`
- Implemented by `PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`

## InspectorViewModel (class)

`internal partial sealed class InspectorViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/InspectorViewModel.cs:11-62`

State of the inspector: the selected tab and the view models of its tabs.

**Members**

- `public InspectorViewModel(EditorState state, ILocalizer localizer, SelectionEditor? editor = null, ObjectEditor? objects = null, LayerEditor? layers = null, PathMenuCommands? paths = null, ITextMeasurer? textMeasurer = null, IFontCatalog? fonts = null, LiveShapeEditor? liveShapes = null, ObjectMenuCommands? objectCommands = null, GeneratorEditor? generators = null, MirrorEditor? mirrors = null, MaskEditor? masks = null, MaskMenuCommands? maskCommands = null, PaletteMenuCommands? paletteCommands = null)` - _(no documentation)_
- `public PropertiesViewModel Properties { get; }` - _(no documentation)_
- `public LayersViewModel Layers { get; }` - _(no documentation)_
- `public HistoryViewModel History { get; }` - _(no documentation)_
- `public InspectorTab SelectedTab { get; set; }` - _(no documentation)_
- `public int SelectedTabIndex { get; set; }` - The selected tab as an index, for binding to the tab strip of the desktop inspector, which starts at Layers: Properties has its own panel there. Out-of-range values are ignored.
- `public void ShowTab(InspectorTab tab)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IFontCatalog`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MaskMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ObjectMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PaletteMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PathMenuCommands`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorEditor`
- Depends on (constructor) `PressToShape.App.Workspace.LayerEditor`
- Depends on (constructor) `PressToShape.App.Workspace.LiveShapeEditor`
- Depends on (constructor) `PressToShape.App.Workspace.MaskEditor`
- Depends on (constructor) `PressToShape.App.Workspace.MirrorEditor`
- Depends on (constructor) `PressToShape.App.Workspace.ObjectEditor`
- Depends on (constructor) `PressToShape.App.Workspace.SelectionEditor`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`

## LayerMenuCommands (class)

`internal sealed class LayerMenuCommands`

Source: `src/PressToShape.App/ViewModels/Editor/LayerMenuCommands.cs:12-82`

What the items of the Layer menu do. Each command runs a PressToShape.App.Workspace.LayerEditor command and is disabled while that would change nothing. Call PressToShape.App.ViewModels.Editor.LayerMenuCommands.NotifyCanExecuteChanged when the document, the active layer or the selection changed.

**Members**

- `public LayerMenuCommands(LayerEditor layers)` - _(no documentation)_
- `public ICommand Add { get; }` - Adds an empty layer above the active layer.
- `public ICommand AddSketch { get; }` - Adds an empty sketch layer below all layers.
- `public ICommand Duplicate { get; }` - Copies the active layer.
- `public ICommand Delete { get; }` - Deletes the active layer. Disabled for the last layer.
- `public ICommand MergeDown { get; }` - Merges the active layer into the one below.
- `public ICommand MergeVisible { get; }` - Merges the neighboring visible layers.
- `public ICommand MoveUp { get; }` - Moves the active layer up.
- `public ICommand MoveDown { get; }` - Moves the active layer down.
- `public ICommand MoveSelectionUp { get; }` - Moves the selected objects to the layer above.
- `public ICommand MoveSelectionDown { get; }` - Moves the selected objects to the layer below.
- `public void NotifyCanExecuteChanged()` - Asks every command to check again whether it can run.

**Relationships**

- Depends on (constructor) `PressToShape.App.Workspace.LayerEditor`
- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## LayersViewModel (class)

`internal partial sealed class LayersViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/LayersViewModel.cs:26-636`

State of the Layers tab: the layers of the document as header rows, and below each layer its shapes and groups as a tree, topmost first. PressToShape.App.ViewModels.Editor.LayersViewModel.Rows is the flat list that the view shows: the rows whose groups and layer are expanded. The list follows the document. When only names, flags or the selection changed, the existing rows are updated, so the list is not rebuilt under the user's click, and which groups are open survives undo and redo as far as the groups still exist.

**Members**

- `public IRelayCommand AddLayerCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.AddLayer`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.AddLayer.
- `public IRelayCommand AddSketchLayerCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.AddSketchLayer`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.AddSketchLayer.
- `public IRelayCommand AdjustReferenceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.AdjustReference`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.AdjustReference.
- `public IRelayCommand DeleteLayerCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.DeleteLayer`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.DeleteLayer.
- `public IRelayCommand DuplicateLayerCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.DuplicateLayer`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.DuplicateLayer.
- `public IRelayCommand LoadReferenceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.LoadReference`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.LoadReference.
- `public IAsyncRelayCommand MergeLayerDownCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.MergeLayerDownAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.MergeLayerDownAsync.
- `public IAsyncRelayCommand MergeVisibleLayersCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.MergeVisibleLayersAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.MergeVisibleLayersAsync.
- `public IRelayCommand MoveLayerDownCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerDown`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerDown.
- `public IRelayCommand MoveLayerUpCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerUp`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.MoveLayerUp.
- `public IRelayCommand RemoveReferenceCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.LayersViewModel.RemoveReference`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.LayersViewModel.RemoveReference.
- `public LayersViewModel(EditorState state, ObjectEditor objects, ILocalizer localizer, LayerEditor? layers = null)` - _(no documentation)_
- `public ObservableCollection<ObjectRowViewModel> Rows { get; }` - The rows to show, topmost first: a layer, then what is in it, and so on. Rows below a closed group or layer are not in it.
- `public NumberFieldViewModel LayerOpacity { get; }` - The opacity of the active layer in percent.
- `public double LayerOpacitySliderValue { get; private set; }` - _(no documentation)_
- `public bool ShowReference { get; }` - Whether the commands of the reference picture are shown.
- `public bool HasReference { get; }` - _(no documentation)_
- `public NumberFieldViewModel ReferenceOpacity { get; }` - The opacity of the reference picture in percent.
- `public double ReferenceOpacitySliderValue { get; private set; }` - _(no documentation)_
- `public void BeginReferenceDrag()` - _(no documentation)_
- `public void PreviewReferenceOpacity(double percent)` - _(no documentation)_
- `public void EndReferenceDrag()` - _(no documentation)_
- `public void BeginOpacityDrag()` - The opacity slider started to move. The changes until PressToShape.App.ViewModels.Editor.LayersViewModel.EndOpacityDrag are one step.
- `public void PreviewOpacity(double percent)` - Shows the slider's opacity on the canvas. Ignored unless a drag began.
- `public void EndOpacityDrag()` - The slider was let go. Records what was shown.
- `public void Select(ObjectRowViewModel row, bool extend)` - A row was clicked. A layer row makes its layer the active one. A shape or group row selects the object on the canvas: the group around it is entered, so the object can be selected, and the selection becomes this row, or with extend grows by it when it has the same parent as the rest. A row that cannot be selected (locked or hidden) is only marked as the current row.
- `public void SetExpanded(ObjectRowViewModel row, bool expanded)` - Shows or hides the rows below a layer or group.
- `public void SetHidden(ObjectRowViewModel row, bool hidden)` - Hides or shows the object of the row, as one step.
- `public void SetLocked(ObjectRowViewModel row, bool locked)` - Locks or unlocks the object of the row, as one step.
- `public void Rename(ObjectRowViewModel row, string name)` - Gives the object or layer of the row a name, as one step. An empty name removes the name of an object. A layer keeps its old name instead, because a layer always has a name.
- `public bool CanReorder(ObjectRowViewModel dragged, ObjectRowViewModel target)` - Whether the dragged row can be dropped on the target row. A layer can be dropped on another layer. An object can be dropped on an object with the same parent, and on a layer that is neither hidden nor locked, when the object can be selected.
- `public void Reorder(ObjectRowViewModel dragged, ObjectRowViewModel target)` - Drops the dragged row on the target, as one step. A layer goes directly above the target layer. An object goes directly above the target object, or to the top of the target layer: the whole selection moves if the object is part of it, otherwise only the object. Does nothing if that is not possible.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.LayerEditor`
- Depends on (constructor) `PressToShape.App.Workspace.ObjectEditor`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.Tests.LayersViewModelLayerTests.Fixture`
- Injected into `PressToShape.App.Tests.LayersViewModelTests.Fixture`
- Injected into `PressToShape.App.Tests.LiveShapeLayersTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.ObjectRowViewModel`

## LiveShapeMenuCommands (record)

`internal sealed record LiveShapeMenuCommands : IEquatable<LiveShapeMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/LiveShapeMenuCommands.cs:7-28`

What the items of the Live Shape submenu do. A command is disabled while it cannot run.

**Members**

- `public LiveShapeMenuCommands(ICommand MakeUnion, ICommand MakeDifference, ICommand MakeIntersection, ICommand MakeExclusion, ICommand AddUnion, ICommand AddDifference, ICommand AddIntersection, ICommand AddExclusion, ICommand Remove, ICommand Expand, ICommand Release)` - What the items of the Live Shape submenu do. A command is disabled while it cannot run.
- `public ICommand MakeUnion { get; init; }` - _(no documentation)_
- `public ICommand MakeDifference { get; init; }` - _(no documentation)_
- `public ICommand MakeIntersection { get; init; }` - _(no documentation)_
- `public ICommand MakeExclusion { get; init; }` - _(no documentation)_
- `public ICommand AddUnion { get; init; }` - _(no documentation)_
- `public ICommand AddDifference { get; init; }` - _(no documentation)_
- `public ICommand AddIntersection { get; init; }` - _(no documentation)_
- `public ICommand AddExclusion { get; init; }` - _(no documentation)_
- `public ICommand Remove { get; init; }` - _(no documentation)_
- `public ICommand Expand { get; init; }` - _(no documentation)_
- `public ICommand Release { get; init; }` - _(no documentation)_
- `public LiveShapeMenuCommands Disabled { get; }` - Eleven commands that can never run, for a menu that has no real ones (a test, or a caller that does not offer live shapes).

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## MaskMenuCommands (record)

`internal sealed record MaskMenuCommands : IEquatable<MaskMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/MaskMenuCommands.cs:7-23`

What the items of the Mask menu do. A command is disabled while it cannot run.

**Members**

- `public MaskMenuCommands(ICommand MakeClipping, ICommand MakeOpacity, ICommand MakeClipGroup, ICommand Add, ICommand Remove, ICommand Release)` - What the items of the Mask menu do. A command is disabled while it cannot run.
- `public ICommand MakeClipping { get; init; }` - _(no documentation)_
- `public ICommand MakeOpacity { get; init; }` - _(no documentation)_
- `public ICommand MakeClipGroup { get; init; }` - _(no documentation)_
- `public ICommand Add { get; init; }` - _(no documentation)_
- `public ICommand Remove { get; init; }` - _(no documentation)_
- `public ICommand Release { get; init; }` - _(no documentation)_
- `public MaskMenuCommands Disabled { get; }` - Commands that can never run, for a menu that has no real ones.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## MaskPanelViewModel (class)

`internal partial sealed class MaskPanelViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/MaskPanelViewModel.cs:11-89`

The settings of the one selected mask group in the Properties tab. Every change is one history step.

**Members**

- `public MaskPanelViewModel(EditorState state, MaskEditor editor, ILocalizer localizer)` - _(no documentation)_
- `public bool IsExpanded { get; set; }` - _(no documentation)_
- `public bool IsShown { get; }` - Whether one mask group that can be edited is selected. A clip group has no settings.
- `public bool IsMaskGroupSelected { get; }` - Whether a mask group or clip group is selected: it has no paint of its own.
- `public bool IsClipping { get; set; }` - _(no documentation)_
- `public bool IsOpacity { get; set; }` - _(no documentation)_
- `public bool Invert { get; set; }` - _(no documentation)_
- `public bool IsLinked { get; set; }` - _(no documentation)_
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.MaskEditor`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## MirrorMenuCommands (record)

`internal sealed record MirrorMenuCommands : IEquatable<MirrorMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/MirrorMenuCommands.cs:7-25`

What the items of the Mirror menu do. A command is disabled while it cannot run.

**Members**

- `public MirrorMenuCommands(ICommand Make, ICommand MakeCentered, ICommand Add, ICommand Remove, ICommand SwapFirst, ICommand SwapSecond, ICommand Expand, ICommand Release)` - What the items of the Mirror menu do. A command is disabled while it cannot run.
- `public ICommand Make { get; init; }` - _(no documentation)_
- `public ICommand MakeCentered { get; init; }` - _(no documentation)_
- `public ICommand Add { get; init; }` - _(no documentation)_
- `public ICommand Remove { get; init; }` - _(no documentation)_
- `public ICommand SwapFirst { get; init; }` - _(no documentation)_
- `public ICommand SwapSecond { get; init; }` - _(no documentation)_
- `public ICommand Expand { get; init; }` - _(no documentation)_
- `public ICommand Release { get; init; }` - _(no documentation)_
- `public MirrorMenuCommands Disabled { get; }` - Commands that can never run, for a menu that has no real ones.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Desktop.ToolbarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## MirrorPanelViewModel (class)

`internal partial sealed class MirrorPanelViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/MirrorPanelViewModel.cs:12-116`

The settings of the one selected mirror in the Properties tab. Every change is one history step.

**Members**

- `public IRelayCommand SwapFirstCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SwapFirst`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SwapFirst.
- `public IRelayCommand SwapSecondCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SwapSecond`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.MirrorPanelViewModel.SwapSecond.
- `public MirrorPanelViewModel(EditorState state, MirrorEditor editor, ILocalizer localizer)` - _(no documentation)_
- `public NumberFieldViewModel X { get; }` - _(no documentation)_
- `public NumberFieldViewModel Y { get; }` - _(no documentation)_
- `public NumberFieldViewModel Angle { get; }` - The angle of the first axis in degrees: 0 is vertical.
- `public bool IsExpanded { get; set; }` - _(no documentation)_
- `public bool IsShown { get; }` - Whether one mirror that can be edited is selected.
- `public bool HasSecondAxis { get; }` - _(no documentation)_
- `public bool JoinHalves { get; set; }` - _(no documentation)_
- `public bool SecondAxis { get; set; }` - _(no documentation)_
- `public void CommitPendingEdits()` - Applies every number field that the user is still typing in.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.MirrorEditor`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## NewDocumentOutcome (enum)

`internal enum NewDocumentOutcome`

Source: `src/PressToShape.App/ViewModels/Editor/NewDocumentOutcome.cs:4-14`

How the new document dialog ended.

**Members**

- `public Cancelled` - The user closed the dialog without a choice.
- `public Created` - The user chose a size. The size is in PressToShape.App.ViewModels.Editor.NewDocumentViewModel.CreatedWidth and PressToShape.App.ViewModels.Editor.NewDocumentViewModel.CreatedHeight.
- `public Opened` - A file was opened from the dialog. The document is already loaded.

## NewDocumentPresetGroupViewModel (class)

`internal sealed class NewDocumentPresetGroupViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/NewDocumentPresetViewModels.cs:30-44`

A titled group of presets.

**Members**

- `public NewDocumentPresetGroupViewModel(PresetGroup group, ILocalizer localizer)` - _(no documentation)_
- `public string Name { get; }` - _(no documentation)_
- `public IReadOnlyList<NewDocumentPresetViewModel> Presets { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.PresetGroup`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## NewDocumentPresetViewModel (class)

`internal partial sealed class NewDocumentPresetViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/NewDocumentPresetViewModels.cs:10-27`

One preset of the new document dialog: its translated name, its size in px and whether it is the chosen one.

**Members**

- `public NewDocumentPresetViewModel(DocumentPreset preset, ILocalizer localizer)` - _(no documentation)_
- `public DocumentPreset Preset { get; }` - _(no documentation)_
- `public string Name { get; }` - _(no documentation)_
- `public string SizeText { get; }` - The size as plain numbers, for example "794 × 1123". It is not translated.
- `public bool IsSelected { get; set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.DocumentPreset`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## NewDocumentRecentEntry (record)

`internal sealed record NewDocumentRecentEntry : IEquatable<NewDocumentRecentEntry>`

Source: `src/PressToShape.App/ViewModels/Editor/NewDocumentPresetViewModels.cs:47-54`

A recent file in the list of the dialog.

**Members**

- `public NewDocumentRecentEntry(string Name, string Path, string? Folder)` - A recent file in the list of the dialog.
- `public string? Folder { get; init; }` - _(no documentation)_
- `public string Name { get; init; }` - _(no documentation)_
- `public string Path { get; init; }` - _(no documentation)_
- `public NewDocumentRecentEntry From(string path)` - _(no documentation)_

## NewDocumentViewModel (class)

`internal partial sealed class NewDocumentViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/NewDocumentViewModel.cs:16-309`

The content of the new document dialog: the presets, the custom size with its unit and orientation, the recent files and the Open button. The dialog ends with an PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Outcome. Opening a file is done by the callbacks of the creator, because that needs the file service.

**Members**

- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Cancel.
- `public IRelayCommand CreateCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Create`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Create.
- `public IRelayCommand<NewDocumentPresetViewModel?> CreateFromPresetCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.CreateFromPreset(PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.CreateFromPreset.
- `public IAsyncRelayCommand OpenFileCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OpenFileAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OpenFileAsync.
- `public IAsyncRelayCommand<string?> OpenRecentCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OpenRecentAsync(System.String)`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.OpenRecentAsync.
- `public IRelayCommand<NewDocumentPresetViewModel?> SelectPresetCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SelectPreset(PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SelectPreset.
- `public IRelayCommand<bool> SetOrientationCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SetOrientation(System.Boolean)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.NewDocumentViewModel.SetOrientation.
- `public NewDocumentViewModel(ILocalizer localizer, RecentFiles recent, Func<Task<bool>> openFile, Func<string, Task<bool>> openRecent)` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised once, when the dialog should close. PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Outcome says why.
- `public NewDocumentOutcome Outcome { get; private set; }` - How the dialog ended. PressToShape.App.ViewModels.Editor.NewDocumentOutcome.Cancelled until a choice is made.
- `public double CreatedWidth { get; private set; }` - The chosen width in px. Valid when PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Outcome is PressToShape.App.ViewModels.Editor.NewDocumentOutcome.Created.
- `public double CreatedHeight { get; private set; }` - The chosen height in px. Valid when PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Outcome is PressToShape.App.ViewModels.Editor.NewDocumentOutcome.Created.
- `public IReadOnlyList<NewDocumentPresetGroupViewModel> Groups { get; }` - _(no documentation)_
- `public NewDocumentPresetGroupViewModel SelectedGroup { get; set; }` - _(no documentation)_
- `public IReadOnlyList<string> UnitNames { get; }` - The unit names for the unit box. Units are not translated.
- `public IReadOnlyList<NewDocumentRecentEntry> RecentEntries { get; private set; }` - _(no documentation)_
- `public bool OffersFiles { get; init; }` - Whether the dialog also opens files. A layout that opens them elsewhere turns it off.
- `public bool HasRecent { get; }` - _(no documentation)_
- `public bool HasNoRecent { get; }` - _(no documentation)_
- `public NewDocumentPresetViewModel? SelectedPreset { get; private set; }` - The chosen preset, or null for a custom size.
- `public string WidthText { get; set; }` - _(no documentation)_
- `public string HeightText { get; set; }` - _(no documentation)_
- `public int SelectedUnitIndex { get; set; }` - _(no documentation)_
- `public bool IsBusy { get; private set; }` - _(no documentation)_
- `public SizeUnit SelectedUnit { get; }` - _(no documentation)_
- `public bool IsLandscape { get; }` - Whether the width is greater than the height. Neither orientation is marked for equal or invalid values.
- `public bool IsPortrait { get; }` - _(no documentation)_
- `public string? WidthError { get; }` - _(no documentation)_
- `public string? HeightError { get; }` - _(no documentation)_
- `public bool HasWidthError { get; }` - _(no documentation)_
- `public bool HasHeightError { get; }` - _(no documentation)_
- `public bool CanCreate { get; }` - Whether both values are valid sizes.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.RecentFiles`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## NumberFieldViewModel (class)

`internal partial sealed class NumberFieldViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/NumberFieldViewModel.cs:12-111`

A number text box of the Properties tab. The text is typed by the user and applied with PressToShape.App.ViewModels.Editor.NumberFieldViewModel.Commit (Enter or leaving the box). Invalid text is never applied: the previous value comes back. Numbers are shown and parsed with the language's culture; a dot is accepted as the decimal separator in every language.

**Members**

- `public NumberFieldViewModel(ILocalizer localizer, double minimum, double maximum, Action<double> apply)` - _(no documentation)_
- `public double Minimum { get; }` - Smallest accepted value.
- `public double Maximum { get; }` - Largest accepted value.
- `public double? Value { get; }` - The number that is shown, or null while the box is disabled. A slider starts from it.
- `public string Text { get; set; }` - _(no documentation)_
- `public bool IsEnabled { get; private set; }` - _(no documentation)_
- `public bool IsMixed { get; private set; }` - _(no documentation)_
- `public bool IsEditing { get; set; }` - _(no documentation)_
- `public void SetValue(double? value, bool mixed = false)` - Shows a value from the document. A null value disables the box.
- `public void Commit()` - Applies the typed text. Text that is empty, not a finite number, or outside the range is refused and the shown value comes back. A value equal to the shown one (at the shown precision) is not applied.
- `public void Revert()` - Puts the shown value back into the text, discarding what the user typed.
- `public string Format(double value)` - The number as the box shows it: at most 3 decimals, no trailing zeros, in the language's culture.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneratorVariationViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.BarNumberViewModel`

## NumberParsing (class)

`internal static class NumberParsing`

Source: `src/PressToShape.App/ViewModels/Editor/NumberParsing.cs:6-26`

Parses the numbers that the user types into a number box.

**Members**

- `public bool TryParse(string? text, CultureInfo culture, out double value)` - Parses a finite number with the given culture. A dot is accepted as the decimal separator in every culture. Surrounding white space is ignored. Gives false and 0 for empty text, text that is not a number, NaN, infinity and numbers with thousands separators.

## ObjectMenuCommands (record)

`internal sealed record ObjectMenuCommands : IEquatable<ObjectMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/ObjectMenuCommands.cs:10-45`

What the Group, Arrange, Lock, Hide, Transform and Align items of the Object menu do. A command is disabled while it would change nothing, and while a drag, a text edit or a background computation is in progress (the transform and align commands).

**Members**

- `public ObjectMenuCommands(ICommand Group, ICommand Ungroup, ICommand BringToFront, ICommand BringForward, ICommand SendBackward, ICommand SendToBack, ICommand Lock, ICommand UnlockAll, ICommand Hide, ICommand ShowAll, ICommand RotateClockwise, ICommand RotateCounterclockwise, ICommand FlipHorizontal, ICommand FlipVertical, ICommand AlignLeft, ICommand AlignCenter, ICommand AlignRight, ICommand AlignTop, ICommand AlignMiddle, ICommand AlignBottom, ICommand DistributeHorizontally, ICommand DistributeVertically, ICommand CropImage)` - What the Group, Arrange, Lock, Hide, Transform and Align items of the Object menu do. A command is disabled while it would change nothing, and while a drag, a text edit or a background computation is in progress (the transform and align commands).
- `public ICommand Group { get; init; }` - _(no documentation)_
- `public ICommand Ungroup { get; init; }` - _(no documentation)_
- `public ICommand BringToFront { get; init; }` - _(no documentation)_
- `public ICommand BringForward { get; init; }` - _(no documentation)_
- `public ICommand SendBackward { get; init; }` - _(no documentation)_
- `public ICommand SendToBack { get; init; }` - _(no documentation)_
- `public ICommand Lock { get; init; }` - _(no documentation)_
- `public ICommand UnlockAll { get; init; }` - _(no documentation)_
- `public ICommand Hide { get; init; }` - _(no documentation)_
- `public ICommand ShowAll { get; init; }` - _(no documentation)_
- `public ICommand RotateClockwise { get; init; }` - _(no documentation)_
- `public ICommand RotateCounterclockwise { get; init; }` - _(no documentation)_
- `public ICommand FlipHorizontal { get; init; }` - _(no documentation)_
- `public ICommand FlipVertical { get; init; }` - _(no documentation)_
- `public ICommand AlignLeft { get; init; }` - _(no documentation)_
- `public ICommand AlignCenter { get; init; }` - _(no documentation)_
- `public ICommand AlignRight { get; init; }` - _(no documentation)_
- `public ICommand AlignTop { get; init; }` - _(no documentation)_
- `public ICommand AlignMiddle { get; init; }` - _(no documentation)_
- `public ICommand AlignBottom { get; init; }` - _(no documentation)_
- `public ICommand DistributeHorizontally { get; init; }` - _(no documentation)_
- `public ICommand DistributeVertically { get; init; }` - _(no documentation)_
- `public ICommand CropImage { get; init; }` - _(no documentation)_
- `public ObjectMenuCommands Disabled { get; }` - Commands that can never run, for a view that has no real ones (a test, or a caller that does not offer the Object menu commands).

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Desktop.ToolbarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## ObjectRowType (enum)

`internal enum ObjectRowType`

Source: `src/PressToShape.App/ViewModels/Editor/ObjectRowType.cs:4-44`

What a row of the object list stands for. It decides the icon and the default name.

**Members**

- `public Layer` - A layer. The row is a header with the layer's name, and has no toggles.
- `public Rectangle` - A rectangle.
- `public Ellipse` - An ellipse.
- `public Image` - An imported picture.
- `public Group` - A group, which has rows of its own below it.
- `public LiveShape` - A live shape, which has rows for its children below it.
- `public Generator` - A generator, which has its sources below it.
- `public Mirror` - A mirror, which has its sources below it.
- `public ClippingMask` - A mask group that clips, which has its content and its mask below it.
- `public OpacityMask` - A mask group that fades, which has its content and its mask below it.
- `public ClipGroup` - A clip group, which has its base and the content that is clipped to it below it.
- `public Path` - A path.
- `public Text` - A text.

## ObjectRowViewModel (class)

`internal partial sealed class ObjectRowViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/ObjectRowViewModel.cs:12-181`

One row of the object list: a layer header, a shape or a group. The values are display values that PressToShape.App.ViewModels.Editor.LayersViewModel copies from the document. The commands ask the list to change the document, they never change these values themselves.

**Members**

- `public IRelayCommand BeginRenameCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.BeginRename`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ObjectRowViewModel.BeginRename.
- `public IRelayCommand CancelRenameCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CancelRename`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CancelRename.
- `public IRelayCommand CommitRenameCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CommitRename`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ObjectRowViewModel.CommitRename.
- `public IRelayCommand ToggleExpandedCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleExpanded`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleExpanded.
- `public IRelayCommand ToggleLockCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleLock`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleLock.
- `public IRelayCommand ToggleVisibilityCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleVisibility`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ObjectRowViewModel.ToggleVisibility.
- `public ObjectRowViewModel(LayersViewModel owner, Guid id, ObjectRowType type, int depth, Guid parentId)` - _(no documentation)_
- `public Guid Id { get; }` - The id of the layer, shape or group.
- `public ObjectRowType Type { get; }` - What the row stands for.
- `public int Depth { get; }` - How deep the row is: 0 for a layer, 1 for what is on the top level of a layer, 2 below a group, and so on.
- `public Guid ParentId { get; }` - The id of the layer or group that holds this row. The layer's own row has its own id here.
- `public bool IsLayer { get; }` - Whether the row is a layer header.
- `public bool IsSketch { get; set; }` - _(no documentation)_
- `public bool IsShapeLayer { get; }` - Whether the row is the header of a layer of shapes.
- `public bool IsGroup { get; }` - Whether the row is a normal group, so it can be opened and closed.
- `public bool IsLiveShape { get; }` - Whether the row is a live shape, which can be opened and closed like a group.
- `public bool IsGenerator { get; }` - Whether the row is a generator.
- `public bool IsMirror { get; }` - Whether the row is a mirror.
- `public bool IsClippingMask { get; }` - Whether the row is a mask group that clips.
- `public bool IsOpacityMask { get; }` - Whether the row is a mask group that fades.
- `public bool IsClipGroup { get; }` - _(no documentation)_
- `public bool IsRectangle { get; }` - Whether the row is a rectangle.
- `public bool IsEllipse { get; }` - Whether the row is an ellipse.
- `public bool IsImage { get; }` - Whether the row is an image.
- `public bool IsPath { get; }` - Whether the row is a path.
- `public bool IsText { get; }` - Whether the row is a text.
- `public bool HasChildren { get; }` - Whether the row has an expander: layers and groups.
- `public bool CanRename { get; }` - Whether the row can be renamed in the list. Every row can: layers, groups and shapes.
- `public string Name { get; private set; }` - _(no documentation)_
- `public string StoredName { get; private set; }` - _(no documentation)_
- `public bool IsVisible { get; private set; }` - _(no documentation)_
- `public bool IsLocked { get; private set; }` - _(no documentation)_
- `public bool IsEffectivelyHidden { get; private set; }` - _(no documentation)_
- `public bool IsEffectivelyLocked { get; private set; }` - _(no documentation)_
- `public bool IsActiveLayer { get; internal set; }` - _(no documentation)_
- `public bool IsSelected { get; internal set; }` - _(no documentation)_
- `public bool IsCurrent { get; internal set; }` - _(no documentation)_
- `public bool IsExpanded { get; internal set; }` - _(no documentation)_
- `public bool IsDropTarget { get; internal set; }` - _(no documentation)_
- `public bool IsRenaming { get; private set; }` - _(no documentation)_
- `public string EditText { get; set; }` - _(no documentation)_
- `public bool IsMask { get; private set; }` - _(no documentation)_
- `public bool IsBase { get; private set; }` - _(no documentation)_
- `public void Update(string name, string storedName, bool isVisible, bool isLocked, bool effectivelyHidden, bool effectivelyLocked, bool isMask, bool isBase)` - Copies the display values. Called when the document changed.
- `public void BeginRename()` - Starts editing the name.
- `public void CommitRename()` - Gives the object or layer the typed name as one step and ends the editing. An empty name removes the name of an object, and a layer keeps its name.
- `public void CancelRename()` - Ends the editing and keeps the old name.

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.LayersViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## PaintType (enum)

`internal enum PaintType`

Source: `src/PressToShape.App/ViewModels/Editor/GradientViewModel.cs:19-25`

The type of a fill or stroke, in the order of the choices in the Properties tab.

**Members**

- `public None` - _(no documentation)_
- `public Flat` - _(no documentation)_
- `public Linear` - _(no documentation)_
- `public Radial` - _(no documentation)_

## PaletteItem (record)

`internal sealed record PaletteItem : IEquatable<PaletteItem>`

Source: `src/PressToShape.App/ViewModels/Editor/PalettesSettingsPageViewModel.cs:16-16`

One palette of the list of the Palettes page.

**Members**

- `public PaletteItem(string Name, IReadOnlyList<Color> Colors, bool IsBuiltIn, bool IsDefault)` - One palette of the list of the Palettes page.
- `public IReadOnlyList<Color> Colors { get; init; }` - _(no documentation)_
- `public bool IsBuiltIn { get; init; }` - _(no documentation)_
- `public bool IsDefault { get; init; }` - _(no documentation)_
- `public string Name { get; init; }` - _(no documentation)_

## PaletteMenuCommands (record)

`internal sealed record PaletteMenuCommands : IEquatable<PaletteMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/PaletteMenuCommands.cs:11-21`

What the items of the palette menu do. A command is disabled while it cannot run.

**Members**

- `public PaletteMenuCommands(ICommand Import, ICommand Export, ICommand Load, ICommand Save, Func<IReadOnlyList<string>> StoredNames)` - What the items of the palette menu do. A command is disabled while it cannot run.
- `public ICommand Export { get; init; }` - _(no documentation)_
- `public ICommand Import { get; init; }` - _(no documentation)_
- `public ICommand Load { get; init; }` - Loads the stored palette whose name is the parameter.
- `public ICommand Save { get; init; }` - _(no documentation)_
- `public Func<IReadOnlyList<string>> StoredNames { get; init; }` - The names for the Load submenu, read when the menu opens.
- `public PaletteMenuCommands Disabled { get; }` - Commands that can never run, for a menu that has no real ones.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## PaletteSettingsServices (record)

`internal sealed record PaletteSettingsServices : IEquatable<PaletteSettingsServices>`

Source: `src/PressToShape.App/ViewModels/Editor/PaletteSettingsServices.cs:7-7`

What the Palettes page of the settings needs from the outside.

**Members**

- `public PaletteSettingsServices(IPaletteStore Store, IFileStore Files, IFileDialogs Dialogs, IMessageDialogs Messages)` - What the Palettes page of the settings needs from the outside.
- `public IFileDialogs Dialogs { get; init; }` - _(no documentation)_
- `public IFileStore Files { get; init; }` - _(no documentation)_
- `public IMessageDialogs Messages { get; init; }` - _(no documentation)_
- `public IPaletteStore Store { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IFileDialogs`
- Depends on (constructor) `PressToShape.App.Services.IFileStore`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Settings.IPaletteStore`
- Injected into `PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.SettingsViewModel`

## PaletteViewModel (class)

`internal sealed class PaletteViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/PaletteViewModel.cs:15-80`

The swatches saved with the document, shown in the Appearance section. Adding and removing a swatch is one undo step. Applying a swatch sets the fill or the stroke like a color chosen in the picker.

**Members**

- `public PaletteViewModel(EditorState state, ColorFieldViewModel fill, ColorFieldViewModel stroke, PaletteMenuCommands? commands = null)` - _(no documentation)_
- `public PaletteMenuCommands Commands { get; }` - Import and export of the swatches.
- `public IReadOnlyList<Color> Swatches { get; }` - The swatches of the current document, in order.
- `public bool IsEmpty { get; }` - Whether the palette has no swatches, for the hint that replaces the list.
- `public void AddSwatch(Color color)` - Adds the color at the end of the palette. Does nothing if the palette has it.
- `public void RemoveSwatch(int index)` - Removes the swatch at this index. Does nothing for an index outside the palette.
- `public void RemoveSwatch(Color color)` - Removes the swatch with this color. Does nothing if the palette does not have it.
- `public void Apply(Color color, bool toStroke)` - Sets the fill (or the stroke) of the selection to the color. Without a selection it sets the default for new shapes.

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ColorFieldViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PaletteMenuCommands`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## PalettesSettingsPageViewModel (class)

`internal partial sealed class PalettesSettingsPageViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/PalettesSettingsPageViewModel.cs:22-246`

The Palettes page of the settings. It edits its own copy of the stored palettes, which PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.SaveAsync writes after OK. Cancel just drops the copy.

**Members**

- `public IRelayCommand DeleteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.Delete`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.Delete.
- `public IRelayCommand DuplicateCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.Duplicate`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.Duplicate.
- `public IAsyncRelayCommand ImportCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.ImportAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.ImportAsync.
- `public IRelayCommand RemoveColorCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.RemoveColor`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.RemoveColor.
- `public IAsyncRelayCommand RenameCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.RenameAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.RenameAsync.
- `public IRelayCommand SetDefaultCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.SetDefault`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel.SetDefault.
- `public PalettesSettingsPageViewModel(PaletteSettingsServices services, ILocalizer localizer)` - _(no documentation)_
- `public bool HasChanges { get; }` - _(no documentation)_
- `public IReadOnlyList<PaletteItem> Items { get; private set; }` - _(no documentation)_
- `public PaletteItem? Selected { get; set; }` - _(no documentation)_
- `public int SelectedColorIndex { get; set; }` - _(no documentation)_
- `public Color? SelectedColor { get; }` - _(no documentation)_
- `public bool CanAddColor { get; }` - _(no documentation)_
- `public bool CanChangeColor { get; }` - _(no documentation)_
- `public void AddColor(Color color)` - Adds the color to the selected palette and selects it. A color the palette has is only selected.
- `public void ChangeColor(Color color)` - Gives the selected color another value. A value the palette has already is only selected, so that no swatch disappears.
- `public void RestoreDefaults()` - Makes the built-in palette the default. No palette is deleted.
- `public Task SaveAsync()` - Writes the changes, and says so if that fails.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PaletteSettingsServices`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## PathMenuCommands (record)

`internal sealed record PathMenuCommands : IEquatable<PathMenuCommands>`

Source: `src/PressToShape.App/ViewModels/Editor/PathMenuCommands.cs:10-34`

What the items of the Path menu do. A command is disabled while it cannot run. ConvertToPath, ReverseDirection, ConvertTextToPath, StrokeToPath, Simplify and the three merges are optional: a caller without them gets disabled items.

**Members**

- `public PathMenuCommands(ICommand Union, ICommand Difference, ICommand Intersection, ICommand Exclusion, ICommand Combine, ICommand BreakApart, ICommand? ConvertToPath = null, ICommand? ReverseDirection = null, ICommand? ConvertTextToPath = null, ICommand? StrokeToPath = null, ICommand? Simplify = null, ICommand? MergeAtFirst = null, ICommand? MergeInMiddle = null, ICommand? MergeAtLast = null)` - What the items of the Path menu do. A command is disabled while it cannot run. ConvertToPath, ReverseDirection, ConvertTextToPath, StrokeToPath, Simplify and the three merges are optional: a caller without them gets disabled items.
- `public ICommand Union { get; init; }` - _(no documentation)_
- `public ICommand Difference { get; init; }` - _(no documentation)_
- `public ICommand Intersection { get; init; }` - _(no documentation)_
- `public ICommand Exclusion { get; init; }` - _(no documentation)_
- `public ICommand Combine { get; init; }` - _(no documentation)_
- `public ICommand BreakApart { get; init; }` - _(no documentation)_
- `public ICommand? ConvertToPath { get; init; }` - _(no documentation)_
- `public ICommand? ReverseDirection { get; init; }` - _(no documentation)_
- `public ICommand? ConvertTextToPath { get; init; }` - _(no documentation)_
- `public ICommand? StrokeToPath { get; init; }` - _(no documentation)_
- `public ICommand? Simplify { get; init; }` - _(no documentation)_
- `public ICommand? MergeAtFirst { get; init; }` - _(no documentation)_
- `public ICommand? MergeInMiddle { get; init; }` - _(no documentation)_
- `public ICommand? MergeAtLast { get; init; }` - _(no documentation)_
- `public PathMenuCommands Disabled { get; }` - Six commands that can never run, for a view that has no real ones (a test, or a caller that does not offer the path operations).

**Relationships**

- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Desktop.ToolbarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`

## PenQuestion (class)

`internal sealed class PenQuestion`

Source: `src/PressToShape.App/ViewModels/Editor/PenQuestion.cs:9-51`

Asks at the first pen touch whether only the pen shall draw, at most once per run and only while nothing was chosen.

**Members**

- `public PenQuestion(PenPreferences pen, IMessageDialogs messages)` - _(no documentation)_
- `public bool WouldAsk { get; }` - Whether the next pen press raises the question.
- `public Task Asking { get; private set; }` - The question that is open or was last asked, for tests to wait on.
- `public bool TakesPenPress()` - A pen touched the canvas.

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Workspace.PenPreferences`

## PlacementBarViewModel (class)

`internal partial sealed class PlacementBarViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/PlacementBarViewModel.cs:10-53`

The bar over the canvas while a piece of a sketch floats: Confirm, Cancel and Delete.

**Members**

- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PlacementBarViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PlacementBarViewModel.Cancel.
- `public IRelayCommand ConfirmCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PlacementBarViewModel.Confirm`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PlacementBarViewModel.Confirm.
- `public IRelayCommand DeleteCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PlacementBarViewModel.Delete`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PlacementBarViewModel.Delete.
- `public PlacementBarViewModel(EditorState state, ILocalizer localizer)` - _(no documentation)_
- `public bool IsVisible { get; }` - _(no documentation)_
- `public bool TryCancel()` - Drops the floating picture. False if there was none.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## PreviewState (enum)

`internal enum PreviewState`

Source: `src/PressToShape.App/ViewModels/Editor/ExportViewModel.cs:20-25`

Where the preview of an export stands.

**Members**

- `public Updating` - _(no documentation)_
- `public Ready` - _(no documentation)_
- `public Failed` - _(no documentation)_

## PropertiesViewModel (class)

`internal partial sealed class PropertiesViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Brush.cs:7-45`

The Brush section: the settings of the tool, which never change the document.

**Members**

- `public bool ShowBrush { get; }` - _(no documentation)_
- `public bool ShowEraser { get; }` - _(no documentation)_
- `public bool ShowSketch { get; }` - _(no documentation)_
- `public bool IsBrushExpanded { get; set; }` - _(no documentation)_
- `public bool IsEraserExpanded { get; set; }` - _(no documentation)_
- `public bool IsSketchExpanded { get; set; }` - _(no documentation)_
- `public IRelayCommand<WidthPresetType> ApplyWidthPresetCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.ApplyWidthPreset(PressToShape.Core.Shapes.WidthPresetType)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.ApplyWidthPreset.
- `public IRelayCommand ClosePathCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.ClosePath`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.ClosePath.
- `public IRelayCommand DeleteWidthPointCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.DeleteWidthPoint`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.DeleteWidthPoint.
- `public NumberFieldViewModel EraserSize { get; }` - _(no documentation)_
- `public IRelayCommand GroupCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.Group`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.Group.
- `public IRelayCommand MakeNodeCornerCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeNodeCorner`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeNodeCorner.
- `public IRelayCommand MakeNodeSmoothCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeNodeSmooth`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeNodeSmooth.
- `public IRelayCommand MakeNodeSymmetricCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeNodeSymmetric`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeNodeSymmetric.
- `public IRelayCommand MakeSegmentCurvedCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeSegmentCurved`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeSegmentCurved.
- `public IRelayCommand MakeSegmentStraightCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeSegmentStraight`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MakeSegmentStraight.
- `public IRelayCommand MergeNodesAtFirstCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MergeNodesAtFirst`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MergeNodesAtFirst.
- `public IRelayCommand MergeNodesAtLastCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MergeNodesAtLast`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MergeNodesAtLast.
- `public IRelayCommand MergeNodesInMiddleCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.MergeNodesInMiddle`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.MergeNodesInMiddle.
- `public IRelayCommand OpenPathCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.OpenPath`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.OpenPath.
- `public IRelayCommand ResetTransformCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.ResetTransform`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.ResetTransform.
- `public IAsyncRelayCommand SetLiveModeAddCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeAdd`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeAdd.
- `public IAsyncRelayCommand SetLiveModeExcludeCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeExclude`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeExclude.
- `public IAsyncRelayCommand SetLiveModeIntersectCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeIntersect`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeIntersect.
- `public IAsyncRelayCommand SetLiveModeSubtractCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeSubtract`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetLiveModeSubtract.
- `public IRelayCommand<StrokeCapType> SetStrokeCapCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetStrokeCap(PressToShape.Core.Shapes.StrokeCapType)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetStrokeCap.
- `public IRelayCommand<StrokeDashType> SetStrokeDashCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetStrokeDash(PressToShape.Core.Shapes.StrokeDashType)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetStrokeDash.
- `public IRelayCommand<StrokeJoinType> SetStrokeJoinCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetStrokeJoin(PressToShape.Core.Shapes.StrokeJoinType)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetStrokeJoin.
- `public IRelayCommand<TextAlignType> SetTextAlignmentCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignment(PressToShape.Core.Shapes.TextAlignType)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.SetTextAlignment.
- `public IRelayCommand UngroupCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.Ungroup`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.Ungroup.
- `public IRelayCommand UseEvenOddFillCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.UseEvenOddFill`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.UseEvenOddFill.
- `public IRelayCommand UseNonZeroFillCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.PropertiesViewModel.UseNonZeroFill`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.PropertiesViewModel.UseNonZeroFill.
- `public NumberFieldViewModel BrushWidth { get; }` - The stroke width of the next line.
- `public bool ShowKnife { get; }` - _(no documentation)_
- `public NumberFieldViewModel SketchSize { get; }` - The width of the active tool: the pencil or the eraser, which each keep their own.
- `public object? StrokeCapValue { get; }` - The cap to picture on the button: a PressToShape.Core.Shapes.StrokeCapType, or null if the selected shapes differ.
- `public NumberFieldViewModel BrushSmoothing { get; }` - _(no documentation)_
- `public bool ShowWidth { get; }` - Whether the section is shown: the tool is Width or a selection tool, and a path, rectangle or ellipse is selected.
- `public bool HasPathSelected { get; }` - Whether the selection has at least one path (also inside a selected group).
- `public bool IsKnifeExpanded { get; set; }` - _(no documentation)_
- `public bool IsNodeExpanded { get; set; }` - _(no documentation)_
- `public NumberFieldViewModel LinkedRadius { get; }` - The radius of all four corners. Empty when the four differ. An entry sets all four radii.
- `public ColorFieldViewModel SketchColor { get; }` - _(no documentation)_
- `public object? StrokeJoinValue { get; }` - The join to picture on the button: a PressToShape.Core.Shapes.StrokeJoinType, or null if the selected shapes differ.
- `public bool TaperEnds { get; set; }` - _(no documentation)_
- `public NumberFieldViewModel KnifeGap { get; }` - _(no documentation)_
- `public bool ShowWidthPoint { get; }` - Whether the field and the delete button of one point are shown.
- `public bool IsPathClosed { get; }` - Whether every sub-path of every selected path is closed.
- `public NumberFieldViewModel NodeX { get; }` - The X of the only selected node on the screen, in document units. Disabled without exactly one selected node.
- `public bool ShowSketchSize { get; }` - The fill has no size.
- `public NumberFieldViewModel TopLeftRadius { get; }` - The radius of the top left corner.
- `public bool IsWidthExpanded { get; set; }` - _(no documentation)_
- `public bool ShowLiveMode { get; }` - Whether exactly one shape is selected and it is a child of a live shape: its mode can be shown.
- `public object? StrokeDashValue { get; }` - The dash style to picture on the button: a PressToShape.Core.Shapes.StrokeDashType, or null if the selected shapes differ.
- `public bool IsPathOpen { get; }` - Whether every sub-path of every selected path is open.
- `public NumberFieldViewModel NodeY { get; }` - The Y of the only selected node on the screen, in document units. Disabled without exactly one selected node.
- `public bool ShowSketchColor { get; }` - The eraser has no color.
- `public NumberFieldViewModel TopRightRadius { get; }` - The radius of the top right corner.
- `public NumberFieldViewModel DashLength { get; }` - The dash of a custom style.
- `public NumberFieldViewModel PointWidth { get; }` - The width at the selected point in percent of the stroke width.
- `public bool ShowLiveEmptyHint { get; }` - Whether one live shape is selected whose result is empty, so the hint is shown.
- `public bool UsePressure { get; set; }` - _(no documentation)_
- `public NumberFieldViewModel BottomRightRadius { get; }` - The radius of the bottom right corner.
- `public bool IsFillRuleNonZero { get; }` - Whether every selected path uses the non-zero fill rule.
- `public double MaxSketchSize { get; }` - The largest size of the active tool.
- `public bool ShowNode { get; }` - Whether the Node section is shown: for Direct Select and the Node tool.
- `public NumberFieldViewModel GapLength { get; }` - The gap of a custom style.
- `public NumberFieldViewModel NibAngle { get; }` - The angle of the Nib preset in degrees. A setting of the panel, which changes nothing by itself.
- `public bool ShowLiveShape { get; }` - Whether the Live Shape section is shown.
- `public NumberFieldViewModel BottomLeftRadius { get; }` - The radius of the bottom left corner.
- `public bool IsFillRuleEvenOdd { get; }` - Whether every selected path uses the even-odd fill rule.
- `public bool ShowNodeTypeTools { get; }` - Whether the buttons for the node type and the segments are shown: only the Node tool changes them.
- `public NumberFieldViewModel BarBrushWidth { get; }` - The width of the next stroke, or of the selected line. Changing it sets both.
- `public bool ExtendStrokes { get; set; }` - _(no documentation)_
- `public bool ShowDashFields { get; }` - Whether the Dash and Gap fields are shown: every shape the panel shows has a custom style.
- `public bool IsCornersExpanded { get; set; }` - _(no documentation)_
- `public bool HasNodesSelected { get; }` - Whether at least one node that can be edited is selected.
- `public string StrokeDashText { get; }` - _(no documentation)_
- `public ColorFieldViewModel BrushColor { get; }` - The color of the next stroke, or of the selected line. Changing it sets both.
- `public bool LiveModeEnabled { get; }` - Whether the mode can be changed: the child is not the lowest shown child (the others are combined onto it, so its mode has no effect) and the live shape can be edited.
- `public bool HasRectangleSelected { get; }` - Whether exactly one rectangle (and nothing else) is selected.
- `public bool IsNodeCorner { get; }` - Whether every selected node is a corner.
- `public bool IsLiveModeAdd { get; }` - Whether the selected child adds (union).
- `public bool ShowCorners { get; }` - Whether the Corners section is shown: the tool has it and one rectangle is selected.
- `public bool IsNodeSmooth { get; }` - Whether every selected node is smooth.
- `public void BeginSliderDrag(SliderTargetType target)` - A slider started to move. The changes until PressToShape.App.ViewModels.Editor.PropertiesViewModel.EndSliderDrag are one step.
- `public bool IsLiveModeSubtract { get; }` - Whether the selected child subtracts (difference).
- `public NumberFieldViewModel FontSize { get; }` - The font size. Empty when the selected texts differ.
- `public bool IsNodeSymmetric { get; }` - Whether every selected node is symmetric.
- `public bool IsLiveModeIntersect { get; }` - Whether the selected child intersects.
- `public bool IsSolidDash { get; }` - _(no documentation)_
- `public NumberFieldViewModel LineSpacing { get; }` - The line spacing as a multiplier of the line height of the font.
- `public bool LinkCorners { get; set; }` - Whether a change of one radius changes all four. Shared with the radius handles (a drag by touch) through the editor state, so the toggle here is the toggle there.
- `public bool IsDashedDash { get; }` - _(no documentation)_
- `public bool IsLiveModeExclude { get; }` - Whether the selected child excludes (exclusive or).
- `public bool IsDottedDash { get; }` - _(no documentation)_
- `public NumberFieldViewModel LetterSpacing { get; }` - The extra space after each character.
- `public PropertiesViewModel(EditorState state, SelectionEditor editor, ILocalizer localizer, ObjectEditor? objects = null, PathMenuCommands? paths = null, ITextMeasurer? textMeasurer = null, IFontCatalog? fonts = null, LiveShapeEditor? liveShapes = null, ObjectMenuCommands? objectCommands = null, GeneratorEditor? generators = null, MirrorEditor? mirrors = null, MaskEditor? masks = null, MaskMenuCommands? maskCommands = null, PaletteMenuCommands? paletteCommands = null)` - _(no documentation)_
- `public bool IsDashDotDash { get; }` - _(no documentation)_
- `public bool IsTextExpanded { get; set; }` - _(no documentation)_
- `public void PreviewSlider(double value)` - Shows the slider's value. Ignored unless a drag began.
- `public bool IsCustomDash { get; }` - _(no documentation)_
- `public string StrokeCapText { get; }` - _(no documentation)_
- `public ObservableCollection<FontFamilyItem> FontFamilies { get; }` - The fonts to choose from. A font of the selected texts that is not installed is added to the end of the list. Made when it is first asked for, because asking the system for its fonts needs the running application. It is always the same collection, changed in place: the box that shows it fails if the list is swapped while the user chooses an entry.
- `public bool CanMergeNodes { get; }` - Whether the selected nodes can be merged.
- `public bool HasTextSelected { get; }` - Whether at least one text is selected.
- `public string StrokeJoinText { get; }` - _(no documentation)_
- `public bool ShowText { get; }` - Whether the Text section is shown: the Text tool, or a tool with the section while a text is selected.
- `public FontFamilyItem? SelectedFont { get; set; }` - The chosen font, or null when the selected texts differ. Choosing one applies it.
- `public bool IsFlatCap { get; }` - _(no documentation)_
- `public bool IsRoundCap { get; }` - _(no documentation)_
- `public bool IsSquareCap { get; }` - _(no documentation)_
- `public bool IsSharpJoin { get; }` - _(no documentation)_
- `public void EndSliderDrag()` - The slider was let go. Records what was shown.
- `public bool IsRoundJoin { get; }` - _(no documentation)_
- `public bool IsBevelJoin { get; }` - _(no documentation)_
- `public bool IsBold { get; set; }` - Whether the text is bold (all of them, for several). Setting it applies it.
- `public bool CanChangeSegment { get; }` - Whether exactly two neighboring nodes of one path are selected.
- `public bool IsItalic { get; set; }` - Whether the text is italic (all of them, for several). Setting it applies it.
- `public bool IsAlignedLeft { get; }` - _(no documentation)_
- `public bool IsAlignedCenter { get; }` - _(no documentation)_
- `public bool IsAlignedRight { get; }` - _(no documentation)_
- `public PropertiesSection? SectionToReveal { get; set; }` - _(no documentation)_
- `public void Reveal(PropertiesSection section)` - Expands the section and asks the view to bring it into sight.
- `public NumberFieldViewModel X { get; }` - _(no documentation)_
- `public NumberFieldViewModel Y { get; }` - _(no documentation)_
- `public NumberFieldViewModel Width { get; }` - _(no documentation)_
- `public NumberFieldViewModel Height { get; }` - _(no documentation)_
- `public NumberFieldViewModel Rotation { get; }` - The rotation in degrees. Disabled for several shapes.
- `public NumberFieldViewModel StrokeWidth { get; }` - _(no documentation)_
- `public NumberFieldViewModel OpacityPercent { get; }` - The opacity from 0 to 100.
- `public GradientViewModel Gradient { get; }` - The paint types and the gradient stops.
- `public ColorFieldViewModel Fill { get; }` - _(no documentation)_
- `public ColorFieldViewModel Stroke { get; }` - _(no documentation)_
- `public PaletteViewModel Palette { get; }` - The swatches saved with the document.
- `public IReadOnlyList<Color> RecentColors { get; }` - The colors picked lately, most recent first.
- `public void CommitPendingEdits()` - Applies every number field that the user is still typing in, as if it had been left. For a layout that hides the fields without moving the focus first, so a typed value is not lost.
- `public bool HasSelection { get; }` - _(no documentation)_
- `public bool ShowNothingSelectedHint { get; }` - _(no documentation)_
- `public GeneratorPanelViewModel? Generator { get; }` - The settings of a selected generator. null without an editor for generators.
- `public bool ShowGenerator { get; }` - _(no documentation)_
- `public MirrorPanelViewModel? Mirror { get; }` - The settings of a selected mirror. null without an editor for mirrors.
- `public bool ShowMirror { get; }` - _(no documentation)_
- `public MaskPanelViewModel? Mask { get; }` - The settings of a selected mask group. null without an editor for masks.
- `public MaskMenuCommands MaskCommands { get; }` - The mask commands behind the Mask button of the quick actions, shared with the menus.
- `public bool ShowMask { get; }` - _(no documentation)_
- `public bool ShowFillAndStroke { get; }` - A generator, a mirror or a mask group has its own opacity only: the fill and the stroke are those of the shapes in it. Images have neither.
- `public bool ColorsApply { get; }` - Whether fill and stroke mean something for the selection, or for the next shape, whichever tool is active.
- `public bool ShowTransform { get; }` - _(no documentation)_
- `public bool ShowAppearance { get; }` - _(no documentation)_
- `public bool ShowPath { get; }` - _(no documentation)_
- `public bool ShowCommandSections { get; set; }` - Whether the sections that only repeat commands (Align and Distribute, Path Operations, Quick Actions) are offered. The desktop layout turns this off, because its toolbar has them.
- `public bool ShowAlign { get; }` - _(no documentation)_
- `public bool ShowQuickActions { get; }` - _(no documentation)_
- `public bool ShowPathOperations { get; }` - Whether the Path Operations section is shown: the tool has it and two or more objects are selected.
- `public PathMenuCommands PathOperations { get; }` - The commands of the buttons of the Path Operations section. Each can run only when the same item of the Path menu can.
- `public ObjectMenuCommands TransformCommands { get; }` - The commands behind the rotate, flip, align and distribute buttons.
- `public bool ShowCrop { get; }` - Whether the Crop button is shown: one image is selected.
- `protected void OnLanguageRefreshed()` - _(no documentation)_
- `public AlignTargetViewModel AlignTo { get; }` - The "Align to" dropdown.
- `public bool ShowHeader { get; }` - Whether the selection header is shown: any tool that has at least one section.
- `public bool ShowNoPropertiesHint { get; }` - Whether the active tool has no properties, so a hint replaces the sections.
- `public string Header { get; }` - "Nothing selected", "1 selected" or "N selected".
- `public double OpacitySliderValue { get; private set; }` - _(no documentation)_
- `public bool KeepProportions { get; set; }` - _(no documentation)_
- `public bool IsTransformExpanded { get; set; }` - _(no documentation)_
- `public bool IsAppearanceExpanded { get; set; }` - _(no documentation)_
- `public bool IsPathExpanded { get; set; }` - _(no documentation)_
- `public bool IsLiveShapeExpanded { get; set; }` - _(no documentation)_
- `public bool IsAlignExpanded { get; set; }` - _(no documentation)_
- `public bool IsQuickActionsExpanded { get; set; }` - _(no documentation)_
- `public bool IsPathOperationsExpanded { get; set; }` - _(no documentation)_
- `public void StartPick(ColorPickTarget target)` - Starts a pick from the canvas for the fill or the stroke. The next click on a shape sets that color.
- `public void StartBrushPick()` - Starts a pick from the canvas for the color of the Brush.
- `public void StartSketchPick()` - Starts a pick from the canvas for the color of the sketch tools.
- `public void BeginOpacityDrag()` - The user started to move the opacity slider. The changes until PressToShape.App.ViewModels.Editor.PropertiesViewModel.EndOpacityDrag are one step.
- `public void PreviewOpacity(double percent)` - Shows the slider's opacity on the canvas. Ignored unless a drag began.
- `public void EndOpacityDrag()` - The slider was let go. Records what was shown as one step, if the opacity changed.
- `public void SwapColors()` - Exchanges fill and stroke of each selected object, or of the preset when nothing is selected.
- `public void ResetColors()` - Gives the selection, or the preset, the start colors of the app. Width and line style stay.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IFontCatalog`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MaskMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ObjectMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PaletteMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PathMenuCommands`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorEditor`
- Depends on (constructor) `PressToShape.App.Workspace.LiveShapeEditor`
- Depends on (constructor) `PressToShape.App.Workspace.MaskEditor`
- Depends on (constructor) `PressToShape.App.Workspace.MirrorEditor`
- Depends on (constructor) `PressToShape.App.Workspace.ObjectEditor`
- Depends on (constructor) `PressToShape.App.Workspace.SelectionEditor`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.SwatchesViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.BarNumberViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`

## RecoveryCandidate (record)

`internal sealed record RecoveryCandidate : IEquatable<RecoveryCandidate>`

Source: `src/PressToShape.App/ViewModels/Editor/RecoveryViewModel.cs:13-13`

A copy that can be offered: the hold on it and what was read from it.

**Members**

- `public RecoveryCandidate(IOrphanedCopy Copy, RecoveryContent Content)` - A copy that can be offered: the hold on it and what was read from it.
- `public RecoveryContent Content { get; init; }` - _(no documentation)_
- `public IOrphanedCopy Copy { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IOrphanedCopy`
- Depends on (constructor) `PressToShape.App.Workspace.RecoveryContent`

## RecoveryEntryViewModel (class)

`internal sealed class RecoveryEntryViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/RecoveryViewModel.cs:16-31`

One row of the recovery dialog.

**Members**

- `public RecoveryEntryViewModel(string name, string writtenAt, bool isReadable, Action restore, Action discard)` - One row of the recovery dialog.
- `public string Name { get; }` - The file name of the drawing, or the word for "Untitled".
- `public string WrittenAt { get; }` - When the copy was written, or an empty text if that is not known.
- `public bool IsReadable { get; }` - Whether the copy can be restored. An unreadable one can only be discarded.
- `public IRelayCommand RestoreCommand { get; }` - _(no documentation)_
- `public IRelayCommand DiscardCommand { get; }` - _(no documentation)_

## RecoveryViewModel (class)

`internal partial sealed class RecoveryViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/RecoveryViewModel.cs:37-112`

The content of the recovery dialog: the copies that are waiting, newest first. It ends with a chosen copy, with nothing when no restorable copy is left, or abandoned when the app is left while it is open.

**Members**

- `public IRelayCommand CloseCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.RecoveryViewModel.Close`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.RecoveryViewModel.Close.
- `public RecoveryViewModel(ILocalizer localizer, IEnumerable<RecoveryCandidate> candidates)` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised when the dialog should close.
- `public ObservableCollection<RecoveryEntryViewModel> Entries { get; }` - _(no documentation)_
- `public RecoveryCandidate? Chosen { get; private set; }` - The copy to restore, or null.
- `public bool IsAbandoned { get; private set; }` - Whether the app is being left, so nothing else is to happen.
- `public bool CanClose { get; }` - Whether the dialog may be closed: nothing that could be restored is left.
- `public bool IsDone { get; }` - Whether the dialog may go away now.
- `public void Abandon()` - Ends the dialog because the app is left. Every copy stays.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## RingMenuContent (class)

`internal static class RingMenuContent`

Source: `src/PressToShape.App/ViewModels/Editor/RingMenuContent.cs:13-49`

The fixed slot tables of the ring menu. Every slot runs a command that the menus already have, so the history entries and the rules for when a command is available are the same. The order and the place of the slots never change, so users can learn them.

**Members**

- `public Func<RingMenuMode, IReadOnlyList<RingSlotDefinition>> Create(ObjectMenuCommands objects, EditMenuCommands edit)` - Gives the slots for a mode: the actions for a selection, or for the empty canvas.

## RingMenuViewModel (class)

`internal partial sealed class RingMenuViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/RingMenuViewModel.cs:14-180`

The state of the ring menu: whether it is open, where, which level of slots it shows, and which slot the pointer or the keyboard is on. The content comes from PressToShape.App.ViewModels.Editor.RingMenuViewModel.Content, so this class knows no commands. It lives as long as the canvas area.

**Members**

- `public RingMenuViewModel(ILocalizer localizer)` - _(no documentation)_
- `public Func<RingMenuMode, IReadOnlyList<RingSlotDefinition>>? Content { get; set; }` - Gives the slots for a mode. Until it is set, the ring does not open.
- `public bool IsOpen { get; private set; }` - _(no documentation)_
- `public double CenterX { get; private set; }` - _(no documentation)_
- `public double CenterY { get; private set; }` - _(no documentation)_
- `public IReadOnlyList<RingSlotViewModel> Slots { get; private set; }` - _(no documentation)_
- `public int? HoveredIndex { get; private set; }` - _(no documentation)_
- `public int? FocusedIndex { get; private set; }` - _(no documentation)_
- `public bool CanGoBack { get; }` - Whether the center goes back one level instead of closing the ring.
- `public string CenterActionName { get; }` - What the center does, translated: "Back" in a submenu, "Close" at the top. For the accessible name of the center.
- `public string CenterText { get; }` - The translated name of the slot under the pointer, else of the focused slot, else empty.
- `public void Open(RingMenuMode mode, double x, double y)` - Opens the ring at a point. Does nothing without content, or when the content has no slots for the mode.
- `public void Close()` - Closes the ring and forgets the levels, so the next opening starts at the top.
- `public void Activate(int index)` - Uses a slot. A submenu slot swaps the level. A command slot closes the ring first and then runs, so a command that changes the selection never meets an open ring. An unavailable slot does nothing.
- `public void ActivateCenter()` - The center was used: goes back one level, or closes at the top.
- `public void Back()` - Goes back one level, or closes at the top.
- `public void Hover(int? index)` - Sets the slot the pointer is over, or none. An index outside the slots counts as none.
- `public void MoveFocus(int step)` - Moves the keyboard focus by steps around the slots, wrapping at both ends. The first move lands on the first or the last slot.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`

## RingSlotViewModel (class)

`internal partial sealed class RingSlotViewModel : ViewModelBase, IDisposable`

Source: `src/PressToShape.App/ViewModels/Editor/RingSlotViewModel.cs:16-77`

One wedge of the ring menu. Slots are made again for every level that is shown, so this is not a PressToShape.App.ViewModels.LocalizedViewModel (that one never unsubscribes from the localizer): the name is translated when it is read, and the ring calls PressToShape.App.ViewModels.Editor.RingSlotViewModel.Refresh on a language change. The slot listens to its command, or to all commands of its submenu, and must be disposed when it is no longer shown.

**Members**

- `public RingSlotViewModel(ILocalizer localizer, RingSlotDefinition definition)` - _(no documentation)_
- `public string Name { get; }` - The translated name.
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public bool HasChildren { get; }` - Whether the slot opens a submenu instead of running a command.
- `public IReadOnlyList<RingSlotDefinition> Children { get; }` - The entries of the submenu, or an empty list for a slot that runs a command.
- `public bool IsAvailable { get; private set; }` - _(no documentation)_
- `public bool Execute()` - Runs the command of the slot if it can run now. Returns whether it ran. A submenu slot runs nothing.
- `public void Refresh()` - Raises the change of the translated name, after a language change.
- `public void Dispose()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.RingSlotDefinition`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## SettingsCategoryType (enum)

`internal enum SettingsCategoryType`

Source: `src/PressToShape.App/ViewModels/Editor/SettingsCategoryType.cs:4-10`

The categories of the settings window, in the order of the list.

**Members**

- `public General` - _(no documentation)_
- `public Canvas` - _(no documentation)_
- `public Snapping` - _(no documentation)_
- `public Palettes` - _(no documentation)_

## SettingsCategoryViewModel (class)

`internal partial sealed class SettingsCategoryViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/SettingsCategoryViewModel.cs:9-39`

One row of the category list of the settings window, with the page it shows.

**Members**

- `public SettingsCategoryViewModel(ILocalizer localizer, SettingsCategoryType type, string title, MaterialIconKind icon, ViewModelBase page)` - _(no documentation)_
- `public SettingsCategoryType Type { get; }` - _(no documentation)_
- `public string Title { get; }` - The translated title.
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public ViewModelBase Page { get; }` - _(no documentation)_
- `public bool HasError { get; set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.ViewModelBase`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## SettingsViewModel (class)

`internal partial sealed class SettingsViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/SettingsViewModel.Navigation.cs:13-121`

The content of the settings window: a copy of the user settings that the user edits, and the rules for applying it. Nothing reaches PressToShape.App.Workspace.SnapPreferences or the language before PressToShape.App.ViewModels.Editor.SettingsViewModel.Apply (the window has OK and Cancel). The categories, the navigation and the commands are in the other part of this class.

**Members**

- `public IRelayCommand BackCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SettingsViewModel.Back`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SettingsViewModel.Back.
- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SettingsViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SettingsViewModel.Cancel.
- `public IRelayCommand OkCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SettingsViewModel.Ok`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SettingsViewModel.Ok.
- `public IRelayCommand<SettingsCategoryViewModel> OpenCategoryCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SettingsViewModel.OpenCategory(PressToShape.App.ViewModels.Editor.SettingsCategoryViewModel)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.SettingsViewModel.OpenCategory.
- `public IRelayCommand RestoreDefaultsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SettingsViewModel.RestoreDefaults`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SettingsViewModel.RestoreDefaults.
- `public EventHandler<bool>? CloseRequested` - Raised when the window should close. true means OK (the values are applied by the caller), false means Cancel.
- `public IReadOnlyList<SettingsCategoryViewModel> Categories { get; private set; }` - The categories in the order of the list.
- `public SettingsCategoryViewModel SelectedCategory { get; set; }` - _(no documentation)_
- `public bool IsPageOpen { get; set; }` - _(no documentation)_
- `public SettingsViewModel(SnapPreferences snapping, ILocalizer localizer, CultureInfo systemUiCulture, bool defaultShowRulers, AutosavePreferences autosave, PaletteSettingsServices? palettes = null, PenPreferences? pen = null, IFileAssociation? association = null, IFileAssociation? svgAssociation = null)` - _(no documentation)_
- `public PalettesSettingsPageViewModel? Palettes { get; }` - The Palettes page, with its own copy of the stored palettes. null where there is none.
- `public Task SavePalettesAsync()` - Stores the changes of the Palettes page. Called after OK, and not for Cancel.
- `public bool OffersAutosave { get; init; }` - Whether the autosave switch is offered. A layout without recovery copies turns it off.
- `public bool OffersFileAssociation { get; }` - Whether the switch for opening drawings on a double-click is offered.
- `public bool OpenDrawingFiles { get; set; }` - _(no documentation)_
- `public bool OffersSvgAssociation { get; }` - Whether the switch for offering the app for SVG files is there.
- `public bool OpenSvgFiles { get; set; }` - _(no documentation)_
- `public IReadOnlyList<LanguageInfo> Languages { get; }` - The languages the user can choose from, each with its name in its own language.
- `public LanguageInfo SelectedLanguage { get; set; }` - _(no documentation)_
- `public bool ShowRulers { get; set; }` - _(no documentation)_
- `public bool ShowGrid { get; set; }` - _(no documentation)_
- `public string GridSpacingText { get; set; }` - _(no documentation)_
- `public bool SnapToGrid { get; set; }` - _(no documentation)_
- `public bool SnapToObjects { get; set; }` - _(no documentation)_
- `public bool SmartGuides { get; set; }` - _(no documentation)_
- `public bool ShowGuides { get; set; }` - _(no documentation)_
- `public bool PenOnly { get; set; }` - _(no documentation)_
- `public bool Autosave { get; set; }` - _(no documentation)_
- `public string? GridSpacingError { get; }` - The message for an invalid grid spacing, or null when the text is valid.
- `public bool HasGridSpacingError { get; }` - Whether PressToShape.App.ViewModels.Editor.SettingsViewModel.GridSpacingError has a message. The page shows the message only then.
- `public bool CanApply { get; }` - Whether the values can be applied: no field has an error.
- `public bool HasChanges { get; }` - Whether any value differs from the one that is in use.
- `public void Apply()` - Writes the values that differ from the ones in use. An invalid spacing is skipped. The language is switched last, so the other values are already stored when the texts refresh.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IFileAssociation`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PaletteSettingsServices`
- Depends on (constructor) `PressToShape.App.Workspace.AutosavePreferences`
- Depends on (constructor) `PressToShape.App.Workspace.PenPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.SnapPreferences`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.Tests.SettingsViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Editor.CanvasSettingsPageViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.GeneralSettingsPageViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.SnappingSettingsPageViewModel`

## SimplifyBarViewModel (class)

`internal partial sealed class SimplifyBarViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/SimplifyBarViewModel.cs:10-57`

The bar over the canvas while Simplify is open: the strength, the node count, Apply and Cancel.

**Members**

- `public IAsyncRelayCommand ApplyCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.Apply`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.Apply.
- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SimplifyBarViewModel.Cancel.
- `public SimplifyBarViewModel(SimplifySession session, ILocalizer localizer)` - _(no documentation)_
- `public bool IsVisible { get; }` - _(no documentation)_
- `public double Strength { get; set; }` - The strength in percent, as the slider holds it.
- `public string NodesText { get; }` - _(no documentation)_
- `public bool TryCancel()` - Closes the bar without a change. False if it was not open.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.SimplifySession`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## SliderTargetType (enum)

`internal enum SliderTargetType`

Source: `src/PressToShape.App/ViewModels/Editor/PropertiesViewModel.Drag.cs:8-18`

The values the settings bar of the tablet changes with a slider.

**Members**

- `public StrokeWidth` - _(no documentation)_
- `public Opacity` - _(no documentation)_
- `public FontSize` - _(no documentation)_
- `public BrushWidth` - _(no documentation)_
- `public BrushSmoothing` - _(no documentation)_
- `public SketchSize` - _(no documentation)_
- `public EraserSize` - _(no documentation)_
- `public KnifeGap` - _(no documentation)_

## SnappingSettingsPageViewModel (class)

`internal sealed class SnappingSettingsPageViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/SnappingSettingsPageViewModel.cs:4-7`

The page of the settings window for the Snapping category. It only gives its view the values of the PressToShape.App.ViewModels.Editor.SettingsViewModel.

**Members**

- `public SnappingSettingsPageViewModel(SettingsViewModel settings)` - The page of the settings window for the Snapping category. It only gives its view the values of the PressToShape.App.ViewModels.Editor.SettingsViewModel.
- `public SettingsViewModel Settings { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## StartRequest (record)

`internal sealed record StartRequest : IEquatable<StartRequest>`

Source: `src/PressToShape.App/ViewModels/Editor/StartRequest.cs:10-26`

What the desktop app was started with.

**Members**

- `public StartRequest(IReadOnlyList<string> Paths, bool OffersRecovery)` - What the desktop app was started with.
- `public bool OffersRecovery { get; init; }` - Whether waiting recovery copies are offered. A window that the app opened itself does not.
- `public IReadOnlyList<string> Paths { get; init; }` - The full paths of the drawings to open, in the given order.
- `public string OpenedByAppArgument` - The argument with which the app starts a window of its own. It is not a path.
- `public StartRequest None { get; }` - _(no documentation)_
- `public StartRequest FromArguments(IReadOnlyList<string> arguments)` - Reads the command line. A relative path counts from the folder the app is started in.

## StatusBarViewModel (class)

`internal partial sealed class StatusBarViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/StatusBarViewModel.cs:13-172`

Status bar of both layouts: selection summary and the busy text on the left, zoom controls on the right.

**Members**

- `public IRelayCommand ActivateHandToolCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.StatusBarViewModel.ActivateHandTool`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.StatusBarViewModel.ActivateHandTool.
- `public StatusBarViewModel(EditorState state, ILocalizer localizer, Action fitToWindow, PathEditor? pathEditing = null, ImageImport? images = null)` - _(no documentation)_
- `public bool IsBusy { get; }` - Whether pictures, a path operation or the result of a live shape are being worked on in the background.
- `public string BusyText { get; }` - The translated text shown while PressToShape.App.ViewModels.Editor.StatusBarViewModel.IsBusy.
- `public bool PenOnly { get; set; }` - Whether only the pen draws.
- `public bool ShowGrid { get; set; }` - Whether the grid is shown. Setting it changes the user setting, so the menu and the other status bar follow.
- `public bool SnapToGrid { get; set; }` - Whether points snap to the grid lines.
- `public bool SnapToObjects { get; set; }` - Whether points snap to the edges, centers and nodes of other objects.
- `public bool SmartGuides { get; set; }` - Whether the smart guides (distance labels, equal spacing, equal size, path points) are on.
- `public bool ShowGuides { get; set; }` - Whether the ruler guides are shown and snapped to.
- `public NumberFieldViewModel GridSpacingField { get; }` - The grid spacing box. A value outside PressToShape.App.Workspace.SnapPreferences.MinSpacing to PressToShape.App.Workspace.SnapPreferences.MaxSpacing or text that is no number is refused and the old value comes back.
- `public string SelectionSummary { get; }` - The translated selection text: "Nothing selected", "1 selected" or "N selected".
- `public string PathLengthText { get; }` - Path length of the selection, for example "Path length: 2,480.6 px". Empty until selections exist.
- `public bool ShowPathLength { get; }` - _(no documentation)_
- `public double ZoomPercent { get; }` - _(no documentation)_
- `public string ZoomText { get; }` - The zoom as shown in the status bar, for example "100%" or "133.33%".
- `public IReadOnlyList<ZoomPresetViewModel> ZoomPresets { get; }` - The zoom values offered in the drop-down. Each entry carries its own command.
- `public IRelayCommand ZoomInCommand { get; }` - _(no documentation)_
- `public IRelayCommand ZoomOutCommand { get; }` - _(no documentation)_
- `public IRelayCommand FitToWindowCommand { get; }` - _(no documentation)_
- `public IRelayCommand<double> SetZoomCommand { get; }` - _(no documentation)_
- `public string FormatZoom(double percent, CultureInfo culture)` - Formats a zoom value with the decimal separator of the given culture, for example "80.75%" or "80,75%".

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.ImageImport`
- Depends on (constructor) `PressToShape.App.Workspace.PathEditor`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## SwatchesViewModel (class)

`internal partial sealed class SwatchesViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/SwatchesViewModel.cs:11-44`

The fill and stroke squares of the tool column. They show and change what the Appearance section of the Properties panel does (the selection, or the next shapes when nothing is selected) through the PressToShape.App.ViewModels.Editor.PropertiesViewModel, so there is one source of truth.

**Members**

- `public SwatchesViewModel(PropertiesViewModel properties)` - _(no documentation)_
- `public IRelayCommand ResetColorsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SwatchesViewModel.ResetColors`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SwatchesViewModel.ResetColors.
- `public IRelayCommand SwapColorsCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.SwatchesViewModel.SwapColors`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.SwatchesViewModel.SwapColors.
- `public PropertiesViewModel Properties { get; }` - The fill and stroke fields, the recent colors and the palette that the pickers of the squares use.
- `public bool IsEnabled { get; }` - Whether there are a fill and a stroke to edit.

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.ViewModels.Editor.ToolboxViewModel`

## ToolItemViewModel (class)

`internal partial sealed class ToolItemViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/ToolItemViewModel.cs:10-37`

One button of the tool column.

**Members**

- `public IRelayCommand SelectCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ToolItemViewModel.Select`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ToolItemViewModel.Select.
- `public ToolItemViewModel(ILocalizer localizer, ToolDefinition definition, IRelayCommand<Tool> selectCommand, bool isActive)` - _(no documentation)_
- `public ToolDefinition Definition { get; }` - _(no documentation)_
- `public string Name { get; }` - The translated tool name.
- `public string ToolTip { get; }` - The translated name with the shortcut key, such as "Select (V)".
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public bool IsActive { get; set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.ToolDefinition`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ToolMenuEntry`

## ToolboxViewModel (class)

`internal partial sealed class ToolboxViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Editor/ToolboxViewModel.cs:13-83`

State of the tool column: tool list, active tool, shortcut lookup, and the color squares below the tools.

**Members**

- `public IRelayCommand<Tool> SelectToolCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ToolboxViewModel.SelectTool(PressToShape.App.Workspace.Tool)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.ToolboxViewModel.SelectTool.
- `public ToolboxViewModel(EditorState state, ILocalizer localizer, SwatchesViewModel? swatches = null)` - _(no documentation)_
- `public IReadOnlyList<ToolItemViewModel> Tools { get; }` - All tools in display order.
- `public IReadOnlyList<ToolItemViewModel> VisibleTools { get; private set; }` - _(no documentation)_
- `public SwatchesViewModel? Swatches { get; }` - _(no documentation)_
- `public Tool ActiveTool { get; }` - _(no documentation)_
- `public bool TrySelectByKey(char key)` - Selects the tool for a shortcut key. Returns false if the key has no tool.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.SwatchesViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ToolMenuViewModel`

## ZoomPresetViewModel (class)

`internal sealed class ZoomPresetViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/ZoomPresetViewModel.cs:8-23`

One entry of the zoom drop-down. It carries its own command so the menu needs no parent lookup.

**Members**

- `public ZoomPresetViewModel(double percent, Action apply)` - _(no documentation)_
- `public double Percent { get; }` - _(no documentation)_
- `public string Text { get; }` - _(no documentation)_
- `public ICommand SelectCommand { get; }` - _(no documentation)_

## ZoomViewModel (class)

`internal partial sealed class ZoomViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Editor/ZoomViewModel.cs:13-59`

The zoom as the user sees it: the text, the preset list and the commands. Shared by the desktop status bar and the tablet toolbar.

**Members**

- `public IRelayCommand FitToWindowCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ZoomViewModel.FitToWindow`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ZoomViewModel.FitToWindow.
- `public IRelayCommand<double> SetZoomCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ZoomViewModel.SetZoom(System.Double)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Editor.ZoomViewModel.SetZoom.
- `public IRelayCommand ZoomInCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ZoomViewModel.ZoomIn`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ZoomViewModel.ZoomIn.
- `public IRelayCommand ZoomOutCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Editor.ZoomViewModel.ZoomOut`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Editor.ZoomViewModel.ZoomOut.
- `public ZoomViewModel(EditorState state, ILocalizer localizer, Action fitToWindow)` - _(no documentation)_
- `public double ZoomPercent { get; }` - _(no documentation)_
- `public string ZoomText { get; }` - The zoom as shown to the user, for example "100%" or "133.33%".
- `public IReadOnlyList<ZoomPresetViewModel> ZoomPresets { get; }` - The zoom values offered in the drop-down. Each entry carries its own command.
- `public string FormatZoom(double percent, CultureInfo culture)` - Formats a zoom value with the decimal separator of the given culture, for example "80.75%" or "80,75%".

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
