namespace PressToShape.App.Services;

/// <summary>What the Help menu needs from the outside: the browser and the About dialog.</summary>
internal sealed record HelpServices(IUriLauncher Launcher, IAboutDialogs AboutDialogs);
