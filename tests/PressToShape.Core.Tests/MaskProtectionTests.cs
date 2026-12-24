using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskProtectionTests
{
    private readonly RectangleShape _first = Box();
    private readonly RectangleShape _second = Box();
    private readonly RectangleShape _mask = Box();

    private static RectangleShape Box() => new() { Width = 1, Height = 1 };

    private Document Masked(Shape? mask = null)
    {
        var document = Document.Create("Layer");
        var group = new GroupShape { Children = [_first, _second, mask ?? _mask], Mask = new MaskSettings() };
        return document with { Layers = [document.Layers[0] with { Shapes = [group] }] };
    }

    private static IEnumerable<Guid> Children(Document document) =>
        Assert.IsType<GroupShape>(Assert.Single(document.Layers[0].Shapes)).Children.Select(child => child.Id);

    [Theory]
    [InlineData(ArrangeType.ToFront)]
    [InlineData(ArrangeType.Forward)]
    public void Arrange_ContentUp_StaysBelowMask(ArrangeType type)
    {
        var result = Masked().Arrange(new HashSet<Guid> { _first.Id }, type);

        Assert.Equal([_second.Id, _first.Id, _mask.Id], Children(result));
    }

    [Theory]
    [InlineData(ArrangeType.ToBack)]
    [InlineData(ArrangeType.Backward)]
    public void Arrange_Mask_DoesNotMove(ArrangeType type)
    {
        var document = Masked();

        Assert.Same(document, document.Arrange(new HashSet<Guid> { _mask.Id }, type));
    }

    [Fact]
    public void MoveAbove_MaskOrAboveMask_DoesNothing()
    {
        var document = Masked();

        Assert.Same(document, document.MoveAbove(_mask.Id, _first.Id));
        Assert.Same(document, document.MoveAbove(_first.Id, _mask.Id));
    }

    [Fact]
    public void Group_WithMask_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Masked().Group([_first.Id, _mask.Id], Guid.NewGuid()));

    [Fact]
    public void Ungroup_GroupThatIsTheMask_Throws()
    {
        var group = new GroupShape { Children = [Box(), Box()] };

        Assert.Throws<InvalidOperationException>(() => Masked(group).Ungroup(new HashSet<Guid> { group.Id }));
    }

    [Fact]
    public void IsMaskObject_OnlyTheMask()
    {
        var document = Masked();

        Assert.True(document.IsMaskObject(_mask.Id));
        Assert.False(document.IsMaskObject(_first.Id));
    }
}
