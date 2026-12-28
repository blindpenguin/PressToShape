using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Views.Tablet;
using PressToShape.App.Workspace;

namespace PressToShape.App;

/// <summary>
/// Chooses the layout, in this one place, by the kind of application: an application with a window (Linux, Windows) shows the desktop layout, an
/// Android activity shows the tablet layout. The two layouts share the document, the tools and the file logic, and differ in the shell around them.
/// The choice takes what it needs as arguments, so it can be tested without the real settings file.
/// </summary>
internal static class AppLayout
{
    /// <param name="lifetime">The application lifetime of the platform.</param>
    /// <param name="settings">The settings file.</param>
    /// <param name="arguments">The command line of the desktop.</param>
    /// <param name="localizer">The translator.</param>
    /// <param name="exitRequested">Gives the call that ends the app (Android). It is read when the user leaves, so the head can set it late.</param>
    /// <param name="recovery">Keeps the recovery copies. <c>null</c> turns autosave and recovery off on the desktop. The tablet makes drawings of the copies it finds.</param>
    public static void Choose(IApplicationLifetime? lifetime, ISettingsStore settings, ILocalizer localizer, Func<Action?> exitRequested, IRecoveryStore? recovery = null, ResumeHooks? resume = null, IIncomingQueue<PictureSource>? incoming = null, ICamera? camera = null, IPaletteStore? palettes = null, ICrashReportStore? crashes = null, Func<string, bool>? share = null, IReadOnlyList<string>? arguments = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(exitRequested);

        if (lifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new FileServices(
                settings,
                new LocalFileStore(),
                new AvaloniaFileDialogs(() => FrontWindow(desktop), localizer),
                new AvaloniaMessageDialogs(() => FrontWindow(desktop), localizer),
                SettingsDialogs: new AvaloniaSettingsDialogs(() => desktop.MainWindow),
                NewDocumentDialogs: new AvaloniaNewDocumentDialogs(() => desktop.MainWindow),
                ExportDialogs: new AvaloniaExportDialogs(() => desktop.MainWindow),
                Recovery: recovery,
                RecoveryDialogs: new AvaloniaRecoveryDialogs(() => desktop.MainWindow),
                DocumentSettingsDialogs: new AvaloniaDocumentSettingsDialogs(() => desktop.MainWindow),
                SystemClipboard: new AvaloniaSystemClipboard(() => desktop.MainWindow, localizer),
                Palettes: palettes,
                Crashes: crashes is null ? null : new CrashServices(crashes, new AvaloniaCrashDialogs(() => desktop.MainWindow), Launcher: new AvaloniaUriLauncher(() => desktop.MainWindow)),
                AppLauncher: new ProcessAppLauncher(),
                FileAssociation: CreateFileAssociation(forSvg: false),
                SvgAssociation: CreateFileAssociation(forSvg: true));
            var window = new MainWindow
            {
                DataContext = new DesktopShellViewModel(
                    new DesktopAppShutdown(),
                    localizer,
                    services,
                    new HelpServices(new AvaloniaUriLauncher(() => desktop.MainWindow), new AvaloniaAboutDialogs(() => desktop.MainWindow)))
                {
                    StartRequest = StartRequest.FromArguments(arguments ?? []),
                },
            };
            window.RememberPlacement(settings);

            // Another program may have copied a picture meanwhile.
            window.Activated += (_, _) => _ = ((EditorShellViewModel)window.DataContext!).RefreshClipboardAsync();
            desktop.MainWindow = window;
        }
        else if (lifetime is IActivityApplicationLifetime activity)
        {
            activity.MainViewFactory = TabletFactory(settings, localizer, exitRequested, recovery, resume: resume, incoming: incoming, camera: camera, palettes: palettes, crashes: crashes, share: share, incomingDrawings: incomingDrawings);
        }
    }

