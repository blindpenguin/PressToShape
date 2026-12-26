using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Desktop;

/// <summary>
/// The content of the About dialog. The texts are read once, because the dialog is short-lived and nothing can change the language while it is open.
/// </summary>
internal sealed partial class AboutViewModel : ViewModelBase
{
    private readonly LinkOpener _links;

    public AboutViewModel(ILocalizer localizer, LinkOpener links, string? nightlyTag, string? commit)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        _links = links ?? throw new ArgumentNullException(nameof(links));

        Version = string.Format(localizer.Culture, localizer.T("Version: {0}"), AppVersion.Text(nightlyTag, commit, localizer));
        License = localizer.T("Free software under the GNU General Public License v3.0. It comes without any warranty.");
    }

    /// <summary>The product name, which is not translated.</summary>
    public string Name { get; } = "PressToShape";

    public string Version { get; }

    public string License { get; }

    [RelayCommand]
    private Task OpenRepositoryAsync() => _links.OpenAsync(AppLinks.Repository);

    [RelayCommand]
    private Task OpenManualAsync() => _links.OpenAsync(AppLinks.Manual);

    [RelayCommand]
    private Task OpenNoticesAsync() => _links.OpenAsync(AppLinks.ThirdPartyNotices);
}
