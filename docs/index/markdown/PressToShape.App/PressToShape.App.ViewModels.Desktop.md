# PressToShape.App.ViewModels.Desktop

Project: PressToShape.App

## AboutViewModel (class)

`internal partial sealed class AboutViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Desktop/AboutViewModel.cs:12-40`

The content of the About dialog. The texts are read once, because the dialog is short-lived and nothing can change the language while it is open.

**Members**

- `public IAsyncRelayCommand OpenManualCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenManualAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenManualAsync.
- `public IAsyncRelayCommand OpenNoticesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenNoticesAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenNoticesAsync.
- `public IAsyncRelayCommand OpenRepositoryCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenRepositoryAsync`)_ - Gets an CommunityToolkit.Mvvm.Input.IAsyncRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.AboutViewModel.OpenRepositoryAsync.
- `public AboutViewModel(ILocalizer localizer, LinkOpener links, string? nightlyTag, string? commit)` - _(no documentation)_
- `public string Name { get; }` - The product name, which is not translated.
- `public string Version { get; }` - _(no documentation)_
- `public string License { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.LinkOpener`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## DesktopShellViewModel (class)

`internal partial sealed class DesktopShellViewModel : EditorShellViewModel`

Source: `src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs:14-80`

Root of the desktop layout. Adds the menu bar, the toolbar and the status bar to what every shell has (see PressToShape.App.ViewModels.Editor.EditorShellViewModel).

**Members**

- `public IRelayCommand ActualSizeCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ActualSize`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ActualSize.
- `public IRelayCommand FitArtboardCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.FitArtboard`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.FitArtboard.
- `public IRelayCommand QuitCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.Quit`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.Quit.
- `public IRelayCommand TogglePropertiesCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ToggleProperties`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ToggleProperties.
- `public IRelayCommand ToggleRulersCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ToggleRulers`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ToggleRulers.
- `public IRelayCommand ZoomInCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomIn`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomIn.
- `public IRelayCommand ZoomOutCommand { get; }` _(generated from `M:PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomOut`)_ - Gets an CommunityToolkit.Mvvm.Input.IRelayCommand instance wrapping PressToShape.App.ViewModels.Desktop.DesktopShellViewModel.ZoomOut.
- `public DesktopShellViewModel(IAppShutdown shutdown, ILocalizer localizer, FileServices services, HelpServices? help = null)` - _(no documentation)_
- `public MenuBarViewModel MenuBar { get; }` - _(no documentation)_
- `public ICommand? UserManualCommand { get; private set; }` - Opens the manual (menu item and F1). null without help services.
- `public PanelPreferences Panels { get; }` - Visibility and wanted width of the Properties panel.
- `public ToolbarViewModel Toolbar { get; }` - _(no documentation)_
- `public StatusBarViewModel StatusBar { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.FileServices`
- Depends on (constructor) `PressToShape.App.Services.HelpServices`
- Depends on (constructor) `PressToShape.App.Services.IAppShutdown`
- Inherits `PressToShape.App.ViewModels.Editor.EditorShellViewModel`

## MenuBarViewModel (class)

`internal sealed class MenuBarViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs:19-289`

The complete menu structure. The File actions, the Edit actions, the group, arrange, lock and hide items, the Layer menu, Quit, the zoom items, the Window items the languages and, where the layout passes them, the Help items have behavior. Everything else has no command and is therefore disabled until its feature exists.

**Members**

