using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>What the canvas shows in crop mode, in screen pixels.</summary>
/// <param name="Whole">The whole picture, drawn faded.</param>
/// <param name="Kept">The part that stays, drawn over it.</param>
/// <param name="Frame">The outline around the part that stays.</param>
/// <param name="Handles">Its eight handles.</param>
internal sealed record CropOverlay(ScreenShape Whole, ScreenShape Kept, ScreenPolygon Frame, IReadOnlyList<ScreenHandle> Handles)
{
    public static CropOverlay Build(ImageShape image, ImageCrop crop, double zoomPercent, double originX, double originY)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(crop);

        var kept = ImageOperations.Crop(image, crop);
        var frame = SelectionGeometry.FrameOf([kept])!;
        ScreenPoint ToScreen(double x, double y) =>
            new(CanvasMapping.ToScreen(x, originX, zoomPercent), CanvasMapping.ToScreen(y, originY, zoomPercent));

        var handles = Enum.GetValues<HandleType>()
            .Where(type => type != HandleType.Rotate)
            .Select(type =>
            {
                var (x, y) = SelectionGeometry.HandlePosition(frame, type, zoomPercent);
                return new ScreenHandle(type, ToScreen(x, y), SelectionOverlay.HandleSize);
            })
            .ToList();
        var center = ToScreen(frame.CenterX, frame.CenterY);
        return new CropOverlay(
            CanvasScene.BuildShape(ImageOperations.Crop(image, ImageCrop.Full), zoomPercent, originX, originY),
            CanvasScene.BuildShape(kept, zoomPercent, originX, originY),
            ScreenPolygon.FromBox(center.X, center.Y, frame.Width * zoomPercent / 100, frame.Height * zoomPercent / 100, frame.Rotation),
            handles);
    }
}
