using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MissingPictureTests
{
    private static ImageShape Lost() => new() { Picture = PictureData.Missing("abc"), Width = 90, Height = 30 };

    [Fact]
    public void Crop_IsNotOffered()
    {
        var state = new EditorState();
        var image = Lost();
        state.Edit(Core.History.HistoryStepType.ImportImage, document => document.AddShapes(document.Layers[0].Id, [image]));
        state.SetSelection([image.Id]);

        Assert.False(state.CanCrop);
    }

    [Fact]
    public void Eyedropper_FindsNoColor() => Assert.Null(PictureSampler.ColorAt(Lost(), 45, 15));
}
