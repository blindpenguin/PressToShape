using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace PressToShape.App.Services;

/// <summary>What a report says about the app and the device. The home folder is only used to take it out of the text.</summary>
internal sealed record CrashReportFacts(string Version, string System, string Runtime, string HomeFolder);

/// <summary>
/// Builds the text of a crash report without the user's personal data. Reports are for developers, so they are in English. The removal is
/// by pattern: when in doubt it takes too much.
/// </summary>
internal static partial class CrashReportText
{
    // A chain or a group of errors longer than this is cut off.
    private const int MaxDepth = 8;
    private const int MaxGroup = 5;
    private const int MaxMessageLength = 2000;

    private const string Extensions = "p2s|p2r|svg|png|jpg|jpeg|webp|pdf|gpl|hex|json";
    private const string Hidden = "<file>";

    public static string Build(CrashReportFacts facts, Exception error, DateTimeOffset time)
    {
        ArgumentNullException.ThrowIfNull(facts);
        ArgumentNullException.ThrowIfNull(error);

        var text = new StringBuilder();
        Line(text, "PressToShape error report");
        Line(text, "Version: " + facts.Version);
        Line(text, "System: " + facts.System);
        Line(text, "Runtime: " + facts.Runtime);
        Line(text, "Time: " + time.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss 'UTC'", CultureInfo.InvariantCulture));
        Line(text, string.Empty);
        Append(text, error, facts.HomeFolder, 0);
        return text.ToString();
    }

    internal static string ScrubMessage(string message, string home)
    {
        var text = ReplaceHome(message, home);
        text = Quoted().Replace(text, match => HoldsFile(match.Groups["text"].Value) ? match.Groups["open"].Value + Hidden + match.Groups["close"].Value : match.Value);
        text = UnquotedPath().Replace(text, Hidden);
        return BareFileName().Replace(text, Hidden);
    }

    internal static string ScrubStackTrace(string trace, string home) => ReplaceHome(SourcePath().Replace(trace, "${frame} in ${file}:line ${line}"), home);

    internal static string ReplaceHome(string text, string home)
    {
        var folder = home.TrimEnd('/', '\\');
        if (folder.Length < 2)
        {
            return text;
        }

        // Windows paths are the same in any case of letters.
        var options = folder.Contains(':', StringComparison.Ordinal) ? RegexOptions.IgnoreCase : RegexOptions.None;
        return Regex.Replace(text, Regex.Escape(folder) + @"(?![\w-]|\.\w)", "~", options | RegexOptions.CultureInvariant);
    }

    private static void Append(StringBuilder text, Exception error, string home, int depth)
    {
        var message = error.Message;
        if (message.Length > MaxMessageLength)
        {
            message = message[..MaxMessageLength];
        }

        Line(text, $"{error.GetType().FullName}: {ScrubMessage(message, home)}");
        if (error.StackTrace is { } trace)
        {
            Line(text, ScrubStackTrace(trace.ReplaceLineEndings("\n"), home));
        }

        if (depth >= MaxDepth)
        {
            return;
        }

        if (error is AggregateException group)
        {
            for (var i = 0; i < Math.Min(group.InnerExceptions.Count, MaxGroup); i++)
            {
                AppendInner(text, group.InnerExceptions[i], home, depth);
            }
        }
        else if (error.InnerException is { } inner)
        {
            AppendInner(text, inner, home, depth);
        }
    }

    private static void AppendInner(StringBuilder text, Exception inner, string home, int depth)
    {
        Line(text, string.Empty);
        Line(text, "Caused by:");
        Append(text, inner, home, depth + 1);
    }

    // The same line ends on every system.
    private static void Line(StringBuilder text, string line) => text.Append(line).Append('\n');

    private static bool HoldsFile(string quoted) =>
        quoted.Contains('/', StringComparison.Ordinal) || quoted.Contains('\\', StringComparison.Ordinal) || UserExtension().IsMatch(quoted);

    // A quote mark followed by a letter is an apostrophe inside the quoted text.
    [GeneratedRegex("""(?<![\p{L}\p{N}])(?<open>['"])(?<text>(?:(?!\k<open>)[^\n]|\k<open>(?=\p{L}))*)(?<close>\k<open>)""")]
    private static partial Regex Quoted();

    // A drive, a network share, an address or a folder at the root. Where such a path ends cannot be told, so the line ends there.
    [GeneratedRegex("""(?:(?<![\p{L}\p{N}])[A-Za-z]:[\\/]|\\\\|[A-Za-z][A-Za-z0-9+.-]*://|~[\\/]|(?<![\p{L}\p{N}_<.)\]])/(?=[^\s/]))[^\n]*""")]
    private static partial Regex UnquotedPath();

    [GeneratedRegex($@"[^\s'""<>()]+\.(?:{Extensions})(?![\p{{L}}\p{{N}}_]|\.[\p{{L}}\p{{N}}_])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex BareFileName();

    [GeneratedRegex($@"\.(?:{Extensions})$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex UserExtension();

    [GeneratedRegex(@"^(?<frame>[^\n]*?\)) in (?:[^\n]*[\\/])?(?<file>[^\\/\n]+):line (?<line>\d+)", RegexOptions.Multiline)]
    private static partial Regex SourcePath();
}
