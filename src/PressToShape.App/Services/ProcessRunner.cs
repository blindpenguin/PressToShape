using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace PressToShape.App.Services;

/// <summary>Runs the real tools.</summary>
internal sealed class ProcessRunner : IProcessRunner
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(30);

    public bool Run(string program, IReadOnlyList<string> arguments)
    {
        var info = new ProcessStartInfo(program) { UseShellExecute = false };
        foreach (var argument in arguments)
        {
            info.ArgumentList.Add(argument);
        }

        try
        {
            using var process = Process.Start(info);
            if (process is null)
            {
                return false;
            }

            if (!process.WaitForExit(Limit))
            {
                process.Kill();
                return false;
            }

            return process.ExitCode == 0;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            Trace.TraceWarning("Could not run {0}: {1}", program, ex.Message);
            return false;
        }
    }
}
