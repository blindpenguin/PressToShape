# PressToShape.App.ViewModels.Tablet

Project: PressToShape.App

## ActionViewModel (class)

`internal sealed class ActionViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:66-119`

One button of the actions panel. It takes its text, availability and check state from a menu item. Its command closes the panel and then runs the command of the item, so that a dialog opens with the panel already gone.

**Members**

- `public ActionViewModel(ILocalizer localizer, MenuItemViewModel item, ActionsTabViewModel tab, ActionsSectionViewModel section, Action close)` - _(no documentation)_
- `public MenuItemViewModel Item { get; }` - The menu item that gives the button its text, availability and check state.
- `public string Label { get; }` - _(no documentation)_
- `public string AccessibleName { get; }` - The label, with the heading in front where the tab has the same label twice (Union and the other operations).
- `public bool IsCheckable { get; }` - _(no documentation)_
- `public bool IsChecked { get; }` - _(no documentation)_
- `public IRelayCommand Command { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Desktop.MenuItemViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ActionsTabViewModel`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## ActionsPanelViewModel (class)

`internal partial sealed class ActionsPanelViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/ActionsPanelViewModel.cs:19-199`

The actions panel of the tablet layout, opened by the "..." button: six tabs with headings and buttons that run the commands of the desktop menus. There is no Open and Save (the drawings are kept in the gallery), no Quit (an Android app is left with the Back button) and no list of recent files (their references do not survive a restart). The tab that was used last is kept while the app runs.

**Members**

- `public IRelayCommand<ActionsTabViewModel> SelectTabCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.SelectTab(PressToShape.App.ViewModels.Tablet.ActionsTabViewModel)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.SelectTab.
- `public IRelayCommand ToggleCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.Toggle`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel.Toggle.
- `public ActionsPanelViewModel(ILocalizer localizer, FileMenuCommands files, EditMenuCommands edit, ObjectMenuCommands objects, PathMenuCommands paths, ICommand? preferences = null, LiveShapeMenuCommands? liveShapes = null, GeneratorMenuCommands? generators = null, GeneratorBarPreferences? bar = null, MirrorMenuCommands? mirrors = null, MaskMenuCommands? masks = null, LayerMenuCommands? layers = null, ICommand? saveCopy = null, ICommand? takePhoto = null)` - _(no documentation)_
- `public IReadOnlyList<ActionsTabViewModel> Tabs { get; }` - _(no documentation)_
- `public ActionsTabViewModel CurrentTab { get; private set; }` - _(no documentation)_
- `public bool IsOpen { get; private set; }` - _(no documentation)_
- `public void Close()` - Closes the panel. Nothing happens if it is not open.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.EditMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.FileMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.GeneratorMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.LayerMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.LiveShapeMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MaskMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MirrorMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ObjectMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PathMenuCommands`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorBarPreferences`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`

## ActionsSectionDefinition (record)

`internal sealed record ActionsSectionDefinition : IEquatable<ActionsSectionDefinition>`

Source: `src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:13-13`

What one heading of a tab holds. The title is looked up with the localizer each time, so it follows the language.

**Members**

- `public ActionsSectionDefinition(Func<ILocalizer, string> Title, params MenuItemViewModel[] Items)` - What one heading of a tab holds. The title is looked up with the localizer each time, so it follows the language.
- `public MenuItemViewModel[] Items { get; init; }` - _(no documentation)_
- `public Func<ILocalizer, string> Title { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`

## ActionsSectionViewModel (class)

`internal sealed class ActionsSectionViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:43-60`

A heading of a tab with its buttons.

**Members**

- `public ActionsSectionViewModel(ILocalizer localizer, ActionsSectionDefinition definition, ActionsTabViewModel tab, Action close)` - _(no documentation)_
- `public string Title { get; }` - _(no documentation)_
- `public IReadOnlyList<ActionViewModel> Actions { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ActionsSectionDefinition`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ActionsTabViewModel`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionViewModel`

## ActionsTabViewModel (class)

`internal partial sealed class ActionsTabViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/ActionsTabViewModel.cs:16-40`

One tab of the actions panel: its title and its headings with their buttons.

**Members**

