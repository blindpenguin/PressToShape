using System;
using System.Linq;
using System.Reflection;
using PressToShape.App.Localization;

namespace PressToShape.App.Services;

/// <summary>
/// The version shown to the user. The nightly workflow stamps a tag into the build (MSBuild property <c>NightlyTag</c>). A local build is
/// told apart by its git commit, which the .NET SDK puts into the informational version.
/// </summary>
internal static class AppVersion
{
    private const int ShortCommit = 7;

    /// <summary>The tag stamped into this build, or <c>null</c>.</summary>
    public static string? NightlyTag { get; } = typeof(AppVersion).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(a => a.Key == "NightlyTag")?.Value;

    /// <summary>The short git commit this build was made from, or <c>null</c>.</summary>
    public static string? Commit { get; } =
        CommitOf(typeof(AppVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    public static string Text(string? nightlyTag, string? commit, ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        if (!string.IsNullOrWhiteSpace(nightlyTag))
        {
            return nightlyTag;
        }

        return commit is null
            ? localizer.T("development build")
            : string.Format(localizer.Culture, localizer.T("development build ({0})"), commit);
    }

    /// <summary>The version as a report names it, always in English.</summary>
    public static string ReportText(string? nightlyTag, string? commit)
    {
        if (!string.IsNullOrWhiteSpace(nightlyTag))
        {
            return nightlyTag;
        }

        return commit is null ? "development build" : $"development build ({commit})";
    }

    // The informational version reads like 1.0.0+<commit>.
    internal static string? CommitOf(string? informationalVersion)
    {
        var parts = informationalVersion?.Split('+');
        return parts is [_, { Length: >= ShortCommit } commit] ? commit[..ShortCommit] : null;
    }
}
