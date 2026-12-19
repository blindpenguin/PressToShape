using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// The autosave switch, kept in the settings file. The stored value is untrusted: a missing or damaged value means on. A real change is
/// saved at once and raises <see cref="Changed"/>.
/// </summary>
internal sealed class AutosavePreferences
{
    /// <summary>Whether autosave is on in a new installation.</summary>
    public const bool DefaultEnabled = true;

    private readonly ISettingsStore _store;
    private bool _enabled;

    public AutosavePreferences(ISettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _enabled = _store.Load().Autosave is { ValueKind: JsonValueKind.False } ? false : DefaultEnabled;
    }

    /// <summary>Raised after the switch changed.</summary>
    public event EventHandler? Changed;

    /// <summary>Whether recovery copies are written.</summary>
    public bool Enabled
    {
        get => _enabled;
        set
        {
            if (value == _enabled)
            {
                return;
            }

            _enabled = value;

            // Load first, so the other settings and the ones this version does not know about are kept.
            var settings = _store.Load();
            settings.Autosave = JsonSerializer.SerializeToElement(value);
            _store.Save(settings);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
