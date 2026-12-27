using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MergeVisibleTests
{
    private static RectangleShape Rect(string name, double opacity = 1) =>
        new() { Name = name, Width = 10, Height = 10, Appearance = Appearance.Default with { Opacity = opacity } };

    private static Layer Layer(string name, double opacity = 1, params Shape[] shapes) =>
        new() { Name = name, Opacity = opacity, Shapes = [.. shapes] };

    // Layers from the bottom, without the empty first one that a new document has.
    private static Document Build(params Layer[] layers)
    {
        var document = Document.Create("first");
        var first = document.Layers[0].Id;
        foreach (var layer in layers)
        {
            document = document.AddLayer(layer);
        }

        return document.RemoveLayer(first);
    }

    [Fact]
    public void MergeDown_FadedUpperLayer_MultipliesIntoItsShapesOnly()
    {
        var document = Build(Layer("low", 1, Rect("a")), Layer("up", 0.5, Rect("b", 0.8)));

        var merged = document.MergeLayerDown(document.Layers[1].Id);

        var layer = Assert.Single(merged.Layers);
        Assert.Equal(1, layer.Opacity);
        Assert.Equal([1, 0.4], layer.Shapes.Select(shape => shape.Appearance.Opacity));
    }

    [Fact]
    public void MergeDown_FadedLowerLayer_FadesItsShapesAndGroupChildren()
    {
        var group = new GroupShape { Children = [Rect("in", 0.5), Rect("out")] };
        var document = Build(Layer("low", 0.5, group), Layer("up", 1, Rect("top")));

        var merged = document.MergeLayerDown(document.Layers[1].Id);

        var layer = Assert.Single(merged.Layers);
        var faded = Assert.IsType<GroupShape>(layer.Shapes[0]);
        Assert.Equal([0.25, 0.5], faded.Children.Select(shape => shape.Appearance.Opacity));
        Assert.Equal(1, layer.Shapes[1].Appearance.Opacity);
    }

    [Fact]
    public void MergeVisible_Runs_BecomeOneLayerEachAndKeepTheOrder()
    {
        var document = Build(
            Layer("a", 1, Rect("1")),
            Layer("b", 1, Rect("2")),
            Layer("hidden") with { IsVisible = false },
            Layer("c", 1, Rect("3")),
            Layer("locked") with { IsLocked = true },
            Layer("d", 1, Rect("4")),
            Layer("e", 1, Rect("5")),
            Layer("f", 1, Rect("6")));

        var merged = document.MergeVisibleLayers();

        Assert.Equal(["a", "hidden", "c", "locked", "d"], merged.Layers.Select(layer => layer.Name));
        Assert.Equal(["1", "2"], merged.Layers[0].Shapes.Select(shape => shape.Name));
        Assert.Equal(["4", "5", "6"], merged.Layers[4].Shapes.Select(shape => shape.Name));
    }

    [Fact]
    public void MergeVisible_NoNeighbors_ReturnsTheSameDocument()
    {
        var document = Build(Layer("a"), Layer("hidden") with { IsVisible = false }, Layer("b"));

        Assert.Same(document, document.MergeVisibleLayers());
    }
}
