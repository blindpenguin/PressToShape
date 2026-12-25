using System.Linq;

namespace PressToShape.App.Workspace;

internal static partial class CanvasScene
{
    /// <summary>The stroke being drawn, moved and scaled to the screen.</summary>
    public static ScreenBrushStroke BuildBrushStroke(BrushPreview stroke, double zoomPercent, double originX, double originY)
    {
        var scale = zoomPercent / 100;
        var pieces = stroke.Pieces
            .Select(piece => piece.Select(point => (originX + point.X * scale, originY + point.Y * scale)).ToArray())
            .ToArray();
        return new ScreenBrushStroke(pieces, stroke.Fill, stroke.Opacity);
    }
}
