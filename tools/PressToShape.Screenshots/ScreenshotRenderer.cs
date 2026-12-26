using System;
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
using PressToShape.App.Views;

namespace PressToShape.Screenshots;

/// <summary>
/// Renders the real desktop window headlessly: the app's own themes and views, dark, in English, with the Inter font, at a fixed size.
/// It keeps its settings in memory and writes no recovery copies, so the user's files are neither read nor changed.
/// Everything must be called from the thread that called <see cref="Start"/>.
/// </summary>
internal static class ScreenshotRenderer
{
    public const int Width = 1440;

    public const int Height = 900;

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
    internal sealed class FixedSettingsStore : ISettingsStore
    {
        public AppSettings Load() => new() { Language = "en" };

        public void Save(AppSettings settings)
        {
        }
    }
}
