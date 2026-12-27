using System;
using System.Globalization;
using System.Text.Json;
using PressToShape.App.Settings;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// The color of the sketch tools and the sizes of pencil and eraser, kept in the settings file. The stored values are untrusted: a
/// missing or invalid value gives the default for that value. Every real change raises <see cref="Changed"/>.
/// </summary>
internal sealed class SketchPreferences
{
    public const double MinSize = 1;
    public const double MaxPencilSize = 50;
    public const double MaxEraserSize = 200;
    public const double DefaultPencilSize = 4;
    public const double DefaultEraserSize = 30;

    /// <summary>Graphite.</summary>
    public static readonly Color DefaultColor = Color.FromRgb(45, 45, 52);

    private readonly ISettingsStore? _store;
    private Color _color = DefaultColor;
    private double _pencilSize = DefaultPencilSize;
    private double _eraserSize = DefaultEraserSize;

    /// <param name="store">The settings file, or <c>null</c> to keep the values only as long as this object.</param>
    public SketchPreferences(ISettingsStore? store = null)
    {
        _store = store;
        if (store?.Load() is not { } settings)
        {
            return;
        }

        if (settings.SketchColor is { ValueKind: JsonValueKind.String } color
            && uint.TryParse(color.GetString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var argb))
        {
            _color = new Color((byte)(argb >> 16), (byte)(argb >> 8), (byte)argb, (byte)(argb >> 24));
        }

        _pencilSize = ReadSize(settings.PencilSize, MaxPencilSize, DefaultPencilSize);
        _eraserSize = ReadSize(settings.EraserSize, MaxEraserSize, DefaultEraserSize);
    }

    /// <summary>Raised after a value changed.</summary>
    public event EventHandler? Changed;

    /// <summary>The color of the pencil and of the fill.</summary>
    public Color Color
    {
        get => _color;
        set
        {
            PreviewColor(value);
            SaveColor();
        }
    }

    /// <summary>The width of the pencil in document units.</summary>
    public double PencilSize
    {
        get => _pencilSize;
        set => SetSize(ref _pencilSize, value, MaxPencilSize, (settings, size) => settings.PencilSize = size);
    }

    /// <summary>The width of the eraser in document units.</summary>
    public double EraserSize
    {
        get => _eraserSize;
        set => SetSize(ref _eraserSize, value, MaxEraserSize, (settings, size) => settings.EraserSize = size);
    }

    /// <summary>Changes the color without writing the settings file, while the color picker is still moving.</summary>
    public void PreviewColor(Color color)
    {
        if (color != _color)
        {
            _color = color;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Writes the color to the settings file.</summary>
    public void SaveColor()
    {
        var text = string.Create(CultureInfo.InvariantCulture, $"{_color.A:X2}{_color.R:X2}{_color.G:X2}{_color.B:X2}");
        Save(settings => settings.SketchColor = JsonSerializer.SerializeToElement(text));
    }

    private void SetSize(ref double field, double value, double maximum, Action<AppSettings, JsonElement> store)
    {
        if (double.IsFinite(value) && Math.Clamp(value, MinSize, maximum) is var size && size != field)
        {
            field = size;
            Save(settings => store(settings, JsonSerializer.SerializeToElement(size)));
            Changed?.Invoke(this, EventArgs.Empty);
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
    }

    private static double ReadSize(JsonElement? stored, double maximum, double fallback) =>
        stored is { ValueKind: JsonValueKind.Number } number && number.TryGetDouble(out var value) && value >= MinSize && value <= maximum
            ? value
            : fallback;
}
