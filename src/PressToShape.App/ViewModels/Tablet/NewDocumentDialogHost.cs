using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// Shows the new document dialog inside the layout, for a platform without windows. The layout shows <see cref="Current"/> over the editor
/// while it is not <c>null</c>. Only one is shown at a time: a second request waits until the first is closed.
/// </summary>
internal sealed partial class NewDocumentDialogHost : ViewModelBase
{
    private readonly SemaphoreSlim _turn = new(1, 1);
    private TaskCompletionSource? _pending;

    /// <summary>The dialog that is shown right now, or <c>null</c>.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOpen))]
    public partial NewDocumentViewModel? Current { get; private set; }

    public bool IsOpen => Current is not null;

    /// <summary>Shows the dialog and returns when it is closed, by Create, Open, Cancel or <see cref="Dismiss"/>.</summary>
    public async Task ShowAsync(NewDocumentViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        await _turn.WaitAsync();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnCloseRequested(object? sender, EventArgs e) => pending.TrySetResult();
        try
        {
            _pending = pending;
            viewModel.CloseRequested += OnCloseRequested;
            Current = viewModel;
            await pending.Task;
        }
        finally
        {
            viewModel.CloseRequested -= OnCloseRequested;
            Current = null;
            _pending = null;
            _turn.Release();
        }
    }

    /// <summary>Closes the dialog without a choice (the Back button). Does nothing if nothing is shown.</summary>
    public void Dismiss() => _pending?.TrySetResult();
}
