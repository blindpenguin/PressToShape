using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskCommandRulesTests
{
    private static RectangleShape Box() => new() { Width = 10, Height = 10 };

    private static GroupShape Masked(params Shape[] children) => new() { Children = [.. children], Mask = new MaskSettings() };

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document with { Layers = [document.Layers[0] with { Shapes = [.. shapes] }] };
    }

    [Fact]
    public void Boolean_WithMaskObject_IsRefused()
    {
        var (content, mask) = (Box(), Box());
        var document = With(Masked(content, mask));

        var result = PathShapeOperations.Boolean(document, [content.Id, mask.Id], PathOperationType.Union, Guid.NewGuid());

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void Combine_WithMaskGroup_IsRefused()
    {
        var group = Masked(Box(), Box());
        var other = Box();

        Assert.False(PathShapeOperations.Combine(With(group, other), [group.Id, other.Id], Guid.NewGuid()).Succeeded);
    }

    [Fact]
    public void MirrorMake_ContentOfAMaskGroup_IsAccepted()
    {
        var content = Box();
        var document = With(Masked(content, Box()));

        Assert.True(MirrorOperations.Make(document, [content.Id], Guid.NewGuid()).Succeeded);
    }

    [Fact]
    public void MirrorMake_MaskObject_IsRefused()
    {
        var mask = Box();
        var document = With(Masked(Box(), mask));

        Assert.False(MirrorOperations.Make(document, [mask.Id], Guid.NewGuid()).Succeeded);
    }

    [Fact]
    public void ReleaseMirrorThatIsTheMask_KeepsOneMaskObject()
    {
        var mirror = new GroupShape { Children = [Box(), Box()], Mirror = new() };
        var content = Box();
        var document = With(Masked(content, mirror));

        var result = MirrorOperations.Release(document, mirror.Id);

        var masked = Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes.Single());
        Assert.Equal(content.Id, masked.Children[0].Id);
        Assert.True(Assert.IsType<GroupShape>(masked.Children[^1]).IsPlain);
        Assert.Equal(2, masked.Children.Length);
    }

    [Fact]
    public void ConvertToPaths_SelectedMaskGroup_ConvertsContentAndMask()
    {
        var group = Masked(Box(), Box());

        var result = PathShapeOperations.ConvertToPaths(With(group), [group.Id]);

        Assert.All(Assert.IsType<GroupShape>(result.Layers[0].Shapes[0]).Children, child => Assert.IsType<PathShape>(child));
    }
}
