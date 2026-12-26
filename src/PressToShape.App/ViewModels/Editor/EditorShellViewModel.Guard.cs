using System;
using System.Threading.Tasks;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Editor;

internal abstract partial class EditorShellViewModel
{
    private readonly IMessageDialogs? _messages;
    private bool _started;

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

    /// <summary>
    /// Offers waiting recovery copies, then tells of a crash, and then, unless a copy was restored, shows the new document dialog. A dialog
    /// that is closed without a choice leaves the blank start document.
    /// </summary>
    protected virtual async Task StartAsync()
    {
        var outcome = await TryRecoverAsync();
        if (outcome == RecoveryOutcome.AppLeft)
        {
            // The crash is told of at the next start.
            return;
        }

        await AnnounceCrashAsync();
        if (outcome == RecoveryOutcome.NothingRestored)
        {
            await _files.ShowNewDocumentDialogAsync();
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
