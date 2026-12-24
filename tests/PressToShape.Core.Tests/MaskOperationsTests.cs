using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskOperationsTests
{
    private readonly RectangleShape _first = Box();
    private readonly RectangleShape _second = Box();
    private readonly RectangleShape _third = Box();

    private static RectangleShape Box() => new() { Width = 10, Height = 10 };

    private Document Three()
    {
        var document = Document.Create("Layer");
        return document with { Layers = [document.Layers[0] with { Shapes = [_first, _second, _third] }] };
    }

    private static IEnumerable<Guid> Ids(IEnumerable<Shape> shapes) => shapes.Select(shape => shape.Id);

    private static GroupShape Group(Document document, Guid id) => Assert.IsType<GroupShape>(document.FindShape(id)!.Shape);

    private Document Made(out Guid id)
    {
        id = Guid.NewGuid();
        return MaskOperations.Make(Three(), [_second.Id, _first.Id], MaskType.Clipping, id).Document!;
    }

    [Fact]
    public void Make_TopmostIsMaskAndGroupTakesItsPlace()
    {
        var result = Made(out var id);

        Assert.Equal([id, _third.Id], Ids(result.Layers[0].Shapes));
        Assert.Equal([_first.Id, _second.Id], Ids(Group(result, id).Children));
        Assert.Equal(new MaskSettings(), Group(result, id).Mask);
    }

    [Fact]
    public void Make_AcrossLayers_GoesToTopmostLayer()
    {
        var document = Three();
        var upper = new Layer { Name = "Upper", Shapes = [Box()] };
        document = document.AddLayer(upper);
        var id = Guid.NewGuid();

        var result = MaskOperations.Make(document, [_first.Id, upper.Shapes[0].Id], MaskType.Opacity, id).Document!;

        Assert.Equal(id, Assert.Single(result.Layers[1].Shapes).Id);
    }

    [Fact]
    public void Make_OneShapeOrLocked_Fails()
    {
        Assert.False(MaskOperations.Make(Three(), [_first.Id], MaskType.Clipping, Guid.NewGuid()).Succeeded);
        var locked = Three().SetLocked(new HashSet<Guid> { _first.Id }, true);
        Assert.False(MaskOperations.Make(locked, [_first.Id, _second.Id], MaskType.Clipping, Guid.NewGuid()).Succeeded);
    }

    [Fact]
    public void Add_PutsShapesBelowMask()
    {
        var made = Made(out var id);

        var result = MaskOperations.Add(made, id, [_third.Id]).Document!;

        Assert.Equal([_first.Id, _third.Id, _second.Id], Ids(Group(result, id).Children));
    }

    [Fact]
    public void Remove_Content_GoesAboveGroup()
    {
        var made = MaskOperations.Add(Made(out var id), id, [_third.Id]).Document!;

        var result = MaskOperations.Remove(made, _first.Id).Document!;

        Assert.Equal([id, _first.Id], Ids(result.Layers[0].Shapes));
    }

    [Fact]
    public void Remove_LastContent_DropsGroup()
    {
        var made = Made(out _);

        var result = MaskOperations.Remove(made, _first.Id).Document!;

        Assert.Equal([_first.Id, _third.Id], Ids(result.Layers[0].Shapes));
    }

    [Fact]
    public void Remove_Mask_Fails() => Assert.False(MaskOperations.Remove(Made(out _), _second.Id).Succeeded);

    [Fact]
    public void SetSettings_ChangesType()
    {
        var made = Made(out var id);

        var result = MaskOperations.SetSettings(made, id, new MaskSettings { Type = MaskType.Opacity }).Document!;

        Assert.Equal(MaskType.Opacity, Group(result, id).Mask!.Type);
        Assert.Same(made, MaskOperations.SetSettings(made, id, new MaskSettings()).Document);
    }

    [Fact]
    public void Release_GivesContentThenMask()
    {
        var made = Made(out var id);

        var result = MaskOperations.Release(made, id);

        Assert.Equal([_first.Id, _second.Id, _third.Id], Ids(result.Document!.Layers[0].Shapes));
        Assert.Equal([_first.Id, _second.Id], result.NewShapeIds);
    }
}
