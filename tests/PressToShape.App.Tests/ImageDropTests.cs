using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class ImageDropTests
{
    private sealed class Importer : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, System.Threading.CancellationToken cancellation = default) =>
            Task.FromResult(PictureData.TryCreate(file) is { } picture
                ? PictureImportResult.Success(picture)
                : PictureImportResult.Failure(PictureImportError.Unsupported));
    }

    private readonly FakeMessageDialogs _messages = new();
    private readonly DesktopShellViewModel _shell;

    public ImageDropTests() => _shell = new DesktopShellViewModel(
        new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { Messages = _messages, PictureImporter = new Importer() });

    private static PictureSource Source(string name, byte[] content) => new(name, () => Task.FromResult(content));

    [Fact]
    public async Task DropPictures_CentersTheImageOnTheDropPoint()
    {
        var canvas = _shell.Canvas;
        _shell.State.ZoomPercent = 200;
        var scale = canvas.ZoomPercent / 100;

        await canvas.DropPicturesAsync([Source("a.png", ImageImportTests.Png(100, 50))], canvas.OriginX + 300 * scale, canvas.OriginY + 200 * scale);

        var image = Assert.IsType<ImageShape>(Assert.Single(_shell.State.Document.Layers[0].Shapes));
        Assert.Equal((250, 175, 100, 50), (image.X, image.Y, image.Width, image.Height));
    }

    [Fact]
    public async Task DropPictures_FileThatIsNoPicture_IsNamed()
    {
        await _shell.Canvas.DropPicturesAsync([Source("notes.txt", [1, 2, 3]), Source("a.png", ImageImportTests.Png(10, 10))], 0, 0);

        Assert.Single(_shell.State.Document.Layers.SelectMany(layer => layer.Shapes));
        Assert.Contains("notes.txt", Assert.Single(_messages.Errors), System.StringComparison.Ordinal);
    }
}
