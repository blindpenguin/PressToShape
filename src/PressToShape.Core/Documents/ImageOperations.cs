using System;
using System.Collections.Generic;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>The commands on images. The result is a new document, the input is never changed.</summary>
public static class ImageOperations
{
    // Rounding of the fractions must not refuse a crop of exactly one pixel.
    private const double PixelTolerance = 1e-6;

    /// <summary>
    /// The image showing another part of its picture. Every pixel stays where it is on the screen: the box shrinks or grows around the
    /// pixels that are shown before and after, also for a turned or flipped image.
    /// </summary>
    /// <exception cref="ArgumentException">The part is less than one pixel of the picture wide or high.</exception>
    public static ImageShape Crop(ImageShape image, ImageCrop crop)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(crop);
        if (crop.Width * image.Picture.Width < 1 - PixelTolerance || crop.Height * image.Picture.Height < 1 - PixelTolerance)
        {
            throw new ArgumentException("A crop must leave at least one pixel of the picture.", nameof(crop));
        }

        if (crop == image.Crop)
        {
            return image;
        }

        // The size the whole picture has at the scale of the image, and where the new part starts relative to the old box, unturned.
        var fullWidth = image.Width / image.Crop.Width;
        var fullHeight = image.Height / image.Crop.Height;
        var left = (image.IsFlipped ? image.Crop.Right - crop.Right : crop.Left - image.Crop.Left) * fullWidth;
        var top = (crop.Top - image.Crop.Top) * fullHeight;
        var width = crop.Width * fullWidth;
        var height = crop.Height * fullHeight;

        // The image turns around the middle of its box, so the move of the middle is turned.
        var (dx, dy) = PointMath.Rotate(left + (width - image.Width) / 2, top + (height - image.Height) / 2, image.Rotation);
        return image with
        {
            Crop = crop,
            X = image.CenterX + dx - width / 2,
            Y = image.CenterY + dy - height / 2,
            Width = width,
            Height = height,
        };
    }

    /// <summary>
    /// Returns a document in which the image shows this part of its picture, see <see cref="Crop"/>. Returns the same document if it does
    /// already.
    /// </summary>
    /// <exception cref="ArgumentException">There is no image with this id, or the crop is not allowed.</exception>
    public static Document SetCrop(Document document, Guid imageId, ImageCrop crop)
    {
        ArgumentNullException.ThrowIfNull(document);

        var image = document.FindShape(imageId)?.Shape as ImageShape ?? throw new ArgumentException("The shape is not an image.", nameof(imageId));
        var cropped = Crop(image, crop);
        return ReferenceEquals(cropped, image) ? document : document.UpdateShapes(new Dictionary<Guid, Shape> { [imageId] = cropped });
    }
}
