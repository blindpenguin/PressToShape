using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// Whether the Properties panel of the desktop layout is shown and how wide the user wants it, kept in the settings file. The stored values are
/// untrusted: a missing or damaged value gives the default and a width outside the limits gives the nearest limit, without touching the file.
/// Every real change is saved at once and raises <see cref="Changed"/>.
/// </summary>
internal sealed class PanelPreferences
{
    /// <summary>The width of a new installation.</summary>
    public const double DefaultWidth = 330;

    private readonly ISettingsStore _store;
    private bool _showProperties;
    private double _propertiesWidth;

    public PanelPreferences(ISettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));

        var settings = _store.Load();
        _showProperties = settings.ShowPropertiesPanel is not { ValueKind: JsonValueKind.False };
        _propertiesWidth = settings.PropertiesPanelWidth is { ValueKind: JsonValueKind.Number } number && number.TryGetDouble(out var width) && double.IsFinite(width)
            ? Clamp(width)
            : DefaultWidth;
    }

    /// <summary>Raised after a value changed.</summary>
    public event EventHandler? Changed;

    /// <summary>Whether the Properties panel is shown.</summary>
    public bool ShowProperties
    {
        get => _showProperties;
        set
        {
            if (value == _showProperties)
            {
                return;
            }

            _showProperties = value;
            Save(settings => settings.ShowPropertiesPanel = JsonSerializer.SerializeToElement(value));
        }
    }

    /// <summary>The width the user wants, within the panel limits. A narrow window may show the panel narrower. A value that is not a number is ignored.</summary>
    public double PropertiesWidth
    {
        get => _propertiesWidth;
        set
        {
            if (!double.IsFinite(value) || Clamp(value) == _propertiesWidth)
            {
                return;
            }

            _propertiesWidth = Clamp(value);
            Save(settings => settings.PropertiesPanelWidth = JsonSerializer.SerializeToElement(_propertiesWidth));
        }
    }

    private static double Clamp(double width) => Math.Clamp(width, PanelWidths.Minimum, PanelWidths.Maximum);

    private void Save(Action<AppSettings> store)
    {
        // Load first, so the other settings, also the ones this version does not know about, are kept.
        var settings = _store.Load();
        store(settings);
        _store.Save(settings);
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
