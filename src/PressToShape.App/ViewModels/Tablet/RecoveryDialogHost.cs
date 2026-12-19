using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// Shows the recovery dialog inside the layout, for a platform without windows. The layout shows <see cref="Current"/> over the editor
/// while it is not <c>null</c>. Only one is shown at a time: a second request waits until the first is closed.
/// </summary>
internal sealed partial class RecoveryDialogHost : ViewModelBase
{
    private readonly SemaphoreSlim _turn = new(1, 1);

    /// <summary>The dialog that is shown right now, or <c>null</c>.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOpen))]
    public partial RecoveryViewModel? Current { get; private set; }

    public bool IsOpen => Current is not null;

    /// <summary>Shows the dialog and returns when it is closed, by a choice or <see cref="Abandon"/>.</summary>
    public async Task ShowAsync(RecoveryViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        await _turn.WaitAsync();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnCloseRequested(object? sender, EventArgs e) => pending.TrySetResult();
        try
        {
            viewModel.CloseRequested += OnCloseRequested;
            Current = viewModel;
            await pending.Task;
        }
        finally
        {
            viewModel.CloseRequested -= OnCloseRequested;
            Current = null;
            _turn.Release();
        }
    }

    /// <summary>The app is left while the dialog is open (the Back button): it closes and every copy stays.</summary>
    public void Abandon() => Current?.Abandon();
}
