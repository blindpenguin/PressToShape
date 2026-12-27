namespace PressToShape.App.Services;

/// <summary>Starts the app again, for a further drawing that gets a window of its own.</summary>
internal interface IAppLauncher
{
    /// <summary>Opens the file in a new window. Returns whether the app could be started.</summary>
    bool OpenInNewWindow(string path);
}
