using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.Core.IO;

/// <summary>
/// PressToShape's own project format: UTF-8 JSON with a format name and a version number.
/// Reading treats the content as untrusted: it is size-checked, parsed with a depth limit and validated
/// by the document model itself. <see cref="Read"/> never throws for bad content, it returns an error.
/// </summary>
public static partial class ProjectFile
{
    /// <summary>The newest format version this code reads, and the one it writes.</summary>
    public const int FormatVersion = 5;

    /// <summary>The largest content <see cref="Read"/> accepts, in bytes.</summary>
    public const long MaxBytes = 512L * 1024 * 1024;

    /// <summary>The largest content of a container once it is unpacked, in bytes.</summary>
    public const long MaxUnpackedBytes = 128L * 1024 * 1024;

    // The first version that is a ZIP container.
    private const int FirstContainerVersion = 4;

    // The newest version that is a plain JSON file, and the one that held pictures as base64 in it, which is no longer read.
    private const int LastPlainVersion = 2;
    private const int Base64PictureVersion = 3;

    private const string FormatName = "PressToShape";
    private const string RectangleType = "rectangle";
    private const string EllipseType = "ellipse";
    private const string GroupType = "group";
    private const string PathType = "path";
    private const string TextType = "text";
    private const string ImageType = "image";
    private const string UnionName = "union";
    private const string DifferenceName = "difference";
    private const string IntersectionName = "intersection";
    private const string ExclusionName = "exclusion";
    private const string HorizontalGuide = "horizontal";
    private const string VerticalGuide = "vertical";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        MaxDepth = 256,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        ReadCommentHandling = JsonCommentHandling.Disallow,
        AllowTrailingCommas = false,
    };

    /// <summary>Writes the document as a ZIP container: <c>drawing.json</c> and a file for each picture.</summary>
    public static byte[] Write(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        return Serialize(document).Bytes;
    }

    /// <summary>Whether the written document would be small enough to be read again.</summary>
    public static bool Fits(Document document) => TryWrite(document) is not null;

    /// <summary>
    /// Writes the document as <see cref="Write"/> does, or returns null if it is over a limit and could not be read again. Use it
    /// wherever a file is saved.
    /// </summary>
    public static byte[]? TryWrite(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var (bytes, unpacked, sketch, entries) = Serialize(document);
        return bytes.LongLength <= MaxBytes && unpacked <= MaxUnpackedBytes && sketch <= MaxSketchBytes && entries <= MaxEntries
            ? bytes
            : null;
    }

    private static (byte[] Bytes, long Unpacked, long Sketch, int Entries) Serialize(Document document)
    {
        var pictures = PicturesOf(document);
        var file = new FileDto
        {
            Format = FormatName,
            Version = FormatVersion,
            Images = pictures.Count == 0 ? null : [.. pictures.Select(picture => picture.Hash).Distinct().Select(hash => (ImageDto?)new ImageDto { Id = hash })],
            Artboard = new ArtboardDto { Width = document.ArtboardWidth, Height = document.ArtboardHeight },
            Layers = new List<LayerDto?>(document.Layers.Select(ToDto)),
            Palette = document.Palette.IsEmpty ? null : new List<string?>(document.Palette.Select(color => ToText(color))),
            Guides = document.Guides.IsEmpty ? null : new List<GuideDto?>(document.Guides.Select(ToDto)),
        };

        var json = JsonSerializer.SerializeToUtf8Bytes(file, Options);
        var tiles = TileEntries(document).ToList();
        return (
            Pack(json, pictures, tiles),
            json.LongLength + pictures.Sum(picture => (long)picture.Bytes.Length),
            (long)tiles.Count * SketchTile.ByteCount,
            1 + pictures.Count + tiles.Count);
    }

    /// <summary>
    /// Reads a document: a container, or a plain JSON file of an older version. Returns an error result for anything that is not a valid
    /// project file.
    /// </summary>
    public static ProjectFileResult Read(ReadOnlyMemory<byte> content)
    {
        if (content.Length > MaxBytes)
        {
            return ProjectFileResult.Failure(ProjectFileError.TooLarge, $"Content has {content.Length} bytes, the limit is {MaxBytes}.");
        }

        if (IsContainer(content.Span))
        {
            return ReadContainer(content);
        }

        if (!TryParse(content.Span, out var file, out var failure))
        {
            return failure!;
        }

        return file!.Version switch
        {
            Base64PictureVersion => ProjectFileResult.Failure(ProjectFileError.UnsupportedFormat, "Pictures stored in the JSON are no longer read."),
            > LastPlainVersion => ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "This version is not a plain file."),
            _ => TryBuild(file, [], tiles: null),
        };
    }

    // The JSON of the drawing, with a format name and a version this code knows.
    private static bool TryParse(ReadOnlySpan<byte> utf8, out FileDto? file, out ProjectFileResult? failure)
    {
        failure = null;
        file = null;
        try
        {
            file = JsonSerializer.Deserialize<FileDto>(utf8, Options);
        }
        catch (Exception ex) when (IsParseFailure(ex))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "Not valid JSON for this format: " + ex.Message);
            return false;
        }

        if (file is null || file.Format != FormatName || file.Version is not { } version || version < 1)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "Missing or wrong format name or version.");
        }
        else if (version > FormatVersion)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NewerVersion, $"File version {version}, this reader knows {FormatVersion}.");
        }

        return failure is null;
    }

    private static ProjectFileResult TryBuild(FileDto file, Dictionary<string, PictureData> pictures, SketchTiles? tiles)
    {
        try
        {
            return Build(file, pictures, tiles);
        }
        catch (ArgumentException ex)
        {
            return ProjectFileResult.Failure(ProjectFileError.InvalidValue, ex.Message);
        }
    }

    private static bool IsParseFailure(Exception ex) =>
        ex is JsonException or FormatException or InvalidOperationException or NotSupportedException or OverflowException;

    private static ProjectFileResult Build(FileDto file, Dictionary<string, PictureData> pictures, SketchTiles? tiles)
    {
        if (file.Artboard is not { Width: { } width, Height: { } height } || file.Layers is null || file.Layers.Count == 0)
        {
            return ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "Missing artboard or layers.");
        }

        var layers = ImmutableArray.CreateBuilder<Layer>();
        foreach (var layerDto in file.Layers)
        {
            if (layerDto is null || layerDto.Name is null || layerDto.Visible is null || layerDto.Locked is null || layerDto.Shapes is null)
            {
                return ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A layer misses an entry.");
            }

            if (!TryParseId(layerDto.Id, out var layerId))
            {
                return ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A layer has no valid id.");
            }

            var shapes = ImmutableArray.CreateBuilder<Shape>();
            foreach (var shapeDto in layerDto.Shapes)
            {
                var shape = BuildShape(shapeDto, 0, inLiveShape: false, pictures, out var failure);
                if (shape is null)
                {
                    return failure!;
                }

                shapes.Add(shape);
            }

            var sketch = BuildSketch(layerDto, tiles, pictures, out var sketchFailure);
            if (sketchFailure is not null)
            {
                return sketchFailure;
            }

            layers.Add(new Layer
            {
                Sketch = sketch,
                Id = layerId,
                Name = layerDto.Name,
                IsVisible = layerDto.Visible.Value,
                IsLocked = layerDto.Locked.Value,
                Opacity = layerDto.Opacity ?? 1,
                Shapes = shapes.ToImmutable(),
            });
        }

        var palette = ImmutableArray.CreateBuilder<Color>();
        foreach (var text in file.Palette ?? [])
        {
            // A swatch is always a color: null ("no color") is not allowed here.
            if (text is null || !TryParseColor(text, out var swatch) || swatch is not { } color)
            {
                return ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A palette entry is not a color.");
            }

            palette.Add(color);
        }

        var document = Document.Create(string.Empty) with
        {
            ArtboardWidth = width,
            ArtboardHeight = height,
            Layers = layers.ToImmutable(),
            Palette = palette.ToImmutable(),
            Guides = BuildGuides(file.Guides),
        };
        return ProjectFileResult.Success(document) with { SketchDataMissing = tiles?.Damaged == true };
    }

    private static GuideDto ToDto(Guide guide) => new()
    {
        Orientation = guide.Orientation == GuideOrientation.Horizontal ? HorizontalGuide : VerticalGuide,
        Position = guide.Position,
    };

    // A guide that is damaged (no or an unknown orientation, no position, a position that is not finite) is left out: it is no reason to
    // refuse the drawing. A guide gets a new id, because the id is not saved.
    private static ImmutableArray<Guide> BuildGuides(List<GuideDto?>? dtos)
    {
        var guides = ImmutableArray.CreateBuilder<Guide>();
        foreach (var dto in dtos ?? [])
        {
            var orientation = dto?.Orientation switch
            {
                HorizontalGuide => GuideOrientation.Horizontal,
                VerticalGuide => GuideOrientation.Vertical,
                _ => (GuideOrientation?)null,
            };
            if (orientation is { } found && dto?.Position is { } position && double.IsFinite(position))
            {
                guides.Add(new Guide { Orientation = found, Position = position });
            }
        }

        return guides.ToImmutable();
    }

    private static Shape? BuildShape(ShapeDto? dto, int groupDepth, bool inLiveShape, Dictionary<string, PictureData> pictures, out ProjectFileResult? failure)
    {
        failure = null;
        if (dto is null || dto.Type is null)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A shape misses an entry.");
            return null;
        }

        if (!TryParseId(dto.Id, out var id))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A shape has no valid id.");
            return null;
        }

        if (dto.Live is not null && dto.Type != GroupType)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "Only a group can be live.");
            return null;
        }

        if (dto.Generator is not null && (dto.Type != GroupType || dto.Live is not null))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "Only a group that is not live can be a generator.");
            return null;
        }

        if (dto.Mirror is not null && (dto.Type != GroupType || dto.Live is not null || dto.Generator is not null))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "Only a group that is not live and not a generator can be a mirror.");
            return null;
        }

        if (dto.Mask is not null && (dto.Type != GroupType || dto.Live is not null || dto.Generator is not null || dto.Mirror is not null))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "Only a group that is not live, a generator or a mirror can be a mask group.");
            return null;
        }

        if (dto.Op is not null && !inLiveShape)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "Only a child of a live shape has an operation.");
            return null;
        }

        if (dto.Number < 0)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A shape has a negative number.");
            return null;
        }

        if (!TryReadOperation(dto.Op, out var operation))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "Unknown operation of a live shape child: " + dto.Op);
            return null;
        }

        var shape = dto.Type == GroupType ? BuildGroup(dto, id, groupDepth, pictures, out failure) : BuildPlainShape(dto, id, pictures, out failure);
        if (shape is not null && dto.Number is { } number)
        {
            shape = shape with { Number = number };
        }

        return shape is null || operation == PathOperationType.Union ? shape : shape with { LiveOperation = operation };
    }

    private static GroupShape? BuildGroup(ShapeDto dto, Guid id, int groupDepth, Dictionary<string, PictureData> pictures, out ProjectFileResult? failure)
    {
        failure = null;
        if (dto.Children is null)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A group misses its children.");
            return null;
        }

        if (groupDepth + 1 > ShapeTree.MaxDepth)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, $"Groups are nested deeper than {ShapeTree.MaxDepth} levels.");
            return null;
        }

        if (dto.Children.Count == 0)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A group has no children.");
            return null;
        }

        var live = dto.Live == true;
        var appearance = Appearance.Default;
        if (live)
        {
            if (dto.Children.Count > GroupShape.MaxLiveChildren)
            {
                failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, $"A live shape has more than {GroupShape.MaxLiveChildren} children.");
                return null;
            }

            if (!TryReadAppearance(dto, out appearance, out failure))
            {
                return null;
            }
        }

        var children = ImmutableArray.CreateBuilder<Shape>(dto.Children.Count);
        foreach (var childDto in dto.Children)
        {
            var child = BuildShape(childDto, groupDepth + 1, live, pictures, out failure);
            if (child is null)
            {
                return null;
            }

            children.Add(child);
        }

        if (dto.Generator is not null)
        {
            return BuildGenerator(dto, id, children.MoveToImmutable(), out failure);
        }

        if (dto.Mirror is not null)
        {
            return BuildMirror(dto, id, children.MoveToImmutable(), out failure);
        }

        if (dto.Mask is not null)
        {
            return BuildMask(dto, id, children.MoveToImmutable(), out failure);
        }

        // The box of a group follows from its children, so the file has none. Only a live group, a generator, a mirror and a mask group have an
        // appearance.
        var group = new GroupShape { Id = id, Children = children.MoveToImmutable(), Name = dto.Name ?? string.Empty, IsVisible = dto.Visible ?? true, IsLocked = dto.Locked ?? false, IsLive = live, Appearance = appearance };
        if (live && DocumentValidation.LiveChildrenProblem(group) is { } problem)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, problem);
            return null;
        }

        return group;
    }

    // Fill, stroke, stroke width and opacity of a shape or a live group.
    private static bool TryReadAppearance(ShapeDto dto, out Appearance appearance, out ProjectFileResult? failure)
    {
        appearance = Appearance.Default;
        failure = null;
        if (dto.StrokeWidth is null || dto.Opacity is null)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A shape misses an entry.");
            return false;
        }

        if (!TryReadPaint(dto.Fill, dto.FillGradient, out var fill) || !TryReadPaint(dto.Stroke, dto.StrokeGradient, out var stroke))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A shape has an invalid color or gradient.");
            return false;
        }

        StrokeCapType? cap = dto.StrokeCap switch
        {
            null => StrokeCapType.Flat,
            "round" => StrokeCapType.Round,
            "square" => StrokeCapType.Square,
            _ => null,
        };
        StrokeJoinType? join = dto.StrokeJoin switch
        {
            null => StrokeJoinType.Sharp,
            "round" => StrokeJoinType.Round,
            "bevel" => StrokeJoinType.Bevel,
            _ => null,
        };
        if (cap is null || join is null)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A shape has an unknown stroke cap or join.");
            return false;
        }

        if (!TryReadDash(dto, out var dash))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A shape has an unknown or invalid stroke dash.");
            return false;
        }

        appearance = new Appearance
        {
            Dash = dash,
            Fill = fill,
            Stroke = stroke,
            StrokeWidth = dto.StrokeWidth.Value,
            StrokeCap = cap.Value,
            StrokeJoin = join.Value,
            Opacity = dto.Opacity.Value,
        };
        return true;
    }

    private static Shape? BuildPlainShape(ShapeDto dto, Guid id, Dictionary<string, PictureData> pictures, out ProjectFileResult? failure)
    {
        failure = null;
        if (dto.X is null || dto.Y is null || dto.Width is null || dto.Height is null)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A shape misses an entry.");
            return null;
        }

        if (!TryReadAppearance(dto, out var appearance, out failure))
        {
            return null;
        }

        var name = dto.Name ?? string.Empty;
        var visible = dto.Visible ?? true;
        var locked = dto.Locked ?? false;
        switch (dto.Type)
        {
            case RectangleType:
                if (!TryReadRadii(dto.Radii, out var radii))
                {
                    failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A rectangle needs four corner radii, each a number that is not negative.");
                    return null;
                }

                return new RectangleShape { Id = id, X = dto.X.Value, Y = dto.Y.Value, Width = dto.Width.Value, Height = dto.Height.Value, Radii = radii, Appearance = appearance, Rotation = dto.Rotation ?? 0, Name = name, IsVisible = visible, IsLocked = locked };
            case EllipseType:
                return new EllipseShape { Id = id, X = dto.X.Value, Y = dto.Y.Value, Width = dto.Width.Value, Height = dto.Height.Value, Appearance = appearance, Rotation = dto.Rotation ?? 0, Name = name, IsVisible = visible, IsLocked = locked };
            case PathType:
                return BuildPath(dto, id, appearance, name, visible, locked, out failure);
            case TextType:
                return BuildText(dto, id, appearance, name, visible, locked, out failure);
            case ImageType:
                return BuildImage(dto, id, appearance, name, visible, locked, pictures, out failure);
            default:
                failure = ProjectFileResult.Failure(ProjectFileError.UnknownShapeType, "Unknown shape type: " + dto.Type);
                return null;
        }
    }

    private static LayerDto ToDto(Layer layer) => new()
    {
        Id = layer.Id.ToString("D", CultureInfo.InvariantCulture),
        Name = ReplaceLoneSurrogates(layer.Name),
        Visible = layer.IsVisible,
        Locked = layer.IsLocked,
        Opacity = layer.Opacity < 1 ? layer.Opacity : null,
        Sketch = ToSketchDto(layer.Sketch),
        Shapes = new List<ShapeDto?>(layer.Shapes.Select(shape => ToDto(shape, inLiveShape: false))),
    };

    private static ShapeDto ToDto(Shape shape, bool inLiveShape)
    {
        var dto = new ShapeDto
        {
            Id = shape.Id.ToString("D", CultureInfo.InvariantCulture),
            Name = shape.Name.Length == 0 ? null : ReplaceLoneSurrogates(shape.Name),
            Visible = shape.IsVisible ? null : false,
            Locked = shape.IsLocked ? true : null,
            Number = shape.Number == 0 ? null : shape.Number,
            Op = inLiveShape ? OperationToText(shape.LiveOperation) : null,
        };

        if (shape is GroupShape group)
        {
            dto.Type = GroupType;
            dto.Children = new List<ShapeDto?>(group.Children.Select(child => ToDto(child, group.IsLive)));
            if (group.IsLive)
            {
                dto.Live = true;
                AddAppearance(dto, group.Appearance);
            }

            if (group.Generator is { } generator)
            {
                dto.Generator = ToDto(generator);
                dto.Opacity = group.Appearance.Opacity;
            }

            if (group.Mask is { } mask)
            {
                dto.Mask = ToDto(mask);
                dto.Opacity = group.Appearance.Opacity;
            }

            if (group.Mirror is { } mirror)
            {
                dto.Mirror = ToDto(mirror);
                dto.Opacity = group.Appearance.Opacity;
            }

            return dto;
        }

        dto.Type = shape switch
        {
            RectangleShape => RectangleType,
            EllipseShape => EllipseType,
            PathShape => PathType,
            TextShape => TextType,
            ImageShape => ImageType,
            _ => throw new NotSupportedException($"Shape type {shape.GetType().Name} cannot be saved."),
        };
        dto.X = shape.X;
        dto.Y = shape.Y;
        dto.Width = shape.Width;
        dto.Height = shape.Height;
        AddAppearance(dto, shape.Appearance);
        dto.Rotation = shape.Rotation == 0 ? null : shape.Rotation;
        if (shape is RectangleShape { Radii.IsZero: false } rectangle)
        {
            var radii = rectangle.Radii;
            dto.Radii = [radii.TopLeft, radii.TopRight, radii.BottomRight, radii.BottomLeft];
        }

        if (shape is PathShape path)
        {
            AddPathData(dto, path);
        }

        if (shape is TextShape text)
        {
            AddTextData(dto, text);
        }

        if (shape is ImageShape image)
        {
            AddImageData(dto, image);
        }

        return dto;
    }

    private static void AddAppearance(ShapeDto dto, Appearance appearance)
    {
        (dto.Fill, dto.FillGradient) = ToDto(appearance.Fill);
        (dto.Stroke, dto.StrokeGradient) = ToDto(appearance.Stroke);
        dto.StrokeWidth = appearance.StrokeWidth;
        dto.StrokeCap = appearance.StrokeCap switch
        {
            StrokeCapType.Round => "round",
            StrokeCapType.Square => "square",
            _ => null,
        };
        dto.StrokeJoin = appearance.StrokeJoin switch
        {
            StrokeJoinType.Round => "round",
            StrokeJoinType.Bevel => "bevel",
            _ => null,
        };
        dto.StrokeDash = appearance.Dash.Type switch
        {
            StrokeDashType.Dashed => "dashed",
            StrokeDashType.Dotted => "dotted",
            StrokeDashType.DashDot => "dashDot",
            StrokeDashType.Custom => "custom",
            _ => null,
        };
        if (appearance.Dash.Type == StrokeDashType.Custom)
        {
            (dto.DashLength, dto.GapLength) = (appearance.Dash.Dash, appearance.Dash.Gap);
        }

        dto.Opacity = appearance.Opacity;
    }

    private static bool TryReadDash(ShapeDto dto, out StrokeDash dash)
    {
        dash = StrokeDash.Solid;
        switch (dto.StrokeDash)
        {
            case null:
                return true;
            case "dashed":
                dash = StrokeDash.Dashed;
                return true;
            case "dotted":
                dash = StrokeDash.Dotted;
                return true;
            case "dashDot":
                dash = StrokeDash.DashDot;
                return true;
            case "custom" when dto.DashLength is >= StrokeDash.MinLength and <= StrokeDash.MaxLength
                && dto.GapLength is >= StrokeDash.MinLength and <= StrokeDash.MaxLength:
                dash = StrokeDash.Custom(dto.DashLength.Value, dto.GapLength.Value);
                return true;
            default:
                return false;
        }
    }

    // Union is the default and is not written.
    private static string? OperationToText(PathOperationType operation) => operation switch
    {
        PathOperationType.Difference => DifferenceName,
        PathOperationType.Intersection => IntersectionName,
        PathOperationType.Exclusion => ExclusionName,
        _ => null,
    };

    private static bool TryReadOperation(string? text, out PathOperationType operation)
    {
        operation = PathOperationType.Union;
        switch (text)
        {
            case null:
            case UnionName:
                return true;
            case DifferenceName:
                operation = PathOperationType.Difference;
                return true;
            case IntersectionName:
                operation = PathOperationType.Intersection;
                return true;
            case ExclusionName:
                operation = PathOperationType.Exclusion;
                return true;
            default:
                return false;
        }
    }

    // Missing radii mean square corners. A value above the limit of the rectangle is fine, it is limited when it is used.
    private static bool TryReadRadii(List<double?>? values, out CornerRadii radii)
    {
        radii = CornerRadii.Zero;
        if (values is null)
        {
            return true;
        }

        if (values.Count != 4 || values.Exists(value => value is not { } number || !double.IsFinite(number) || number < 0))
        {
            return false;
        }

        radii = new CornerRadii(values[0]!.Value, values[1]!.Value, values[2]!.Value, values[3]!.Value);
        return true;
    }

    // A lone surrogate cannot be written as UTF-8 JSON. It is replaced, like text encoders do.
    private static string ReplaceLoneSurrogates(string text)
    {
        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (char.IsHighSurrogate(chars[i]) && i + 1 < chars.Length && char.IsLowSurrogate(chars[i + 1]))
            {
                i++;
            }
            else if (char.IsSurrogate(chars[i]))
            {
                chars[i] = '�';
            }
        }

        return new string(chars);
    }

    private static string? ToText(Color? color) =>
        color is { } c ? string.Create(CultureInfo.InvariantCulture, $"#{c.R:x2}{c.G:x2}{c.B:x2}{c.A:x2}") : null;

    private static bool TryParseId(string? text, out Guid id)
    {
        id = Guid.Empty;
        return text is not null && Guid.TryParseExact(text, "D", out id) && id != Guid.Empty;
    }

    // Null text means "no color". Anything else must be #rrggbbaa.
    private static bool TryParseColor(string? text, out Color? color)
    {
        color = null;
        if (text is null)
        {
            return true;
        }

        if (text.Length != 9 || text[0] != '#' || !text.Skip(1).All(Uri.IsHexDigit))
        {
            return false;
        }

        byte Channel(int index) => byte.Parse(text.AsSpan(1 + index * 2, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
        color = new Color(Channel(0), Channel(1), Channel(2), Channel(3));
        return true;
    }
}
