using System;

namespace PressToShape.App.Services;

/// <summary>What happens with an error nothing handled. It neither handles the error nor keeps the app running.</summary>
internal sealed class CrashReporter(ICrashReportStore store)
{
    private Exception? _last;

    /// <summary>An error that ends the app.</summary>
    public void Crashed(Exception? error) => Write(error, endsApp: true);

    /// <summary>An error of a background task that nobody waited for. The app keeps running.</summary>
    public void Background(Exception? error) => Write(error, endsApp: false);

    private void Write(Exception? error, bool endsApp)
    {
        // Android tells of the same error twice: once on its own way and once through the runtime.
        if (error is null || ReferenceEquals(error, _last))
        {
            return;
        }

        _last = error;
        store.Write(error, endsApp);
    }
}
