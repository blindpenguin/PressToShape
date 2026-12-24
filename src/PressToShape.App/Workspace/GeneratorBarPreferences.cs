using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// Whether the floating bar of a generator is shown, kept in the settings file. The stored value is untrusted: a missing or damaged value
/// gives the default. A change is saved at once and raises <see cref="Changed"/>.
/// </summary>
internal sealed class GeneratorBarPreferences
{
    private readonly ISettingsStore _store;
    private bool _show;

    public GeneratorBarPreferences(ISettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _show = _store.Load().ShowGeneratorBar is not { ValueKind: JsonValueKind.False };
    }

    public event EventHandler? Changed;

    public bool ShowBar
    {
        get => _show;
        set
        {
            if (value == _show)
            {
                return;
            }

            _show = value;

            // Load first, so the other settings are kept.
            var settings = _store.Load();
            settings.ShowGeneratorBar = JsonSerializer.SerializeToElement(value);
            _store.Save(settings);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
