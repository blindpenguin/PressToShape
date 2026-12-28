using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

/// <summary>What an SVG file holds that is left out or changed by reading it.</summary>
public enum SvgNoteType
{
    Filter,
    Pattern,
    Marker,
    GradientSpread,
    DashPattern,
    Slant,
    MirroredText,
    UnevenScale,
    MixedTextStyle,
    TextOnPath,
    LinkedPicture,
    UnreadablePicture,
    StyleRule,
    UnsupportedElement,
    DamagedElement,
    ObjectOverLimit,
}

/// <param name="Count">How often it was met.</param>
/// <param name="Details">The names that belong to it, such as linked files or element names. Empty for most types.</param>
public sealed record SvgNote(SvgNoteType Type, int Count, ImmutableArray<string> Details);

/// <summary>Why nothing was read.</summary>
public enum SvgImportError
{
    NotSvg,
    TooLarge,
    TooManyObjects,
    TooManyNodes,
    TooDeep,
    PageTooLarge,
}

/// <param name="Measurer">Places texts.</param>
/// <param name="Pictures">Makes a picture of the bytes of an embedded one, or <c>null</c> if it cannot.</param>
/// <param name="MaxPageSide">The longest side a page may have, in pixels.</param>
/// <param name="LayerName">The name of the layer for what is in no layer of the file.</param>
public sealed record SvgImportOptions(
    ITextMeasurer Measurer,
    Func<byte[], CancellationToken, Task<PictureData?>> Pictures,
    double MaxPageSide,
    string LayerName);

/// <summary>What was read from an SVG file.</summary>
/// <param name="Page">The page of the file, or the box around its content if the file gives no page size.</param>
/// <param name="Layers">From the bottom to the top. Empty on an error.</param>
public sealed record SvgImportResult(Bounds Page, ImmutableArray<Layer> Layers, ImmutableArray<SvgNote> Notes, SvgImportError? Error)
{
    /// <summary>A drawing with the page as its artboard.</summary>
    public Document ToDocument(string layerName)
    {
        var layers = Layers.IsEmpty ? [new Layer { Name = layerName }] : Layers;
        if (Page.X != 0 || Page.Y != 0)
        {
            layers = [.. layers.Select(layer => layer with { Shapes = [.. layer.Shapes.Select(shape => ShapeTree.Translate(shape, -Page.X, -Page.Y))] })];
        }

        var document = Document.Create(layerName) with { Layers = layers };
        return ObjectNumbering.Apply(null, document.WithArtboardSize(Math.Max(1, Page.Width), Math.Max(1, Page.Height)));
    }

    internal static SvgImportResult Failure(SvgImportError error) => new(default, [], [], error);
}
