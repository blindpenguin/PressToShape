using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorOperationsTests
{
    private static readonly RectangleShape Bottom = new() { X = 0, Y = 0, Width = 10, Height = 20 };
    private static readonly EllipseShape Top = new() { X = 30, Y = 0, Width = 10, Height = 10 };

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static GroupShape Generator(Document document) => (GroupShape)document.Layers[0].Shapes.Single(s => s is GroupShape { Generator: not null });

    private static (Document Document, Guid Id) Made(params Shape[] sources)
    {
        var id = Guid.NewGuid();
        return (GeneratorOperations.Make(With(sources), [.. sources.Select(s => s.Id)], id, 7).Document!, id);
    }

    [Fact]
    public void Make_Shapes_GivesAPlainGridAroundThem()
    {
        var (document, id) = Made(Bottom, Top);

        var generator = Generator(document);
        Assert.Equal(id, generator.Id);
        Assert.Equal([Bottom.Id, Top.Id], generator.Children.Select(c => c.Id));
        Assert.Equal((20, 10, 12, 24, 7), (generator.Generator!.OriginX, generator.Generator.OriginY, generator.Generator.SpacingX, generator.Generator.SpacingY, generator.Generator.Seed));
        Assert.Single(document.Layers[0].Shapes);
    }

    [Fact]
    public void Make_LockedOrGeneratorOrNothing_Fails()
    {
        var (made, id) = Made(Bottom);

        Assert.False(GeneratorOperations.Make(With(Bottom with { IsLocked = true }), [Bottom.Id], Guid.NewGuid(), 0).Succeeded);
        Assert.False(GeneratorOperations.Make(made, [id], Guid.NewGuid(), 0).Succeeded);
        Assert.False(GeneratorOperations.Make(made, [Bottom.Id], Guid.NewGuid(), 0).Succeeded);
        Assert.False(GeneratorOperations.Make(With(Bottom), [], Guid.NewGuid(), 0).Succeeded);
    }

    [Fact]
    public void AddAndRemove_MoveSources()
    {
        var (made, id) = Made(Bottom);
        var document = made.AddShapes(made.Layers[0].Id, [Top]);

        var added = GeneratorOperations.Add(document, id, [Top.Id]).Document!;
        var removed = GeneratorOperations.Remove(added, Bottom.Id).Document!;
        var gone = GeneratorOperations.Remove(removed, Top.Id).Document!;

        Assert.Equal([Bottom.Id, Top.Id], Generator(added).Children.Select(c => c.Id));
        Assert.Equal([id, Bottom.Id], removed.Layers[0].Shapes.Select(s => s.Id));
        Assert.Equal([Top.Id, Bottom.Id], gone.Layers[0].Shapes.Select(s => s.Id));
    }

    [Fact]
    public void Commands_OnAShapeThatIsNoUsableGenerator_FailAsInvalid()
    {
        var (made, id) = Made(Bottom);
        var locked = made.UpdateShapes(new System.Collections.Generic.Dictionary<Guid, Shape> { [id] = Generator(made) with { IsLocked = true } });

        foreach (var (document, target) in new[] { (With(Bottom), Bottom.Id), (locked, id) })
        {
            Assert.Equal(PathOperationFailure.Invalid, GeneratorOperations.Add(document, target, [Bottom.Id]).Failure);
            Assert.Equal(PathOperationFailure.Invalid, GeneratorOperations.SetSettings(document, target, new GeneratorSettings()).Failure);
            Assert.Equal(PathOperationFailure.Invalid, GeneratorOperations.Expand(document, target, Guid.NewGuid).Failure);
            Assert.Equal(PathOperationFailure.Invalid, GeneratorOperations.Release(document, target).Failure);
        }

        Assert.Equal(PathOperationFailure.Invalid, GeneratorOperations.Remove(locked, Bottom.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, GeneratorOperations.Add(made, id, [id]).Failure);
    }

    [Fact]
    public void SetSettings_SameSettings_GivesTheSameDocument()
    {
        var (document, id) = Made(Bottom);

        var result = GeneratorOperations.SetSettings(document, id, Generator(document).Generator! with { });

        Assert.Same(document, result.Document);
        Assert.Equal([id], result.NewShapeIds);
    }

    [Fact]
    public void Shuffle_ChangesOnlyTheSeed()
    {
        var (document, id) = Made(Bottom);

        var shuffled = GeneratorOperations.Shuffle(document, id, 8).Document!;

        Assert.Equal(Generator(document).Generator! with { Seed = 8 }, Generator(shuffled).Generator);
    }

    [Fact]
    public void Expand_GivesAGroupThatLooksLikeTheCopies()
    {
        var (made, id) = Made(Bottom);
        var generator = Generator(made) with { Appearance = Generator(made).Appearance with { Opacity = 0.5 } };
        var document = made.UpdateShapes(new System.Collections.Generic.Dictionary<Guid, Shape> { [id] = generator });

        var group = (GroupShape)GeneratorOperations.Expand(document, id, Guid.NewGuid).Document!.Layers[0].Shapes.Single();

        Assert.True(group.IsPlain);
        Assert.Equal(id, group.Id);
        Assert.Equal(9, group.Children.Length);
        Assert.Equal(9, group.Children.Select(c => c.Id).Distinct().Count());
        Assert.All(group.Children, c => Assert.Equal(0.5, c.Appearance.Opacity));
        Assert.Equal(generator.Bounds, group.Bounds);
    }

    [Fact]
    public void Release_GivesTheSourcesBack()
    {
        var (document, id) = Made(Bottom, Top);

        var released = GeneratorOperations.Release(document, id).Document!;

        Assert.Equal(2, released.Layers[0].Shapes.Length);
        Assert.Equal((Shape)Bottom, released.Layers[0].Shapes[0]);
        Assert.Equal((Shape)Top, released.Layers[0].Shapes[1]);
    }
}
