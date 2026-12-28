# PressToShape.App.Settings

Project: PressToShape.App

## AppSettings (class)

`internal sealed class AppSettings`

Source: `src/PressToShape.App/Settings/AppSettings.cs:8-106`

User settings stored in settings.json. Unknown entries are kept, so newer settings survive a save by an older version.

**Members**

- `public string? Language { get; set; }` - The language code chosen by the user, for example "de". Null means no choice has been made.
- `public JsonElement? RecentFiles { get; set; }` - The recently used files, most recent first, as a JSON array of paths. It is kept as a raw JSON value on purpose: a damaged value must not make the whole settings file unreadable. PressToShape.App.Workspace.RecentFiles reads and writes it.
- `public JsonElement? ShowGrid { get; set; }` - Whether the grid is shown. Kept as a raw JSON value on purpose, like PressToShape.App.Settings.AppSettings.RecentFiles: a damaged value must not make the whole file unreadable.
- `public JsonElement? SnapToGrid { get; set; }` - Whether moves and drawing snap to the grid (raw JSON value).
- `public JsonElement? SnapToObjects { get; set; }` - Whether moves and drawing snap to other objects (raw JSON value).
- `public JsonElement? GridSpacing { get; set; }` - The grid spacing in document units (raw JSON value).
- `public JsonElement? PenOnly { get; set; }` - Whether only the pen draws (raw JSON value). Missing means never decided.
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
- `public JsonElement? BrushWidth { get; set; }` - The width of a filled brush stroke in document units (raw JSON value).
- `public JsonElement? BrushSmoothing { get; set; }` - The smoothing of the brush in percent (raw JSON value).
- `public JsonElement? BrushTaper { get; set; }` - Whether the ends of a filled stroke taper (raw JSON value). Missing means on.
- `public JsonElement? BrushPressure { get; set; }` - Whether stylus pressure changes the width of a filled stroke (raw JSON value). Missing means on.
- `public JsonElement? SketchColor { get; set; }` - The color of the sketch tools as eight hex digits, alpha first (raw JSON value).
- `public JsonElement? PencilSize { get; set; }` - The width of the sketch pencil in document units (raw JSON value).
- `public JsonElement? EraserSize { get; set; }` - The width of the sketch eraser in document units (raw JSON value).
- `public JsonElement? EraserWidth { get; set; }` - The width of the eraser of vector layers, see CutPreferences.
- `public JsonElement? KnifeStraight { get; set; }` - Whether the knife cuts straight lines.
- `public JsonElement? BrushExtend { get; set; }` - Whether a brush stroke carries on a line it starts at.
- `public JsonElement? FavoriteTools { get; set; }` - The favorite tools of the tablet for layers of shapes: a JSON array of tool names (raw JSON value). Missing means the defaults.
- `public JsonElement? FavoriteSketchTools { get; set; }` - The favorite tools of the tablet for sketch layers, like PressToShape.App.Settings.AppSettings.FavoriteTools (raw JSON value).
- `public Dictionary<string, JsonElement>? ExtraData { get; set; }` - Entries this version does not know about.

## IPaletteStore (interface)

`internal interface IPaletteStore`

Source: `src/PressToShape.App/Settings/IPaletteStore.cs:20-28`

Loads and saves the stored palettes.

**Members**

- `public PaletteData Load()` - Returns the saved palettes, or none if nothing is saved or the file is damaged. It does not throw.
- `public void Save(PaletteData data)` - Saves the palettes.

**Relationships**

- Implemented by `PressToShape.App.Settings.JsonPaletteStore`
- Implemented by `PressToShape.App.Tests.FakePaletteStore`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteSettingsServices`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.Workspace.DocumentFileService`
- Injected into `PressToShape.App.Workspace.PaletteLibrary`
- Injected into `PressToShape.App.Workspace.StoredPaletteActions`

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
- Injected into `PressToShape.App.Workspace.CutPreferences`
- Injected into `PressToShape.App.Workspace.GeneratorBarPreferences`
- Injected into `PressToShape.App.Workspace.PanelPreferences`
- Injected into `PressToShape.App.Workspace.PenPreferences`
- Injected into `PressToShape.App.Workspace.RecentFiles`
- Injected into `PressToShape.App.Workspace.SketchPreferences`
- Injected into `PressToShape.App.Workspace.SnapPreferences`
- Injected into `PressToShape.App.Workspace.ToolFavorites`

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

## JsonPaletteStore (class)

`internal sealed class JsonPaletteStore : IPaletteStore`

Source: `src/PressToShape.App/Settings/JsonPaletteStore.cs:16-130`

Stores the palettes as JSON in a file. The content is untrusted input: anything out of the rules makes the whole file damaged.

**Members**

- `public int MaxBytes` - _(no documentation)_
- `public int MaxNameLength` - _(no documentation)_
- `public JsonPaletteStore(string path)` - _(no documentation)_
- `public string DefaultPath { get; }` - The palette file next to the settings file.
- `public PaletteData Load()` - _(no documentation)_
- `public void Save(PaletteData data)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Settings.IPaletteStore`

## PaletteData (record)

`internal sealed record PaletteData : IEquatable<PaletteData>`

Source: `src/PressToShape.App/Settings/IPaletteStore.cs:14-17`

What the palette file holds. The built-in palette is not part of it.

**Members**

- `public PaletteData(IReadOnlyList<StoredPalette> Palettes, string? DefaultName = null, bool IsDamaged = false)` - What the palette file holds. The built-in palette is not part of it.
- `public string? DefaultName { get; init; }` - The name of the palette of new drawings. null means the built-in one.
- `public bool IsDamaged { get; init; }` - Whether there is a file that could not be read. The data is empty then.
- `public IReadOnlyList<StoredPalette> Palettes { get; init; }` - The palettes of the user, in the order they were added.
- `public PaletteData Empty { get; }` - _(no documentation)_

## StoredPalette (record)

`internal sealed record StoredPalette : IEquatable<StoredPalette>`

Source: `src/PressToShape.App/Settings/IPaletteStore.cs:8-8`

A palette the user keeps, under a name that no other stored palette has.

**Members**

- `public StoredPalette(string Name, ImmutableArray<Color> Colors)` - A palette the user keeps, under a name that no other stored palette has.
- `public ImmutableArray<Color> Colors { get; init; }` - _(no documentation)_
- `public string Name { get; init; }` - _(no documentation)_
