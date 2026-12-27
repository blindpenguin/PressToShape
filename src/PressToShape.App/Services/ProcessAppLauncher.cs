using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Services;

/// <summary>Starts the running program again, as a process of its own.</summary>
internal sealed class ProcessAppLauncher(Action<ProcessStartInfo> start, Func<string, string?> environment, string? programPath) : IAppLauncher
{
    public ProcessAppLauncher()
        : this(info => Process.Start(info)?.Dispose(), Environment.GetEnvironmentVariable, Environment.ProcessPath)
    {
    }

    /// <summary>
    /// The file that starts this app again. Inside an AppImage the running file is in a mounted folder that goes away with the process,
    /// so it is the image itself.
    /// </summary>
    public static string? ProgramPath(Func<string, string?> environment, string? runningPath) =>
        environment("APPIMAGE") is { Length: > 0 } image ? image : runningPath;

    public bool OpenInNewWindow(string path)
    {
        var program = ProgramPath(environment, programPath);
        if (program is null)
        {
            return false;
        }

        var info = new ProcessStartInfo(program) { UseShellExecute = false };
        info.ArgumentList.Add(StartRequest.OpenedByAppArgument);
        info.ArgumentList.Add(path);
        try
        {
            start(info);
            return true;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("Could not open a new window: {0}", ex.Message);
            return false;
        }
    }
}
