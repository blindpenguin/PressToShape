using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views;
using PressToShape.App.Views.Tablet;

namespace PressToShape.Screenshots;

/// <summary>
/// Renders the real desktop window or tablet layout headlessly: the app's own themes and views, dark, in English, with the Inter font, at a fixed size.
/// It keeps its settings in memory and writes no recovery copies, so the user's files are neither read nor changed.
/// Everything must be called from the thread that called <see cref="Start"/>.
/// </summary>
internal static class ScreenshotRenderer
{
    public const int Width = 1440;

    public const int Height = 900;

    /// <summary>The size of a tablet of 2560x1600 pixels in layout units.</summary>
    public const int TabletWidth = 1280;

    public const int TabletHeight = 800;

    private static readonly TimeSpan LoadLimit = TimeSpan.FromSeconds(30);

    private static bool _started;

    public static void Start()
    {
        if (_started)
        {
            return;
        }

        AppBuilder.Configure(() => new PressToShapeApp(new FixedSettingsStore()))
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .WithInterFont()
            .SetupWithoutStarting();
        _started = true;
    }

    /// <summary>Shows a fresh window, lets <paramref name="setup"/> arrange it and returns the picture.</summary>
    public static Bitmap Render(Action<DesktopShellViewModel> setup, Func<DesktopShellViewModel, Window>? dialog = null)
    {
        ArgumentNullException.ThrowIfNull(setup);

        var localizer = LocalizationHost.Localizer;
        MainWindow? window = null;
        var services = new FileServices(
            new FixedSettingsStore(),
            new LocalFileStore(),
            new AvaloniaFileDialogs(() => window, localizer),
            new AvaloniaMessageDialogs(() => window, localizer));
        var shell = new DesktopShellViewModel(new DelegateAppShutdown(() => { }), localizer, services);
        window = new MainWindow { DataContext = shell, Width = Width, Height = Height };
        try
        {
            window.Show();
            Settle();
            setup(shell);
            Settle();
            return dialog is null ? Capture(window) : RenderDialog(dialog(shell));
        }
        finally
        {
            window.Close();
            Settle();
        }
    }

    /// <summary>
    /// Shows a fresh tablet layout with the samples in its gallery, opens the drawing <paramref name="open"/> if one is given, lets
    /// <paramref name="setup"/> arrange it and returns the picture.
    /// </summary>
    /// <exception cref="InvalidDataException">The gallery or the drawing did not load.</exception>
    public static Bitmap RenderTablet(SampleLibrary library, Guid? open, Action<TabletShellViewModel>? setup)
    {
        ArgumentNullException.ThrowIfNull(library);

        var localizer = LocalizationHost.Localizer;
        var settings = new FixedSettingsStore(penOnly: true);
        var dialogs = new MessageDialogHost();
        var settingsHost = new SettingsDialogHost();
        var newDocumentHost = new NewDocumentDialogHost();
        var exportHost = new ExportDialogHost();
        var documentSettingsHost = new DocumentSettingsDialogHost();
        var view = new TabletShellView();
        var services = new FileServices(
            settings,
            new LocalFileStore(),
            new AvaloniaFileDialogs(() => TopLevel.GetTopLevel(view), localizer),
            new OverlayMessageDialogs(dialogs, localizer),
            RemembersRecentFiles: false,
            SettingsDialogs: new OverlaySettingsDialogs(settingsHost),
            NewDocumentDialogs: new OverlayNewDocumentDialogs(newDocumentHost),
            ExportDialogs: new OverlayExportDialogs(exportHost),
            DocumentSettingsDialogs: new OverlayDocumentSettingsDialogs(documentSettingsHost));
        var shell = new TabletShellViewModel(
            new DelegateAppShutdown(() => { }), localizer, services, dialogs, library, settingsHost, newDocumentHost, exportHost, documentSettingsHost);
        view.DataContext = shell;
        var window = new Window { Width = TabletWidth, Height = TabletHeight, Content = view };
        try
        {
            window.Show();
            WaitFor(() => shell.Gallery.Items.Count > 0 && shell.Gallery.Thumbnails.IsCompleted, "The gallery did not load.");
            if (open is { } id)
            {
                var opening = shell.Gallery.Items.Single(item => item.Id == id).OpenCommand.ExecuteAsync(null);
                WaitFor(() => opening.IsCompleted && !shell.Gallery.IsOpen, "The drawing did not open.");
                shell.FitToWindow();
            }

            Settle();
            setup?.Invoke(shell);
            Settle();
            return Capture(window);
        }
        finally
        {
            shell.ReleaseAutosave();
            window.Close();
            Settle();
        }
    }

    private static void WaitFor(Func<bool> done, string failure)
    {
        // Listing, thumbnails and reading a drawing run on other threads.
        var watch = Stopwatch.StartNew();
        do
        {
            Settle();
            if (done())
            {
                return;
            }

            Thread.Sleep(1);
        }
        while (watch.Elapsed < LoadLimit);

        throw new InvalidDataException(failure);
    }

    private static WriteableBitmap RenderDialog(Window dialog)
    {
        try
        {
            dialog.Show();
            Settle();

            // The export dialog makes its preview on other threads.
            if (dialog.DataContext is ExportViewModel export)
            {
                export.Start();
                while (export.IsUpdating)
                {
                    Settle();
                }
            }

            Settle();
            return Capture(dialog);
        }
        finally
        {
            dialog.Close();
        }
    }

    private static WriteableBitmap Capture(Window window) =>
        window.CaptureRenderedFrame() ?? throw new InvalidOperationException("Nothing was rendered.");

    // Layout and rendering post further work, so a few rounds are needed.
    private static void Settle()
    {
        for (var round = 0; round < 3; round++)
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        }
    }

    // The defaults of a fresh installation, in English on every machine.
    internal sealed class FixedSettingsStore(bool penOnly = false) : ISettingsStore
    {
        public AppSettings Load() => new() { Language = "en", PenOnly = penOnly ? JsonSerializer.SerializeToElement(true) : null };

        public void Save(AppSettings settings)
        {
        }
    }
}
