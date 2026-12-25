using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>The dialog that asks for the new name of a drawing. Its texts are in the view.</summary>
internal sealed partial class RenameViewModel : ViewModelBase
{
    public RenameViewModel(string name) => Name = name ?? throw new ArgumentNullException(nameof(name));

    /// <summary>Raised when the dialog is to be closed.</summary>
    public event EventHandler? CloseRequested;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmCommand))]
    public partial string Name { get; set; }

    /// <summary>Whether a new name was confirmed.</summary>
    public bool IsConfirmed { get; private set; }

    private bool CanConfirm => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    private void Confirm()
    {
        IsConfirmed = true;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, EventArgs.Empty);
}
