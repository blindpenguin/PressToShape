using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.IO;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// Root of the tablet layout. Adds the compact toolbar, the actions panel, the tool menu and favorites, the floating panel and the
/// in-layout message dialog to what every shell has (see <see cref="EditorShellViewModel"/>). The Back button goes through
/// <see cref="RequestBackAsync"/>.
/// </summary>
internal sealed partial class TabletShellViewModel : EditorShellViewModel
{
    private readonly IAppShutdown _shutdown;
    private readonly ILocalizer _localizer;
    private readonly IPaletteStore? _palettes;
    private readonly IDrawingLibrary _library;
    private readonly IRecoveryStore? _oldCopies;
    private readonly IMessageDialogs _messages;
    private readonly DrawingSaver _saver;
    private bool _switching;
    private bool _tickFailed;
    private readonly Func<string?>? _takeResume;
    private ResumeState? _pendingView;
    private bool _reopening;

    /// <param name="shutdown">Ends the app. Called only when leaving is allowed.</param>
    /// <param name="localizer">The translator.</param>
    /// <param name="services">Files, pickers and dialogs. On the tablet the dialogs are shown through <paramref name="dialogs"/>.</param>
    /// <param name="dialogs">Holds the message dialog that the layout shows over everything else.</param>
    /// <param name="library">Keeps the drawings.</param>
    /// <param name="settingsHost">Holds the settings that the layout shows.</param>
    /// <param name="newDocumentHost">Holds the new document dialog that the layout shows.</param>
    /// <param name="exportHost">Holds the export dialog that the layout shows.</param>
    /// <param name="documentSettingsHost">Holds the Document Settings dialog that the layout shows.</param>
    /// <param name="oldCopies">The recovery copies of earlier versions, which become drawings at the start.</param>
    /// <param name="takeResume">Gives the <see cref="ResumeState"/> text the platform kept, or <c>null</c>.</param>
    /// <param name="incoming">The pictures the platform hands over, or <c>null</c> where there are none.</param>
    public TabletShellViewModel(IAppShutdown shutdown, ILocalizer localizer, FileServices services, MessageDialogHost dialogs, IDrawingLibrary library, SettingsDialogHost? settingsHost = null, NewDocumentDialogHost? newDocumentHost = null, ExportDialogHost? exportHost = null, DocumentSettingsDialogHost? documentSettingsHost = null, IRecoveryStore? oldCopies = null, Func<string?>? takeResume = null, IIncomingQueue<PictureSource>? incoming = null, CrashReportDialogHost? crashHost = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)
        : base(localizer, services, showRulersByDefault: false, handleLayout: HandleLayout.Touch)
    {
        _shutdown = shutdown ?? throw new ArgumentNullException(nameof(shutdown));
        Dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        CrashHost = crashHost ?? new CrashReportDialogHost();
        SettingsHost = settingsHost ?? new SettingsDialogHost();
        NewDocumentHost = newDocumentHost ?? new NewDocumentDialogHost();
        ExportHost = exportHost ?? new ExportDialogHost();
        DocumentSettingsHost = documentSettingsHost ?? new DocumentSettingsDialogHost();

        Panel = new TabletPanelViewModel(Inspector, localizer);
        SettingsBar = new SettingsBarViewModel(State, Inspector.Properties, Panel, Canvas);
        var favorites = new ToolFavorites(services.Settings);
        ToolMenu = new ToolMenuViewModel(Toolbox, State, favorites, localizer, SettingsBar);
        FavoriteTools = new FavoriteToolsViewModel(Toolbox, State, favorites);
        Actions = new ActionsPanelViewModel(localizer, FileCommands, EditCommands, ObjectCommands, PathCommands, OpenSettingsCommand, LiveShapeCommands, GeneratorCommands, BarPreferences, MirrorCommands, MaskCommands, LayerCommands,
            new AsyncRelayCommand(() => GuardAsync(async () =>
            {
                await FileService.SaveCopyAsync();
                return false;
            })),
            services.Camera is { IsAvailable: true } ? TakePhotoCommand : null);
        _camera = services.Camera;
        _localizer = localizer;
        _palettes = services.Palettes;
        _library = library ?? throw new ArgumentNullException(nameof(library));
        _oldCopies = oldCopies;
        _takeResume = takeResume;
        _messages = services.Messages;
        var time = services.Time ?? TimeProvider.System;
        _saver = new DrawingSaver(State, library, TextMeasurer, time, services.Messages, localizer);
        Gallery = new GalleryViewModel(
            localizer, library, services.Files, services.Dialogs, services.Messages, dialogs,
            services.DocumentExporter ?? new DocumentExporter(TextMeasurer), OpenDrawingAsync, CreateDocumentAsync, pictures: services.PictureImporter, palettes: services.Palettes,
            svg: new SvgLoader(TextMeasurer, services.PictureImporter ?? new PictureImporter(), localizer));
        ModifierButtons = new ModifierButtonsViewModel(State, Gallery);
        FileService.NameWithoutFile = () => _saver.Name;
        Toolbar = new TabletToolbarViewModel(localizer, this, UndoCommand, RedoCommand, Actions, Panel, new AsyncRelayCommand(() => GuardAsync(CloseDrawingAsync)));
        // The panel lives as long as the shell, so this subscription is never removed.
        Actions.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ActionsPanelViewModel.IsOpen) && Actions.IsOpen)
            {
                TakePhotoCommand.NotifyCanExecuteChanged();
            }
        };
        Canvas.PropertyChanged += OnCanvasSized;
        Canvas.PressGuard = Panel;
        StatusBar = new StatusBarViewModel(State, localizer, FitToWindow, PathEditing, Images);
        AttachIncoming(incoming, services.PictureImporter);
        AttachIncomingDrawings(incomingDrawings);
    }

    public TabletToolbarViewModel Toolbar { get; }

    /// <summary>The status bar under the canvas: selection summary, the busy text and the zoom controls.</summary>
    public StatusBarViewModel StatusBar { get; }

    public TabletPanelViewModel Panel { get; }

    /// <summary>The bar at the top of the canvas with the settings that fit what is selected or the active tool.</summary>
    public SettingsBarViewModel SettingsBar { get; }

    /// <summary>The actions panel that the "..." button opens.</summary>
    public ActionsPanelViewModel Actions { get; }

    /// <summary>The menu with every tool, which the button at the left end of the status bar opens.</summary>
    public ToolMenuViewModel ToolMenu { get; }

    /// <summary>The favorite tools that float over the left side of the canvas.</summary>
    public FavoriteToolsViewModel FavoriteTools { get; }

    /// <summary>The Shift and Alt buttons at the bottom left of the canvas.</summary>
    public ModifierButtonsViewModel ModifierButtons { get; }

    /// <summary>The message dialog that is shown over the layout, or nothing.</summary>
    public MessageDialogHost Dialogs { get; }

    /// <summary>The message about a crash that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayCrashDialogs"/>.</summary>
    public CrashReportDialogHost CrashHost { get; }

    /// <summary>The settings that are shown over the layout, or nothing. The same host is given to <see cref="Services.OverlaySettingsDialogs"/>.</summary>
    public SettingsDialogHost SettingsHost { get; }

    /// <summary>The new document dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayNewDocumentDialogs"/>.</summary>
    public NewDocumentDialogHost NewDocumentHost { get; }

    /// <summary>The export dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayExportDialogs"/>.</summary>
    public ExportDialogHost ExportHost { get; }

    /// <summary>The Document Settings dialog that is shown over the layout, or nothing. The same host is given to <see cref="Services.OverlayDocumentSettingsDialogs"/>.</summary>
    public DocumentSettingsDialogHost DocumentSettingsHost { get; }

    /// <summary>The drawings, shown over the editor while no drawing is open.</summary>
    public GalleryViewModel Gallery { get; }

    /// <summary>The name of the open drawing.</summary>
    public override string DocumentName => _saver.Name ?? base.DocumentName;

    // The drawings are always saved, so there is nothing to switch.
    protected override bool OffersAutosave => false;

    /// <summary>Never: the drawings are saved by themselves.</summary>
    public override bool IsDirty => false;

    /// <inheritdoc/>
    public override async Task AutosaveTickAsync()
    {
        try
        {
            await _saver.TickAsync();
            EndReopening();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (!_tickFailed)
            {
                _tickFailed = true;
                await ReportFailureAsync();
            }
        }
    }

    /// <summary>Saves the drawing before returning, for when the system may end the app. No failure escapes.</summary>
    public override void FlushAutosave()
    {
        try
        {
            _saver.FlushNow();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // There is no time and no place to show anything.
            Trace.TraceWarning("Could not save the drawing: {0}", ex.Message);
        }
    }

    /// <summary>Saves the drawing and lets go of the old copies, when this shell is replaced by another one in the same process.</summary>
    public override void ReleaseAutosave()
    {
        DetachIncoming();
        FlushAutosave();
        _saver.Stop();
        Gallery.ReleaseCopies();
    }

    /// <summary>
    /// The text to keep for the case that the system ends the app, or <c>null</c> when no drawing is open. The drawing is saved first, so a new
    /// one has its place in the library.
    /// </summary>
    public string? CaptureResumeState()
    {
        FlushAutosave();
        return _saver.Id is { } id ? new ResumeState(id, State.ZoomPercent, State.PanX, State.PanY).Write() : null;
    }

    /// <summary>Shows an empty drawing with the next free name. It gets its place in the library with its first change.</summary>
    internal void StartNewDrawing((double Width, double Height)? size)
    {
        var name = Gallery.NextUntitledName();
        FileService.ReplaceWithNewDocument(size);
        ShowDrawing(null, name);
    }

    /// <summary>The start: the copies of earlier versions become drawings, and the gallery is shown.</summary>
    protected override async Task StartAsync()
    {
        Gallery.IsOpen = true;
        var failed = false;
        if (_oldCopies is not null)
        {
            var result = await Task.Run(() => RecoveryMigration.Run(_oldCopies, _library, _localizer));
            Gallery.AddUnreadableCopies(result.Unreadable);
            failed = result.Failed;
        }

        if (!await TryReopenAsync())
        {
            await Gallery.RefreshAsync();
        }

        if (failed)
        {
            await ReportFailureAsync();
        }

        await AnnounceCrashAsync();

        // Pictures that were shared to start the app have been waiting.
        _ready = true;
        ReceiveWaiting();
    }

    /// <summary>New: asks for the size, closes the open drawing and shows an empty one.</summary>
    protected override async Task CreateDocumentAsync()
    {
        await GuardAsync(async () =>
        {
            if (await FileService.AskNewSizeAsync() is not { } size)
            {
                return false;
            }

            await SwitchAsync(async () =>
            {
                if (await SaveAndStopAsync())
                {
                    StartNewDrawing(size);
                }
            });
            return false;
        });
    }

    // Goes back to the drawing that was open when the system ended the app. It never gets in the way: whatever fails, the gallery stays.
    private async Task<bool> TryReopenAsync()
    {
        var resume = ResumeState.Read(_takeResume?.Invoke());
        try
        {
            // A marker that is still there means that the last reopening did not get through.
            if (_library.HasReopenMarker)
            {
                _library.HasReopenMarker = false;
                return false;
            }

            if (resume is null)
            {
                return false;
            }

            _library.HasReopenMarker = true;
            var (name, result) = await Task.Run(() => (
                _library.List().FirstOrDefault(entry => entry.Id == resume.Id)?.Name,
                ProjectFile.Read(_library.Read(resume.Id))));
            var document = result.Document;
            if (document is null || string.IsNullOrWhiteSpace(name))
            {
                _library.HasReopenMarker = false;
                return false;
            }

            FileService.Show(document);
            ShowDrawing(resume.Id, name);
            _reopening = true;
            if (Canvas.ViewportWidth > 0 && Canvas.ViewportHeight > 0)
            {
                Apply(resume);
            }
            else
            {
                _pendingView = resume;
            }

            await ReportMissingSketchAsync(result);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Trace.TraceWarning("Could not reopen the drawing: {0}", ex.Message);
            ClearMarker();
            return false;
        }
    }

    // The base class fits the drawing when the canvas gets its first size. This handler was added later, so it runs after that.
    private void OnCanvasSized(object? sender, PropertyChangedEventArgs e)
    {
        // Only the size: the fit of the base class raises other changes of the canvas while it is still running.
        if (_pendingView is { } view && e.PropertyName is nameof(Canvas.ViewportWidth) or nameof(Canvas.ViewportHeight) && Canvas.ViewportWidth > 0 && Canvas.ViewportHeight > 0)
        {
            _pendingView = null;
            Apply(view);
        }
    }

    private void Apply(ResumeState view)
    {
        State.ZoomPercent = view.Zoom;
        State.SetPan(view.PanX, view.PanY);
    }

    private void EndReopening()
    {
        if (_reopening)
        {
            _reopening = false;
            ClearMarker();
        }
    }

    private void ClearMarker()
    {
        try
        {
            _library.HasReopenMarker = false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The next start shows the gallery instead of the drawing, which does no harm.
            Trace.TraceWarning("Could not remove the reopen marker: {0}", ex.Message);
        }
    }

    private async Task OpenDrawingAsync(Guid id, string name) =>
        await GuardAsync(async () =>
        {
            await SwitchAsync(() => LoadDrawingAsync(id, name));
            return false;
        });

    private async Task LoadDrawingAsync(Guid id, string name)
    {
        ProjectFileResult? result = null;
        try
        {
            result = await Task.Run(() => ProjectFile.Read(_library.Read(id)));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            // Reported below.
        }

        if (result?.Document is not { } document)
        {
            await ReportFailureAsync();
            await Gallery.RefreshAsync();
            return;
        }

        FileService.Show(document);
        ShowDrawing(id, name);
        await ReportMissingSketchAsync(result);
    }

    private Task ReportMissingSketchAsync(ProjectFileResult result) =>
        result.SketchDataMissing
            ? _messages.ShowErrorAsync(_localizer.T("Parts of a sketch could not be read and are empty."))
            : Task.CompletedTask;

    // Back and the gallery button. The result is always "the app stays".
    private async Task<bool> CloseDrawingAsync()
    {
        await SwitchAsync(async () =>
        {
            if (await SaveAndStopAsync())
            {
                ToolMenu.Close();
                Actions.Close();
                Panel.Close();
                Gallery.IsOpen = true;
                await Gallery.RefreshAsync();
            }
        });
        return false;
    }

    // One drawing is opened or closed at a time. A second request meanwhile is ignored.
    private async Task SwitchAsync(Func<Task> change)
    {
        if (_switching)
        {
            return;
        }

        _switching = true;
        try
        {
            await change();
        }
        finally
        {
            _switching = false;
        }

        ReceiveWaiting();
    }

    // Returns false when the drawing cannot be saved and the user wants to stay with it.
    private async Task<bool> SaveAndStopAsync()
    {
        if (!_saver.IsActive)
        {
            return true;
        }

        Canvas.CommitTextEditCommand.Execute(null);
        Canvas.SimplifyBar?.TryCancel();

        // What is drawn while a write runs is written too.
        bool saved;
        do
        {
            saved = await _saver.SaveNowAsync();
        }
        while (saved && _saver.HasUnsaved);

        if (!saved && await Dialogs.ShowAsync(MessageDialogViewModel.ForLosingChanges(_localizer, DocumentName)) != 1)
        {
            return false;
        }

        _saver.Stop();
        _pendingView = null;
        EndReopening();
        return true;
    }

    private void ShowDrawing(Guid? id, string name)
    {
        _saver.Start(id, name);
        Gallery.IsOpen = false;
        Panel.RequestPrepare();
        OnPropertyChanged(nameof(DocumentName));
        OnPropertyChanged(nameof(WindowTitle));
    }

    /// <summary>
    /// The Back button was pressed (after the view closed a menu of the status bar, if one was open). It closes the topmost thing that is open and
    /// stops there: a message dialog (as Cancel), the message about a crash, the rename dialog, the export and the Document Settings dialog, the new document dialog, the
    /// settings (a page goes back to the list, the list cancels), select mode of the gallery, the ring menu, the actions panel, the panel. Only when none of them is open
    /// does it do what <see cref="RequestLeaveAsync"/> does.
    /// </summary>
    /// <returns>Whether the app was told to end.</returns>
    public Task<bool> RequestBackAsync()
    {
        if (Dialogs.IsOpen)
        {
            Dialogs.Dismiss();
            return Task.FromResult(false);
        }

        if (CrashHost.IsOpen)
        {
            CrashHost.Dismiss();
            return Task.FromResult(false);
        }

        if (Gallery.RenameHost.IsOpen)
        {
            Gallery.RenameHost.Dismiss();
            return Task.FromResult(false);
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

        if (Gallery.IsOpen && Gallery.IsSelecting)
        {
            Gallery.CancelSelectionCommand.Execute(null);
            return Task.FromResult(false);
        }

        if (Canvas.Ring is { IsOpen: true } ring)
        {
            ring.Close();
            return Task.FromResult(false);
        }

        if (ToolMenu.IsOpen)
        {
            ToolMenu.Close();
            return Task.FromResult(false);
        }

        if (Actions.IsOpen)
        {
            Actions.Close();
            return Task.FromResult(false);
        }

        if (Canvas.CropBar?.TryCancel() == true)
        {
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
    /// Leaving was asked for. While a dialog is open, it is closed and the app stays. With a drawing open, the drawing is saved and the
    /// gallery is shown. In the gallery the app is left, without a question, because nothing is unsaved there.
    /// </summary>
    /// <returns>Whether the app was told to end.</returns>
    public async Task<bool> RequestLeaveAsync()
    {
        if (Dialogs.IsOpen)
        {
            Dialogs.Dismiss();
            return false;
        }

        if (CrashHost.IsOpen)
        {
            CrashHost.Dismiss();
            return false;
        }

        if (Gallery.RenameHost.IsOpen)
        {
            Gallery.RenameHost.Dismiss();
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

        if (!Gallery.IsOpen)
        {
            return await CloseDrawingAsync();
        }

        _shutdown.Shutdown();
        return true;
    }
}
