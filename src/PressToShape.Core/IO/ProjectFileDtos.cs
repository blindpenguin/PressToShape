using System.Text.Json;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PressToShape.Core.IO;

// The shapes of the project file as JSON. Optional entries are written only when they differ from the default, so older files stay valid.
internal sealed class FileDto
{
    [JsonPropertyName("format")] public string? Format { get; set; }

    [JsonPropertyName("version")] public int? Version { get; set; }

    [JsonPropertyName("artboard")] public ArtboardDto? Artboard { get; set; }

    [JsonPropertyName("layers")] public List<LayerDto?>? Layers { get; set; }

    // Optional: the pictures of the images, each stored once. Written only for a drawing with images.
    [JsonPropertyName("images")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ImageDto?>? Images { get; set; }

    // Optional: written only for a document with swatches, and missing means an empty palette.
    [JsonPropertyName("palette")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string?>? Palette { get; set; }

    // Optional: written only for a document with guides, and missing means no guides.
    [JsonPropertyName("guides")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<GuideDto?>? Guides { get; set; }
}

internal sealed class GuideDto
{
    [JsonPropertyName("orientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Orientation { get; set; }

    [JsonPropertyName("position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Position { get; set; }
}

internal sealed class ArtboardDto
{
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; set; }

    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; set; }
}

internal sealed class LayerDto
{
    [JsonPropertyName("id")] public string? Id { get; set; }

    [JsonPropertyName("name")] public string? Name { get; set; }

    [JsonPropertyName("visible")] public bool? Visible { get; set; }

    [JsonPropertyName("locked")] public bool? Locked { get; set; }

    // Missing for an opaque layer, as in files older than version 5.
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; set; }

    // Written only for a sketch layer.
    [JsonPropertyName("sketch")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SketchDto? Sketch { get; set; }

    [JsonPropertyName("shapes")] public List<ShapeDto?>? Shapes { get; set; }
}

internal sealed class SketchDto
{
    [JsonPropertyName("left")] public double? Left { get; set; }

    [JsonPropertyName("top")] public double? Top { get; set; }

    // The width of a pixel in document units.
    [JsonPropertyName("scale")] public double? Scale { get; set; }

    // Column and row of each tile that has an entry.
    [JsonPropertyName("tiles")] public List<int[]?>? Tiles { get; set; }

    [JsonPropertyName("reference")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ShapeDto? Reference { get; set; }
}

internal sealed class ShapeDto
{
    [JsonPropertyName("type")] public string? Type { get; set; }

    [JsonPropertyName("id")] public string? Id { get; set; }

    [JsonPropertyName("number")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Number { get; set; }

    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; set; }

    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; set; }

    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; set; }

    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; set; }

    [JsonPropertyName("fill")] public string? Fill { get; set; }

    [JsonPropertyName("stroke")] public string? Stroke { get; set; }

    // Optional: written instead of the color for a gradient.
    [JsonPropertyName("fillGradient")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GradientDto? FillGradient { get; set; }

    [JsonPropertyName("strokeGradient")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GradientDto? StrokeGradient { get; set; }

    [JsonPropertyName("strokeWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StrokeWidth { get; set; }

    // Optional: "round" or "square", written only when the cap is not flat.
    [JsonPropertyName("strokeCap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeCap { get; set; }

    // Optional: "round" or "bevel", written only when the join is not sharp.
    [JsonPropertyName("strokeJoin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeJoin { get; set; }

    // Optional: "dashed", "dotted", "dashDot" or "custom", written only when the stroke is not solid.
    [JsonPropertyName("strokeDash")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeDash { get; set; }

    // In stroke widths, both written for a custom dash only.
    [JsonPropertyName("dashLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? DashLength { get; set; }

    [JsonPropertyName("gapLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? GapLength { get; set; }

    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; set; }

    // Optional: written only for a rotated shape, and missing means no rotation.
    [JsonPropertyName("rotation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Rotation { get; set; }

    // Optional: written only for a shape with a name, and missing means no name.
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; set; }

    // Optional: written only for a hidden shape, and missing means visible.
    [JsonPropertyName("visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Visible { get; set; }

    // Optional: written only for a locked shape, and missing means unlocked.
    [JsonPropertyName("locked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Locked { get; set; }

    // Only for a rectangle: the corner radii as entered, top left, top right, bottom right, bottom left. Written only when one is not 0,
    // and missing means square corners.
    [JsonPropertyName("radii")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<double?>? Radii { get; set; }

    // Only for a path: its nodes, as fractions of the box (see PathNode).
    [JsonPropertyName("nodes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<NodeDto?>? Nodes { get; set; }

    // Only for a path with more than one sub-path: its sub-paths. Then the path has no "nodes" and no "closed" of its own.
    [JsonPropertyName("subPaths")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<SubPathDto?>? SubPaths { get; set; }

    // Only for a path: written only when the path is closed, and missing means open.
    [JsonPropertyName("closed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Closed { get; set; }

    [JsonPropertyName("widths")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<List<double>?>? Widths { get; set; }

    // Only for a path: written only as "evenodd", and missing means the non-zero rule.
    [JsonPropertyName("fillRule")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FillRule { get; set; }

    // Only for a live group: true. Written only for a live group, and missing means a normal group. A live group has fill, stroke,
    // strokeWidth and opacity of its own, a normal group has none.
    [JsonPropertyName("live")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Live { get; set; }

    // Only for a child of a live group: "difference", "intersection" or "exclusion". Written only when it is not union, and missing means union.
    [JsonPropertyName("op")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Op { get; set; }

    // Only for a generator, which is a group: its settings. The children are its sources, and "opacity" is its own.
    [JsonPropertyName("generator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GeneratorDto? Generator { get; set; }

    // Only for a mirror, which is a group: its settings. The children are its sources, and "opacity" is its own.
    [JsonPropertyName("mirror")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MirrorDto? Mirror { get; set; }

    // Only for a mask group, which is a group: its settings. The last child is the mask, and "opacity" is its own.
    [JsonPropertyName("mask")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MaskDto? Mask { get; set; }

    // Only for a group: its children, bottom first. A group has no box and no rotation in the file, and an appearance only if it is live.
    [JsonPropertyName("children")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ShapeDto?>? Children { get; set; }

    // Only for a text: the content. Line breaks are "\n".
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; set; }

    // Only for a text: written only for area text, and missing means point text.
    [JsonPropertyName("area")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Area { get; set; }

    // Only for a text: the font family name, kept even when the font is not installed. Missing means the default font.
    [JsonPropertyName("font")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Font { get; set; }

    // Only for a text: missing means the default size.
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; set; }

    // Only for a text: written only when bold, and missing means regular.
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; set; }

    // Only for a text: written only when italic, and missing means upright.
    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; set; }

    // Only for a text: "center" or "right", and missing means left.
    [JsonPropertyName("align")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Align { get; set; }

    // Only for a text: written only when not 1.
    [JsonPropertyName("lineSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LineSpacing { get; set; }

    // Only for a text: written only when not 0.
    [JsonPropertyName("letterSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LetterSpacing { get; set; }

    // Only for an image: the id of its picture in the list of the file.
    [JsonPropertyName("image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Image { get; set; }

    // Only for an image: left, top, right and bottom of the visible part as fractions, written only when a part is cut off.
    [JsonPropertyName("crop")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? Crop { get; set; }

    // Only for an image: written only when mirrored.
    [JsonPropertyName("flipped")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Flipped { get; set; }
}

internal sealed class ImageDto
{
    // The SHA-256 of the picture file, by which the shapes refer to it and which names its entry in the container.
    [JsonPropertyName("id")] public string? Id { get; set; }
}

internal sealed class MirrorDto
{
    [JsonPropertyName("x")]
    public double? X { get; set; }

    [JsonPropertyName("y")]
    public double? Y { get; set; }

    [JsonPropertyName("angle")]
    public double? Angle { get; set; }

    [JsonPropertyName("secondAxis")]
    public bool? SecondAxis { get; set; }

    [JsonPropertyName("joinHalves")]
    public bool? JoinHalves { get; set; }

    [JsonPropertyName("keep1")]
    public string? Keep1 { get; set; }

    [JsonPropertyName("keep2")]
    public string? Keep2 { get; set; }
}

internal sealed class MaskDto
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("invert")]
    public bool? Invert { get; set; }

    [JsonPropertyName("linked")]
    public bool? Linked { get; set; }
}

// The settings of a generator. Every entry but the origin is written only when it differs from the default.
internal sealed class GeneratorDto
{
    [JsonPropertyName("originX")] public double? OriginX { get; set; }

    [JsonPropertyName("originY")] public double? OriginY { get; set; }

    [JsonExtensionData] public Dictionary<string, JsonElement>? Values { get; set; }
}

// A sub-path of a compound path: its nodes and whether it is closed (written only when it is, missing means open).
internal sealed class SubPathDto
{
    [JsonPropertyName("nodes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<NodeDto?>? Nodes { get; set; }

    [JsonPropertyName("closed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Closed { get; set; }

    // Each entry is a position and a factor; written only for a line that has width points.
    [JsonPropertyName("widths")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<List<double>?>? Widths { get; set; }
}

// A node of a path. The handle points are written only for a node that has them, and then in pairs.
internal sealed class NodeDto
{
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; set; }

    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; set; }

    [JsonPropertyName("inX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? InX { get; set; }

    [JsonPropertyName("inY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? InY { get; set; }

    [JsonPropertyName("outX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? OutX { get; set; }

    [JsonPropertyName("outY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? OutY { get; set; }

    // Optional: written only when the type differs from the one that follows from the handles, and missing means that derived type.
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; set; }
}

internal sealed class GradientDto
{
    [JsonPropertyName("type")] public string? Type { get; set; }

    [JsonPropertyName("stops")] public List<GradientStopDto?>? Stops { get; set; }

    [JsonPropertyName("start")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? Start { get; set; }

    [JsonPropertyName("end")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? End { get; set; }

    [JsonPropertyName("center")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? Center { get; set; }

    [JsonPropertyName("axisX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? AxisX { get; set; }

    [JsonPropertyName("axisY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? AxisY { get; set; }

    [JsonPropertyName("focal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double[]? Focal { get; set; }
}

internal sealed class GradientStopDto
{
    [JsonPropertyName("position")] public double? Position { get; set; }

    [JsonPropertyName("color")] public string? Color { get; set; }
}
