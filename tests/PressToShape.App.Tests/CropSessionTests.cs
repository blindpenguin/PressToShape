using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CropSessionTests
{
    private readonly EditorState _state = new();
    private readonly CanvasInteraction _interaction;

    public CropSessionTests() => _interaction = new CanvasInteraction(_state);

    // A picture of 200 x 100 pixels shown at (100, 100), one pixel for each unit.
    private ImageShape Add(bool flipped = false, double rotation = 0)
    {
        var image = new ImageShape
        {
            Picture = PictureData.TryCreate(ImageImportTests.Png(200, 100))!,
            X = 100,
            Y = 100,
            Width = 200,
            Height = 100,
            IsFlipped = flipped,
            Rotation = rotation,
        };
        _state.Edit(HistoryStepType.ImportImage, document => document.AddShapes(_state.ActiveLayerId, [image]));
        _state.SetSelection([image.Id]);
        _state.BeginCrop();
        return image;
    }

    private void Drag(double fromX, double fromY, double toX, double toY, InputPointerType input = InputPointerType.Mouse)
    {
        _interaction.PointerPressed(fromX, fromY, inputType: input);
        _interaction.PointerMoved(toX, toY);
        _interaction.PointerReleased(toX, toY);
    }

    private ImageShape Current(ImageShape image) => (ImageShape)_state.Document.FindShape(image.Id)!.Shape;

    [Fact]
    public void BeginCrop_WithoutOneImage_DoesNothing()
    {
        var box = new RectangleShape { Width = 10, Height = 10 };
        _state.Edit(HistoryStepType.DrawRectangle, document => document.AddShapes(_state.ActiveLayerId, [box]));
        _state.SetSelection([box.Id]);

        _state.BeginCrop();

        Assert.False(_state.CanCrop);
        Assert.Null(_state.Crop);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Drag_Corner_MovesTheFrameAndLeavesTheDocument(bool touch)
    {
        var image = Add();
        var before = _state.Document;

        Drag(100, 100, 150, 120, touch ? InputPointerType.Touch : InputPointerType.Mouse);

        Assert.Equal(new ImageCrop(0.25, 0.2, 1, 1), _state.Crop!.Frame);
        Assert.Same(before, _state.Document);
        Assert.Equal(image.Id, _state.Crop.ImageId);
    }

    [Fact]
    public void Drag_Side_MovesOneEdge()
    {
        Add();

        Drag(300, 150, 200, 170);

        Assert.Equal(new ImageCrop(0, 0, 0.5, 1), _state.Crop!.Frame);
    }

    [Fact]
    public void Drag_PastThePicture_StaysInside()
    {
        Add();

        Drag(300, 200, 900, 900);
        Drag(100, 100, -50, -50);

        Assert.Equal(ImageCrop.Full, _state.Crop!.Frame);
    }

    [Fact]
    public void Drag_PastTheOtherEdge_LeavesOnePixel()
    {
        Add();

        Drag(100, 100, 900, 900);

        Assert.Equal(1, _state.Crop!.Frame.Width * 200, 6);
        Assert.Equal(1, _state.Crop.Frame.Height * 100, 6);
    }

    [Fact]
    public void Drag_FlippedImage_MovesTheMirroredEdge()
    {
        Add(flipped: true);

        Drag(100, 150, 150, 150);

        Assert.Equal(new ImageCrop(0, 0, 0.75, 1), _state.Crop!.Frame);
    }

    [Fact]
    public void Drag_RotatedImage_FollowsTheTurnedHandles()
    {
        // Turned by a quarter around (200, 150), the left edge of the picture is at the top, y = 50.
        Add(rotation: 90);

        Drag(200, 50, 200, 100);

        Assert.Equal(0.25, _state.Crop!.Frame.Left, 6);
        Assert.Equal(1, _state.Crop.Frame.Right, 6);
    }

    [Fact]
    public void Confirm_AppliesOneStepThatUndoes()
    {
        var image = Add();
        Drag(100, 100, 150, 100);

        _state.ConfirmCrop();

        Assert.Null(_state.Crop);
        var cropped = Current(image);
        Assert.Equal((150, 100, 150, 100), (cropped.X, cropped.Y, cropped.Width, cropped.Height));

        _state.Undo();

        Assert.Equal(image.Crop, Current(image).Crop);
    }

    [Fact]
    public void Crop_Again_CanShowTheWholePicture()
    {
        var image = Add();
        Drag(100, 100, 150, 100);
        _state.ConfirmCrop();
        _state.BeginCrop();

        Drag(150, 100, 0, 100);
        _state.ConfirmCrop();

        Assert.Equal(ImageCrop.Full, Current(image).Crop);
        Assert.Equal((100d, 200d), (Current(image).X, Current(image).Width));
    }

    [Fact]
    public void Confirm_WithoutAChange_AddsNoStep()
    {
        Add();
        var before = _state.Document;

        _state.ConfirmCrop();

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Cancel_ChangesNothing()
    {
        var image = Add();
        Drag(100, 100, 150, 100);

        _state.CancelCrop();

        Assert.Null(_state.Crop);
        Assert.Equal(image.Crop, Current(image).Crop);
    }

    [Fact]
    public void Abort_DuringADrag_RestoresTheFrame()
    {
        Add();
        _interaction.PointerPressed(100, 100);
        _interaction.PointerMoved(150, 120);

        _interaction.Abort();

        Assert.Equal(ImageCrop.Full, _state.Crop!.Frame);
        Assert.False(_state.IsDragInProgress);
    }

    [Fact]
    public void Press_AwayFromTheHandles_KeepsTheSelectionAndTheMode()
    {
        var image = Add();

        Drag(700, 700, 750, 750);

        Assert.Equal(image.Id, Assert.Single(_state.SelectedShapeIds));
        Assert.NotNull(_state.Crop);
    }

    [Theory]
    [InlineData("tool")]
    [InlineData("selection")]
    [InlineData("document")]
    public void Crop_IsDiscarded_WhenSomethingElseChanges(string what)
    {
        Add();

        switch (what)
        {
            case "tool":
                _state.ActiveTool = Tool.Rectangle;
                break;
            case "selection":
                _state.ClearSelection();
                break;
            default:
                _state.Undo();
                break;
        }

        Assert.Null(_state.Crop);
    }
}
