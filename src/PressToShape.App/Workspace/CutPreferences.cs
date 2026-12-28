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

    private readonly ISettingsStore? _store;
    private double _eraserWidth = DefaultWidth;
    private bool _isKnifeStraight;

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

        _isKnifeStraight = settings.KnifeStraight is { ValueKind: JsonValueKind.True };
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

    /// <summary>Whether the knife cuts from press to release in a straight line, also without Shift.</summary>
    public bool IsKnifeStraight
    {
        get => _isKnifeStraight;
        set
        {
            if (value != _isKnifeStraight)
            {
                _isKnifeStraight = value;
                Save(settings => settings.KnifeStraight = JsonSerializer.SerializeToElement(value));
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
