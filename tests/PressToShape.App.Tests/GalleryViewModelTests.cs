using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.App.Tests;

public class GalleryViewModelTests
{
    private readonly FakeDrawingLibrary _library = new();
    private readonly FakeFileStore _files = new();
    private readonly FakeFileDialogs _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly MessageDialogHost _questions = new();
    private readonly FakeThumbnails _exporter = new();
    private readonly List<(Guid Id, string Name)> _opened = [];
    private readonly GalleryViewModel _gallery;
    private int _created;

    public GalleryViewModelTests() =>
        _gallery = new GalleryViewModel(
            FakeLocalizer.Create(), _library, _files, _dialogs, _messages, _questions, _exporter,
            (id, name) =>
            {
                _opened.Add((id, name));
                return Task.CompletedTask;
            },
            () =>
            {
                _created++;
                return Task.CompletedTask;
            });

    private static byte[] Project(double width = 100) => ProjectFile.Write(Document.Create("Layer").WithArtboardSize(width, 100));

    private async Task RefreshAsync()
    {
        await _gallery.RefreshAsync();
        await _gallery.Thumbnails;
    }

    private GalleryItemViewModel Item(string name) => _gallery.Items.Single(i => i.Name == name);

    private IEnumerable<string> Names => _gallery.Items.Select(i => i.Name);

    [Fact]
    public async Task Refresh_ListsTheLastChangedFirstWithThumbnails()
    {
        _library.Add("Old", Project());
        _library.Add("New", Project());

        await RefreshAsync();

        Assert.Equal(["New", "Old"], Names);
        Assert.All(_gallery.Items, item => Assert.NotNull(item.Thumbnail));
        Assert.False(_gallery.IsEmpty);
        await RefreshAsync();
        Assert.Equal(2, _exporter.Count);
    }

    [Fact]
    public async Task Refresh_NoDrawings_IsEmpty()
    {
        await RefreshAsync();

        Assert.True(_gallery.IsEmpty);
    }

    [Fact]
    public async Task Refresh_LostName_GetsTheNextUntitled()
    {
        _library.Add("Untitled", Project());
        _library.Add(null, Project());

        await RefreshAsync();

        Assert.Contains("Untitled 2", Names);
    }

    [Fact]
    public async Task Refresh_BrokenDrawing_OffersDeleteOnly()
    {
        _library.Add("Broken", Encoding.UTF8.GetBytes("nonsense"));

        await RefreshAsync();

        var item = Item("Broken");
        Assert.False(item.OpenCommand.CanExecute(null));
        Assert.False(item.RenameCommand.CanExecute(null));
        Assert.False(item.DuplicateCommand.CanExecute(null));
        Assert.False(item.SaveCopyCommand.CanExecute(null));
        Assert.True(item.DeleteCommand.CanExecute(null));
    }

    [Fact]
    public async Task Open_AndNew_AreLeftToTheShell()
    {
        var id = _library.Add("Logo", Project());
        await RefreshAsync();

        await Item("Logo").OpenCommand.ExecuteAsync(null);
        await _gallery.NewCommand.ExecuteAsync(null);

        Assert.Equal((id, "Logo"), Assert.Single(_opened));
        Assert.Equal(1, _created);
    }

    [Fact]
    public async Task Rename_TakenName_GetsANumber()
    {
        _library.Add("Logo", Project());
        _library.Add("Sign", Project());
        await RefreshAsync();

        var renaming = Item("Sign").RenameCommand.ExecuteAsync(null);
        _gallery.RenameHost.Current!.Name = "Logo";
        _gallery.RenameHost.Current.ConfirmCommand.Execute(null);
        await renaming;

        Assert.Equal(["Logo", "Logo 2"], Names.Order());
    }

    [Fact]
    public async Task Duplicate_AddsACopyAsTheNewest()
    {
        _library.Add("Logo", Project());
        await RefreshAsync();

        await Item("Logo").DuplicateCommand.ExecuteAsync(null);

        Assert.Equal(["Logo 2", "Logo"], Names);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    public async Task Delete_AsksFirst(int answer, int left)
    {
        _library.Add("Logo", Project());
        await RefreshAsync();

        var deleting = Item("Logo").DeleteCommand.ExecuteAsync(null);
        _questions.Current!.Buttons[answer == 1 ? 0 : 1].Command.Execute(null);
        await deleting;

        Assert.Equal(left, _library.Drawings.Count);
    }

    [Fact]
    public async Task SaveCopy_WritesTheDrawingToThePickedFile()
    {
        var id = _library.Add("Logo", Project());
        await RefreshAsync();
        _dialogs.SaveAnswers.Enqueue("/out/copy");

        await Item("Logo").SaveCopyCommand.ExecuteAsync(null);

        Assert.Equal(_library.Drawings[id].Bytes, _files.Files["/out/copy.p2s"]);
        Assert.Equal("Logo.p2s", Assert.Single(_dialogs.SuggestedSaveNames));
    }

    [Fact]
    public async Task Import_AddsACopyNamedAfterTheFile()
    {
        _files.Files["/in/Sign.p2s"] = Project(300);
        _dialogs.OpenAnswers.Enqueue("/in/Sign.p2s");

        await _gallery.ImportCommand.ExecuteAsync(null);

        Assert.Equal(["Sign"], Names);
        Assert.Equal(0, _files.WriteCount);
    }

    [Fact]
    public async Task Import_BadFile_ShowsTheReasonAndAddsNothing()
    {
        _files.Files["/in/a.p2s"] = [1, 2, 3];
        _dialogs.OpenAnswers.Enqueue("/in/a.p2s");

        await _gallery.ImportCommand.ExecuteAsync(null);

        Assert.Contains("a.p2s", Assert.Single(_messages.Errors));
        Assert.Empty(_library.Drawings);
    }

    [Fact]
    public async Task Refresh_StorageFails_ShowsAnErrorAndNothing()
    {
        _library.Failure = new IOException("gone");

        await RefreshAsync();

        Assert.True(_gallery.IsEmpty);
        Assert.Single(_messages.Errors);
    }

    [Fact]
    public async Task UnreadableCopy_IsATileWhoseDeleteRemovesTheCopy()
    {
        var copy = new FakeOrphan([1]);
        _gallery.AddUnreadableCopies([new UnreadableCopy(copy, "Lost", null)]);
        await RefreshAsync();
        var item = Item("Lost");
        Assert.False(item.OpenCommand.CanExecute(null));

        var deleting = item.DeleteCommand.ExecuteAsync(null);
        _questions.Current!.Buttons[0].Command.Execute(null);
        await deleting;

        Assert.True(copy.Deleted);
        Assert.True(_gallery.IsEmpty);
    }
}
