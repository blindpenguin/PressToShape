using System;
using System.IO;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class LocalRecoveryStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "PressToShape.Tests." + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private LocalRecoveryStore Store() => new(_folder);

    [Fact]
    public void ClaimOrphans_SlotStillHeld_DoesNotOfferIt()
    {
        using var slot = Store().CreateSlot();
        slot.Write([1]);

        Assert.Empty(Store().ClaimOrphans());
    }

    [Fact]
    public void ClaimOrphans_SlotReleased_OffersItToOneClaimerOnly()
    {
        var slot = Store().CreateSlot();
        slot.Write([1, 2]);
        slot.Dispose();

        using var claimed = Assert.Single(Store().ClaimOrphans());

        Assert.Equal([1, 2], claimed.Read());
        Assert.Empty(Store().ClaimOrphans());
    }

    [Fact]
    public void Delete_ThenRelease_LeavesNothingBehind()
    {
        var slot = Store().CreateSlot();
        slot.Write([1]);
        slot.Delete();
        slot.Dispose();

        Assert.Empty(Directory.GetFiles(_folder));
    }

    [Fact]
    public void ClaimOrphans_LeftoverTemporaryAndLockFiles_AreRemoved()
    {
        Directory.CreateDirectory(_folder);
        var id = Guid.NewGuid().ToString("N");
        File.WriteAllText(Path.Combine(_folder, id + ".lock"), string.Empty);
        File.WriteAllText(Path.Combine(_folder, id + ".p2r.x.tmp"), "half");

        Assert.Empty(Store().ClaimOrphans());

        Assert.Empty(Directory.GetFiles(_folder));
    }

    [Fact]
    public void Write_FolderCannotBeCreated_Throws()
    {
        File.WriteAllText(_folder, "a file, not a folder");
        try
        {
            using var slot = Store().CreateSlot();

            Assert.ThrowsAny<IOException>(() => slot.Write([1]));
        }
        finally
        {
            File.Delete(_folder);
        }
    }
}
