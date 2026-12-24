using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskInMirrorGeneratorTests
{
    private static RectangleShape Box(double x) => new() { X = x, Width = 10, Height = 10 };

    private static GroupShape Masked() => new() { Children = [Box(0), Box(5)], Mask = new MaskSettings() };

    private static GroupShape Mirror() => new() { Children = [Masked()], Mirror = new MirrorSettings { X = 30 } };

    private static GroupShape Generator() => new()
    {
        Children = [Masked()],
        Generator = new GeneratorSettings
        {
            Columns = 2,
            Rows = 1,
            SpacingX = 50,
            Colors = [Color.FromRgb(1, 2, 3)],
            ColorTarget = ColorTargetType.Fill,
        },
    };

    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer");
        return document with { Layers = [document.Layers[0] with { Shapes = [shape] }] };
    }

    [Fact]
    public void Mirror_ReflectsMaskGroupAsAWhole()
    {
        var shapes = MirrorGeometry.Of(Mirror()).Shapes;

        Assert.Equal(2, shapes.Length);
        var reflected = Assert.IsType<GroupShape>(shapes[1]);
        Assert.NotNull(reflected.Mask);
        Assert.Equal(50, reflected.X);
        Assert.Equal(5, reflected.Width);
    }

    [Fact]
    public void Generator_CopiesStructureAndColorsContentOnly()
    {
        var copies = GeneratorCopies.Of(Generator()).Copies;

        Assert.Equal(2, copies.Length);
        var copy = Assert.IsType<GroupShape>(Assert.Single(copies[0]));
        Assert.NotNull(copy.Mask);
        Assert.Equal(Color.FromRgb(1, 2, 3), copy.Children[0].Appearance.Fill);
        Assert.Equal(Appearance.Default.Fill, copy.Children[1].Appearance.Fill);
    }

    [Fact]
    public void Expand_MirrorAndGenerator_GiveNewIdsToNestedShapes()
    {
        var mirror = Mirror();
        var generator = Generator();

        var fromMirror = MirrorOperations.Expand(With(mirror), mirror.Id, Guid.NewGuid);
        var fromGenerator = GeneratorOperations.Expand(With(generator), generator.Id, Guid.NewGuid);

        // A document refuses repeated ids, so success means they are new.
        Assert.True(fromMirror.Succeeded);
        Assert.True(fromGenerator.Succeeded);
        Assert.Equal(2, ((GroupShape)fromGenerator.Document!.Layers[0].Shapes.Single()).Children.Length);
    }
}
