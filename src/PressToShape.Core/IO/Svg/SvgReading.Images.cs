using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using PressToShape.Core.Images;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

// Embedded pictures. They are made before the elements are read, because that takes its time.
internal sealed partial class SvgReading
{
    private readonly Dictionary<XElement, PictureData?> _pictures = [];

    public async Task LoadPicturesAsync(CancellationToken cancellation)
    {
        var made = new Dictionary<string, PictureData?>(StringComparer.Ordinal);
        foreach (var element in _root.DescendantsAndSelf().Where(e => e.Name.LocalName == "image").Take(SvgImport.MaxObjects))
        {
            cancellation.ThrowIfCancellationRequested();
            var href = Href(element)?.Trim() ?? string.Empty;
            if (!made.TryGetValue(href, out var picture))
            {
                picture = DataOf(href) is { } bytes ? await _options.Pictures(bytes, cancellation).ConfigureAwait(false) : null;
                made[href] = picture;
            }

            _pictures[element] = picture;
        }
    }

    // The bytes of a base64 data URI.
    private static byte[]? DataOf(string href)
    {
        if (!href.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || href.IndexOf(',', StringComparison.Ordinal) is var comma && comma < 0
            || !href[..comma].EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var text = string.Concat(href[(comma + 1)..].Where(c => !char.IsWhiteSpace(c)));
        var bytes = new byte[text.Length / 4 * 3 + 3];
        return Convert.TryFromBase64String(text, bytes, out var length) ? bytes[..length] : null;
    }

    // The picture of an image element, or null with a note why there is none.
    private PictureData? PictureOf(XElement element)
    {
        if (_pictures.GetValueOrDefault(element) is { } picture)
        {
            return picture;
        }

        var href = Href(element)?.Trim() ?? string.Empty;
        if (href.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            Note(SvgNoteType.UnreadablePicture);
        }
        else
        {
            Note(SvgNoteType.LinkedPicture, href);
        }

        return null;
    }

    private ImageShape? Image(XElement element, SvgScope scope)
    {
        if (PictureOf(element) is not { } picture)
        {
            return null;
        }

        var x = Length(element, "x", scope.ViewWidth);
        var y = Length(element, "y", scope.ViewHeight);
        var width = Length(element, "width", scope.ViewWidth, picture.Width);
        var height = Length(element, "height", scope.ViewHeight, picture.Height);
        if (width <= 0 || height <= 0)
        {
            return null;
        }

        // The picture keeps its proportions inside the box unless the file says otherwise.
        var box = Fit(new Bounds(0, 0, picture.Width, picture.Height), x, y, width, height, Value(element, "preserveAspectRatio"));
        var (left, top) = box.Apply((0, 0));
        var (right, bottom) = box.Apply((picture.Width, picture.Height));
        return Pictured(picture, ImageCrop.Full, new Bounds(left, top, right - left, bottom - top), scope);
    }

    private ImageShape Pictured(PictureData picture, ImageCrop crop, Bounds local, SvgScope scope)
    {
        var matrix = scope.Matrix;
        NoteSlant(matrix);
        var box = Placed(local, matrix);

        // A mirrored picture is a flipped one, turned half round.
        var shape = new ImageShape
        {
            Picture = picture,
            Crop = crop,
            X = box.X,
            Y = box.Y,
            Width = box.Width,
            Height = box.Height,
            IsFlipped = matrix.IsMirrored,
            Rotation = matrix.IsMirrored ? matrix.Angle + 180 : matrix.Angle,
        };
        return Count(shape with { Appearance = shape.Appearance with { Opacity = Alpha(scope.Style["opacity"]) } });
    }

    // The one image a viewport holds, directly or through a use element.
    private XElement? SinglePicture(XElement viewport)
    {
        var children = viewport.Elements().Take(2).ToList();
        if (children.Count != 1)
        {
            return null;
        }

        var child = children[0];
        if (child.Name.LocalName == "use" && child.Attribute("transform") is null && child.Attribute("x") is null && child.Attribute("y") is null)
        {
            child = Referenced(Href(child)) ?? child;
        }

        return child.Name.LocalName == "image" && child.Attribute("transform") is null ? child : null;
    }

    // The part of a picture that a viewport shows.
    private ImageShape? Cropped(XElement element, Bounds view, double x, double y, double width, double height, string? preserve, SvgScope scope)
    {
        if (PictureOf(element) is not { } picture)
        {
            return null;
        }

        var placed = Fit(
            new Bounds(0, 0, picture.Width, picture.Height),
            Length(element, "x", view.Width),
            Length(element, "y", view.Height),
            Length(element, "width", view.Width, picture.Width),
            Length(element, "height", view.Height, picture.Height),
            Value(element, "preserveAspectRatio"));
        var (imageLeft, imageTop) = placed.Apply((0, 0));
        var (imageRight, imageBottom) = placed.Apply((picture.Width, picture.Height));
        var left = Math.Max(imageLeft, view.X);
        var top = Math.Max(imageTop, view.Y);
        var right = Math.Min(imageRight, view.X + view.Width);
        var bottom = Math.Min(imageBottom, view.Y + view.Height);
        if (right - left <= 1e-6 || bottom - top <= 1e-6)
        {
            return null;
        }

        var crop = new ImageCrop(
            Math.Clamp((left - imageLeft) / (imageRight - imageLeft), 0, 1),
            Math.Clamp((top - imageTop) / (imageBottom - imageTop), 0, 1),
            Math.Clamp((right - imageLeft) / (imageRight - imageLeft), 0, 1),
            Math.Clamp((bottom - imageTop) / (imageBottom - imageTop), 0, 1));
        var viewport = Fit(view, x, y, width, height, preserve);
        var (shownLeft, shownTop) = viewport.Apply((left, top));
        var (shownRight, shownBottom) = viewport.Apply((right, bottom));
        return Pictured(picture, crop, new Bounds(shownLeft, shownTop, shownRight - shownLeft, shownBottom - shownTop), scope);
    }
}
