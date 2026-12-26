using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CrashReportStoreTests : IDisposable
{
    private static readonly CrashReportFacts Facts = new("v1", "os", "rt", "/home/jane");

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "PressToShape.Tests." + Guid.NewGuid().ToString("N"));
    private readonly ManualTimeProvider _time = new();

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }

        File.Delete(_folder);
    }

    private CrashReportStore Store() => new(_folder, Facts, _time);

    private void Write(string message, bool endsApp = true)
    {
        _time.Advance(1000);
        Store().Write(new InvalidOperationException(message), endsApp);
    }

    [Fact]
    public void TakeUnannounced_NoFolder_IsNull() => Assert.Null(Store().TakeUnannounced());

    [Fact]
    public void TakeUnannounced_Crashes_GivesTheNewestOnce()
    {
        Write("first");
        Write("second");

        var text = Store().TakeUnannounced();

        Assert.Contains("second", text, StringComparison.Ordinal);
        Assert.Null(Store().TakeUnannounced());
        Assert.Equal(2, Directory.GetFiles(_folder).Length);
    }

    [Fact]
    public void TakeUnannounced_BackgroundError_IsNotAnnounced()
    {
        Write("background", endsApp: false);

        Assert.Null(Store().TakeUnannounced());
        Assert.Single(Directory.GetFiles(_folder));
    }

    [Fact]
    public void TakeUnannounced_NewestIsEmptyOrTooLarge_GivesAnOlderOne()
    {
        Write("good");
        File.WriteAllBytes(Path.Combine(_folder, "99990101-000000000-a.new.txt"), []);
        File.WriteAllBytes(Path.Combine(_folder, "99990101-000000000-b.new.txt"), new byte[1024 * 1024 + 1]);

        Assert.Contains("good", Store().TakeUnannounced(), StringComparison.Ordinal);
        Assert.Null(Store().TakeUnannounced());
    }

    [Fact]
    public void TakeUnannounced_CutOffWrite_IsRemoved()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(Path.Combine(_folder, "x.new.txt.123.tmp"), "half");

        Assert.Null(Store().TakeUnannounced());
        Assert.Empty(Directory.GetFiles(_folder));
    }

    [Fact]
    public void Write_MoreThanFive_KeepsTheNewest()
    {
        for (var i = 0; i < 8; i++)
        {
            Write($"report {i}.", endsApp: i % 2 == 0);
        }

        var texts = Directory.GetFiles(_folder).Select(File.ReadAllText).ToList();

        Assert.Equal(5, texts.Count);
        Assert.All(Enumerable.Range(3, 5), i => Assert.Contains(texts, t => t.Contains($"report {i}.", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Write_AtTheSameTime_LeavesWholeReports()
    {
        var store = Store();

        await Task.WhenAll(Enumerable.Range(0, 20).Select(i => Task.Run(() => store.Write(new InvalidOperationException("parallel"), endsApp: true))));

        var files = Directory.GetFiles(_folder);
        Assert.Equal(5, files.Length);
        Assert.All(files, f => Assert.EndsWith("parallel\n", File.ReadAllText(f), StringComparison.Ordinal));
    }

    [Fact]
    public void Write_FolderCannotBeMade_DoesNotThrow()
    {
        File.WriteAllText(_folder, "a file is in the way");

        Store().Write(new InvalidOperationException(), endsApp: true);

        Assert.Null(Store().TakeUnannounced());
    }
}
