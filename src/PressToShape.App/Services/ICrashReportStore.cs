using System;

namespace PressToShape.App.Services;

/// <summary>The crash reports on this device. Nothing here throws: reporting an error must not cause another.</summary>
internal interface ICrashReportStore
{
    /// <summary>The folder the reports are in.</summary>
    string Folder { get; }

    /// <summary>Writes a report. Only one that ends the app is announced at the next start.</summary>
    void Write(Exception error, bool endsApp);

    /// <summary>
    /// The text of the newest report that has not been announced, or <c>null</c>. All waiting reports count as announced afterwards.
    /// </summary>
    string? TakeUnannounced();
}
