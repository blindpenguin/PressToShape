using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// The favorite tools of the tablet layout, one set for layers of shapes and one for sketch layers, in the order they were pinned and kept
/// in the settings file. The stored values are untrusted: a missing or damaged value gives the defaults, and entries that are unknown, twice
/// there, of the other layer type or beyond <see cref="Limit"/> are skipped. An empty list stays empty. Every change is saved at once.
/// </summary>
internal sealed class ToolFavorites
{
    /// <summary>The most tools a set holds.</summary>
    public const int Limit = 6;

    private readonly ISettingsStore _store;
    private readonly List<Tool> _shapes;
    private readonly List<Tool> _sketch;

    public ToolFavorites(ISettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));

        var settings = _store.Load();
        _shapes = Read(settings.FavoriteTools, false) ?? [Tool.Select, Tool.Pen, Tool.Brush, Tool.Rectangle];
        _sketch = Read(settings.FavoriteSketchTools, true) ?? [Tool.Pencil, Tool.SketchEraser, Tool.Fill, Tool.Lasso];
    }

    /// <summary>Raised after a set changed.</summary>
    public event EventHandler? Changed;

    /// <summary>The set for a sketch layer or for a layer of shapes.</summary>
    public IReadOnlyList<Tool> Get(bool sketch) => sketch ? _sketch : _shapes;

    /// <summary>Pins the tool at the end of the set, or unpins it.</summary>
    /// <returns>False, without a change, when the set is full or the tool does not work on such a layer.</returns>
    public bool TryToggle(Tool tool, bool sketch)
    {
        var set = sketch ? _sketch : _shapes;
        if (!set.Remove(tool))
        {
            if (set.Count >= Limit || !ToolDefinitions.Get(tool).Fits(sketch))
            {
                return false;
            }

            set.Add(tool);
        }

        Save(sketch);
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    private static List<Tool>? Read(JsonElement? value, bool sketch)
    {
        if (value is not { ValueKind: JsonValueKind.Array } array)
        {
            return null;
        }

        // By name only: a number would depend on the order of the enum.
        return array.EnumerateArray()
            .Where(entry => entry.ValueKind == JsonValueKind.String)
            .Select(entry => ToolDefinitions.All.FirstOrDefault(d => d.Tool.ToString() == entry.GetString()))
            .Where(definition => definition?.Fits(sketch) == true)
            .Select(definition => definition!.Tool) // Not null: the filter above lets only found definitions through.
            .Distinct()
            .Take(Limit)
            .ToList();
    }

    private void Save(bool sketch)
    {
        var value = JsonSerializer.SerializeToElement(Get(sketch).Select(tool => tool.ToString()).ToArray());

        // Load first, so the other settings, also the ones this version does not know about, are kept.
        var settings = _store.Load();
        if (sketch)
        {
            settings.FavoriteSketchTools = value;
        }
        else
        {
            settings.FavoriteTools = value;
        }

        _store.Save(settings);
    }
}
