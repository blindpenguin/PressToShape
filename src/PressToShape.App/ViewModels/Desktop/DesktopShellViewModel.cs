using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Desktop;

/// <summary>
/// Root of the desktop layout. Adds the menu bar, the toolbar and the status bar to what every shell has (see <see cref="EditorShellViewModel"/>).
/// </summary>
internal sealed partial class DesktopShellViewModel : EditorShellViewModel
{
    private readonly IAppShutdown _shutdown;

    public DesktopShellViewModel(IAppShutdown shutdown, ILocalizer localizer, FileServices services, HelpServices? help = null)
        : base(localizer, services)
    {
        _shutdown = shutdown ?? throw new ArgumentNullException(nameof(shutdown));

        // Properties has its own panel on the left, and the toolbar offers what its command sections would repeat.
        Panels = new PanelPreferences(services.Settings);
        Inspector.Properties.ShowCommandSections = false;
        Inspector.ShowTab(InspectorTab.Layers);
        Toolbar = new ToolbarViewModel(State, localizer, UndoCommand, RedoCommand, ObjectCommands, PathCommands, MirrorCommands, FileCommands);
        StatusBar = new StatusBarViewModel(State, localizer, FitToWindow, PathEditing, Images);
        MenuBar = new MenuBarViewModel(State, shutdown, localizer, Inspector.ShowTab, Panels, FitToWindow, FileCommands, EditCommands, ObjectCommands, LayerCommands, PathCommands, Recent, UndoCommand, RedoCommand, OpenSettingsCommand, LiveShapeCommands, GeneratorCommands, BarPreferences, MirrorCommands, MaskCommands, CreateHelpCommands(help, services, localizer));
    }

    public MenuBarViewModel MenuBar { get; }

    /// <summary>Opens the manual (menu item and F1). <c>null</c> without help services.</summary>
    public ICommand? UserManualCommand { get; private set; }

    /// <summary>Visibility and wanted width of the Properties panel.</summary>
    public PanelPreferences Panels { get; }

    public ToolbarViewModel Toolbar { get; }

    public StatusBarViewModel StatusBar { get; }

    // Commands for window-level keyboard shortcuts. They do the same as the matching menu items.
    [RelayCommand]
    private void ZoomIn() => State.ZoomIn();

    [RelayCommand]
    private void ZoomOut() => State.ZoomOut();

    [RelayCommand]
    private void ActualSize() => State.ZoomToActualSize();

    [RelayCommand]
    private void FitArtboard() => FitToWindow();

    [RelayCommand]
    private void ToggleProperties() => Panels.ShowProperties = !Panels.ShowProperties;

    private HelpMenuCommands? CreateHelpCommands(HelpServices? help, FileServices services, ILocalizer localizer)
    {
        if (help is null)
        {
            return null;
        }

        var links = new LinkOpener(help.Launcher, services.Messages, localizer);
        UserManualCommand = new AsyncRelayCommand(() => links.OpenAsync(AppLinks.Manual));
        return new HelpMenuCommands(
            UserManualCommand,
            new AsyncRelayCommand(() => links.OpenAsync(AppLinks.Shortcuts)),
            new AsyncRelayCommand(() => help.AboutDialogs.ShowAsync(new AboutViewModel(localizer, links, AppVersion.NightlyTag, AppVersion.Commit))));
    }

    [RelayCommand]
    private void ToggleRulers() => State.Snapping.ShowRulers = !State.Snapping.ShowRulers;

    [RelayCommand]
    private void Quit() => _shutdown.Shutdown();
}
