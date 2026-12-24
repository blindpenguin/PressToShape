using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasSceneMaskTests
{
    private static RectangleShape Box(double at, double size, bool visible = true) =>
        new() { X = at, Y = at, Width = size, Height = size, IsVisible = visible };

    private static GroupShape Masked(MaskType type, Shape mask) => new()
    {
        Children = [Box(0, 100), mask],
        Mask = new MaskSettings { Type = type },
        Appearance = Appearance.Default with { Opacity = 0.5 },
    };

    private static ScreenShape Scene(Shape shape)
    {
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [shape] }] };
        return CanvasScene.Build(document, 100, 0, 0).First();
    }

    [Fact]
    public void Build_Clipping_PaintsMaskSolid()
    {
        var entry = Scene(Masked(MaskType.Clipping, Box(10, 20)));

        Assert.Equal(ScreenShapeType.Masked, entry.Type);
        Assert.Equal(0.5, entry.Opacity);
        var mask = Assert.Single(entry.Masked!.Mask!);
        Assert.Equal(Color.FromRgb(255, 255, 255), mask.Fill);
        Assert.Null(mask.Stroke);
        Assert.Equal(Appearance.Default.Fill, Assert.Single(entry.Masked.Content).Fill);
    }

    [Fact]
    public void Build_Opacity_KeepsMaskPaint() =>
        Assert.Equal(Appearance.Default.Fill, Assert.Single(Scene(Masked(MaskType.Opacity, Box(10, 20))).Masked!.Mask!).Fill);

    [Fact]
    public void Build_HiddenMask_HasNoMask() => Assert.Null(Scene(Masked(MaskType.Clipping, Box(10, 20, visible: false))).Masked!.Mask);

    [Fact]
    public void Build_MaskGroupInMirror_GivesEntriesForBothSides()
    {
        var mirror = new GroupShape { Children = [Masked(MaskType.Clipping, Box(10, 20))], Mirror = new MirrorSettings { X = 200 } };
        var document = Document.Create("Layer");
        document = document with { Layers = [document.Layers[0] with { Shapes = [mirror] }] };

        var scene = CanvasScene.Build(document, 100, 0, 0);

        Assert.Equal(2, scene.Count(shape => shape.Type == ScreenShapeType.Masked));
    }
}
