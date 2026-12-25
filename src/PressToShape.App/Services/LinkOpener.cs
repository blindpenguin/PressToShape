using System;
using System.Threading.Tasks;
using PressToShape.App.Localization;

namespace PressToShape.App.Services;

/// <summary>Opens a web address, and shows it in a message when that fails, so it can be copied.</summary>
internal sealed class LinkOpener
{
    private readonly IUriLauncher _launcher;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;

    public LinkOpener(IUriLauncher launcher, IMessageDialogs messages, ILocalizer localizer)
    {
        _launcher = launcher ?? throw new ArgumentNullException(nameof(launcher));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
    }

    public async Task OpenAsync(Uri uri)
    {
        ArgumentNullException.ThrowIfNull(uri);

        if (!await _launcher.OpenAsync(uri))
        {
            await _messages.ShowErrorAsync(string.Format(
                _localizer.Culture,
                _localizer.T("The page could not be opened. You can copy its address: {0}"),
                uri.AbsoluteUri));
        }
    }
}