- `public ActionsTabViewModel(ILocalizer localizer, Func<ILocalizer, string> title, Action close, params ActionsSectionDefinition[] sections)` - _(no documentation)_
- `public string Title { get; }` - _(no documentation)_
- `public bool IsCurrent { get; set; }` - _(no documentation)_
- `public IReadOnlyList<ActionsSectionViewModel> Sections { get; }` - _(no documentation)_
- `public IEnumerable<ActionViewModel> Actions { get; }` - The buttons of all headings, in the order they are shown.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`

## BarContentType (enum)

`internal enum BarContentType`

Source: `src/PressToShape.App/ViewModels/Tablet/SettingsBarViewModel.cs:13-24`

What the settings bar is about.

**Members**

- `public None` - _(no documentation)_
- `public Node` - _(no documentation)_
- `public Brush` - _(no documentation)_
- `public Sketch` - _(no documentation)_
- `public Eraser` - _(no documentation)_
- `public Knife` - _(no documentation)_
- `public Text` - _(no documentation)_
- `public Object` - _(no documentation)_
- `public NextShape` - _(no documentation)_

## BarNumberViewModel (class)

`internal sealed class BarNumberViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/BarNumberViewModel.cs:11-67`

A number of the settings bar: a button with the value, which opens a popup with a slider and the field to type it. The slider covers the practical range; a typed value has the range of the field.

**Members**

- `public BarNumberViewModel(PropertiesViewModel properties, NumberFieldViewModel field, SliderTargetType target, double minimum, double maximum, string unit)` - _(no documentation)_
- `public NumberFieldViewModel Field { get; }` - _(no documentation)_
- `public double Minimum { get; }` - _(no documentation)_
- `public double Maximum { get; }` - _(no documentation)_
- `public double SliderValue { get; }` - _(no documentation)_
- `public string Display { get; }` - What the button shows: the value with its unit, or a dash for different values.
- `public void BeginDrag()` - _(no documentation)_
- `public void Preview(double value)` - _(no documentation)_
- `public void EndDrag()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.NumberFieldViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## CrashReportDialogHost (class)

`internal sealed class CrashReportDialogHost : OverlayDialogHost<CrashReportViewModel>`

Source: `src/PressToShape.App/ViewModels/Tablet/CrashReportDialogHost.cs:7-15`

Shows the crash message inside the layout. It is closed by Close or the Back button (dismiss).

**Members**

- `protected IDisposable Subscribe(CrashReportViewModel viewModel, Action close)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Injected into `PressToShape.App.Services.OverlayCrashDialogs`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## DocumentSettingsDialogHost (class)

`internal sealed class DocumentSettingsDialogHost : OverlayDialogHost<DocumentSettingsViewModel>`

Source: `src/PressToShape.App/ViewModels/Tablet/DocumentSettingsDialogHost.cs:7-15`

Shows the Document Settings dialog inside the layout. It is closed by Apply, Cancel or the Back button (dismiss).

**Members**

- `protected IDisposable Subscribe(DocumentSettingsViewModel viewModel, Action close)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Injected into `PressToShape.App.Services.OverlayDocumentSettingsDialogs`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## EventSubscription (class)

`internal sealed class EventSubscription : IDisposable`

Source: `src/PressToShape.App/ViewModels/Tablet/EventSubscription.cs:6-9`

Ends an event subscription when it is disposed.

**Members**

- `public EventSubscription(Action unsubscribe)` - Ends an event subscription when it is disposed.
- `public void Dispose()` - _(no documentation)_

## ExportDialogHost (class)

`internal sealed class ExportDialogHost : OverlayDialogHost<ExportViewModel>`

Source: `src/PressToShape.App/ViewModels/Tablet/ExportDialogHost.cs:7-15`

Shows the export dialog inside the layout. It is closed by Export, Cancel or the Back button (dismiss).

**Members**