    // Only Linux can be set up from inside the app.
    private static LinuxFileAssociation? CreateFileAssociation(bool forSvg) => OperatingSystem.IsLinux()
        ? new LinuxFileAssociation(
            new LocalUserFiles(),
            new ProcessRunner(),
            LinuxFileAssociation.DataFolder(Environment.GetEnvironmentVariable, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)),
            ProcessAppLauncher.ProgramPath(Environment.GetEnvironmentVariable, Environment.ProcessPath),
            forSvg)
        : null;

    // Questions and pickers opened from the settings window must be owned by it, or they could open behind it.
    private static Window? FrontWindow(IClassicDesktopStyleApplicationLifetime desktop) =>
        desktop.MainWindow?.OwnedWindows.LastOrDefault(window => window is SettingsWindow) ?? desktop.MainWindow;

    /// <summary>The call that builds the tablet layout when the activity asks for its view. Nothing is built before that.</summary>
    internal static Func<Control> TabletFactory(ISettingsStore settings, ILocalizer localizer, Func<Action?> exitRequested, IRecoveryStore? recovery = null, IDrawingLibrary? drawings = null, ResumeHooks? resume = null, IIncomingQueue<PictureSource>? incoming = null, ICamera? camera = null, IPaletteStore? palettes = null, ICrashReportStore? crashes = null, Func<string, bool>? share = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(exitRequested);

        // Android can ask for a new view in the same process. The shell before must let go of its copy, so the new one can take it over.
        TabletShellViewModel? previous = null;
        return () =>
        {
            previous?.ReleaseAutosave();
            var view = CreateTabletShell(settings, localizer, exitRequested, recovery, drawings, resume, incoming, camera, palettes, crashes, share, incomingDrawings);
            previous = view.DataContext as TabletShellViewModel;
            return view;
        };
    }

    // The files of Android come from the system picker and have no path, so they are kept in a registry and read through it. Their references
    // do not survive a restart, so the recent files live in memory only while the app runs. The dialogs are shown inside the layout, because there are no windows.
    internal static TabletShellView CreateTabletShell(ISettingsStore settings, ILocalizer localizer, Func<Action?> exitRequested, IRecoveryStore? recovery = null, IDrawingLibrary? drawings = null, ResumeHooks? resume = null, IIncomingQueue<PictureSource>? incoming = null, ICamera? camera = null, IPaletteStore? palettes = null, ICrashReportStore? crashes = null, Func<string, bool>? share = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)
    {
        var registry = new StorageFileRegistry();
        var dialogs = new MessageDialogHost();
        var settingsHost = new SettingsDialogHost();
        var newDocumentHost = new NewDocumentDialogHost();
        var exportHost = new ExportDialogHost();
        var documentSettingsHost = new DocumentSettingsDialogHost();
        var crashHost = new CrashReportDialogHost();
        var view = new TabletShellView();
        var services = new FileServices(
            settings,
            new StorageFileStore(registry),
            new AvaloniaFileDialogs(() => TopLevel.GetTopLevel(view), localizer, registry),
            new OverlayMessageDialogs(dialogs, localizer),
            RemembersRecentFiles: false,
            SettingsDialogs: new OverlaySettingsDialogs(settingsHost),
            NewDocumentDialogs: new OverlayNewDocumentDialogs(newDocumentHost),
            ExportDialogs: new OverlayExportDialogs(exportHost),
            DocumentSettingsDialogs: new OverlayDocumentSettingsDialogs(documentSettingsHost),
            SystemClipboard: new AvaloniaSystemClipboard(() => TopLevel.GetTopLevel(view), localizer),
            Camera: camera,
            Palettes: palettes,
            Crashes: crashes is null ? null : new CrashServices(crashes, new OverlayCrashDialogs(crashHost), Share: share));
        var shell = new TabletShellViewModel(new DelegateAppShutdown(() => exitRequested()?.Invoke()), localizer, services, dialogs, drawings ?? new LocalDrawingLibrary(LocalDrawingLibrary.DefaultFolder), settingsHost, newDocumentHost, exportHost, documentSettingsHost, recovery, resume?.Take, incoming, crashHost, incomingDrawings);
        resume?.OnCapture(shell.CaptureResumeState);
        view.DataContext = shell;
        return view;
    }
}
