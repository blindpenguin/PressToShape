using System;

namespace PressToShape.App.Services;

/// <summary>What the message about a crash needs from the outside.</summary>
/// <param name="Launcher">Opens the folder of the reports, or <c>null</c> where that is not offered.</param>
/// <param name="Share">Hands a report to other apps, or <c>null</c> where that is not offered.</param>
internal sealed record CrashServices(ICrashReportStore Store, ICrashDialogs Dialogs, IUriLauncher? Launcher = null, Func<string, bool>? Share = null);
