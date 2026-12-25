using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CameraTests
{
    private sealed class Importer : IPictureImporter
    {
        public Task<PictureImportResult> ImportAsync(byte[] file, System.Threading.CancellationToken cancellation = default) =>
            Task.FromResult(PictureImportResult.Success(PictureData.TryCreate(file)!));
    }

    private sealed class Camera(bool available) : ICamera
    {
        public PictureSource? Photo { get; set; }

        public bool IsAvailable => available;

        public Task<PictureSource?> TakePhotoAsync() => Task.FromResult(Photo);
    }

    private static TabletShellViewModel Shell(Camera camera) => new(
        new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { Camera = camera, PictureImporter = new Importer() },
        new MessageDialogHost(), new FakeDrawingLibrary());

    private static bool OffersPhoto(TabletShellViewModel shell) =>
        shell.Actions.Tabs[0].Actions.Any(action => action.Label.Contains("Photo", System.StringComparison.Ordinal));

    private static int Images(TabletShellViewModel shell) =>
        shell.State.Document.Layers.SelectMany(layer => layer.Shapes).OfType<ImageShape>().Count();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Actions_OfferThePhoto_OnlyWithACamera(bool available) => Assert.Equal(available, OffersPhoto(Shell(new Camera(available))));

    [Fact]
    public async Task TakePhoto_AddsItToTheDrawing_AndCancelChangesNothing()
    {
        var camera = new Camera(true);
        var shell = Shell(camera);
        await shell.TryStartAsync();
        shell.StartNewDrawing((800, 600));

        var before = shell.State.Document;
        await shell.TakePhotoCommand.ExecuteAsync(null);
        Assert.Same(before, shell.State.Document);

        camera.Photo = new PictureSource("photo.jpg", () => Task.FromResult(ImageImportTests.Png(40, 30)));
        await shell.TakePhotoCommand.ExecuteAsync(null);

        Assert.Equal(1, Images(shell));
    }
}
