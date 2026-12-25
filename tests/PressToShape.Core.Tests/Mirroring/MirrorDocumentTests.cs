using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Mirroring;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Mirroring;

public class MirrorDocumentTests
{
    private static readonly RectangleShape Square = new() { X = 10, Y = 0, Width = 10, Height = 10 };

    private static GroupShape Mirror(MirrorSettings settings, params Shape[] sources) =>
        new() { Children = [.. sources], Mirror = settings };

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static (double, double, double, double) Box(Shape shape) =>
        (Math.Round(shape.X, 6), Math.Round(shape.Y, 6), Math.Round(shape.Width, 6), Math.Round(shape.Height, 6));

    private static GroupShape Made(Document document, Guid id) => (GroupShape)document.FindShape(id)!.Shape;

    [Fact]
    public void Of_CopyWithTwoAxes_GivesFourShapesAndTheBoxAroundThem()
    {
        var mirror = Mirror(new MirrorSettings { SecondAxis = true, Y = -5, JoinHalves = false }, Square);

        Assert.Equal(4, MirrorGeometry.Of(mirror).Shapes.Length);
        Assert.Equal((-20, -20, 40, 30), Box(mirror));
    }

    [Fact]
    public void Of_JoinNotTouching_CopiesAndKeepsTheType()
    {
        var shapes = MirrorGeometry.Of(Mirror(new MirrorSettings(), Square)).Shapes;

        Assert.Equal(2, shapes.Length);
        Assert.All(shapes, shape => Assert.IsType<RectangleShape>(shape));
    }

    [Fact]
    public void Of_JoinTwoShapes_JoinsEachWithItself()
    {
        var a = Square with { Id = Guid.NewGuid(), X = -10 + 10 };
        var b = Square with { Id = Guid.NewGuid(), X = 0, Y = 20 };

        var shapes = MirrorGeometry.Of(Mirror(new MirrorSettings(), a, b)).Shapes;

        Assert.Equal([a.Id, b.Id], shapes.Select(shape => shape.Id));
        Assert.All(shapes, shape => Assert.Equal(20, shape.Width, 6));
    }

    [Fact]
    public void Of_HiddenSource_IsLeftOut()
    {
        Assert.Empty(MirrorGeometry.Of(Mirror(new MirrorSettings(), Square with { IsVisible = false })).Shapes);
    }

    [Fact]
    public void Make_Selection_PutsTheAxisOnTheRightEdge()
    {
        var id = Guid.NewGuid();

        var result = MirrorOperations.Make(With(Square), [Square.Id], id);

        var mirror = Made(result.Document!, id);
        Assert.Equal((20, 5), (mirror.Mirror!.X, mirror.Mirror.Y));
        Assert.Equal((10, 0, 20, 10), Box(mirror));
    }

    [Fact]
    public void Make_MirrorAsSource_Fails()
    {
        var mirror = Mirror(new MirrorSettings(), Square);

        Assert.False(MirrorOperations.Make(With(mirror), [mirror.Id], Guid.NewGuid()).Succeeded);
    }

    [Fact]
    public void Remove_LastSource_RemovesTheMirror()
    {
        var mirror = Mirror(new MirrorSettings(), Square);

        var result = MirrorOperations.Remove(With(mirror), Square.Id);

        Assert.Null(result.Document!.FindShape(mirror.Id));
        Assert.NotNull(result.Document.FindShape(Square.Id));
    }

    [Fact]
    public void Expand_Mirror_GivesPlainShapesWithTheOpacity()
    {
        var mirror = Mirror(new MirrorSettings { X = 30 }, Square);
        mirror = mirror with { Appearance = mirror.Appearance with { Opacity = 0.5 } };

        var result = MirrorOperations.Expand(With(mirror), mirror.Id, Guid.NewGuid);

        var group = Made(result.Document!, mirror.Id);
        Assert.True(group.IsPlain);
        Assert.Equal(2, group.Children.Length);
        Assert.All(group.Children, child => Assert.Equal(0.5, child.Appearance.Opacity));
    }

