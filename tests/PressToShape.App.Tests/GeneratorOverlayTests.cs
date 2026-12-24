using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorOverlayTests
{
    private static SelectionOverlay Build(GeneratorSettings settings, Tool tool = Tool.Select, bool locked = false, double zoom = 100)
    {
        var generator = new GroupShape { Children = [new RectangleShape { Width = 10, Height = 10 }], Generator = settings, IsLocked = locked };
        var document = Document.Create("x");
        document = document.AddShapes(document.Layers[0].Id, [generator]);
        return SelectionOverlay.Build(document, [generator.Id], tool, zoom, 0, 0);
    }

    [Fact]
    public void Build_Grid_HasHandlesWithTheirDirectionAndNoOutline()
    {
        var overlay = Build(new GeneratorSettings());

        Assert.Empty(overlay.GeneratorOutline);
        Assert.Equal(0, overlay.GeneratorHandles.Single(h => h.Type == GeneratorHandleType.SpacingX).Direction);
        Assert.Equal(90, overlay.GeneratorHandles.Single(h => h.Type == GeneratorHandleType.SpacingY).Direction);
    }

    [Theory]
    [InlineData(GeneratorLayoutType.Circle)]
    [InlineData(GeneratorLayoutType.Scatter)]
    public void Build_CircleAndScatter_ShowWhatTheyCover(GeneratorLayoutType layout)
    {
        Assert.NotEmpty(Build(new GeneratorSettings { Layout = layout }).GeneratorOutline);
    }

    [Fact]
    public void Build_WithAnOpenCopy_ShowsItsHandlesInPlaceOfTheOthers()
    {
        var generator = new GroupShape { Children = [new RectangleShape { Width = 10, Height = 10 }], Generator = new GeneratorSettings() };
        var document = Document.Create("x");
        document = document.AddShapes(document.Layers[0].Id, [generator]);

        var closed = SelectionOverlay.Build(document, [generator.Id], Tool.Select, 100, 0, 0);
        var open = SelectionOverlay.Build(document, [generator.Id], Tool.Select, 100, 0, 0, editedCopy: CopyEndType.First);

        Assert.Equal(2, closed.CopyMarkers.Count);
        Assert.Empty(closed.CopyHandles);
        Assert.NotEmpty(open.CopyHandles);
        Assert.NotNull(open.CopySlider);
        Assert.Equal(4, open.CopyOutline.Count);
        Assert.Empty(open.Handles);
        Assert.Empty(open.GeneratorHandles);
    }

    [Fact]
    public void Build_Circle_HasATrack() => Assert.NotEmpty(Build(new GeneratorSettings { Layout = GeneratorLayoutType.Circle }).GeneratorTrack);

    [Fact]
    public void Build_SmallCircle_HasNoArcHandles()
    {
        var types = Build(new GeneratorSettings { Layout = GeneratorLayoutType.Circle }, zoom: 10).GeneratorHandles.Select(h => h.Type);

        Assert.DoesNotContain(GeneratorHandleType.ArcStart, types);
        Assert.Contains(GeneratorHandleType.SpiralRadius, types);
    }

    [Theory]
    [InlineData(Tool.DirectSelect, false)]
    [InlineData(Tool.Select, true)]
    public void Build_OtherToolOrLockedGenerator_HasNoHandles(object tool, bool locked)
    {
        var overlay = Build(new GeneratorSettings { Layout = GeneratorLayoutType.Circle }, (Tool)tool, locked);

        Assert.Empty(overlay.GeneratorHandles);
        Assert.Empty(overlay.GeneratorOutline);
    }
}
