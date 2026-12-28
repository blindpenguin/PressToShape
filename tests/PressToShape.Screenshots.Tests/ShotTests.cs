using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Avalonia.Threading;
using Xunit;

namespace PressToShape.Screenshots.Tests;

public partial class ShotTests
{
    private static readonly string Manual = ManualFolder.Find(AppContext.BaseDirectory)
        ?? throw new InvalidOperationException("PressToShape.sln not found above " + AppContext.BaseDirectory);

    private static readonly Lazy<ManualResetEventSlim> UiThread = new(StartUiThread);

    [Fact]
    public void Images_UsedByThePages_AreExactlyTheShots()
    {
        var used = Directory.EnumerateFiles(Manual, "*.md")
            .SelectMany(page => ImageReference().Matches(File.ReadAllText(page)).Select(match => match.Groups[1].Value))
            .Distinct()
            .Order(StringComparer.Ordinal);

        Assert.Equal(Shots.All.Select(shot => shot.Name).Order(StringComparer.Ordinal), used);
    }

    [Fact]
    public void Images_Committed_AreExactlyTheShots()
    {
        var committed = Directory.EnumerateFiles(Path.Combine(Manual, "images"), "*.png")
            .Select(Path.GetFileNameWithoutExtension)
            .Order(StringComparer.Ordinal);

        Assert.Equal(Shots.All.Select(shot => shot.Name).Order(StringComparer.Ordinal), committed);
    }

    [Fact]
    public void RenderPng_Twice_GivesTheSameBytes()
    {
        var samples = Path.Combine(Manual, "samples");

        var (first, second) = OnUiThread(() =>
            (ShotRenderer.RenderPng(Shots.All[0], samples), ShotRenderer.RenderPng(Shots.All[0], samples)));

        Assert.Equal(first, second);
    }

    // The gallery has the dates and the thumbnails, which are made on other threads.
    [Fact]
    public void RenderPng_TabletGalleryTwice_GivesTheSameBytes()
    {
        var samples = Path.Combine(Manual, "samples");
        var shot = new TabletShot("x", null);

        var (first, second) = OnUiThread(() => (ShotRenderer.RenderPng(shot, samples), ShotRenderer.RenderPng(shot, samples)));

        Assert.Equal(first, second);
    }

    [Fact]
    public void RenderPng_MissingSample_NamesTheFile()
    {
        var shot = new DesktopShot("x", "missing.p2s");

        var exception = Assert.Throws<InvalidDataException>(() => ShotRenderer.RenderPng(shot, Path.Combine(Manual, "samples")));

        Assert.Contains("missing.p2s", exception.Message);
    }

    // Avalonia must be started and used on one thread with a running dispatcher.
    private static T OnUiThread<T>(Func<T> action)
    {
        UiThread.Value.Wait();
        return Dispatcher.UIThread.Invoke(action);
    }

    private static ManualResetEventSlim StartUiThread()
    {
        var ready = new ManualResetEventSlim();
        var thread = new Thread(() =>
        {
            ScreenshotRenderer.Start();
            ready.Set();
            Dispatcher.UIThread.MainLoop(CancellationToken.None);
        })
        {
            IsBackground = true,
        };
        thread.Start();
        return ready;
    }

    [GeneratedRegex(@"\]\(images/([^)\s]+)\.png")]
    private static partial Regex ImageReference();
}
