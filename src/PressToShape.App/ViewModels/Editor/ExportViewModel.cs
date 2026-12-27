using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.Core.Documents;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>Where the preview of an export stands.</summary>
internal enum PreviewState
{
    Updating,
    Ready,
    Failed,
}

/// <summary>
/// The export dialog: the format, its options and a preview. The size in pixels keeps the proportions of the artboard, with no side larger
/// than <see cref="MaxSide"/>, and is remembered as a multiple of the artboard's size.
/// </summary>
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The token source has no timer or wait handle; it is cancelled when the dialog closes.")]
internal sealed partial class ExportViewModel : LocalizedViewModel
{
    /// <summary>The largest width or height of a picture in pixels.</summary>
    public const int MaxSide = 8192;

    /// <summary>The quality of JPEG and WebP unless another one was chosen.</summary>
    public const int DefaultQuality = 90;

    /// <summary>How long the options have to rest before the preview is made.</summary>
    public static readonly TimeSpan PreviewDelay = TimeSpan.FromMilliseconds(300);

    private const string FormatName = "format";
    private const string ScaleName = "scale";
    private const string TransparentName = "transparent";
    private const string QualityName = "quality";

    private readonly Document _document;
    private readonly ISettingsStore _settings;
    private readonly IDocumentExporter _exporter;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;
    private CancellationTokenSource? _running;
    private ExportOptions? _previewed;
    private bool _started;
    private double _scale;
    private bool _following;
    private long _fileSize;

    public ExportViewModel(
        ILocalizer localizer,
        ISettingsStore settings,
        IDocumentExporter exporter,
        Document document,
        Func<TimeSpan, CancellationToken, Task>? delay = null)
        : base(localizer)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _exporter = exporter ?? throw new ArgumentNullException(nameof(exporter));
        _document = document ?? throw new ArgumentNullException(nameof(document));
        _delay = delay ?? Task.Delay;

