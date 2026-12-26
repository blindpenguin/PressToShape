using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the message about a crash offers. A failed action is told in <see cref="Status"/> and the message stays.</summary>
internal sealed partial class CrashReportViewModel : ViewModelBase
{
    private readonly ILocalizer _localizer;
    private readonly string _report;
    private readonly ISystemClipboard? _clipboard;
    private readonly IUriLauncher? _launcher;
    private readonly string _folder;
    private readonly Func<string, bool>? _share;

    /// <param name="share">Hands the report to other apps, or <c>null</c> where the folder of the reports can be opened instead.</param>
    public CrashReportViewModel(ILocalizer localizer, string report, string folder, ISystemClipboard? clipboard, IUriLauncher? launcher, Func<string, bool>? share)
    {
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _report = report ?? throw new ArgumentNullException(nameof(report));
        _folder = folder ?? throw new ArgumentNullException(nameof(folder));
        _clipboard = clipboard;
        _launcher = launcher;
        _share = share;
    }

    /// <summary>Raised when the message should close.</summary>
    public event EventHandler? CloseRequested;

    public bool CanCopy => _clipboard is not null;

    public bool CanOpenFolder => _share is null && _launcher is not null;

    public bool CanShare => _share is not null;

    /// <summary>How the last action went, or <c>null</c>.</summary>
    [ObservableProperty]
    public partial string? Status { get; private set; }

    [RelayCommand]
    private async Task CopyAsync() =>
        Status = _clipboard is not null && await _clipboard.WriteTextAsync(_report)
            ? _localizer.T("The report was copied.")
            : _localizer.T("The report could not be copied.");

    [RelayCommand]
    private async Task OpenFolderAsync() =>
        Status = _launcher is not null && Uri.TryCreate(_folder, UriKind.Absolute, out var folder) && await _launcher.OpenAsync(folder)
            ? null
            : _localizer.T("The folder could not be opened.");

    [RelayCommand]
    private void Share() => Status = _share?.Invoke(_report) == true ? null : _localizer.T("The report could not be shared.");

    [RelayCommand]
    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);
}
