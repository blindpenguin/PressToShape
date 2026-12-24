using System;
using System.Collections.Immutable;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// The mask of a group.
public static partial class ProjectFile
{
    private const string ClippingMask = "clipping";
    private const string OpacityMask = "opacity";
    private const string ClipGroup = "base";

    private static MaskDto ToDto(MaskSettings settings) => new()
    {
        Type = settings.Type switch
        {
            MaskType.Clipping => ClippingMask,
            MaskType.Opacity => OpacityMask,
            _ => ClipGroup,
        },
        Invert = settings.Invert,
        Linked = settings.IsLinked,
    };

    private static GroupShape? BuildMask(ShapeDto dto, Guid id, ImmutableArray<Shape> children, out ProjectFileResult? failure)
    {
        failure = null;
        var data = dto.Mask!;
        if (data.Type is not { } type || data.Invert is not { } invert || data.Linked is not { } linked || dto.Opacity is not { } opacity)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A mask group misses an entry.");
            return null;
        }

        if (type is not (ClippingMask or OpacityMask or ClipGroup) || children.Length < 2)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A mask group needs a known type, a mask and content.");
            return null;
        }

        if (type == ClipGroup && (invert || !linked))
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A clip group is neither inverted nor unlinked.");
            return null;
        }

        try
        {
            return new GroupShape
            {
                Id = id,
                Children = children,
                Mask = new MaskSettings
                {
                    Type = type switch { ClippingMask => MaskType.Clipping, OpacityMask => MaskType.Opacity, _ => MaskType.Base },
                    Invert = invert,
                    IsLinked = linked,
                },
                Appearance = Appearance.Default with { Opacity = opacity },
                Name = dto.Name ?? string.Empty,
                IsVisible = dto.Visible ?? true,
                IsLocked = dto.Locked ?? false,
            };
        }
        catch (ArgumentException)
        {
            failure = ProjectFileResult.Failure(ProjectFileError.InvalidValue, "A mask group has an invalid setting.");
            return null;
        }
    }
}
