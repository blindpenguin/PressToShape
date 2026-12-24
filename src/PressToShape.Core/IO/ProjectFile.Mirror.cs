using System;
using System.Collections.Immutable;
using PressToShape.Core.Documents;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// The mirror of a group.
public static partial class ProjectFile
{
    private const string PositiveSide = "positive";
    private const string NegativeSide = "negative";

    private static MirrorDto ToDto(MirrorSettings settings) => new()
    {
        X = settings.X,
        Y = settings.Y,
        Angle = settings.Angle,
        SecondAxis = settings.SecondAxis,
        JoinHalves = settings.JoinHalves,
        Keep1 = SideToText(settings.Keep1),
        Keep2 = SideToText(settings.Keep2),
    };

    private static GroupShape? BuildMirror(ShapeDto dto, Guid id, ImmutableArray<Shape> sources, out ProjectFileResult? failure)
    {
        failure = null;
        var data = dto.Mirror!;
        if (data.X is not { } x || data.Y is not { } y || data.Angle is not { } angle || data.SecondAxis is not { } second
            || data.JoinHalves is not { } join || dto.Opacity is not { } opacity)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A mirror misses an entry.");
            return null;
        }

        try
        {
            var settings = new MirrorSettings
            {
                X = x,
                Y = y,
                Angle = angle,
                SecondAxis = second,
                JoinHalves = join,
                Keep1 = TextToSide(data.Keep1),
                Keep2 = TextToSide(data.Keep2),
            };

            // The limits are checked before the mirror is made, because making it computes its box from the result.
            var plain = new GroupShape { Id = id, Children = sources };
            if (DocumentValidation.MirrorSourcesProblem(plain) is { } problem)
            {
                failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, problem);
                return null;
            }

            return plain with
            {
                Mirror = settings,
                Appearance = Appearance.Default with { Opacity = opacity },
                Name = dto.Name ?? string.Empty,
                IsVisible = dto.Visible ?? true,
                IsLocked = dto.Locked ?? false,
            };
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or FormatException)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A mirror has an invalid setting.");
            return null;
        }
    }

    private static string SideToText(MirrorSide side) => side == MirrorSide.Positive ? PositiveSide : NegativeSide;

    private static MirrorSide TextToSide(string? text) => text switch
    {
        PositiveSide => MirrorSide.Positive,
        NegativeSide => MirrorSide.Negative,
        _ => throw new FormatException("Unknown side."),
    };
}
