using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Editor;

internal abstract partial class EditorShellViewModel
{
    private readonly IMessageDialogs? _messages;
    private bool _started;
    private readonly IAppLauncher? _appLauncher;
    private readonly IFileAssociation? _fileAssociation;
    private readonly IFileAssociation? _svgAssociation;

    /// <summary>
    /// Runs the start of the layout, once, when it is shown. A failure is reported to the user and does not escape, because the view calls
    /// this from an <c>async void</c> handler. Later calls do nothing.
    /// </summary>
    public async Task TryStartAsync()
    {
        if (_started)
        {
            return;
        }

        _started = true;
        await GuardAsync(async () =>
        {
            await StartAsync();
            return false;
        });
    }

    /// <summary>What the app was started with. Set before the start runs.</summary>
    public StartRequest StartRequest { get; init; } = StartRequest.None;

    /// <summary>
    /// Offers waiting recovery copies, then tells of a crash, then opens the drawings the app was started with, and, unless this window has
    /// a drawing by then, shows the new document dialog. A dialog that is closed without a choice leaves the blank start document.
    /// </summary>
    protected virtual async Task StartAsync()
    {
        // The app may have been moved, or be a newer copy, since it was registered for the drawings.
        if (_fileAssociation is not null)
        {
            await _fileAssociation.RefreshAsync();
        }

        if (_svgAssociation is not null)
        {
            await _svgAssociation.RefreshAsync();
        }

        var outcome = StartRequest.OffersRecovery ? await TryRecoverAsync() : RecoveryOutcome.NothingRestored;
        if (outcome == RecoveryOutcome.AppLeft)
        {
            // The crash is told of at the next start.
            return;
        }

        await AnnounceCrashAsync();

        // A restored drawing keeps this window. Otherwise the first file takes it.
        var isFree = outcome == RecoveryOutcome.NothingRestored;
        var further = StartRequest.Paths.Skip(isFree ? 1 : 0).ToList();
        if (isFree && StartRequest.Paths.Count > 0)
        {
            isFree = !await _files.OpenStartFileAsync(StartRequest.Paths[0]);
        }

        foreach (var path in further)
        {
            await OpenInNewWindowAsync(path);
        }

        if (isFree)
        {
            await _files.ShowNewDocumentDialogAsync();
        }
    }

    private async Task OpenInNewWindowAsync(string path)
    {
        if (_appLauncher?.OpenInNewWindow(path) != true && _messages is not null)
        {
            await _messages.ShowErrorAsync(string.Format(_localizer.Culture, _localizer.T("Could not open “{0}”."), Path.GetFileName(path)));
        }
    }

    /// <summary>
    /// Like <see cref="ConfirmCloseAsync"/>, but a failure does not escape: it is reported to the user and closing is not allowed.
    /// The view calls this from an <c>async void</c> handler, where an exception would end the app.
    /// </summary>
    public Task<bool> TryConfirmCloseAsync() => GuardAsync(ConfirmCloseAsync);

    /// <summary>Runs a flow that may close or leave the app. If it fails, the user gets an error message and the answer is "stay".</summary>
    /// <param name="flow">The flow. It returns whether the app was told to end.</param>
    protected async Task<bool> GuardAsync(Func<Task<bool>> flow)
    {
        ArgumentNullException.ThrowIfNull(flow);

        try
        {
            return await flow();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await ReportFailureAsync();
            return false;
        }
    }

    protected async Task ReportFailureAsync()
    {
        try
        {
            if (_messages is not null)
            {
                await _messages.ShowErrorAsync(_localizer.T("The operation could not be done."));
            }
        }
        catch (Exception)
        {
            // The message itself failed. Nothing more can be shown, and the app stays open.
        }
    }
}
