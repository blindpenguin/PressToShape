using System;
using System.Linq;
using System.Reflection;
using PressToShape.App.Localization;

namespace PressToShape.App.Services;

/// <summary>The version shown to the user. Only the nightly workflow stamps one into the build (MSBuild property <c>NightlyTag</c>).</summary>
internal static class AppVersion
{
    /// <summary>The tag stamped into this build, or <c>null</c>.</summary>
    public static string? NightlyTag { get; } = typeof(AppVersion).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(a => a.Key == "NightlyTag")?.Value;

    public static string Text(string? nightlyTag, ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        return string.IsNullOrWhiteSpace(nightlyTag) ? localizer.T("development build") : nightlyTag;
    }
}
