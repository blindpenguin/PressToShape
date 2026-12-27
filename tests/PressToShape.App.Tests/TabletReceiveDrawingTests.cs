using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.App.Tests;

public class TabletReceiveDrawingTests
{
    private readonly IncomingQueue<SharedDrawing> _incoming = new();
    private readonly FakeDrawingLibrary _library = new();
    private readonly MessageDialogHost _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly TabletShellViewModel _shell;

    public TabletReceiveDrawingTests() => _shell = new TabletShellViewModel(
        new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { Messages = _messages, DocumentExporter = new FakeThumbnails() },
        _dialogs, _library, incomingDrawings: _incoming);

    private static SharedDrawing Drawing(string name, double width) =>
        new(name, ProjectFile.Write(Document.Create("Layer").WithArtboardSize(width, 100)));

    private async Task Receive(params SharedDrawing[] drawings)
    {
        _incoming.Add(drawings);
        await _shell.Receiving;
    }

    [Fact]
    public async Task Arrive_AtTheGallery_CopiesAndOpensTheDrawing()
    {
        await _shell.TryStartAsync();

        await Receive(Drawing("logo.p2s", 500));

        Assert.False(_shell.Gallery.IsOpen);
        Assert.Equal("logo", _shell.DocumentName);
        Assert.Equal(500, _shell.State.Document.ArtboardWidth);
        Assert.Equal("logo", Assert.Single(_library.Drawings.Values).Name);
    }

    [Fact]
    public async Task Arrive_BeforeTheStart_WaitsForIt()
    {
        _incoming.Add([Drawing("logo.p2s", 500)]);

        await _shell.TryStartAsync();
        await _shell.Receiving;

        Assert.Equal("logo", _shell.DocumentName);
    }

    [Fact]
    public async Task Arrive_WithADrawingOpen_SavesItAndOpensTheNewOne()
    {
        await _shell.TryStartAsync();
        _shell.StartNewDrawing((300, 100));
        _shell.State.Edit(Core.History.HistoryStepType.DrawRectangle, document => document.WithArtboardSize(301, 100));

        await Receive(Drawing("logo.p2s", 500));

        Assert.Equal("logo", _shell.DocumentName);
        Assert.Equal(2, _library.Drawings.Count);
    }

    [Fact]
    public async Task Arrive_Several_CopiesAllAndOpensTheFirst()
    {
        await _shell.TryStartAsync();

        await Receive(Drawing("one.p2s", 500), Drawing("one.p2s", 600));

        Assert.Equal("one", _shell.DocumentName);
        Assert.Equal(500, _shell.State.Document.ArtboardWidth);
        Assert.Equal(2, _library.Drawings.Values.Select(drawing => drawing.Name).Distinct().Count());
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task Arrive_NotADrawing_TellsItAndAddsNothing(bool isTooLarge, bool isUnreadable)
    {
        await _shell.TryStartAsync();

        await Receive(new SharedDrawing("notes.txt", isTooLarge || isUnreadable ? null : [1, 2, 3], isTooLarge));

        Assert.Single(_messages.Errors);
        Assert.Empty(_library.Drawings);
        Assert.True(_shell.Gallery.IsOpen);
    }

    [Fact]
    public async Task Arrive_WhileADialogIsOpen_WaitsUntilItCloses()
    {
        await _shell.TryStartAsync();
        var question = _dialogs.ShowAsync(MessageDialogViewModel.ForDeleteDrawing(FakeLocalizer.Create(), "x"));

        _incoming.Add([Drawing("logo.p2s", 500)]);
        Assert.True(_incoming.HasItems);
        _dialogs.Dismiss();
        await question;
        await _shell.Receiving;

        Assert.Equal("logo", _shell.DocumentName);
    }
}