- `public MenuBarViewModel(EditorState state, IAppShutdown shutdown, ILocalizer localizer, Action<InspectorTab> showTab, PanelPreferences panels, Action fitToWindow, FileMenuCommands files, EditMenuCommands edit, ObjectMenuCommands objects, LayerMenuCommands layers, PathMenuCommands paths, RecentFiles recent, ICommand undo, ICommand redo, ICommand? preferences = null, LiveShapeMenuCommands? liveShapes = null, GeneratorMenuCommands? generators = null, GeneratorBarPreferences? bar = null, MirrorMenuCommands? mirrors = null, MaskMenuCommands? masks = null, HelpMenuCommands? help = null)` - _(no documentation)_
- `public IReadOnlyList<MenuItemViewModel> Menus { get; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IAppShutdown`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.EditMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.FileMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.GeneratorMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.HelpMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.LayerMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.LiveShapeMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MaskMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MirrorMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ObjectMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PathMenuCommands`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Depends on (constructor) `PressToShape.App.Workspace.GeneratorBarPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.PanelPreferences`
- Depends on (constructor) `PressToShape.App.Workspace.RecentFiles`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## MenuItemViewModel (class)

`internal sealed class MenuItemViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Desktop/MenuItemViewModel.cs:15-160`

One entry of the menu bar. The header is translated and refreshes when the language changes. A leaf item without a command is disabled. A submenu is always enabled so it can be opened and its (possibly disabled) items inspected. A separator is rendered with the header "-".

**Members**

- `public string SeparatorHeader` - _(no documentation)_
- `public string Header { get; }` - The shown header: the translation of the message id, or a fixed text for language names.
- `public string PlainHeader { get; }` - The header without the Alt-key underscore, for a menu that has no Alt keys, such as the actions panel of the tablet layout. A single underscore marks the key and is dropped, a double underscore is one underscore. A fixed text (a file or language name) is data and stays as it is.
- `public string? Gesture { get; }` - Shortcut text shown next to the item. Display only.
- `public string? ToolTip { get; }` - Tooltip text, or null. Not translated: it is used for data such as a folder path.
- `public ICommand? Command { get; }` - _(no documentation)_
- `public IReadOnlyList<MenuItemViewModel> Children { get; }` - _(no documentation)_
- `public bool IsSeparator { get; }` - _(no documentation)_
- `public bool IsEnabled { get; }` - A submenu is always enabled. A leaf item is enabled while its command can execute, and an item without a command is disabled.
- `public bool IsCheckable { get; }` - True for items that show a check state, such as the languages in the Language submenu.
- `public bool IsChecked { get; set; }` - The check state. Setting it has no effect: the item's command changes the state, and the state is then read again.
- `public MenuItemViewModel Item(ILocalizer localizer, string header, string? gesture = null, ICommand? command = null)` - A menu item whose header is a message id (an English text, usually with an Alt-key underscore).
- `public MenuItemViewModel Submenu(ILocalizer localizer, string header, params MenuItemViewModel[] children)` - _(no documentation)_
- `public MenuItemViewModel Submenu(ILocalizer localizer, string header, ObservableCollection<MenuItemViewModel> children)` - A submenu whose items are replaced while the app runs, such as Open Recent. The caller changes the collection, and the menu follows. Give it at least one item at all times so the submenu stays enabled.
- `public MenuItemViewModel Fixed(ILocalizer localizer, string text, ICommand command, string? toolTip = null)` - An item with a fixed, untranslated text, for data such as a file name, and an optional tooltip.
- `public MenuItemViewModel Separator(ILocalizer localizer)` - _(no documentation)_
- `public MenuItemViewModel Toggle(ILocalizer localizer, string header, string? gesture, ICommand command, Func<bool> isChecked)` - A checkable item with a translated header (a message id) and an optional shortcut text, for a switch such as Show Grid. The command changes the state. Call PressToShape.App.ViewModels.Desktop.MenuItemViewModel.RefreshChecked when the state changes from somewhere else.
- `public void RefreshChecked()` - Reads the check state again. For a state that was changed by something other than this item's command.
- `public MenuItemViewModel Checkable(ILocalizer localizer, string fixedHeader, ICommand command, Func<bool> isChecked)` - A checkable item with a fixed, untranslated header, for language names such as "Deutsch".
- `internal string RemoveMnemonic(string text)` - Removes the mnemonic marker of a menu text: "_Save" gives "Save", "Save __ As" gives "Save _ As".
- `public MenuItemViewModel[] LanguageItems(ILocalizer localizer)` - One checkable item for every language of the app, named in its own language. Choosing one switches the language.
- `public IEnumerable<MenuItemViewModel> Descendants()` - All items of this item and its descendants.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.ActionViewModel`

## ToolbarButtonViewModel (class)

`internal sealed class ToolbarButtonViewModel : LocalizedViewModel`

Source: `src/PressToShape.App/ViewModels/Desktop/ToolbarButtonViewModel.cs:8-36`

A toolbar button. Without a command it is disabled until its feature exists.

**Members**

- `public ToolbarButtonViewModel(ILocalizer localizer, string name, MaterialIconKind icon, ICommand? command = null)` - _(no documentation)_
- `public string Name { get; }` - The translated name, used as the tooltip and as the accessible name.
- `public MaterialIconKind Icon { get; }` - _(no documentation)_
- `public ICommand? Command { get; }` - _(no documentation)_
- `public bool IsEnabled { get; }` - Enabled while the command can execute. A button without a command is disabled.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherits `PressToShape.App.ViewModels.LocalizedViewModel`

## ToolbarViewModel (class)

`internal sealed class ToolbarViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/Desktop/ToolbarViewModel.cs:19-145`

The toolbar groups from the mockup, left to right: file actions, history, tool toggles, horizontal alignment with its "Align to" choice, transform buttons, vertical alignment, other actions, path operations and grouping. Position and size are edited in the Properties panel. The file, history, transform, align, distribute, export, path and group buttons work. The Select and Node toggles are wired to the active tool.

**Members**

- `public ToolbarViewModel(EditorState state, ILocalizer localizer, ICommand undo, ICommand redo, ObjectMenuCommands objects, PathMenuCommands paths, MirrorMenuCommands? mirrors = null, FileMenuCommands? files = null)` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> FileActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> HistoryActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> HorizontalAlignActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> TransformActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> VerticalAlignActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> OtherActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> PathActions { get; }` - _(no documentation)_
- `public IReadOnlyList<ToolbarButtonViewModel> GroupActions { get; }` - _(no documentation)_
- `public AlignTargetViewModel AlignTo { get; }` - The "Align to" dropdown next to the align buttons.
- `public bool IsSelectToolActive { get; set; }` - Two-way for the Select toggle. Unchecking has no effect, because one tool is always active.
- `public bool IsNodeToolActive { get; set; }` - Two-way for the Node toggle. Unchecking has no effect, because one tool is always active.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.FileMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.MirrorMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.ObjectMenuCommands`
- Depends on (constructor) `PressToShape.App.ViewModels.Editor.PathMenuCommands`
- Depends on (constructor) `PressToShape.App.Workspace.EditorState`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`
