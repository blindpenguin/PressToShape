using System;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;

namespace PressToShape.App.Workspace;

/// <summary>
/// Runs a document command for an editor: a success is applied as one step, anything else is explained to the user and changes nothing.
/// A command can run off the UI thread, and the runner is busy meanwhile.
/// </summary>
internal sealed class CommandRunner
{
    private readonly EditorState _state;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Func<Func<PathOperationResult>, Task<PathOperationResult>> _background;

    public CommandRunner(
        EditorState state,
        IMessageDialogs messages,
        ILocalizer localizer,
        Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _background = background ?? (work => Task.Run(work));
    }

    /// <summary>Raised when <see cref="IsBusy"/> changes.</summary>
    public event EventHandler? BusyChanged;

    /// <summary>
    /// Whether an operation is running off the UI thread. The editor state counts that as a drag in progress, which keeps undo, redo and the
    /// keys that edit from running meanwhile.
    /// </summary>
    public bool IsBusy { get; private set; }

    /// <summary>
    /// Runs the operation, off the UI thread if asked, and applies the result if the document is still the one the work started from. A thrown
    /// argument, state or arithmetic error counts as a failed operation.
    /// </summary>
    public async Task RunAsync(Document start, Func<PathOperationResult> operation, HistoryStepType step, bool background = false, Action? beforeEdit = null)
    {
        var result = background ? await RunInBackgroundAsync(operation).ConfigureAwait(true) : Guarded(operation);
        if (ReferenceEquals(_state.Document, start))
        {
            await ApplyAsync(result, step, beforeEdit).ConfigureAwait(true);
        }
    }

    /// <summary>Applies the result of an operation that already ran.</summary>
    /// <param name="result">The result.</param>
    /// <param name="step">The name of the history step.</param>
    /// <param name="beforeEdit">Runs before a success is applied.</param>
    /// <param name="afterEdit">Runs after a success is applied and its shapes are selected.</param>
    public async Task ApplyAsync(PathOperationResult result, HistoryStepType step, Action? beforeEdit = null, Action? afterEdit = null)
    {
        if (result.Succeeded)
        {
            beforeEdit?.Invoke();
            _state.Edit(step, _ => result.Document!);
            _state.SetSelection(result.NewShapeIds);
            afterEdit?.Invoke();
            return;
        }

        var text = result.Failure == PathOperationFailure.Empty
            ? _localizer.T("The operation left nothing, so nothing was changed.")
            : _localizer.T("The operation could not be done.");
        await _messages.ShowErrorAsync(text).ConfigureAwait(true);
    }

    private async Task<PathOperationResult> RunInBackgroundAsync(Func<PathOperationResult> operation)
    {
        SetBusy(true);
        try
        {
            return await _background(() => Guarded(operation)).ConfigureAwait(true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        IsBusy = busy;
        _state.IsDragInProgress = busy;
        BusyChanged?.Invoke(this, EventArgs.Empty);
    }

    private static PathOperationResult Guarded(Func<PathOperationResult> operation)
    {
        try
        {
            return operation();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or ArithmeticException)
        {
            return PathOperationResult.Fail(PathOperationFailure.Invalid);
        }
    }
}
