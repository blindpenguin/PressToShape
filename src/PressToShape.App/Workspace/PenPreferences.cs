using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// The switch "Draw with the pen only", kept in the settings file. A missing or damaged value means it was never decided: it is off, and the
/// app asks at the first pen touch.
/// </summary>
internal sealed class PenPreferences
{
    private readonly ISettingsStore? _store;
    private bool? _decision;

    public PenPreferences(ISettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _decision = _store.Load().PenOnly switch
        {
            { ValueKind: JsonValueKind.True } => true,
            { ValueKind: JsonValueKind.False } => false,
            _ => null,
        };
    }

    private PenPreferences()
    {
    }

    /// <summary>Preferences that are kept only in memory, for a state that has no settings file.</summary>
    public static PenPreferences InMemory() => new();

    /// <summary>Raised after the switch changed.</summary>
    public event EventHandler? Changed;

    /// <summary>Whether fingers leave the drawing alone. Setting the value that already shows decides nothing.</summary>
    public bool PenOnly
    {
        get => _decision == true;
        set
        {
            if (value != PenOnly)
            {
                Decide(value);
            }
        }
    }

    /// <summary>Whether the user ever chose, by the question or by a switch.</summary>
    public bool IsDecided => _decision is not null;

    /// <summary>Stores a choice, also when it is the value that already shows, as the answer "No" is.</summary>
    public void Decide(bool penOnly)
    {
        var changed = penOnly != PenOnly;
        _decision = penOnly;
        if (_store is not null)
        {
            // Load first, so the settings this class does not know about are kept.
            var settings = _store.Load();
            settings.PenOnly = JsonSerializer.SerializeToElement(penOnly);
            _store.Save(settings);
        }

        if (changed)
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
