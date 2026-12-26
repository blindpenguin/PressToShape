using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace PressToShape.App.Services;

/// <summary>
/// Reports as text files, named by their time: <c>.new.txt</c> waits to be announced, <c>.log.txt</c> is a background error and
/// <c>.txt</c> has been announced. Only the newest ones are kept.
/// </summary>
internal sealed class CrashReportStore : ICrashReportStore
{
    private const int Kept = 5;
    private const long MaxBytes = 1024 * 1024;
    private const string Extension = ".txt";
    private const string UnannouncedExtension = ".new.txt";
    private const string BackgroundExtension = ".log.txt";

    private readonly CrashReportFacts _facts;
    private readonly TimeProvider _time;
    private readonly Lock _writing = new();

    public CrashReportStore(string folder, CrashReportFacts facts, TimeProvider time)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Folder = folder;
        _facts = facts ?? throw new ArgumentNullException(nameof(facts));
        _time = time ?? throw new ArgumentNullException(nameof(time));
    }

    /// <summary>The folder in the user's local application data: PressToShape/crashes.</summary>
    public static string DefaultFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify), "PressToShape", "crashes");

    public string Folder { get; }

    public void Write(Exception error, bool endsApp)
    {
        try
        {
            var now = _time.GetUtcNow();
            var name = now.UtcDateTime.ToString("yyyyMMdd'-'HHmmssfff", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N")[..8];
            var path = Path.Combine(Folder, name + (endsApp ? UnannouncedExtension : BackgroundExtension));
            var bytes = Encoding.UTF8.GetBytes(CrashReportText.Build(_facts, error, now));
            lock (_writing)
            {
                LocalFileStore.WriteAllBytesAtomic(path, bytes);
                foreach (var old in Reports().Skip(Kept))
                {
                    File.Delete(old);
                }
            }
        }
        catch (Exception ex)
        {
            // Anything may be broken while the app crashes. It ends as it would have without a report.
            Trace.TraceWarning("Could not write the error report: {0}", ex.Message);
        }
    }

    public string? TakeUnannounced()
    {
        try
        {
            if (!Directory.Exists(Folder))
            {
                return null;
            }

            // Leftovers of writes that were cut off.
            foreach (var leftover in Directory.GetFiles(Folder, "*.tmp"))
            {
                File.Delete(leftover);
            }

            string? newest = null;
            foreach (var path in Reports().Where(p => p.EndsWith(UnannouncedExtension, StringComparison.Ordinal)))
            {
                var text = newest is null ? TryRead(path) : null;

                // Marked before it is shown, so that a failure while showing it cannot repeat at every start.
                File.Move(path, path[..^UnannouncedExtension.Length] + Extension, overwrite: true);
                newest ??= text;
            }

            return newest;
        }
        catch (Exception ex)
        {
            Trace.TraceWarning("Could not read the error reports: {0}", ex.Message);
            return null;
        }
    }

    // Newest first: the names begin with the time.
    private string[] Reports() =>
        [.. Directory.GetFiles(Folder, "*" + Extension).OrderByDescending(Path.GetFileName, StringComparer.Ordinal)];

    private static string? TryRead(string path)
    {
        try
        {
            return new FileInfo(path).Length is > 0 and <= MaxBytes ? File.ReadAllText(path) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("Could not read an error report: {0}", ex.Message);
            return null;
        }
    }
}
