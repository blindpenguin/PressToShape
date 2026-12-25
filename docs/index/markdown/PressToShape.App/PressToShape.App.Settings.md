# PressToShape.App.Settings

Project: PressToShape.App

## AppSettings (class)

`internal sealed class AppSettings`

Source: `src/PressToShape.App/Settings/AppSettings.cs:8-82`

User settings stored in settings.json. Unknown entries are kept, so newer settings survive a save by an older version.

**Members**

- `public string? Language { get; set; }` - The language code chosen by the user, for example "de". Null means no choice has been made.
- `public JsonElement? RecentFiles { get; set; }` - The recently used files, most recent first, as a JSON array of paths. It is kept as a raw JSON value on purpose: a damaged value must not make the whole settings file unreadable. PressToShape.App.Workspace.RecentFiles reads and writes it.
- `public JsonElement? ShowGrid { get; set; }` - Whether the grid is shown. Kept as a raw JSON value on purpose, like PressToShape.App.Settings.AppSettings.RecentFiles: a damaged value must not make the whole file unreadable.
- `public JsonElement? SnapToGrid { get; set; }` - Whether moves and drawing snap to the grid (raw JSON value).
- `public JsonElement? SnapToObjects { get; set; }` - Whether moves and drawing snap to other objects (raw JSON value).
- `public JsonElement? GridSpacing { get; set; }` - The grid spacing in document units (raw JSON value).
- `public JsonElement? ShowRulers { get; set; }` - Whether the rulers are shown (raw JSON value). Missing means the default of the layout.
- `public JsonElement? SmartGuides { get; set; }` - Whether the smart guides (distance labels, equal spacing, equal size, path points) are on (raw JSON value).
- `public JsonElement? ShowGuides { get; set; }` - Whether the ruler guides are shown and snapped to (raw JSON value). Missing means on.
- `public JsonElement? AlignTarget { get; set; }` - What Align lines the objects up to: the text "selection" or "artboard" (raw JSON value). Missing or unknown means the selection.
- `public JsonElement? Autosave { get; set; }` - Whether recovery copies are written (raw JSON value). Missing means on.
- `public JsonElement? ShowPropertiesPanel { get; set; }` - Whether the Properties panel of the desktop layout is shown (raw JSON value). Missing means shown.
- `public JsonElement? PropertiesPanelWidth { get; set; }` - The wanted width of the Properties panel of the desktop layout (raw JSON value).
- `public JsonElement? ShowGeneratorBar { get; set; }` - Whether the floating bar of a generator is shown (raw JSON value). Missing means shown.
- `public JsonElement? WindowPlacement { get; set; }` - Position, size and maximized state of the desktop window (raw JSON value).
- `public JsonElement? Export { get; set; }` - The size factor and background of the last PNG export.
- `public JsonElement? DocumentSettingsUnit { get; set; }` - The unit last applied in Document Settings: "px", "mm" or "in" (raw JSON value). Missing or unknown means px.
- `public JsonElement? BrushMode { get; set; }` - The mode of the brush: the text "line" or "filled" (raw JSON value). Missing or unknown means a line.
- `public JsonElement? BrushWidth { get; set; }` - The width of a filled brush stroke in document units (raw JSON value).
- `public JsonElement? BrushSmoothing { get; set; }` - The smoothing of the brush in percent (raw JSON value).
- `public JsonElement? BrushTaper { get; set; }` - Whether the ends of a filled stroke taper (raw JSON value). Missing means on.
- `public JsonElement? BrushPressure { get; set; }` - Whether stylus pressure changes the width of a filled stroke (raw JSON value). Missing means on.
- `public Dictionary<string, JsonElement>? ExtraData { get; set; }` - Entries this version does not know about.

## ISettingsStore (interface)

`internal interface ISettingsStore`

Source: `src/PressToShape.App/Settings/ISettingsStore.cs:4-11`

Loads and saves PressToShape.App.Settings.AppSettings. Neither operation throws.

**Members**

- `public AppSettings Load()` - Returns the saved settings, or default settings if there are none or they cannot be read.
- `public void Save(AppSettings settings)` - Saves the settings. Failures are ignored: the settings then only apply to the current session.

**Relationships**

- Implemented by `PressToShape.App.Settings.JsonFileSettingsStore`
- Implemented by `PressToShape.App.Tests.BrushPreferencesTests.Store`
- Implemented by `PressToShape.App.Tests.LanguagePreferenceTests.MemoryStore`
- Implemented by `PressToShape.App.Tests.MemorySettingsStore`
- Implemented by `PressToShape.App.Tests.RecentFilesTests.MemoryStore`
- Implemented by `PressToShape.App.Workspace.AlignPreferences.NoStore`
- Implemented by `PressToShape.App.Workspace.BrushPreferences.NoStore`
- Implemented by `PressToShape.App.Workspace.SnapPreferences.NoStore`
- Injected into `PressToShape.App.Localization.LanguagePreference`
- Injected into `PressToShape.App.PressToShapeApp`
- Injected into `PressToShape.App.Services.ExportServices`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.ExportViewModel`
- Injected into `PressToShape.App.Workspace.AlignPreferences`
- Injected into `PressToShape.App.Workspace.AutosavePreferences`
- Injected into `PressToShape.App.Workspace.BrushPreferences`
- Injected into `PressToShape.App.Workspace.GeneratorBarPreferences`
- Injected into `PressToShape.App.Workspace.PanelPreferences`
- Injected into `PressToShape.App.Workspace.RecentFiles`
- Injected into `PressToShape.App.Workspace.SnapPreferences`

## JsonFileSettingsStore (class)

`internal sealed class JsonFileSettingsStore : ISettingsStore`

Source: `src/PressToShape.App/Settings/JsonFileSettingsStore.cs:14-66`

Stores settings as JSON in a file. The file content is treated as untrusted input: anything unreadable gives default settings. Saving is atomic (see PressToShape.App.Services.LocalFileStore.WriteAllBytesAtomic), so a failed write does not damage an existing file.

**Members**

- `public JsonFileSettingsStore(string path)` - _(no documentation)_
- `public string DefaultPath { get; }` - The settings file in the user's application-data folder: PressToShape/settings.json.
- `public AppSettings Load()` - _(no documentation)_
- `public void Save(AppSettings settings)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Settings.ISettingsStore`
