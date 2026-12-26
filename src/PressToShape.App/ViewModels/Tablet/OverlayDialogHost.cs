using System.Diagnostics.CodeAnalysis;
using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// Shows a dialog inside the layout, for a platform without windows. The layout shows <see cref="Current"/> over the editor while it is not
/// <c>null</c>. Only one is shown at a time: a second request waits until the first is closed.
/// </summary>
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The semaphore lives as long as the layout and never creates a wait handle.")]
internal abstract partial class OverlayDialogHost<TViewModel> : ViewModelBase
    where TViewModel : class
{
    private readonly SemaphoreSlim _turn = new(1, 1);
    private TaskCompletionSource? _pending;

    /// <summary>The dialog that is shown right now, or <c>null</c>.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOpen))]
    public partial TViewModel? Current { get; private set; }

    public bool IsOpen => Current is not null;

    /// <summary>Shows the dialog and returns when the view model asks to be closed, or by <see cref="Dismiss"/>.</summary>
    public async Task ShowAsync(TViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        await _turn.WaitAsync();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            _pending = pending;
            using var subscription = Subscribe(viewModel, () => pending.TrySetResult());
            Current = viewModel;
            await pending.Task;
        }
        finally
        {
            Current = null;
            _pending = null;
            _turn.Release();
        }
    }

    /// <summary>Closes the dialog without a choice. Does nothing if nothing is shown.</summary>
    public void Dismiss() => _pending?.TrySetResult();

    /// <summary>Calls <paramref name="close"/> when the view model asks to be closed. Disposing the result ends that.</summary>
    protected abstract IDisposable Subscribe(TViewModel viewModel, Action close);
}
