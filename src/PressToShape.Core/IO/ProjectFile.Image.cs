using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// Images and their pictures.
public static partial class ProjectFile
{
    // The pictures that images of the document show, each once. A missing one is listed too, so that its images can name it.
    private static List<PictureData> PicturesOf(Document document)
    {
        var references = document.Layers.Select(layer => layer.Sketch?.Reference).OfType<ImageShape>();
        return [.. document.Layers.SelectMany(layer => layer.Shapes).SelectMany(Images).Concat(references).Select(image => image.Picture).Distinct()];

        static IEnumerable<ImageShape> Images(Shape shape) => shape switch
        {
            ImageShape image => [image],
            GroupShape group => group.Children.SelectMany(Images),
            _ => [],
        };
    }

    private static void AddImageData(ShapeDto dto, ImageShape image)
    {
        dto.Image = image.Picture.Hash;
        dto.Crop = image.Crop == ImageCrop.Full ? null : [image.Crop.Left, image.Crop.Top, image.Crop.Right, image.Crop.Bottom];
        dto.Flipped = image.IsFlipped ? true : null;
    }

    private static ImageShape? BuildImage(ShapeDto dto, Guid id, Appearance appearance, string name, bool visible, bool locked, Dictionary<string, PictureData> pictures, out ProjectFileResult? failure)
    {
        failure = null;
        if (dto.Image is null || !pictures.TryGetValue(dto.Image, out var picture))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "An image has no picture.");
            return null;
        }

        var crop = ImageCrop.Full;
        if (dto.Crop is not null)
        {
            if (dto.Crop is not [var left, var top, var right, var bottom])
            {
                failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A crop needs four numbers.");
                return null;
            }

            // Values outside the picture and an empty part throw, which the caller reports as an invalid value.
            crop = new ImageCrop(left, top, right, bottom);
        }

        return new ImageShape { Id = id, Picture = picture, Crop = crop, IsFlipped = dto.Flipped ?? false, X = dto.X!.Value, Y = dto.Y!.Value, Width = dto.Width!.Value, Height = dto.Height!.Value, Appearance = appearance, Rotation = dto.Rotation ?? 0, Name = name, IsVisible = visible, IsLocked = locked };
    }
}