        var saved = Read(settings.Load().Export);
        FormatIndex = (int)saved.Format;
        Transparent = saved.Transparent;
        Quality = saved.Quality;
        Use(saved.Scale);
    }

    /// <summary>Raised once, when the dialog should close.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Whether the user chose Export.</summary>
    public bool IsConfirmed { get; private set; }

    /// <summary>The names of the formats, in the order of <see cref="ExportFormat"/>.</summary>
    public IReadOnlyList<string> Formats { get; } = [.. Enum.GetValues<ExportFormat>().Select(format => format.Name())];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Format), nameof(ShowsSize), nameof(ShowsTransparent), nameof(ShowsQuality))]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    public partial int FormatIndex { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    public partial string WidthText { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    public partial string HeightText { get; set; } = string.Empty;

    [ObservableProperty] public partial bool Transparent { get; set; }

    /// <summary>Whether the sketch layers are exported too. Off each time, so that a sketch does not slip into a file.</summary>
    [ObservableProperty] public partial bool IncludeSketches { get; set; }

    public bool ShowsIncludeSketches => _document.Layers.Any(layer => layer.Sketch is not null && layer.IsVisible);

    /// <summary>From 1 to 100. A double, because a slider sets it.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QualityText))]
    public partial double Quality { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText), nameof(IsUpdating))]
    public partial PreviewState State { get; private set; }

    /// <summary>The preview picture, or nothing while there is none.</summary>
    [ObservableProperty] public partial Bitmap? Picture { get; private set; }

    public ExportFormat Format => (ExportFormat)Math.Clamp(FormatIndex, 0, Formats.Count - 1);

    public bool ShowsSize => Format.HasSize();

    public bool ShowsTransparent => Format.HasTransparency();

    public bool ShowsQuality => Format.HasQuality();

    public string QualityText => Percent.ToString(CultureInfo.InvariantCulture);

    public bool IsUpdating => State == PreviewState.Updating;

    /// <summary>The size of the file, or why there is none yet.</summary>
    public string StatusText => State switch
    {
        PreviewState.Updating => Localizer.T("Updating preview…"),
        PreviewState.Failed => Localizer.T("No preview available."),
        _ => Format2(Localizer.T("File size: {0}"), SizeText(_fileSize)),
    };

    /// <summary>The width of the picture in pixels.</summary>
    public int Width => Pixels(_document.ArtboardWidth);

    /// <summary>The height of the picture in pixels.</summary>
    public int Height => Pixels(_document.ArtboardHeight);

    /// <summary>What Export would write.</summary>
    public ExportOptions Options => new(Format, Width, Height, Transparent && ShowsTransparent, Percent, IncludeSketches);

    /// <summary>The preview that is being made, for tests.</summary>
    internal Task Preview { get; private set; } = Task.CompletedTask;

    private int Percent => (int)Math.Clamp(Math.Round(Quality), 1, 100);

    private double MaxScale => MaxSide / Math.Max(_document.ArtboardWidth, _document.ArtboardHeight);

    private bool IsSizeValid => TryRead(WidthText, out _) && TryRead(HeightText, out _);

    private bool CanExport => !ShowsSize || IsSizeValid;

    partial void OnFormatIndexChanged(int value) => Update();

    partial void OnTransparentChanged(bool value) => Update();

    partial void OnIncludeSketchesChanged(bool value) => Update();

    partial void OnQualityChanged(double value) => Update();

    partial void OnWidthTextChanged(string value)
    {
        Follow(value, _document.ArtboardWidth, text => HeightText = text, _document.ArtboardHeight);
        Update();
    }

    partial void OnHeightTextChanged(string value)
    {
        Follow(value, _document.ArtboardHeight, text => WidthText = text, _document.ArtboardWidth);
        Update();
    }

    /// <summary>Makes the first preview; from then on every change of an option makes a new one.</summary>
    public void Start()
    {
        _started = true;
        _previewed = null;
        Update();
    }

    /// <summary>Stops the preview. Called when the dialog is gone.</summary>
    public void Stop()
    {
        _started = false;
        Cancel(ref _running);
    }

    /// <summary>Shows the sizes that will be used, for example after a value above the limit was typed and the box is left.</summary>
    public void Normalize()
    {
        if (IsSizeValid)
        {
            Use(_scale);
        }
    }

    private bool CanUseFactor(string? factor) => Factor(factor) <= MaxScale;

    /// <summary>Sets the size to a multiple of the artboard's size: "1", "2" or "4".</summary>
    [RelayCommand(CanExecute = nameof(CanUseFactor))]
    private void UseFactor(string? factor)
    {
        Use(Factor(factor));
        Update();
    }

    [RelayCommand(CanExecute = nameof(CanExport))]
    private void Export()
    {
        if (!CanExport)
        {
            return;
        }

        var settings = _settings.Load();
        settings.Export = JsonSerializer.SerializeToElement(new Dictionary<string, object>
        {
            [FormatName] = Format.ToString(),
            [ScaleName] = _scale,
            [TransparentName] = Transparent,
            [QualityName] = Percent,
        });
        _settings.Save(settings);
        IsConfirmed = true;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, EventArgs.Empty);

    private static void Cancel(ref CancellationTokenSource? running)
    {
        running?.Cancel();
        running?.Dispose();
        running = null;
    }

    // Starts over, if the change makes a difference to the file.
    private void Update()
    {
        if (!_started || _following)
        {
            return;
        }

        if (ShowsSize && !IsSizeValid)
        {
            Cancel(ref _running);
            _previewed = null;
            Picture = null;
            State = PreviewState.Failed;
            return;
        }

        var options = Options;
        if (options == _previewed)
        {
            return;
        }

        _previewed = options;
        Cancel(ref _running);
        _running = new CancellationTokenSource();
        State = PreviewState.Updating;
        Preview = MakePreviewAsync(options, _running.Token);
    }

    private async Task MakePreviewAsync(ExportOptions options, CancellationToken cancellation)
    {
        try
        {
            await _delay(PreviewDelay, cancellation);
            var preview = await _exporter.PreviewAsync(_document, options, cancellation);
            if (cancellation.IsCancellationRequested)
            {
                return;
            }

            _fileSize = preview.FileSize;
            Picture = preview.Picture;
            State = PreviewState.Ready;
            OnPropertyChanged(nameof(StatusText));
        }
        catch (OperationCanceledException)
        {
            // A newer preview took over, or the dialog is gone.
        }
        catch (ExportFailedException)
        {
            if (!cancellation.IsCancellationRequested)
            {
                Picture = null;
                State = PreviewState.Failed;
            }
        }
    }

    private string SizeText(long bytes) => bytes < 1024 * 1024
        ? Math.Max(1, Math.Round(bytes / 1024.0)).ToString("0", Localizer.Culture) + " KB"
        : (bytes / (1024.0 * 1024)).ToString("0.0", Localizer.Culture) + " MB";

    private string Format2(string text, string value) => string.Format(Localizer.Culture, text, value);

    private static double Factor(string? factor) => double.TryParse(factor, CultureInfo.InvariantCulture, out var value) ? value : 1;

    private static (ExportFormat Format, double Scale, bool Transparent, int Quality) Read(JsonElement? saved)
    {
        if (saved is not { ValueKind: JsonValueKind.Object } value)
        {
            return (ExportFormat.Png, 1, false, DefaultQuality);
        }

        var format = value.TryGetProperty(FormatName, out var f) && f.ValueKind == JsonValueKind.String
            && Enum.GetValues<ExportFormat>().Cast<ExportFormat?>().FirstOrDefault(known => known.ToString() == f.GetString()) is { } found
            ? found
            : ExportFormat.Png;
        var scale = Number(value, ScaleName) is { } s && s > 0 ? s : 1;
        var quality = Number(value, QualityName) is { } q && q is >= 1 and <= 100 ? (int)Math.Round(q) : DefaultQuality;
        return (format, scale, value.TryGetProperty(TransparentName, out var t) && t.ValueKind == JsonValueKind.True, quality);
    }

    private static double? Number(JsonElement value, string name) =>
        value.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.Number && p.GetDouble() is var number && double.IsFinite(number)
            ? number
            : null;

    private int Pixels(double side) => (int)Math.Clamp(Math.Round(side * _scale, MidpointRounding.AwayFromZero), 1, MaxSide);

    // Takes a factor, brought down to the limit, and shows both sizes.
    private void Use(double scale)
    {
        _scale = Math.Min(scale, MaxScale);
        _following = true;
        WidthText = Width.ToString(CultureInfo.InvariantCulture);
        HeightText = Height.ToString(CultureInfo.InvariantCulture);
        _following = false;
    }

    // The typed box stays as it is while the user types, the other one follows.
    private void Follow(string typed, double side, Action<string> setOther, double otherSide)
    {
        if (_following || !TryRead(typed, out var pixels))
        {
            return;
        }

        _scale = Math.Min(pixels / side, MaxScale);
        _following = true;
        setOther(Pixels(otherSide).ToString(CultureInfo.InvariantCulture));
        _following = false;
    }

    // Whole pixels, without separators: a dot or a comma would mean different things in different languages.
    private static bool TryRead(string text, out int pixels) =>
        int.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out pixels) && pixels > 0;
}
