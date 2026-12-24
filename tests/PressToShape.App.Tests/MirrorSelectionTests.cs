using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorSelectionTests
{
    [Fact]
    public void CanUngroup_Mirror_False()
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        Assert.False(new ObjectEditor(fixture.State).CanUngroup);
    }

    [Fact]
    public void SelectedLeaves_Mirror_IsTheMirrorItself()
    {
        var fixture = new MirrorFixture();

        Assert.Equal(fixture.Id, Assert.Single(SelectionQueries.SelectedLeaves(fixture.State.Document, [fixture.Id])).Id);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Keeps_SelectedMirror_OnlyOutsideTheNodeTool(bool nodeTool)
    {
        var fixture = new MirrorFixture();
        fixture.Select();

        Assert.Equal(!nodeTool, ToolSelection.Keeps(nodeTool ? Tool.Node : Tool.Select, fixture.State));
    }

    [Fact]
    public void SnapTargets_Mirror_UseTheDrawnResult()
    {
        var fixture = new MirrorFixture(others: new EllipseShape { X = 300, Width = 10, Height = 10 });
        var other = fixture.Shapes.Last();

        var targets = SnapTargets.Collect(fixture.State.Document, new System.Collections.Generic.HashSet<System.Guid> { other.Id }, includeGuides: false);
        var snap = Snapper.Snap([189], [], targets, new SnapSettings(SnapToGrid: false, SnapToObjects: true, GridSpacing: 10), 100);

        // The reflection of the square ends at x = 190.
        Assert.Equal(1, snap.OffsetX, 6);
    }
}
