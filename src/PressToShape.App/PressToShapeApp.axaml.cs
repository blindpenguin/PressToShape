using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Markup.Xaml;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using PressToShape.Core.IO;

namespace PressToShape.App;

public partial class PressToShapeApp : Application
{
    // Keeps the language preference (which saves the language on change) alive for the app's lifetime.
    [SuppressMessage("CodeQuality", "IDE0052:Remove unread private members", Justification = "Held so that the preference, which saves the language, lives as long as the app.")]
    private LanguagePreference? _languagePreference;
    private ISettingsStore? _settingsStore;

    /// <summary>The largest picture file that is taken. A head need not read more of one.</summary>
    public const long MaxPictureBytes = PictureImporter.MaxFileBytes;

    private readonly IncomingQueue<PictureSource> _incoming = new();
    private readonly IncomingQueue<SharedDrawing> _incomingDrawings = new();
    private readonly IPaletteStore? _paletteStore;
    private readonly ICrashReportStore? _crashReports;

    public PressToShapeApp()
    {
        _crashReports = CrashReporting.CreateStore();
        _paletteStore = new JsonPaletteStore(JsonPaletteStore.DefaultPath);
    }

    /// <summary>For tools that run the real application without touching the user's settings file.</summary>
    internal PressToShapeApp(ISettingsStore settingsStore)
    {
        _settingsStore = settingsStore ?? throw new ArgumentNullException(nameof(settingsStore));
    }

    /// <summary>
    /// Ends the app. The Android head sets it to the call that finishes the activity. It is read when the user leaves the app, so the head
    /// can set it after the layout was created. The desktop layout closes its window and does not use it.
    /// </summary>
    public Action? ExitRequested { get; set; }

    /// <summary>
    /// The text the Android head kept when the system ended the app, or <c>null</c>. It is taken once, when the layout starts.
    /// </summary>
    public string? ResumeState { get; set; }

    /// <summary>The command line of the desktop head. It is read when the layout is built.</summary>
    public IReadOnlyList<string> StartArguments { get; set; } = [];

    /// <summary>Gives the text for the Android head to keep, or <c>null</c> when there is nothing to come back to.</summary>
    public Func<string?>? CaptureResumeState { get; private set; }

    public override void Initialize()
    {
        // The localizer must exist before the XAML is loaded, because {loc:T} extensions read it while loading.
        _settingsStore ??= new JsonFileSettingsStore(JsonFileSettingsStore.DefaultPath);
        var localizer = new Localizer(
            new EmbeddedCatalogSource(),
            LanguagePreference.ChooseStartLanguage(_settingsStore, CultureInfo.CurrentUICulture));
        LocalizationHost.Initialize(localizer);
        _languagePreference = LanguagePreference.Attach(_settingsStore, localizer);

        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        AppLayout.Choose(
            ApplicationLifetime,
            _settingsStore ?? throw new InvalidOperationException("The settings store is created in Initialize."),
            LocalizationHost.Localizer,
            () => ExitRequested,
            new LocalRecoveryStore(LocalRecoveryStore.DefaultFolder),
            new ResumeHooks(TakeResumeState, capture => CaptureResumeState = capture),
            _incoming,
            new HeadCamera(() => TakePhoto),
            _paletteStore,
            _crashReports,
            // Read when it is used: the Android head sets it after the app is built.
            text => ShareText?.Invoke(text) == true,
            StartArguments,
            _incomingDrawings);

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Takes a photo. The Android head sets it before the layout is created, if there is a camera app. The result is <c>null</c> if the
    /// user cancelled.
    /// </summary>
    public Func<Task<SharedPicture?>>? TakePhoto { get; set; }

    /// <summary>
    /// Offers a text to other apps. The Android head sets it. The result is <c>false</c> if nothing could take it.
    /// </summary>
    public Func<string, bool>? ShareText { get; set; }

    /// <summary>
    /// The Android head hands over pictures that another app shared. They wait until the layout can take them. Called on the UI thread.
    /// </summary>
    public void ReceivePictures(IReadOnlyList<SharedPicture> pictures)
    {
        ArgumentNullException.ThrowIfNull(pictures);

        _incoming.Add([.. pictures.Select(SourceOf)]);
    }

    /// <summary>The largest drawing that is taken. A head need not read more of one.</summary>
    public const long MaxDrawingBytes = ProjectFile.MaxBytes;

    /// <summary>The Android head hands over drawings that another app asked to open. Called on the UI thread.</summary>
    public void ReceiveDrawings(IReadOnlyList<SharedDrawing> drawings)
    {
        ArgumentNullException.ThrowIfNull(drawings);

        _incomingDrawings.Add(drawings);
    }

    private static PictureSource SourceOf(SharedPicture picture) => new(picture.Name, () => Read(picture));

    private sealed class HeadCamera(Func<Func<Task<SharedPicture?>>?> take) : ICamera
    {
        public bool IsAvailable => take() is not null;

        public async Task<PictureSource?> TakePhotoAsync() =>
            take() is { } takePhoto && await takePhoto() is { } photo ? SourceOf(photo) : null;
    }

    private static Task<byte[]> Read(SharedPicture picture) => picture switch
    {
        { IsTooLarge: true } => Task.FromException<byte[]>(new InvalidDataException("The file is too large.")),
        { Content: { } content } => Task.FromResult(content),
        _ => Task.FromException<byte[]>(new IOException("The shared file could not be read.")),
    };

    private string? TakeResumeState()
    {
        var text = ResumeState;
        ResumeState = null;
        return text;
    }
}
