using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// The settings of the eraser and the knife, kept in the settings file. The stored values are untrusted: a missing or invalid value
/// gives the default for that value. Every real change raises <see cref="Changed"/>.
/// </summary>
internal sealed class CutPreferences
{
    public const double MinWidth = 1;
    public const double MaxWidth = 200;
    public const double DefaultWidth = 30;

    public const double MaxGap = 200;

    private readonly ISettingsStore? _store;
    private double _eraserWidth = DefaultWidth;
    private double _knifeGap;

    /// <param name="store">The settings file, or <c>null</c> to keep the values only as long as this object.</param>
    public CutPreferences(ISettingsStore? store = null)
    {
        _store = store;
        if (store?.Load() is not { } settings)
        {
            return;
        }

        if (settings.EraserWidth is { ValueKind: JsonValueKind.Number } number && number.TryGetDouble(out var width)
            && width >= MinWidth && width <= MaxWidth)
        {
            _eraserWidth = width;
        }

        if (settings.KnifeGap is { ValueKind: JsonValueKind.Number } stored && stored.TryGetDouble(out var gap)
            && gap >= 0 && gap <= MaxGap)
        {
            _knifeGap = gap;
        }
    }

    /// <summary>Raised after a value changed.</summary>
    public event EventHandler? Changed;

    /// <summary>The width of the eraser tip in document units.</summary>
    public double EraserWidth
    {
        get => _eraserWidth;
        set
        {
            if (double.IsFinite(value) && Math.Clamp(value, MinWidth, MaxWidth) is var width && width != _eraserWidth)
            {
                _eraserWidth = width;
                Save(settings => settings.EraserWidth = JsonSerializer.SerializeToElement(width));
            }
        }
    }

    /// <summary>The width of the strip the knife removes, in document units. Zero cuts without a gap.</summary>
    public double KnifeGap
    {
        get => _knifeGap;
        set
        {
            if (double.IsFinite(value) && Math.Clamp(value, 0, MaxGap) is var gap && gap != _knifeGap)
            {
                _knifeGap = gap;
                Save(settings => settings.KnifeGap = JsonSerializer.SerializeToElement(gap));
            }
        }
    }

    private void Save(Action<AppSettings> store)
    {
        if (_store is not null)
        {
            // Load first, so the other settings are kept.
            var settings = _store.Load();
            store(settings);
            _store.Save(settings);
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }
}
