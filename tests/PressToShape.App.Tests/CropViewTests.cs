using System.Linq;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CropViewTests
{
    private static (DesktopShellViewModel Shell, ImageShape Image) Create()
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var image = new ImageShape { Picture = PictureData.TryCreate(ImageImportTests.Png(200, 100))!, Width = 200, Height = 100 };
        shell.State.Edit(HistoryStepType.ImportImage, document => document.AddShapes(shell.State.ActiveLayerId, [image]));
        shell.State.SetSelection([image.Id]);
        return (shell, image);
    }

    [Fact]
    public void CropImageCommand_StartsCropModeWithBarAndOverlay()
    {
        var (shell, image) = Create();
        Assert.True(shell.CropImageCommand.CanExecute(null));
        Assert.True(shell.Inspector.Properties.ShowCrop);

        shell.CropImageCommand.Execute(null);

        Assert.True(shell.Canvas.CropBar!.IsVisible);
        Assert.Equal(image.Id, shell.Canvas.HiddenShapeId);
        Assert.Equal(8, shell.Canvas.CropOverlay!.Handles.Count);
        Assert.Empty(shell.Canvas.Overlay.Handles);
        Assert.False(shell.CropImageCommand.CanExecute(null));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void KeyPressed_InCropMode_EndsIt(bool confirm)
    {
        var key = confirm ? CanvasKey.Enter : CanvasKey.Escape;
        var (shell, image) = Create();
        shell.State.BeginCrop();
        shell.State.SetCropFrame(new ImageCrop(0, 0, 0.5, 1));

        Assert.True(shell.Canvas.KeyPressed(key, shift: false));

        Assert.False(shell.Canvas.CropBar!.IsVisible);
        var width = shell.State.Document.FindShape(image.Id)!.Shape.Width;
        Assert.Equal(confirm ? 100 : 200, width);
    }

    [Fact]
    public void KeyPressed_ArrowInCropMode_DoesNotMoveTheImage()
    {
        var (shell, _) = Create();
        shell.State.BeginCrop();
        var before = shell.State.Document;

        shell.Canvas.KeyPressed(CanvasKey.Left, shift: false);

        Assert.Same(before, shell.State.Document);
        Assert.NotNull(shell.State.Crop);
    }

    [Fact]
    public void Scene_InCropMode_LeavesOutTheImageAlsoInsideAGroup()
    {
        var (shell, image) = Create();
        var other = new RectangleShape { Width = 10, Height = 10 };
        shell.State.Edit(
            HistoryStepType.DrawRectangle,
            document => document with { Layers = [document.Layers[0] with { Shapes = [new GroupShape { Children = [document.Layers[0].Shapes.Single(), other] }] }] });

        var shapes = CanvasScene.Build(shell.State.Document, 100, 0, 0, hiddenShapeId: image.Id);

        Assert.Equal(ScreenShapeType.Rectangle, Assert.Single(shapes).Type);
    }
}
