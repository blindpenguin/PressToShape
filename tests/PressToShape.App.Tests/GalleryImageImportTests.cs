using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GalleryImageImportTests
{
    private sealed class Importer : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, System.Threading.CancellationToken cancellation = default) =>
            Task.FromResult(PictureData.TryCreate(file) is { } picture
                ? PictureImportResult.Success(picture)
                : PictureImportResult.Failure(PictureImportError.Unsupported));
    }

    private readonly FakeDrawingLibrary _library = new();
    private readonly FakeFileStore _files = new();
    private readonly FakeFileDialogs _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly GalleryViewModel _gallery;

    public GalleryImageImportTests() => _gallery = new GalleryViewModel(
        FakeLocalizer.Create(), _library, _files, _dialogs, _messages, new(), new FakeThumbnails(),
        (_, _) => Task.CompletedTask, () => Task.CompletedTask, pictures: new Importer());

    private Document Drawing(string name) =>
        ProjectFile.Read(_library.Read(_library.List().Single(entry => entry.Name == name).Id)).Document!;

    [Fact]
    public async Task Import_Picture_MakesADrawingInItsSizeNamedAfterTheFile()
    {
        _files.Files["/in/Holiday.png"] = ImageImportTests.Png(640, 480);
        _dialogs.ImportAnswers.Enqueue(["/in/Holiday.png"]);

        await _gallery.ImportCommand.ExecuteAsync(null);

        var drawing = Drawing("Holiday");
        Assert.Equal((640, 480), (drawing.ArtboardWidth, drawing.ArtboardHeight));
        var image = Assert.IsType<ImageShape>(Assert.Single(drawing.Layers[0].Shapes));
        Assert.Equal((0, 0, 640, 480), (image.X, image.Y, image.Width, image.Height));
        Assert.Contains("/in/Holiday.png", _files.Released);
        Assert.Equal(DefaultPalette.Colors.ToArray(), drawing.Palette.ToArray());
    }

    [Fact]
    public async Task Import_Mixed_EachBecomesADrawingAndFailuresAreNamed()
    {
        _files.Files["/in/a.png"] = ImageImportTests.Png(10, 10);
        _files.Files["/in/b.png"] = ImageImportTests.Png(20, 20);
        _files.Files["/in/plan.p2s"] = ProjectFile.Write(Document.Create("L"));
        _files.Files["/in/bad.png"] = [1, 2, 3];
        _dialogs.ImportAnswers.Enqueue(["/in/a.png", "/in/bad.png", "/in/plan.p2s", "/in/b.png"]);

        await _gallery.ImportCommand.ExecuteAsync(null);

        Assert.Equal(["a", "b", "plan"], _library.List().Select(entry => entry.Name).Order());
        Assert.Contains("bad.png", Assert.Single(_messages.Errors), System.StringComparison.Ordinal);
    }
}
