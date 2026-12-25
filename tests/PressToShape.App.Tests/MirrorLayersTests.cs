using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorLayersTests
{
    private static LayersViewModel Layers(MirrorFixture fixture) =>
        new(fixture.State, new ObjectEditor(fixture.State), FakeLocalizer.Create());

    [Fact]
    public void Rows_Mirror_IsNamedAndHasChildren()
    {
        var fixture = new MirrorFixture();

        var row = Layers(fixture).Rows.Single(item => item.Id == fixture.Id);

        Assert.True(row.IsMirror);
        Assert.True(row.HasChildren);
        Assert.Equal("Mirror 1", row.Name);
    }

    [Fact]
    public void CanReorder_ShapeOntoASourceOfAMirror_False()
    {
        var circle = new EllipseShape { X = 40, Width = 10, Height = 10 };
        var fixture = new MirrorFixture(others: circle);
        var layers = Layers(fixture);
        fixture.State.SetSelection([MirrorFixture.Square.Id]);
        var rows = layers.Rows;

        Assert.False(layers.CanReorder(rows.Single(row => row.Id == circle.Id), rows.Single(row => row.Id == MirrorFixture.Square.Id)));
    }
}
