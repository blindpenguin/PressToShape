using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PressToShape.App.Services;

/// <summary>Writes a report for errors nothing handles. The heads call <see cref="Install"/> before anything else.</summary>
public static class CrashReporting
{
    private static CrashReporter? _reporter;

    /// <summary>Hooks the handlers of the process. Later calls do nothing.</summary>
    public static void Install()
    {
        if (_reporter is not null)
        {
            return;
        }

        var reporter = _reporter = new CrashReporter(CreateStore());
        AppDomain.CurrentDomain.UnhandledException += (_, e) => reporter.Crashed(e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => reporter.Background(e.Exception);
    }

    /// <summary>For a head that learns of an error that ends the app in a way of its own. Does nothing before <see cref="Install"/>.</summary>
    public static void Crashed(Exception error) => _reporter?.Crashed(error);

    internal static ICrashReportStore CreateStore() => new CrashReportStore(
        CrashReportStore.DefaultFolder,
        new CrashReportFacts(
            AppVersion.ReportText(AppVersion.NightlyTag, AppVersion.Commit),
            RuntimeInformation.OSDescription,
            RuntimeInformation.FrameworkDescription,
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.DoNotVerify)),
        TimeProvider.System);
}
