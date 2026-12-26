using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Services;

/// <summary>Tells the user that the app ended unexpectedly.</summary>
internal interface ICrashDialogs
{
    /// <summary>Shows the message and returns when it is closed.</summary>
    Task ShowAsync(CrashReportViewModel viewModel);
}
