using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

/// <summary>A drawing without anything of the editor, scaled. It is not shown: it is drawn onto a page of an exported file.</summary>
internal sealed class PictureControl : Control
{
    private readonly IReadOnlyList<ScreenShape> _shapes;
    private readonly Size _size;
    private readonly double _scale;
    private readonly double _maskScaling;
    private readonly bool _transparent;

    public PictureControl(IReadOnlyList<ScreenShape> shapes, Size size, double scale, double maskScaling, bool transparent)
    {
        _shapes = shapes;
        _size = size;
        _scale = scale;
        _maskScaling = maskScaling;
        _transparent = transparent;
    }

    public override void Render(DrawingContext context)
    {
        var area = new Rect(_size);
        using (context.PushTransform(Matrix.CreateScale(_scale, _scale)))
        using (context.PushClip(area))
        {
            if (!_transparent)
            {
                context.FillRectangle(Brushes.White, area);
            }

            DocumentCanvasControl.PaintPicture(context, _shapes, area, _maskScaling);
        }
    }
}