- `protected IDisposable Subscribe(ExportViewModel viewModel, Action close)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Injected into `PressToShape.App.Services.OverlayExportDialogs`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## FavoriteToolsViewModel (class)

`internal partial sealed class FavoriteToolsViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/FavoriteToolsViewModel.cs:12-47`

The favorite tools that float over the left side of the tablet canvas: the set of the active layer type.

**Members**

- `public FavoriteToolsViewModel(ToolboxViewModel toolbox, EditorState state, ToolFavorites favorites)` - _(no documentation)_
- `public IReadOnlyList<ToolItemViewModel> Items { get; private set; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ToolboxViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.ToolFavorites`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## GalleryItemViewModel (class)

`internal partial sealed class GalleryItemViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/GalleryItemViewModel.cs:11-90`

One tile of the gallery: a drawing with its picture and what can be done with it.

**Members**

- `public GalleryItemViewModel(ILocalizer localizer, DrawingEntry entry, string name, Func<GalleryItemViewModel, Task> open, Func<GalleryItemViewModel, Task> rename, Func<GalleryItemViewModel, Task> duplicate, Func<GalleryItemViewModel, Task> saveCopy, Func<GalleryItemViewModel, Task> delete)` - _(no documentation)_
- `public Guid Id { get; }` - _(no documentation)_
- `public DateTimeOffset ChangedAt { get; }` - _(no documentation)_
- `public string Name { get; }` - _(no documentation)_
- `public string DateText { get; }` - The date and time of the last change, in the way of the chosen language.
- `public byte[]? Thumbnail { get; set; }` - _(no documentation)_
- `public bool IsReadable { get; set; }` - _(no documentation)_
- `public bool IsSelecting { get; set; }` - _(no documentation)_
- `public bool IsSelected { get; set; }` - _(no documentation)_
- `public string AccessibleName { get; }` - What a screen reader says for the tile.
- `public IAsyncRelayCommand OpenCommand { get; }` - _(no documentation)_
- `public IAsyncRelayCommand RenameCommand { get; }` - _(no documentation)_
- `public IAsyncRelayCommand DuplicateCommand { get; }` - _(no documentation)_
- `public IAsyncRelayCommand SaveCopyCommand { get; }` - _(no documentation)_
- `public IAsyncRelayCommand DeleteCommand { get; }` - _(no documentation)_
- `public void RefreshTexts()` - The language changed: the date is written differently.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.DrawingEntry`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## GalleryViewModel (class)

`internal partial sealed class GalleryViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/GalleryViewModel.Select.cs:14-142`

The gallery of the tablet layout: the drawings of the library, the last changed first, with New, Import and what can be done with a drawing. Opening and creating are done by the shell.

**Members**

- `public IRelayCommand CancelSelectionCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.GalleryViewModel.CancelSelection`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.GalleryViewModel.CancelSelection.
- `public IAsyncRelayCommand DeleteSelectedCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.GalleryViewModel.DeleteSelectedAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.GalleryViewModel.DeleteSelectedAsync.
- `public IAsyncRelayCommand ImportCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.GalleryViewModel.ImportAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.GalleryViewModel.ImportAsync.
- `public IAsyncRelayCommand NewCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.GalleryViewModel.NewAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.GalleryViewModel.NewAsync.
- `public IRelayCommand SelectAllCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.GalleryViewModel.SelectAll`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.GalleryViewModel.SelectAll.
- `public IRelayCommand SelectCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.GalleryViewModel.Select`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.GalleryViewModel.Select.
- `public bool IsSelecting { get; private set; }` - _(no documentation)_
- `public bool CanSelect { get; }` - _(no documentation)_
- `public int SelectedCount { get; }` - _(no documentation)_
- `public string SelectionText { get; }` - _(no documentation)_
- `public int ThumbnailSide` - The longer side of a thumbnail in pixels.
- `public GalleryViewModel(ILocalizer localizer, IDrawingLibrary library, IFileStore files, IFileDialogs dialogs, IMessageDialogs messages, MessageDialogHost questions, IDocumentExporter exporter, Func<Guid, string, Task> open, Func<Task> create, RenameDialogHost? renameHost = null, IPictureImporter? pictures = null, IPaletteStore? palettes = null, SvgLoader? svg = null)` - _(no documentation)_
- `public bool IsOpen { get; set; }` - _(no documentation)_
- `public ObservableCollection<GalleryItemViewModel> Items { get; }` - _(no documentation)_
- `public bool IsEmpty { get; }` - _(no documentation)_
- `public RenameDialogHost RenameHost { get; }` - _(no documentation)_
- `public Task Thumbnails { get; private set; }` - Done when the thumbnails of the last listing are made.
- `public string NextUntitledName()` - The name for a new drawing: "Untitled", "Untitled 2", and so on.
- `public string UniqueName(string wanted)` - The wanted name for a new drawing, with a number if another drawing has it already.
- `public void AddUnreadableCopies(IEnumerable<UnreadableCopy> copies)` - Shows these recovery copies as drawings that can only be deleted, from the next listing on.
- `public void ReleaseCopies()` - Lets go of the recovery copies and keeps them.
- `public Task RefreshAsync()` - Lists the drawings again. Thumbnails that are missing are made afterwards, see PressToShape.App.ViewModels.Tablet.GalleryViewModel.Thumbnails.
- `protected void OnLanguageRefreshed()` - _(no documentation)_
- `public Task<(Guid Id, string Name)?> AddSharedDrawingAsync(SharedDrawing drawing)` - Adds a drawing that another app asked to open, as Import does. Returns what it is in the library, or null if it was not added; the user was told why.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IDocumentExporter`
- Depends on (constructor) `PressToShape.App.Services.IDrawingLibrary`
- Depends on (constructor) `PressToShape.App.Services.IFileDialogs`
- Depends on (constructor) `PressToShape.App.Services.IFileStore`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Services.IPictureImporter`
- Depends on (constructor) `PressToShape.App.Settings.IPaletteStore`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.MessageDialogHost`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.RenameDialogHost`
- Depends on (constructor) `PressToShape.App.Workspace.SvgLoader`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel`

## MessageDialogHost (class)

`internal partial sealed class MessageDialogHost : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/MessageDialogHost.cs:13-52`

Shows message dialogs inside the layout, for a platform without windows. The layout shows PressToShape.App.ViewModels.Tablet.MessageDialogHost.Current over everything else while it is not null. Only one dialog is shown at a time: a second request waits until the first is closed.

**Members**

- `public MessageDialogViewModel? Current { get; private set; }` - _(no documentation)_
- `public bool IsOpen { get; }` - _(no documentation)_
- `public Task<int?> ShowAsync(MessageDialogViewModel dialog)` - Shows a dialog and waits for the result of the button that was chosen. Gives null if the dialog was dismissed without a choice.
- `public void Dismiss()` - Closes the dialog that is shown without a choice, for example when the Back button is pressed. Does nothing if there is none.

**Relationships**

- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.Services.OverlayMessageDialogs`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## ModifierButtonsViewModel (class)

`internal sealed class ModifierButtonsViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/ModifierButtonsViewModel.cs:11-70`

The Shift and Alt buttons of the tablet layout. They show while fingers leave the drawing alone and a drawing is open. Nothing stays on while they are hidden.

**Members**

- `public ModifierButtonsViewModel(EditorState state, GalleryViewModel gallery)` - _(no documentation)_
- `public bool IsVisible { get; }` - _(no documentation)_
- `public bool IsShiftOn { get; }` - _(no documentation)_
- `public bool IsAltOn { get; }` - _(no documentation)_
- `public void Press(ModifierType type)` - _(no documentation)_
- `public void Release(ModifierType type)` - _(no documentation)_
- `public void Cancel(ModifierType type)` - The finger was taken away without going up.
- `public void Clear()` - Turns both off, for when the app goes away.

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## NewDocumentDialogHost (class)

`internal sealed class NewDocumentDialogHost : OverlayDialogHost<NewDocumentViewModel>`

Source: `src/PressToShape.App/ViewModels/Tablet/NewDocumentDialogHost.cs:7-15`

Shows the new document dialog inside the layout. It is closed by Create, Open, Cancel or the Back button (dismiss).

**Members**

- `protected IDisposable Subscribe(NewDocumentViewModel viewModel, Action close)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Injected into `PressToShape.App.Services.OverlayNewDocumentDialogs`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## OverlayDialogHost<TViewModel> (class)

`internal abstract partial class OverlayDialogHost<TViewModel> : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/OverlayDialogHost.cs:13-54`

Shows a dialog inside the layout, for a platform without windows. The layout shows PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Current over the editor while it is not null. Only one is shown at a time: a second request waits until the first is closed.

**Members**

- `public TViewModel? Current { get; private set; }` - _(no documentation)_
- `public bool IsOpen { get; }` - _(no documentation)_
- `public Task ShowAsync(TViewModel viewModel)` - Shows the dialog and returns when the view model asks to be closed, or by PressToShape.App.ViewModels.Tablet.OverlayDialogHost`1.Dismiss.
- `public void Dismiss()` - Closes the dialog without a choice. Does nothing if nothing is shown.
- `protected IDisposable Subscribe(TViewModel viewModel, Action close)` - Calls close when the view model asks to be closed. Disposing the result ends that.

**Relationships**

- Inherited by `PressToShape.App.ViewModels.Tablet.CrashReportDialogHost`
- Inherited by `PressToShape.App.ViewModels.Tablet.DocumentSettingsDialogHost`
- Inherited by `PressToShape.App.ViewModels.Tablet.ExportDialogHost`
- Inherited by `PressToShape.App.ViewModels.Tablet.NewDocumentDialogHost`
- Inherited by `PressToShape.App.ViewModels.Tablet.RenameDialogHost`
- Inherited by `PressToShape.App.ViewModels.Tablet.SettingsDialogHost`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## PanelButtonViewModel (class)

`internal sealed class PanelButtonViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/PanelButtonViewModel.cs:12-50`

A toolbar icon that opens the floating panel with one tab, or closes it when that tab is the open one.

**Members**

- `public PanelButtonViewModel(ILocalizer localizer, InspectorTab tab, string name, MaterialIconKind icon, TabletPanelViewModel panel)` - _(no documentation)_
- `public InspectorTab Tab { get; }` - _(no documentation)_
- `public string Name { get; }` - The translated name, used as the tooltip and as the accessible name.
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public bool IsActive { get; }` - Whether the panel is open with this button's tab.
- `public ICommand ToggleCommand { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## RenameDialogHost (class)

`internal sealed class RenameDialogHost : OverlayDialogHost<RenameViewModel>`

Source: `src/PressToShape.App/ViewModels/Tablet/RenameDialogHost.cs:6-14`

Shows the rename dialog inside the layout. It is closed by its buttons or the Back button (dismiss).

**Members**

- `protected IDisposable Subscribe(RenameViewModel viewModel, Action close)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`

## RenameViewModel (class)

`internal partial sealed class RenameViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/RenameViewModel.cs:8-33`

The dialog that asks for the new name of a drawing. Its texts are in the view.

**Members**

- `public RenameViewModel(string name)` - _(no documentation)_
- `public EventHandler? CloseRequested` - Raised when the dialog is to be closed.
- `public IRelayCommand CancelCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.RenameViewModel.Cancel`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.RenameViewModel.Cancel.
- `public IRelayCommand ConfirmCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.RenameViewModel.Confirm`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.RenameViewModel.Confirm.
- `public string Name { get; set; }` - _(no documentation)_
- `public bool IsConfirmed { get; private set; }` - Whether a new name was confirmed.

**Relationships**

- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## SettingsBarViewModel (class)

`internal partial sealed class SettingsBarViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/SettingsBarViewModel.cs:30-310`

The settings bar of the tablet: the few settings that fit what is selected or which tool is active. Values and rules are those of the PressToShape.App.ViewModels.Editor.PropertiesViewModel and the PressToShape.App.Workspace.NodeEditor; this class only decides what is shown.

**Members**

- `public IRelayCommand CurveCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.Curve`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.Curve.
- `public IRelayCommand DeleteNodesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.DeleteNodes`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.DeleteNodes.
- `public IRelayCommand MakeCornerCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MakeCorner`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MakeCorner.
- `public IRelayCommand MakeSmoothCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MakeSmooth`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MakeSmooth.
- `public IRelayCommand MakeSymmetricCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MakeSymmetric`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MakeSymmetric.
- `public IRelayCommand MergeAtFirstCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MergeAtFirst`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MergeAtFirst.
- `public IRelayCommand MergeAtLastCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MergeAtLast`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MergeAtLast.
- `public IRelayCommand MergeInMiddleCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MergeInMiddle`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.MergeInMiddle.
- `public IRelayCommand MoreCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.More`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.More.
- `public IRelayCommand StraightenCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.Straighten`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.SettingsBarViewModel.Straighten.
- `public SettingsBarViewModel(EditorState state, PropertiesViewModel properties, TabletPanelViewModel panel, CanvasAreaViewModel canvas)` - _(no documentation)_
- `public EventHandler? ContextChanged` - Raised when the bar is about something else, so an open popup no longer fits.
- `public PropertiesViewModel Properties { get; }` - _(no documentation)_
- `public BarNumberViewModel StrokeWidth { get; }` - _(no documentation)_
- `public BarNumberViewModel Opacity { get; }` - _(no documentation)_
- `public BarNumberViewModel FontSize { get; }` - _(no documentation)_
- `public BarNumberViewModel BrushWidth { get; }` - _(no documentation)_
- `public BarNumberViewModel Smoothing { get; }` - _(no documentation)_
- `public BarNumberViewModel SketchSize { get; }` - _(no documentation)_
- `public BarNumberViewModel EraserSize { get; }` - _(no documentation)_
- `public BarNumberViewModel KnifeGap { get; }` - _(no documentation)_
- `public BarContentType Content { get; private set; }` - _(no documentation)_
- `public bool IsVisible { get; private set; }` - _(no documentation)_
- `public bool IsEnabled { get; private set; }` - _(no documentation)_
- `public bool ShowFillColor { get; private set; }` - _(no documentation)_
- `public bool ShowStrokeColor { get; private set; }` - _(no documentation)_
- `public bool ShowBrushColor { get; private set; }` - _(no documentation)_
- `public bool ShowSketchColor { get; private set; }` - _(no documentation)_
- `public bool ShowNode { get; }` - _(no documentation)_
- `public bool ShowBrush { get; }` - _(no documentation)_
- `public bool ShowText { get; }` - _(no documentation)_
- `public bool ShowSketch { get; }` - _(no documentation)_
- `public bool ShowEraser { get; }` - _(no documentation)_
- `public bool ShowKnife { get; }` - _(no documentation)_
- `public bool ShowStrokeWidth { get; }` - _(no documentation)_
- `public bool ShowOpacity { get; }` - _(no documentation)_
- `public bool IsCorner { get; }` - _(no documentation)_
- `public bool IsSmooth { get; }` - _(no documentation)_
- `public bool IsSymmetric { get; }` - _(no documentation)_
- `public bool CanMerge { get; }` - Whether the selected nodes can be merged, which the Merge button opens its choices for.

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Tablet.ToolMenuViewModel`

## SettingsDialogHost (class)

`internal sealed class SettingsDialogHost : OverlayDialogHost<SettingsViewModel>`

Source: `src/PressToShape.App/ViewModels/Tablet/SettingsDialogHost.cs:7-18`

Shows the settings inside the layout. They are closed by OK, by Cancel or by dismiss.

**Members**

- `public void Back()` - The Back button: goes from a page to the list, and cancels from the list. Does nothing if nothing is shown.
- `protected IDisposable Subscribe(SettingsViewModel viewModel, Action close)` - _(no documentation)_

**Relationships**

- Inherits `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Injected into `PressToShape.App.Services.OverlaySettingsDialogs`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## TabletPanelViewModel (class)

`internal partial sealed class TabletPanelViewModel : LocalizedViewModel, ICanvasPressGuard`

Source: `src/PressToShape.App/ViewModels/Tablet/TabletPanelViewModel.cs:14-135`

The panel of the tablet layout, which floats over the canvas and shows one of the inspector's tabs (Properties, Layers or History) while it is open. A toolbar icon toggles it. The shown tab is kept in PressToShape.App.ViewModels.Editor.InspectorViewModel.SelectedTab, as on the desktop.

**Members**

- `public TabletPanelViewModel(InspectorViewModel inspector, ILocalizer localizer)` - _(no documentation)_
- `public InspectorViewModel Inspector { get; }` - _(no documentation)_
- `public InspectorTab? OpenTab { get; private set; }` - _(no documentation)_
- `public bool IsPrepareRequested { get; private set; }` - _(no documentation)_
- `public bool IsPreparing { get; private set; }` - _(no documentation)_
- `public bool IsOpen { get; }` - _(no documentation)_
- `public bool IsShown { get; }` - Whether the view is laid out: while open and while it is built ahead.
- `public bool ShowsProperties { get; }` - _(no documentation)_
- `public bool ShowsLayers { get; }` - _(no documentation)_
- `public bool ShowsHistory { get; }` - _(no documentation)_
- `public string Title { get; }` - The translated name of the open tab.
- `public bool Claims(Tool tool)` - _(no documentation)_
- `public void Toggle(InspectorTab tab)` - The icon of a tab was tapped. The panel opens with that tab, shows it if another one was open, or closes if it was the open one.
- `public void Open(InspectorTab tab)` - Opens the panel with a tab, or shows that tab if another one is open. Unlike PressToShape.App.ViewModels.Tablet.TabletPanelViewModel.Toggle it never closes.
- `public void RequestPrepare()` - Asks for the Properties view to be built before it is first opened. It is built once while the app runs.
- `public void BeginPrepare()` - Starts building ahead, if it was asked for. Nothing happens while the panel is open.
- `public void EndPrepare()` - The view was laid out.
- `public void Close()` - Closes the panel. A number field that is still being typed in is applied first.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Implements `PressToShape.App.ViewModels.Editor.ICanvasPressGuard`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.Tests.SettingsBarViewModelTests.Fixture`
- Injected into `PressToShape.App.ViewModels.Tablet.PanelButtonViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`

## TabletShellViewModel (class)

`internal partial sealed class TabletShellViewModel : EditorShellViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/TabletShellViewModel.Images.cs:18-239`

Root of the tablet layout. Adds the compact toolbar, the actions panel, the tool menu and favorites, the floating panel and the in-layout message dialog to what every shell has (see PressToShape.App.ViewModels.Editor.EditorShellViewModel). The Back button goes through PressToShape.App.ViewModels.Tablet.TabletShellViewModel.RequestBackAsync.

**Members**

- `public IAsyncRelayCommand TakePhotoCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.TabletShellViewModel.TakePhotoAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.TabletShellViewModel.TakePhotoAsync.
- `public Task Receiving { get; private set; }` - Done when the pictures that arrived last were dealt with, or are left waiting.
- `public TabletShellViewModel(IAppShutdown shutdown, ILocalizer localizer, FileServices services, MessageDialogHost dialogs, IDrawingLibrary library, SettingsDialogHost? settingsHost = null, NewDocumentDialogHost? newDocumentHost = null, ExportDialogHost? exportHost = null, DocumentSettingsDialogHost? documentSettingsHost = null, IRecoveryStore? oldCopies = null, Func<string?>? takeResume = null, IIncomingQueue<PictureSource>? incoming = null, CrashReportDialogHost? crashHost = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)` - _(no documentation)_
- `public TabletToolbarViewModel Toolbar { get; }` - _(no documentation)_
- `public StatusBarViewModel StatusBar { get; }` - The status bar under the canvas: selection summary, the busy text and the zoom controls.
- `public TabletPanelViewModel Panel { get; }` - _(no documentation)_
- `public SettingsBarViewModel SettingsBar { get; }` - The bar at the top of the canvas with the settings that fit what is selected or the active tool.
- `public ActionsPanelViewModel Actions { get; }` - The actions panel that the "..." button opens.
- `public ToolMenuViewModel ToolMenu { get; }` - The menu with every tool, which the button at the left end of the status bar opens.
- `public FavoriteToolsViewModel FavoriteTools { get; }` - The favorite tools that float over the left side of the canvas.
- `public ModifierButtonsViewModel ModifierButtons { get; }` - The Shift and Alt buttons at the bottom left of the canvas.
- `public MessageDialogHost Dialogs { get; }` - The message dialog that is shown over the layout, or nothing.
- `public CrashReportDialogHost CrashHost { get; }` - The message about a crash that is shown over the layout, or nothing. The same host is given to PressToShape.App.Services.OverlayCrashDialogs.
- `public SettingsDialogHost SettingsHost { get; }` - The settings that are shown over the layout, or nothing. The same host is given to PressToShape.App.Services.OverlaySettingsDialogs.
- `public NewDocumentDialogHost NewDocumentHost { get; }` - The new document dialog that is shown over the layout, or nothing. The same host is given to PressToShape.App.Services.OverlayNewDocumentDialogs.
- `public ExportDialogHost ExportHost { get; }` - The export dialog that is shown over the layout, or nothing. The same host is given to PressToShape.App.Services.OverlayExportDialogs.
- `public DocumentSettingsDialogHost DocumentSettingsHost { get; }` - The Document Settings dialog that is shown over the layout, or nothing. The same host is given to PressToShape.App.Services.OverlayDocumentSettingsDialogs.
- `public GalleryViewModel Gallery { get; }` - The drawings, shown over the editor while no drawing is open.
- `public string DocumentName { get; }` - The name of the open drawing.
- `protected bool OffersAutosave { get; }` - _(no documentation)_
- `public bool IsDirty { get; }` - Never: the drawings are saved by themselves.
- `public Task AutosaveTickAsync()` - Looks for changes to protect. The view calls this about once a second; no failure escapes.
- `public void FlushAutosave()` - Saves the drawing before returning, for when the system may end the app. No failure escapes.
- `public void ReleaseAutosave()` - Saves the drawing and lets go of the old copies, when this shell is replaced by another one in the same process.
- `public string? CaptureResumeState()` - The text to keep for the case that the system ends the app, or null when no drawing is open. The drawing is saved first, so a new one has its place in the library.
- `internal void StartNewDrawing((double Width, double Height)? size)` - Shows an empty drawing with the next free name. It gets its place in the library with its first change.
- `protected Task StartAsync()` - The start: the copies of earlier versions become drawings, and the gallery is shown.
- `protected Task CreateDocumentAsync()` - New: asks for the size, closes the open drawing and shows an empty one.
- `public Task<bool> RequestBackAsync()` - The Back button was pressed (after the view closed a menu of the status bar, if one was open). It closes the topmost thing that is open and stops there: a message dialog (as Cancel), the message about a crash, the rename dialog, the export and the Document Settings dialog, the new document dialog, the settings (a page goes back to the list, the list cancels), select mode of the gallery, the ring menu, the actions panel, the panel. Only when none of them is open does it do what PressToShape.App.ViewModels.Tablet.TabletShellViewModel.RequestLeaveAsync does.
- `public Task<bool> TryRequestBackAsync()` - Like PressToShape.App.ViewModels.Tablet.TabletShellViewModel.RequestBackAsync, but a failure does not escape: it is reported to the user and the app stays. The view calls this from an async void handler, where an exception would end the app.
- `public Task<bool> RequestLeaveAsync()` - Leaving was asked for. While a dialog is open, it is closed and the app stays. With a drawing open, the drawing is saved and the gallery is shown. In the gallery the app is left, without a question, because nothing is unsaved there.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.FileServices`
- Depends on (constructor) `PressToShape.App.Services.IAppShutdown`
- Depends on (constructor) `PressToShape.App.Services.IDrawingLibrary`
- Depends on (constructor) `PressToShape.App.Services.IIncomingQueue<T>`
- Depends on (constructor) `PressToShape.App.Services.IRecoveryStore`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.CrashReportDialogHost`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.DocumentSettingsDialogHost`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ExportDialogHost`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.MessageDialogHost`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.NewDocumentDialogHost`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.SettingsDialogHost`
- Inherits `PressToShape.App.ViewModels.Editor.EditorShellViewModel`

## TabletToolbarViewModel (class)

`internal sealed class TabletToolbarViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Tablet/TabletToolbarViewModel.cs:19-84`

The compact toolbar of the tablet layout: the gallery button, the name of the drawing, undo and redo, Duplicate and Delete, the icons that open the panel, the zoom, and the "..." button. Everything else of the desktop toolbar and menu bar is in the actions panel that it opens.

**Members**

- `public TabletToolbarViewModel(ILocalizer localizer, EditorShellViewModel shell, ICommand undo, ICommand redo, ActionsPanelViewModel actions, TabletPanelViewModel panel, ICommand gallery)` - _(no documentation)_
- `public string DocumentTitle { get; }` - The name of the open drawing.
- `public ToolbarButtonViewModel GalleryButton { get; }` - Saves the drawing and shows the gallery.
- `public ToolbarButtonViewModel UndoButton { get; }` - _(no documentation)_
- `public ToolbarButtonViewModel RedoButton { get; }` - _(no documentation)_
- `public ToolbarButtonViewModel DuplicateButton { get; }` - Duplicates the selection. Enabled only while something is selected.
- `public ToolbarButtonViewModel DeleteButton { get; }` - Deletes the selection (one undo step). Enabled only while something is selected.
- `public IReadOnlyList<PanelButtonViewModel> PanelButtons { get; }` - The icons that open the panel: Properties, Layers, History.
- `public ActionsPanelViewModel Actions { get; }` - The actions panel that the "..." button opens.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.EditorShellViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## ToolMenuEntry (record)

`internal sealed record ToolMenuEntry : IEquatable<ToolMenuEntry>`

Source: `src/PressToShape.App/ViewModels/Tablet/ToolMenuViewModel.cs:16-16`

One tool in the tool menu. PressToShape.App.ViewModels.Tablet.ToolMenuEntry.IsPinned says whether it is a favorite.

**Members**

- `public ToolMenuEntry(ToolItemViewModel Tool, bool IsPinned)` - One tool in the tool menu. PressToShape.App.ViewModels.Tablet.ToolMenuEntry.IsPinned says whether it is a favorite.
- `public bool IsPinned { get; init; }` - _(no documentation)_
- `public ToolItemViewModel Tool { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ToolItemViewModel`

## ToolMenuSection (record)

`internal sealed record ToolMenuSection : IEquatable<ToolMenuSection>`

Source: `src/PressToShape.App/ViewModels/Tablet/ToolMenuViewModel.cs:19-19`

A titled group of the tool menu with the entries that the search left.

**Members**

- `public ToolMenuSection(string Title, IReadOnlyList<ToolMenuEntry> Entries)` - A titled group of the tool menu with the entries that the search left.
- `public IReadOnlyList<ToolMenuEntry> Entries { get; init; }` - _(no documentation)_
- `public string Title { get; init; }` - _(no documentation)_

## ToolMenuViewModel (class)

`internal partial sealed class ToolMenuViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Tablet/ToolMenuViewModel.cs:25-150`

The tool menu that the button at the left end of the tablet status bar opens: every tool of the active layer type, a search, and the edit mode for the favorites. It selects tools through PressToShape.App.ViewModels.Editor.ToolboxViewModel; the favorites are in PressToShape.App.Workspace.ToolFavorites.

**Members**

- `public IRelayCommand<ToolMenuEntry> PickCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.Pick(PressToShape.App.ViewModels.Tablet.ToolMenuEntry)`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand`1 instance wrapping PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.Pick.
- `public IRelayCommand ToggleEditCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ToggleEdit`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ToggleEdit.
- `public IRelayCommand ToggleOpenCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ToggleOpen`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Tablet.ToolMenuViewModel.ToggleOpen.
- `public ToolMenuViewModel(ToolboxViewModel toolbox, EditorState state, ToolFavorites favorites, ILocalizer localizer, SettingsBarViewModel colors)` - _(no documentation)_
- `public SettingsBarViewModel Colors { get; }` - What the color buttons beside the menu button show. It is the view model of the settings bar, which holds their rules.
- `public bool IsOpen { get; private set; }` - _(no documentation)_
- `public string SearchText { get; set; }` - _(no documentation)_
- `public bool IsEditing { get; private set; }` - _(no documentation)_
- `public bool IsFull { get; private set; }` - _(no documentation)_
- `public IReadOnlyList<ToolMenuSection> Groups { get; private set; }` - _(no documentation)_
- `public bool HasNoMatch { get; }` - _(no documentation)_
- `public MaterialIconKind ActiveIcon { get; }` - The icon of the active tool, which the menu button shows.
- `public void Close()` - Ends the menu. The search, the edit mode and the message do not stay for the next time.
- `protected void OnLanguageRefreshed()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ToolboxViewModel`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.ToolFavorites`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