    [Fact]
    public void AddAndRelease_MoveSources()
    {
        var mirror = Mirror(new MirrorSettings { X = 30 }, Square);
        var other = new EllipseShape { X = 0, Width = 5, Height = 5 };

        var added = MirrorOperations.Add(With(mirror, other), mirror.Id, [other.Id]).Document!;
        var released = MirrorOperations.Release(added, mirror.Id);

        Assert.Equal([Square.Id, other.Id], Made(added, mirror.Id).Children.Select(child => child.Id));
        Assert.Equal([Square.Id, other.Id], released.NewShapeIds);
        Assert.Equal([Square.Id, other.Id], released.Document!.Layers[0].Shapes.Select(shape => shape.Id));
    }

    [Fact]
    public void Commands_OnAShapeThatIsNoUsableMirror_FailAsInvalid()
    {
        var mirror = Mirror(new MirrorSettings(), Square) with { IsLocked = true };
        var document = With(mirror);

        Assert.Equal(PathOperationFailure.Invalid, MirrorOperations.Add(document, mirror.Id, [Square.Id]).Failure);
        Assert.Equal(PathOperationFailure.Invalid, MirrorOperations.Remove(document, Square.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, MirrorOperations.SetSettings(document, mirror.Id, new MirrorSettings()).Failure);
        Assert.Equal(PathOperationFailure.Invalid, MirrorOperations.Expand(document, mirror.Id, Guid.NewGuid).Failure);
        Assert.Equal(PathOperationFailure.Invalid, MirrorOperations.Release(document, mirror.Id).Failure);
    }

    [Fact]
    public void SetSettings_SameSettings_GivesTheSameDocument()
    {
        var mirror = Mirror(new MirrorSettings { X = 30 }, Square);
        var document = With(mirror);

        Assert.Same(document, MirrorOperations.SetSettings(document, mirror.Id, mirror.Mirror! with { }).Document);
    }

    [Fact]
    public void Transform_NestedMirror_TurnsTheInnerAxisToo()
    {
        var inner = Mirror(new MirrorSettings { X = 30 }, Square);
        var outer = Mirror(new MirrorSettings { X = 50 }, new GroupShape { Children = [inner] });

        var turned = MirrorTransforms.Turned(outer, 0, 0, 90);

        var turnedInner = (GroupShape)((GroupShape)turned.Children[0]).Children[0];
        Assert.Equal(90, turnedInner.Mirror!.Angle);
        Assert.Equal(30, turnedInner.Mirror.Y, 9);
    }

    [Theory]
    [InlineData("move")]
    [InlineData("turn")]
    [InlineData("scale")]
    [InlineData("flip")]
    public void Transform_Mirror_TransformsTheResult(string transform)
    {
        var mirror = Mirror(new MirrorSettings { X = 12, Angle = 20, SecondAxis = true }, Square);
        Func<double, double, (double, double)> map = transform switch
        {
            "move" => (x, y) => (x + 5, y - 3),
            "turn" => (x, y) => (-y, x),
            "scale" => (x, y) => (2 * x, 2 * y),
            _ => (x, y) => (-x, y),
        };
        var changed = transform switch
        {
            "move" => MirrorTransforms.Moved(mirror, 5, -3),
            "turn" => MirrorTransforms.Turned(mirror, 0, 0, 90),
            "scale" => MirrorTransforms.Scaled(mirror, 0, 0, 2),
            _ => MirrorTransforms.Flipped(mirror, 0),
        };

        var expected = Corners(MirrorGeometry.Of(mirror).Shapes).Select(p => map(p.X, p.Y)).Select(Rounded).Distinct().Order();

        Assert.Equal(expected.ToList(), Corners(MirrorGeometry.Of(changed).Shapes).Select(Rounded).Distinct().Order().ToList());
    }

    [Fact]
    public void Generator_WithMirrorSource_CopiesItsResult()
    {
        var mirror = Mirror(new MirrorSettings { X = 30 }, Square);
        var generator = new GroupShape { Children = [mirror], Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 100 } };

        Assert.All(GeneratorCopies.Of(generator).Copies, copy => Assert.Equal(2, copy.Length));
    }

    // The anchor points of the outlines of the shapes.
    private static IEnumerable<(double X, double Y)> Corners(IEnumerable<Shape> shapes) =>
        shapes.SelectMany(shape => (shape as PathShape ?? ShapeConversion.ToPath(shape)!).WithRotationApplied().ToDocumentSubPaths())
            .SelectMany(subPath => subPath.Nodes)
            .Select(node => (node.X, node.Y));

    private static (double, double) Rounded((double X, double Y) point) => (Math.Round(point.X, 3) + 0.0, Math.Round(point.Y, 3) + 0.0);
}
