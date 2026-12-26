using System;
using System.Threading.Tasks;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The message about a crash of an earlier run.</summary>
internal abstract partial class EditorShellViewModel
{
    private readonly CrashServices? _crashes;

    /// <summary>Tells of a crash that has not been told of yet. A failure never blocks the start.</summary>
    protected async Task AnnounceCrashAsync()
    {
        if (_crashes is null)
        {
            return;
        }

        try
        {
            if (await Task.Run(_crashes.Store.TakeUnannounced) is { } report)
            {
                await _crashes.Dialogs.ShowAsync(
                    new CrashReportViewModel(_localizer, report, _crashes.Store.Folder, _systemClipboard, _crashes.Launcher, _crashes.Share));
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await ReportFailureAsync();
        }
    }
}
