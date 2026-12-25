using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class LayersViewModelPathTests
{
    private static PathShape Path(string name = "") =>
        PathShape.Create([new DocumentNode(0, 0), new DocumentNode(10, 10)]) with { Name = name };

    private static (EditorState State, LayersViewModel List) Create(Localizer? localizer, params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, shapes));
        return (state, new LayersViewModel(state, new ObjectEditor(state), localizer ?? FakeLocalizer.Create()));
    }

    [Fact]
    public void Rows_Path_HasThePathTypeAndNoOtherShapeFlag()
    {
        var path = Path();
        var (_, list) = Create(null, path);

        var row = list.Rows.Single(r => r.Id == path.Id);

        Assert.Equal(ObjectRowType.Path, row.Type);
        Assert.True(row.IsPath);
        Assert.False(row.IsRectangle);
        Assert.False(row.IsEllipse);
        Assert.False(row.IsGroup);
        Assert.False(row.HasChildren);
    }

    [Fact]
    public void Rows_PathWithoutAName_IsCalledPath()
    {
        var (_, list) = Create(null, Path());

        Assert.Equal(["Layer", "Path 1"], list.Rows.Select(r => r.Name).ToArray());
    }

    [Fact]
    public void Rows_PathWithAName_ShowsTheName()
    {
        var (_, list) = Create(null, Path("Wave"));

        Assert.Equal("Wave", list.Rows[1].Name);
    }

    [Fact]
    public void Rows_PathName_IsTranslatedAndFollowsALanguageChange()
    {
        var localizer = FakeLocalizer.Create("en", new Dictionary<string, string> { ["Path"] = "Pfad" });
        var (_, list) = Create(localizer, Path());
        Assert.Equal("Path 1", list.Rows[1].Name);

        localizer.SetLanguage("de");

        Assert.Equal("Pfad 1", list.Rows[1].Name);
    }

    [Fact]
    public void Rows_PathInsideAGroup_IsListedBelowTheGroup()
    {
        var path = Path();
        var group = new GroupShape { Children = [path, new RectangleShape { Width = 1, Height = 1 }] };
        var (_, list) = Create(null, group);

        // The group is closed at first, so open it.
        list.SetExpanded(list.Rows.Single(r => r.IsGroup), true);

        var row = list.Rows.Single(r => r.Id == path.Id);
        Assert.Equal(ObjectRowType.Path, row.Type);
        Assert.Equal(2, row.Depth);
    }

    [Fact]
    public void Rows_RectangleAndEllipse_AreNotMistakenForPaths()
    {
        var (_, list) = Create(null, new RectangleShape { Width = 1, Height = 1 }, new EllipseShape { Width = 1, Height = 1 });

        Assert.All(list.Rows, row => Assert.False(row.IsPath));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rows_ARectangleOrEllipseThatBecomesAPath_GetsThePathTypeAndIcon(bool ellipse)
    {
        Shape original = ellipse ? new EllipseShape { Width = 50, Height = 40 } : new RectangleShape { Width = 50, Height = 40 };
        var (state, list) = Create(null, original);
        Assert.Equal(ellipse ? ObjectRowType.Ellipse : ObjectRowType.Rectangle, list.Rows.Single(r => r.Id == original.Id).Type);

        var converted = ShapeConversion.ToPath(original)!;
        state.Edit(HistoryStepType.MovePathPoints, d => d.UpdateShapes(new Dictionary<System.Guid, Shape> { [original.Id] = converted }));

        var row = list.Rows.Single(r => r.Id == original.Id);
        Assert.Equal(ObjectRowType.Path, row.Type);
        Assert.True(row.IsPath);
        Assert.False(row.IsRectangle);
        Assert.False(row.IsEllipse);
        Assert.Equal("Path 1", row.Name);
    }

    [Fact]
    public void Rows_APathThatIsUndoneToARectangle_GetsTheRectangleTypeAgain()
    {
        var rectangle = new RectangleShape { Width = 50, Height = 40 };
        var (state, list) = Create(null, rectangle);
        state.Edit(HistoryStepType.MovePathPoints, d => d.UpdateShapes(new Dictionary<System.Guid, Shape> { [rectangle.Id] = ShapeConversion.ToPath(rectangle)! }));

        state.Undo();

        Assert.Equal(ObjectRowType.Rectangle, list.Rows.Single(r => r.Id == rectangle.Id).Type);
    }
}
