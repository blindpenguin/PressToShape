using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;

namespace PressToShape.App.Controls;

// Images. A picture that is not decoded yet is a plain box, and the canvas draws again when it is there.
internal sealed partial class DocumentCanvasControl
{
    public static readonly StyledProperty<IBrush?> ImagePlaceholderBrushProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, IBrush?>(nameof(ImagePlaceholderBrush));

    private readonly HashSet<PictureData> _awaitedPictures = [];

    public IBrush? ImagePlaceholderBrush
    {
        get => GetValue(ImagePlaceholderBrushProperty);
        set => SetValue(ImagePlaceholderBrushProperty, value);
    }

    private void DrawImageShape(DrawingContext context, ScreenShape shape, ScreenImage image)
    {
        if (!(shape.Width > 0) || !(shape.Height > 0))
        {
            return;
        }

        var box = new Rect(shape.X, shape.Y, shape.Width, shape.Height);
        var load = PictureBitmaps.LoadAsync(image.Picture);
        if (!load.IsCompletedSuccessfully)
        {
            context.FillRectangle(ImagePlaceholderBrush ?? Brushes.Transparent, box);
            if (_awaitedPictures.Add(image.Picture))
            {
                _ = DrawAgainWhenLoadedAsync(image.Picture, load);
            }

            return;
        }

        if (load.Result is not { } bitmap)
        {
            if (_failsOnError)
            {
                throw new InvalidOperationException("A picture of the drawing is damaged.");
            }

            context.FillRectangle(ImagePlaceholderBrush ?? Brushes.Transparent, box);
            return;
        }

        var size = bitmap.PixelSize;
        var source = new Rect(
            image.Crop.Left * size.Width,
            image.Crop.Top * size.Height,
            image.Crop.Width * size.Width,
            image.Crop.Height * size.Height);
        var mirror = Matrix.CreateTranslation(-box.Center.X, 0) * Matrix.CreateScale(-1, 1) * Matrix.CreateTranslation(box.Center.X, 0);
        using (context.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = BitmapInterpolationMode.MediumQuality }))
        using (image.IsFlipped ? context.PushTransform(mirror) : default(DrawingContext.PushedState?))
        {
            context.DrawImage(bitmap, source, box);
        }
    }

    private async Task DrawAgainWhenLoadedAsync(PictureData picture, Task<Bitmap?> load)
    {
        await load;
        _awaitedPictures.Remove(picture);
        InvalidateVisual();
    }
}
