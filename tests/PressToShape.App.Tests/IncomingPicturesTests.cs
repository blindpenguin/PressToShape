using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class IncomingPicturesTests
{
    private sealed class Importer : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, System.Threading.CancellationToken cancellation = default) =>
            Task.FromResult(PictureData.TryCreate(file) is { } picture
                ? PictureImportResult.Success(picture)
                : PictureImportResult.Failure(PictureImportError.Unsupported));
    }

    private readonly IncomingPictures _incoming = new();
    private readonly FakeDrawingLibrary _library = new();
    private readonly MessageDialogHost _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly TabletShellViewModel _shell;

    public IncomingPicturesTests() => _shell = new TabletShellViewModel(
        new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { Messages = _messages, PictureImporter = new Importer() },
        _dialogs, _library, incoming: _incoming);

    [Fact]
    public async Task Arrive_WithoutAName_TheFailureStillSaysWhat()
    {
        await _shell.TryStartAsync();

        _incoming.Add([new PictureSource("", () => Task.FromException<byte[]>(new IOException()))]);
        await _shell.Receiving;

        Assert.Contains("\nPicture: ", Assert.Single(_messages.Errors), System.StringComparison.Ordinal);
    }

    private static PictureSource Picture(string name, int width, int height) => new(name, () => Task.FromResult(ImageImportTests.Png(width, height)));

    private System.Collections.Generic.List<ImageShape> Images => _shell.State.Document.Layers.SelectMany(layer => layer.Shapes).OfType<ImageShape>().ToList();

    [Fact]
    public async Task Arrive_BeforeTheLayoutStarted_WaitAndThenMakeOneDrawing()
    {
        _incoming.Add([Picture("Cat.png", 300, 200), Picture("dog.png", 50, 50)]);
        Assert.Empty(_library.List());

        await _shell.TryStartAsync();
        await _shell.Receiving;

        Assert.Equal("Cat", Assert.Single(_library.List()).Name);
        Assert.False(_shell.Gallery.IsOpen);
        Assert.Equal((300, 200), (_shell.State.Document.ArtboardWidth, _shell.State.Document.ArtboardHeight));
        Assert.Equal(2, Images.Count);
    }

    [Fact]
    public async Task Arrive_WithAnOpenDrawing_AreAddedToIt()
    {
        await _shell.TryStartAsync();
        _shell.StartNewDrawing((1000, 800));

        _incoming.Add([Picture("a.png", 100, 100)]);
        await _shell.Receiving;

        Assert.Single(Images);
        Assert.Equal(1000, _shell.State.Document.ArtboardWidth);
    }

    [Fact]
    public async Task Arrive_WhileADialogIsOpen_WaitUntilItCloses()
    {
        await _shell.TryStartAsync();
        var question = _dialogs.ShowAsync(ViewModels.MessageDialogViewModel.ForDeleteDrawing(FakeLocalizer.Create(), "x"));

        _incoming.Add([Picture("a.png", 100, 100)]);
        Assert.Empty(_library.List());
        _dialogs.Dismiss();
        await question;
        await _shell.Receiving;

        Assert.Single(_library.List());
    }

    [Fact]
    public async Task Arrive_NothingReadable_NamesThemAndStaysInTheGallery()
    {
        await _shell.TryStartAsync();

        _incoming.Add([new PictureSource("gone.png", () => Task.FromException<byte[]>(new IOException()))]);
        await _shell.Receiving;

        Assert.True(_shell.Gallery.IsOpen);
        Assert.Empty(_library.List());
        Assert.Contains("gone.png", Assert.Single(_messages.Errors), System.StringComparison.Ordinal);
    }
}
