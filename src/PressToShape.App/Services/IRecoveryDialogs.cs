using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Services;

/// <summary>Shows the recovery dialog.</summary>
internal interface IRecoveryDialogs
{
    /// <summary>Shows the dialog and returns when it is closed.</summary>
    Task ShowAsync(RecoveryViewModel viewModel);
}
