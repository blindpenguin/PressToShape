using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PressToShape.App.Settings;

/// <summary>User settings stored in settings.json. Unknown entries are kept, so newer settings survive a save by an older version.</summary>
internal sealed class AppSettings
{
    /// <summary>The language code chosen by the user, for example "de". Null means no choice has been made.</summary>
    public string? Language { get; set; }

    /// <summary>
    /// The recently used files, most recent first, as a JSON array of paths. It is kept as a raw JSON value on purpose:
    /// a damaged value must not make the whole settings file unreadable. <see cref="Workspace.RecentFiles"/> reads and writes it.
    /// </summary>
    public JsonElement? RecentFiles { get; set; }

    /// <summary>Whether the grid is shown. Kept as a raw JSON value on purpose, like <see cref="RecentFiles"/>: a damaged value must not make the whole file unreadable.</summary>
    public JsonElement? ShowGrid { get; set; }

    /// <summary>Whether moves and drawing snap to the grid (raw JSON value).</summary>
    public JsonElement? SnapToGrid { get; set; }

    /// <summary>Whether moves and drawing snap to other objects (raw JSON value).</summary>
    public JsonElement? SnapToObjects { get; set; }

    /// <summary>The grid spacing in document units (raw JSON value).</summary>
    public JsonElement? GridSpacing { get; set; }

    /// <summary>Whether only the pen draws (raw JSON value). Missing means never decided.</summary>
    public JsonElement? PenOnly { get; set; }

    /// <summary>Whether the rulers are shown (raw JSON value). Missing means the default of the layout.</summary>
    public JsonElement? ShowRulers { get; set; }

    /// <summary>Whether the smart guides (distance labels, equal spacing, equal size, path points) are on (raw JSON value).</summary>
    public JsonElement? SmartGuides { get; set; }

    /// <summary>Whether the ruler guides are shown and snapped to (raw JSON value). Missing means on.</summary>
    public JsonElement? ShowGuides { get; set; }

    /// <summary>What Align lines the objects up to: the text "selection" or "artboard" (raw JSON value). Missing or unknown means the selection.</summary>
    public JsonElement? AlignTarget { get; set; }

    /// <summary>Whether recovery copies are written (raw JSON value). Missing means on.</summary>
    public JsonElement? Autosave { get; set; }

    /// <summary>Whether the Properties panel of the desktop layout is shown (raw JSON value). Missing means shown.</summary>
    public JsonElement? ShowPropertiesPanel { get; set; }

    /// <summary>The wanted width of the Properties panel of the desktop layout (raw JSON value).</summary>
    public JsonElement? PropertiesPanelWidth { get; set; }

    /// <summary>Whether the floating bar of a generator is shown (raw JSON value). Missing means shown.</summary>
    public JsonElement? ShowGeneratorBar { get; set; }

    /// <summary>Position, size and maximized state of the desktop window (raw JSON value).</summary>
    public JsonElement? WindowPlacement { get; set; }

    /// <summary>The size factor and background of the last PNG export.</summary>
    public JsonElement? Export { get; set; }

    /// <summary>The unit last applied in Document Settings: "px", "mm" or "in" (raw JSON value). Missing or unknown means px.</summary>
    public JsonElement? DocumentSettingsUnit { get; set; }

    /// <summary>The width of a filled brush stroke in document units (raw JSON value).</summary>
    public JsonElement? BrushWidth { get; set; }

    /// <summary>The smoothing of the brush in percent (raw JSON value).</summary>
    public JsonElement? BrushSmoothing { get; set; }

    /// <summary>Whether the ends of a filled stroke taper (raw JSON value). Missing means on.</summary>
    public JsonElement? BrushTaper { get; set; }

    /// <summary>Whether stylus pressure changes the width of a filled stroke (raw JSON value). Missing means on.</summary>
    public JsonElement? BrushPressure { get; set; }

    /// <summary>The color of the sketch tools as eight hex digits, alpha first (raw JSON value).</summary>
    public JsonElement? SketchColor { get; set; }

    /// <summary>The width of the sketch pencil in document units (raw JSON value).</summary>
    public JsonElement? PencilSize { get; set; }

    /// <summary>The width of the sketch eraser in document units (raw JSON value).</summary>
    public JsonElement? EraserSize { get; set; }

    /// <summary>The width of the eraser of vector layers, see <c>CutPreferences</c>.</summary>
    public JsonElement? EraserWidth { get; set; }

    /// <summary>The gap of the knife, see <c>CutPreferences</c>.</summary>
    public JsonElement? KnifeGap { get; set; }

    /// <summary>Whether a brush stroke carries on a line it starts at.</summary>
    public JsonElement? BrushExtend { get; set; }

    /// <summary>The favorite tools of the tablet for layers of shapes: a JSON array of tool names (raw JSON value). Missing means the defaults.</summary>
    public JsonElement? FavoriteTools { get; set; }

    /// <summary>The favorite tools of the tablet for sketch layers, like <see cref="FavoriteTools"/> (raw JSON value).</summary>
    public JsonElement? FavoriteSketchTools { get; set; }

    /// <summary>Entries this version does not know about.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtraData { get; set; }
}
