using System;
using System.Text.Json;
using PressToShape.App.Settings;

namespace PressToShape.App.Workspace;

/// <summary>
/// The settings of the Brush tool, kept in the settings file. The stored values are untrusted: a missing, damaged or invalid value
/// gives the default for that value. A number that is set outside its range is brought into it. Every real change is saved at once and raises
/// <see cref="Changed"/>.
/// </summary>
internal sealed class BrushPreferences
{
    public const double MinWidth = 1;
    public const double MaxWidth = 200;
    public const double DefaultWidth = 8;
    public const double MaxSmoothing = 100;
    public const double DefaultSmoothing = 50;

    private const string LineText = "line";
    private const string FilledText = "filled";

    private readonly ISettingsStore _store;
    private readonly bool _persist;
    private BrushModeType _mode;
    private double _width;
    private double _smoothing;
    private bool _taperEnds;
    private bool _usePressure;

    /// <param name="store">The settings file.</param>
    /// <param name="persist">Whether changes are saved. When false the values only live as long as this object.</param>
    public BrushPreferences(ISettingsStore store, bool persist = true)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _persist = persist;

        var settings = _store.Load();
        _mode = settings.BrushMode is { ValueKind: JsonValueKind.String } mode && mode.GetString() == FilledText ? BrushModeType.Filled : BrushModeType.Line;
        _width = ReadNumber(settings.BrushWidth, MinWidth, MaxWidth, DefaultWidth);
        _smoothing = ReadNumber(settings.BrushSmoothing, 0, MaxSmoothing, DefaultSmoothing);
        _taperEnds = ReadBool(settings.BrushTaper);
        _usePressure = ReadBool(settings.BrushPressure);
    }

    /// <summary>Preferences that are kept only in memory, with the defaults.</summary>
    public static BrushPreferences InMemory() => new(new NoStore(), persist: false);

    /// <summary>Raised after a value changed.</summary>
    public event EventHandler? Changed;

    public BrushModeType Mode
    {
        get => _mode;
        set
        {
            if (value != _mode && Enum.IsDefined(value))
            {
                _mode = value;
                Save(settings => settings.BrushMode = JsonSerializer.SerializeToElement(value == BrushModeType.Filled ? FilledText : LineText));
            }
        }
    }

    /// <summary>The width of a filled stroke in document units.</summary>
    public double Width
    {
        get => _width;
        set
        {
            if (double.IsFinite(value) && Math.Clamp(value, MinWidth, MaxWidth) is var width && width != _width)
            {
                _width = width;
                Save(settings => settings.BrushWidth = JsonSerializer.SerializeToElement(width));
            }
        }
    }

    /// <summary>From 0 to 100 percent.</summary>
    public double Smoothing
    {
        get => _smoothing;
        set
        {
            if (double.IsFinite(value) && Math.Clamp(value, 0, MaxSmoothing) is var smoothing && smoothing != _smoothing)
            {
                _smoothing = smoothing;
                Save(settings => settings.BrushSmoothing = JsonSerializer.SerializeToElement(smoothing));
            }
        }
    }

    public bool TaperEnds
    {
        get => _taperEnds;
        set
        {
            if (value != _taperEnds)
            {
                _taperEnds = value;
                Save(settings => settings.BrushTaper = JsonSerializer.SerializeToElement(value));
            }
        }
    }

    public bool UsePressure
    {
        get => _usePressure;
        set
        {
            if (value != _usePressure)
            {
                _usePressure = value;
                Save(settings => settings.BrushPressure = JsonSerializer.SerializeToElement(value));
            }
        }
    }

    /// <summary>
    /// The width one key press further: 1 more or less up to a width of 10, 2 up to 30, 5 up to 80 and 10 beyond, kept from 1 to
    /// <paramref name="maximum"/>.
    /// </summary>
    /// <param name="width">The width now.</param>
    /// <param name="wider">Whether to make it wider.</param>
    /// <param name="maximum">The largest width.</param>
    public static double Step(double width, bool wider, double maximum)
    {
        // Going down, a width on a boundary still belongs to the finer range below it.
        var step = wider
            ? width < 10 ? 1 : width < 30 ? 2 : width < 80 ? 5 : 10
            : width <= 10 ? 1 : width <= 30 ? 2 : width <= 80 ? 5 : 10;
        return Math.Clamp(width + (wider ? step : -step), MinWidth, maximum);
    }

    private void Save(Action<AppSettings> store)
    {
        if (_persist)
        {
            // Load first, so the other settings are kept.
            var settings = _store.Load();
            store(settings);
            _store.Save(settings);
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static bool ReadBool(JsonElement? stored) => stored is not { ValueKind: JsonValueKind.False };

    private static double ReadNumber(JsonElement? stored, double minimum, double maximum, double fallback) =>
        stored is { ValueKind: JsonValueKind.Number } number && number.TryGetDouble(out var value) && value >= minimum && value <= maximum
            ? value
            : fallback;

    private sealed class NoStore : ISettingsStore
    {
        public AppSettings Load() => new();

        public void Save(AppSettings settings)
        {
        }
    }
}
