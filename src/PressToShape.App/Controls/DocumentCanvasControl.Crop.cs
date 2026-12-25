using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// Crop mode: the whole picture faded, the part that stays at full strength, and the frame with its handles. It is drawn over the
// document, which leaves the image out meanwhile.
internal sealed partial class DocumentCanvasControl
{
    public static readonly StyledProperty<CropOverlay?> CropOverlayProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, CropOverlay?>(nameof(CropOverlay));

    public CropOverlay? CropOverlay
    {
        get => GetValue(CropOverlayProperty);
        set => SetValue(CropOverlayProperty, value);
    }

    private void DrawCrop(DrawingContext context, double dim)
    {
        if (CropOverlay is not { } crop)
        {
            return;
        }

        using (context.PushOpacity(dim))
        {
            DrawWithOpacity(context, crop.Whole);
        }

        DrawWithOpacity(context, crop.Kept);
        if (SelectionBrush is not { } brush)
        {
            return;
        }

        var pen = new Pen(brush, OutlineThickness);
        context.DrawGeometry(null, pen, ToGeometry(crop.Frame));
        var size = double.IsFinite(HandleSize) && HandleSize > 0 ? HandleSize : SelectionOverlay.HandleSize;
        foreach (var handle in crop.Handles)
        {
            context.DrawRectangle(SelectionHandleFillBrush, pen, new Rect(handle.Center.X - size / 2, handle.Center.Y - size / 2, size, size));
        }
    }
}
