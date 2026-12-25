using System;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Dragging the frame in crop mode. Everything is computed in the whole picture: fractions from its left and top edge.
internal sealed partial class CanvasInteraction
{
    private ImageCrop? _cropAtPress;
    private (double Across, double Down) _cropGrab;

    private HandleType? HoverCropHandle(double x, double y) => CropHandleAt(x, y, SelectionGeometry.GrabSize);

    private HandleType? CropHandleAt(double x, double y, double grabSize)
    {
        if (_state.CroppedImage is not { } image || _state.Crop is not { } session)
        {
            return null;
        }

        var frame = SelectionGeometry.FrameOf([ImageOperations.Crop(image, session.Frame)])!;
        var handle = SelectionGeometry.HitHandle(frame, x, y, _state.ZoomPercent, grabSize, HandleLayout);
        return handle == HandleType.Rotate ? null : handle;
    }

    private void PressOnCrop(double x, double y, InputPointerType inputType)
    {
        if (_state.CroppedImage is not { } image || _state.Crop is not { } session)
        {
            return;
        }

        var grabSize = inputType == InputPointerType.Touch ? TouchGrabSize : SelectionGeometry.GrabSize;
        if (CropHandleAt(x, y, grabSize) is not { } handle)
        {
            return;
        }

        _handle = handle;
        _cropAtPress = session.Frame;

        // The edge stays where it is under the pointer, however the handle was hit.
        var (across, down) = InPicture(image, x, y);
        var (dx, dy) = PictureDirection(image, handle);
        _cropGrab = (
            across - (dx < 0 ? session.Frame.Left : session.Frame.Right),
            down - (dy < 0 ? session.Frame.Top : session.Frame.Bottom));
        BeginDrag(DragType.Cropping, x, y);
    }

    private void ShowCropDrag(double x, double y)
    {
        if (_state.CroppedImage is not { } image || _state.Crop is not { } session)
        {
            return;
        }

        var (across, down) = InPicture(image, x, y);
        var (dx, dy) = PictureDirection(image, _handle);
        var (left, top, right, bottom) = (session.Frame.Left, session.Frame.Top, session.Frame.Right, session.Frame.Bottom);

        // At least one pixel of the picture stays.
        var pixelAcross = 1d / image.Picture.Width;
        var pixelDown = 1d / image.Picture.Height;
        across -= _cropGrab.Across;
        down -= _cropGrab.Down;
        if (dx < 0)
        {
            left = Math.Clamp(across, 0, Math.Max(0, right - pixelAcross));
        }
        else if (dx > 0)
        {
            right = Math.Clamp(across, Math.Min(1, left + pixelAcross), 1);
        }

        if (dy < 0)
        {
            top = Math.Clamp(down, 0, Math.Max(0, bottom - pixelDown));
        }
        else if (dy > 0)
        {
            bottom = Math.Clamp(down, Math.Min(1, top + pixelDown), 1);
        }

        _state.SetCropFrame(new ImageCrop(left, top, right, bottom));
    }

    // Where a point of the document lies on the whole picture, as fractions from its left and top edge. Outside it below 0 or above 1.
    private static (double Across, double Down) InPicture(ImageShape image, double x, double y)
    {
        var whole = ImageOperations.Crop(image, ImageCrop.Full);
        var (dx, dy) = PointMath.Rotate(x - whole.CenterX, y - whole.CenterY, -whole.Rotation);
        var across = dx / whole.Width + 0.5;
        return (whole.IsFlipped ? 1 - across : across, dy / whole.Height + 0.5);
    }

    // The edges of the picture that a handle moves: a flipped image shows the right edge of its picture on the left.
    private static (int X, int Y) PictureDirection(ImageShape image, HandleType handle)
    {
        var (dx, dy) = SelectionGeometry.Direction(handle);
        return (image.IsFlipped ? -dx : dx, dy);
    }
}
