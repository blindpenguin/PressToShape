using System;
using System.Globalization;
using Avalonia;
using Avalonia.Markup.Xaml;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;

namespace PressToShape.App;

public partial class PressToShapeApp : Application
{
    // Keeps the language preference (which saves the language on change) alive for the app's lifetime.
    private LanguagePreference? _languagePreference;
    private ISettingsStore? _settingsStore;

    public PressToShapeApp()
    {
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
            new ResumeHooks(TakeResumeState, capture => CaptureResumeState = capture));

        base.OnFrameworkInitializationCompleted();
    }

    private string? TakeResumeState()
    {
        var text = ResumeState;
        ResumeState = null;
        return text;
    }
}
