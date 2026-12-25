using System;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// Root of the tablet layout. Adds the compact toolbar, the actions panel, the tool column, the floating panel and the
/// in-layout message dialog to what every shell has (see <see cref="EditorShellViewModel"/>). The Back button goes through
/// <see cref="RequestBackAsync"/>.
/// </summary>
internal sealed class TabletShellViewModel : EditorShellViewModel
{
    private readonly IAppShutdown _shutdown;

    /// <param name="shutdown">Ends the app. Called only when leaving is allowed.</param>
    /// <param name="localizer">The translator.</param>
    /// <param name="services">Files, pickers and dialogs. On the tablet the dialogs are shown through <paramref name="dialogs"/>.</param>
    /// <param name="dialogs">Holds the message dialog that the layout shows over everything else.</param>
    public TabletShellViewModel(IAppShutdown shutdown, ILocalizer localizer, FileServices services, MessageDialogHost dialogs, SettingsDialogHost? settingsHost = null, NewDocumentDialogHost? newDocumentHost = null, RecoveryDialogHost? recoveryHost = null, ExportDialogHost? exportHost = null, DocumentSettingsDialogHost? documentSettingsHost = null)
        : base(localizer, services, showRulersByDefault: false, handleLayout: HandleLayout.Touch)
    {
        _shutdown = shutdown ?? throw new ArgumentNullException(nameof(shutdown));
        Dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        SettingsHost = settingsHost ?? new SettingsDialogHost();
        NewDocumentHost = newDocumentHost ?? new NewDocumentDialogHost();
        RecoveryHost = recoveryHost ?? new RecoveryDialogHost();
        ExportHost = exportHost ?? new ExportDialogHost();
        DocumentSettingsHost = documentSettingsHost ?? new DocumentSettingsDialogHost();

        Panel = new TabletPanelViewModel(Inspector, localizer);
        Column = new TabletToolColumnViewModel(Toolbox, State, localizer, new TabletColorSwatchViewModel(Inspector.Properties, Panel, localizer));
        Actions = new ActionsPanelViewModel(localizer, FileCommands, EditCommands, ObjectCommands, PathCommands, OpenSettingsCommand, LiveShapeCommands, GeneratorCommands, BarPreferences, MirrorCommands, MaskCommands, LayerCommands);
        Toolbar = new TabletToolbarViewModel(localizer, this, UndoCommand, RedoCommand, Actions, Panel);
        // The panel and the column live as long as the shell, so this subscription is never removed.
        Actions.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ActionsPanelViewModel.IsOpen) && Actions.IsOpen)
            {
                Column.CloseFlyouts();
            }
        };
        StatusBar = new StatusBarViewModel(State, localizer, FitToWindow, PathEditing);
    }

    public TabletToolbarViewModel Toolbar { get; }

    /// <summary>The status bar under the canvas: selection summary, the busy text and the zoom controls.</summary>
    public StatusBarViewModel StatusBar { get; }

    public TabletPanelViewModel Panel { get; }

    /// <summary>The actions panel that the "..." button opens.</summary>
    public ActionsPanelViewModel Actions { get; }

    /// <summary>The tool column with its tool groups and the swatches.</summary>
    public TabletToolColumnViewModel Column { get; }

    /// <summary>The message dialog that is shown over the layout, or nothing.</summary>
    public MessageDialogHost Dialogs { get; }

    /// <summary>The settings that are shown over the layout, or nothing. The same host is given to <see cref="Services.OverlaySettingsDialogs"/>.</summary>
    public SettingsDialogHost SettingsHost { get; }

    /// <summary>The new document dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayNewDocumentDialogs"/>.</summary>
    public NewDocumentDialogHost NewDocumentHost { get; }

    /// <summary>The export dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayExportDialogs"/>.</summary>
    public ExportDialogHost ExportHost { get; }

    /// <summary>The Document Settings dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayDocumentSettingsDialogs"/>.</summary>
    public DocumentSettingsDialogHost DocumentSettingsHost { get; }

    /// <summary>The recovery dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayRecoveryDialogs"/>.</summary>
    public RecoveryDialogHost RecoveryHost { get; }

    /// <summary>
    /// The Back button was pressed (after the view closed a menu of the status bar, if one was open). It closes the topmost thing that is open and
    /// stops there: a message dialog (as Cancel), then the new document dialog (closed without a choice), then the settings (a page goes back to the list, the list cancels), then the actions panel, then a tool group flyout, then the panel. Only when none of them is open does it do what
    /// <see cref="RequestLeaveAsync"/> does.
    /// </summary>
    /// <returns>Whether the app was told to end.</returns>
    public Task<bool> RequestBackAsync()
    {
        if (Dialogs.IsOpen)
        {
            Dialogs.Dismiss();
            return Task.FromResult(false);
        }

        // Nothing is open behind the recovery dialog yet, so Back leaves without a question and the copies stay.
        if (RecoveryHost.IsOpen)
        {
            RecoveryHost.Abandon();
            _shutdown.Shutdown();
            return Task.FromResult(true);
        }

        if (ExportHost.IsOpen)
        {
            ExportHost.Dismiss();
            return Task.FromResult(false);
        }

        if (DocumentSettingsHost.IsOpen)
        {
            DocumentSettingsHost.Dismiss();
            return Task.FromResult(false);
        }

        if (NewDocumentHost.IsOpen)
        {
            NewDocumentHost.Dismiss();
            return Task.FromResult(false);
        }

        if (SettingsHost.IsOpen)
        {
            SettingsHost.Back();
            return Task.FromResult(false);
        }

        if (Actions.IsOpen)
        {
            Actions.Close();
            return Task.FromResult(false);
        }

        if (Column.HasOpenFlyout)
        {
            Column.CloseFlyouts();
            return Task.FromResult(false);
        }

        if (Panel.IsOpen)
        {
            Panel.Close();
            return Task.FromResult(false);
        }

        if (Canvas.SimplifyBar?.TryCancel() == true)
        {
            return Task.FromResult(false);
        }

        return RequestLeaveAsync();
    }

    /// <summary>
    /// Like <see cref="RequestBackAsync"/>, but a failure does not escape: it is reported to the user and the app stays. The view calls this from
    /// an <c>async void</c> handler, where an exception would end the app.
    /// </summary>
    public Task<bool> TryRequestBackAsync() => GuardAsync(RequestBackAsync);

    /// <summary>
    /// Leaving was asked for. While a message dialog is open, Back closes it like Cancel and the app stays. Otherwise: without unsaved
    /// changes the app is left at once, with them the user is asked to save, discard or cancel, and the app is left only after a
    /// successful save or after discarding.
    /// </summary>
    /// <returns>Whether the app was told to end.</returns>
    public async Task<bool> RequestLeaveAsync()
    {
        if (Dialogs.IsOpen)
        {
            Dialogs.Dismiss();
            return false;
        }

        if (ExportHost.IsOpen)
        {
            ExportHost.Dismiss();
            return false;
        }

        if (DocumentSettingsHost.IsOpen)
        {
            DocumentSettingsHost.Dismiss();
            return false;
        }

        if (NewDocumentHost.IsOpen)
        {
            NewDocumentHost.Dismiss();
            return false;
        }

        if (SettingsHost.IsOpen)
        {
            SettingsHost.Dismiss();
            return false;
        }

        if (!await ConfirmCloseAsync())
        {
            return false;
        }

        _shutdown.Shutdown();
        return true;
    }
}
