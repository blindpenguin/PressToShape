using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class ClipGroupOperationsTests
{
    private readonly RectangleShape _base = Box(40);
    private readonly RectangleShape _content = Box(20);
    private readonly Guid _groupId = Guid.NewGuid();
    private readonly Document _document;

    public ClipGroupOperationsTests()
    {
        var document = Document.Create("Layer");
        _document = document.AddShapes(document.Layers[0].Id, [_base, _content]);
    }

    private static RectangleShape Box(double size) => new() { Width = size, Height = size };

    private Document Made() => MaskOperations.Make(_document, [_content.Id, _base.Id], MaskType.Base, _groupId).Document!;

    private static GroupShape Group(Document document) => (GroupShape)document.Layers[0].Shapes[0];

    [Fact]
    public void Make_Base_TakesTheBottommostShapeAsBase()
    {
        var group = Group(Made());

        Assert.Equal(_base.Id, group.MaskChild.Id);
        Assert.Equal(_base.Bounds, group.Bounds);
    }

    [Fact]
    public void Add_ClipGroup_PutsTheShapeOnTop()
    {
        var added = Box(5);
        var document = Made();
        document = document.AddShapes(document.Layers[0].Id, [added]);

        var result = MaskOperations.Add(document, _groupId, [added.Id]);

        Assert.Equal([_base.Id, _content.Id, added.Id], Group(result.Document!).Children.Select(child => child.Id));
    }

    [Fact]
    public void Remove_LastContent_KeepsTheBaseBelowIt()
    {
        var result = MaskOperations.Remove(Made(), _content.Id);

        Assert.Equal([_base.Id, _content.Id], result.Document!.Layers[0].Shapes.Select(shape => shape.Id));
    }

    [Fact]
    public void Remove_Base_Fails() => Assert.False(MaskOperations.Remove(Made(), _base.Id).Succeeded);

    [Fact]
    public void Release_ClipGroup_KeepsTheOrder() =>
        Assert.Equal([_base.Id, _content.Id], MaskOperations.Release(Made(), _groupId).Document!.Layers[0].Shapes.Select(shape => shape.Id));

    [Theory]
    [InlineData(MaskType.Clipping, false)]
    [InlineData(MaskType.Base, true)]
    public void SetSettings_ClipGroup_CannotChange(MaskType type, bool invert) =>
        Assert.False(MaskOperations.SetSettings(Made(), _groupId, new MaskSettings { Type = type, Invert = invert }).Succeeded);

    [Fact]
    public void Generator_ColorList_ColorsTheBaseOnly()
    {
        var red = Color.FromRgb(255, 0, 0);
        var group = Group(Made());
        var generator = new GroupShape
        {
            Children = [group],
            Generator = new GeneratorSettings { Columns = 2, Rows = 1, Colors = [red] },
        };

        var copy = (GroupShape)GeneratorCopies.Complete(generator).Copies[0][0];

        Assert.Equal(red, copy.MaskChild.Appearance.Fill);
        Assert.Equal(_content.Appearance.Fill, copy.ContentChildren[0].Appearance.Fill);
    }
}
