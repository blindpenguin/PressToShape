using System;
using System.IO;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.App.Tests;

public class RecoveryMigrationTests
{
    private readonly FakeRecoveryStore _store = new();
    private readonly FakeDrawingLibrary _library = new();

    private FakeOrphan Add(string? name, int minute)
    {
        var header = new RecoveryHeader(new DateTimeOffset(2026, 1, 1, 0, minute, 0, TimeSpan.Zero), Name: name);
        var copy = new FakeOrphan(RecoveryFile.Write(Document.Create("Layer"), header));
        _store.Orphans.Add(copy);
        return copy;
    }

    private MigrationResult Run() => RecoveryMigration.Run(_store, _library, FakeLocalizer.Create());

    [Fact]
    public void Run_ReadableCopies_BecomeDrawingsAndAreRemoved()
    {
        var newer = Add(null, 2);
        var older = Add("Logo.p2s", 1);

        var result = Run();

        var drawings = _library.Drawings.Values.OrderBy(d => d.ChangedAt).ToList();
        Assert.Equal(["Logo", "Untitled"], drawings.Select(d => d.Name));
        Assert.All(drawings, d => Assert.NotNull(ProjectFile.Read(d.Bytes).Document));
        Assert.True(newer.Deleted && older.Deleted && newer.Disposed && older.Disposed);
        Assert.Empty(result.Unreadable);
        Assert.False(result.Failed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Run_UnreadableOrTooLargeCopy_IsKeptAndReported(bool tooLarge)
    {
        var copy = new FakeOrphan([1, 2, 3]) { TooLarge = tooLarge };
        _store.Orphans.Add(copy);

        var result = Run();

        Assert.Same(copy, Assert.Single(result.Unreadable).Copy);
        Assert.False(copy.Deleted);
        Assert.False(copy.Disposed);
        Assert.Empty(_library.Drawings);
    }

    [Fact]
    public void Run_StoringFails_KeepsTheCopy()
    {
        var copy = Add("Logo", 1);
        _library.Failure = new IOException("full");

        var result = Run();

        Assert.True(result.Failed);
        Assert.False(copy.Deleted);
        Assert.True(copy.Disposed);
    }
}
