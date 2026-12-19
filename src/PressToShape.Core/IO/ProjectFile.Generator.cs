using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// The part of the project file that reads and writes generators.
public static partial class ProjectFile
{
    // The entries of the settings in the file: how each is written and read. Enums are written as their names.
    private static readonly (string Name, Func<GeneratorSettings, object> Get, Func<GeneratorSettings, JsonElement, GeneratorSettings> Set)[] GeneratorEntries =
    [
        ("layout", s => s.Layout.ToString(), (s, v) => s with { Layout = ReadName<GeneratorLayoutType>(v) }),
        ("angle", s => s.Angle, (s, v) => s with { Angle = v.GetDouble() }),
        ("mirrored", s => s.Mirrored, (s, v) => s with { Mirrored = v.GetBoolean() }),
        ("columns", s => s.Columns, (s, v) => s with { Columns = v.GetInt32() }),
        ("rows", s => s.Rows, (s, v) => s with { Rows = v.GetInt32() }),
        ("spacingX", s => s.SpacingX, (s, v) => s with { SpacingX = v.GetDouble() }),
        ("spacingY", s => s.SpacingY, (s, v) => s with { SpacingY = v.GetDouble() }),
        ("circleCount", s => s.CircleCount, (s, v) => s with { CircleCount = v.GetInt32() }),
        ("startRadius", s => s.StartRadius, (s, v) => s with { StartRadius = v.GetDouble() }),
        ("endRadius", s => s.EndRadius, (s, v) => s with { EndRadius = v.GetDouble() }),
        ("startAngle", s => s.StartAngle, (s, v) => s with { StartAngle = v.GetDouble() }),
        ("sweepAngle", s => s.SweepAngle, (s, v) => s with { SweepAngle = v.GetDouble() }),
        ("turnToCenter", s => s.TurnToCenter, (s, v) => s with { TurnToCenter = v.GetBoolean() }),
        ("scatterCount", s => s.ScatterCount, (s, v) => s with { ScatterCount = v.GetInt32() }),
        ("area", s => s.Area.ToString(), (s, v) => s with { Area = ReadName<ScatterAreaType>(v) }),
        ("areaWidth", s => s.AreaWidth, (s, v) => s with { AreaWidth = v.GetDouble() }),
        ("areaHeight", s => s.AreaHeight, (s, v) => s with { AreaHeight = v.GetDouble() }),
        ("sourcePick", s => s.SourcePick.ToString(), (s, v) => s with { SourcePick = ReadName<SourcePickType>(v) }),
        ("progressBy", s => s.ProgressBy.ToString(), (s, v) => s with { ProgressBy = ReadName<ProgressType>(v) }),
        ("size", s => ToArray(s.Size), (s, v) => s with { Size = ReadVariation(v) }),
        ("width", s => ToArray(s.Width), (s, v) => s with { Width = ReadVariation(v) }),
        ("height", s => ToArray(s.Height), (s, v) => s with { Height = ReadVariation(v) }),
        ("rotation", s => ToArray(s.Rotation), (s, v) => s with { Rotation = ReadVariation(v) }),
        ("opacity", s => ToArray(s.Opacity), (s, v) => s with { Opacity = ReadVariation(v) }),
        ("strokeWidth", s => ToArray(s.StrokeWidth), (s, v) => s with { StrokeWidth = ReadVariation(v) }),
        ("positionJitter", s => s.PositionJitter, (s, v) => s with { PositionJitter = v.GetDouble() }),
        ("flipShare", s => s.FlipShare, (s, v) => s with { FlipShare = v.GetDouble() }),
        ("seed", s => s.Seed, (s, v) => s with { Seed = v.GetInt32() }),
        ("colors", s => s.Colors.Select(c => ToText(c)!).ToArray(), (s, v) => s with { Colors = ReadColors(v) }),
        ("colorTarget", s => s.ColorTarget.ToString(), (s, v) => s with { ColorTarget = ReadName<ColorTargetType>(v) }),
        ("colorMode", s => s.ColorMode.ToString(), (s, v) => s with { ColorMode = ReadName<ColorModeType>(v) }),
    ];

    private static GeneratorDto ToDto(GeneratorSettings settings)
    {
        var defaults = new GeneratorSettings();
        var values = new Dictionary<string, JsonElement>();
        foreach (var (name, get, _) in GeneratorEntries)
        {
            var value = JsonSerializer.SerializeToElement(get(settings));
            if (value.GetRawText() != JsonSerializer.SerializeToElement(get(defaults)).GetRawText())
            {
                values[name] = value;
            }
        }

        return new GeneratorDto { OriginX = settings.OriginX, OriginY = settings.OriginY, Values = values };
    }

    private static GroupShape? BuildGenerator(ShapeDto dto, Guid id, ImmutableArray<Shape> sources, out ProjectFileResult? failure)
    {
        failure = null;
        var data = dto.Generator!;
        if (data.OriginX is not { } originX || data.OriginY is not { } originY || dto.Opacity is not { } opacity)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A generator misses an entry.");
            return null;
        }

        GroupShape generator;
        try
        {
            var settings = new GeneratorSettings { OriginX = originX, OriginY = originY };
            foreach (var (name, _, set) in GeneratorEntries)
            {
                if (data.Values is not null && data.Values.TryGetValue(name, out var value))
                {
                    settings = set(settings, value);
                }
            }

            // The limits are checked before the group is made, because making it computes its box from the copies.
            var plain = new GroupShape { Id = id, Children = sources };
            if (DocumentValidation.GeneratorSourcesProblem(plain) is { } problem)
            {
                failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, problem);
                return null;
            }

            generator = plain with
            {
                Generator = settings,
                Appearance = Appearance.Default with { Opacity = opacity },
                Name = dto.Name ?? string.Empty,
                IsVisible = dto.Visible ?? true,
                IsLocked = dto.Locked ?? false,
            };
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or FormatException)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A generator has an invalid setting.");
            return null;
        }

        return generator;
    }

    private static double[] ToArray(Variation variation) => [variation.Start, variation.End, variation.Random];

    private static Variation ReadVariation(JsonElement value) => value.GetArrayLength() == 3
        ? new Variation(value[0].GetDouble(), value[1].GetDouble(), value[2].GetDouble())
        : throw new FormatException("A variation has three numbers.");

    private static T ReadName<T>(JsonElement value)
        where T : struct, Enum =>
        Enum.GetNames<T>().Contains(value.GetString()) ? Enum.Parse<T>(value.GetString()!) : throw new FormatException("Unknown value.");

    private static ImmutableArray<Color> ReadColors(JsonElement value)
    {
        if (value.GetArrayLength() > GeneratorSettings.MaxColors)
        {
            throw new FormatException("Too many colors.");
        }

        return [.. value.EnumerateArray().Select(item =>
            TryParseColor(item.GetString(), out var color) && color is { } found ? found : throw new FormatException("Invalid color."))];
    }
}
