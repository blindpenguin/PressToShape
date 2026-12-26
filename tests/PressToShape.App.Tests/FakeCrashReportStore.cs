using System;
using System.Collections.Generic;
using PressToShape.App.Services;

namespace PressToShape.App.Tests;

internal sealed class FakeCrashReportStore : ICrashReportStore
{
    public List<(Exception Error, bool EndsApp)> Written { get; } = [];

    /// <summary>The report that waits to be announced. It is given once.</summary>
    public string? Unannounced { get; set; }

    public string Folder { get; set; } = "crashes";

    public void Write(Exception error, bool endsApp) => Written.Add((error, endsApp));

    public string? TakeUnannounced()
    {
        var text = Unannounced;
        Unannounced = null;
        return text;
    }
}
