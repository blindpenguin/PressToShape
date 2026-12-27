using System.IO;
using PressToShape.App.ViewModels.Editor;
using Xunit;

namespace PressToShape.App.Tests;

public class StartRequestTests
{
    [Fact]
    public void FromArguments_RelativeAndFullPaths_GivesFullPathsInOrder()
    {
        var full = Path.GetFullPath("two.p2s");

        var request = StartRequest.FromArguments(["drawings/one.p2s", full, ""]);

        Assert.Equal([Path.GetFullPath("drawings/one.p2s"), full], request.Paths);
        Assert.True(request.OffersRecovery);
    }

    [Fact]
    public void FromArguments_OpenedByTheApp_DoesNotOfferRecovery()
    {
        var request = StartRequest.FromArguments(["--opened-by-app", "one.p2s"]);

        Assert.Equal([Path.GetFullPath("one.p2s")], request.Paths);
        Assert.False(request.OffersRecovery);
    }

    [Fact]
    public void FromArguments_None_OffersRecovery()
    {
        var request = StartRequest.FromArguments([]);

        Assert.Empty(request.Paths);
        Assert.True(request.OffersRecovery);
    }
}
