using System.Threading.Tasks;
using PressToShape.App.ViewModels.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the About dialog.</summary>
internal interface IAboutDialogs
{
    /// <summary>Shows the dialog and returns when it is closed.</summary>
    Task ShowAsync(AboutViewModel viewModel);
}
