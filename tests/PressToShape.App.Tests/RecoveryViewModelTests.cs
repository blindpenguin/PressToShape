using System;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class RecoveryViewModelTests
{
    private static RecoveryCandidate Candidate(int hour, string? name = null, bool readable = true) => new(
        new FakeOrphan([]),
        new RecoveryContent(
            new RecoveryHeader(new DateTimeOffset(2026, 12, 19, hour, 0, 0, TimeSpan.Zero), Name: name),
            readable ? Document.Create("Layer") : null));

    private static RecoveryViewModel Create(params RecoveryCandidate[] candidates) => new(FakeLocalizer.Create(), candidates);

    [Fact]
    public void Entries_AreNewestFirstWithNameOrUntitled()
    {
        var viewModel = Create(Candidate(8, "old.p2s"), Candidate(12));

        Assert.Equal(["Untitled", "old.p2s"], viewModel.Entries.Select(e => e.Name));
        Assert.All(viewModel.Entries, e => Assert.NotEqual(string.Empty, e.WrittenAt));
    }

    [Fact]
    public void Restore_ChoosesThatCopyAndCloses()
    {
        var candidate = Candidate(8);
        var viewModel = Create(candidate);
        var closed = 0;
        viewModel.CloseRequested += (_, _) => closed++;
        Assert.False(viewModel.IsDone);
        Assert.False(viewModel.CloseCommand.CanExecute(null));

        viewModel.Entries[0].RestoreCommand.Execute(null);

        Assert.Same(candidate, viewModel.Chosen);
        Assert.Equal(1, closed);
    }

    [Fact]
    public void Discard_EveryEntry_DeletesThemAndCloses()
    {
        var first = Candidate(8);
        var second = Candidate(9);
        var viewModel = Create(first, second);
        var closed = 0;
        viewModel.CloseRequested += (_, _) => closed++;

        viewModel.Entries[0].DiscardCommand.Execute(null);
        Assert.Equal(0, closed);
        viewModel.Entries[0].DiscardCommand.Execute(null);

        Assert.True(((FakeOrphan)first.Copy).Deleted && ((FakeOrphan)second.Copy).Deleted);
        Assert.Equal(1, closed);
    }

    [Fact]
    public void CanClose_OnlyUnreadableLeft_IsTrue()
    {
        var viewModel = Create(Candidate(8), Candidate(9, readable: false));
        Assert.False(viewModel.CanClose);

        viewModel.Entries.Single(e => e.IsReadable).DiscardCommand.Execute(null);

        Assert.True(viewModel.CloseCommand.CanExecute(null));
        Assert.False(viewModel.Entries[0].RestoreCommand.CanExecute(null));
    }
}
