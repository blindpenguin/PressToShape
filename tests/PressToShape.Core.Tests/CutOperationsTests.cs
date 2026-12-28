using System;
using System.Linq;
using PressToShape.Core.Cutting;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;
using static PressToShape.Core.Tests.CutShapes;

namespace PressToShape.Core.Tests;

public class CutOperationsTests
{
    private static readonly CutTool Across = CutTool.Erase([(50, -50), (50, 250)], 5);

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer 1");
        return ObjectNumbering.Apply(null, document.AddShapes(document.Layers[0].Id, shapes));
    }

    private static CutResult Apply(Document document, CutTool tool, params Guid[] selected) =>
        CutOperations.Apply(document, tool, selected, Guid.NewGuid);

    private static Shape[] Shapes(CutResult result) => [.. result.Document.Layers[0].Shapes];

    private static RectangleShape Box(double y = 0) => new() { X = 0, Y = y, Width = 100, Height = 100, Appearance = Filled, Name = "Plank" };

    [Fact]
    public void Apply_NothingSelected_CutsEverythingReached()
    {
        var result = Apply(With(Box(), Box(120)), Across);

        Assert.Equal(4, Shapes(result).Length);
        Assert.Equal(4, result.PieceIds.Length);
        Assert.All(Shapes(result), shape => Assert.Equal("Plank", shape.Name));
    }

    [Fact]
    public void Apply_Selection_CutsOnlyThat()
    {
        var first = Box();
        var second = Box(120);

        var result = Apply(With(first, second), Across, second.Id);

        Assert.Equal(3, Shapes(result).Length);
        Assert.IsType<RectangleShape>(Shapes(result)[0]);
        Assert.Equal(second.Id, Shapes(result)[1].Id);
    }

    [Fact]
    public void Apply_HiddenAndLocked_StayAsTheyAre()
    {
        var document = With(Box() with { IsVisible = false }, Box() with { IsLocked = true });

        Assert.Same(document, Apply(document, Across).Document);
    }

    [Fact]
    public void Apply_NotReached_KeepsTheInstance()
    {
        var document = With(Box(500));

        Assert.Same(document, Apply(document, Across).Document);
    }

    [Fact]
    public void Apply_CoveredShape_IsRemovedWithItsEmptyGroup()
    {
        var group = new GroupShape { Children = [Box()] };

        var result = Apply(With(group), CutTool.Erase([(50, 50)], 200));

        Assert.Empty(Shapes(result));
    }

    [Fact]
    public void Apply_MemberOfAGroup_StaysInIt()
    {
        var result = Apply(With(new GroupShape { Children = [Box()] }), Across);

        var group = Assert.IsType<GroupShape>(Assert.Single(Shapes(result)));
        Assert.Equal(2, group.Children.Length);
    }

    [Fact]
    public void Apply_TextAndPicture_AreReportedAndKept()
    {
        var text = new TextShape { X = 0, Y = 0, Width = 100, Height = 20, Text = "Hi" };
        var document = With(text);

        var result = Apply(document, Across);

        Assert.Same(document, result.Document);
        Assert.Equal(CutSkippedType.Text, Assert.Single(result.Skipped));
    }

    [Fact]
    public void Apply_RotatedShape_PiecesLieWhereItWas()
    {
        var turned = Box() with { Rotation = 45 };

        var result = Apply(With(turned), CutTool.Slice([(-50, 40), (150, 40)]));

        var pieces = Shapes(result);
        Assert.Equal(2, pieces.Length);
        Assert.All(pieces, piece => Assert.Equal(0, piece.Rotation));
        Assert.Equal(turned.RotatedBounds.Y, pieces.Min(piece => piece.Y), 2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(45)]
    public void Apply_KnifeThroughTheCorners_Splits(double rotation)
    {
        var square = Box() with { Rotation = rotation };
        var knife = rotation == 0 ? CutTool.Slice([(-30, -30), (130, 130)]) : CutTool.Slice([(-50, 50), (150, 50)]);

        Assert.Equal(2, Shapes(Apply(With(square), knife)).Length);
    }

    [Fact]
    public void Apply_ScissorsOnAnEllipse_OpensItAndKeepsTheFill()
    {
        var ellipse = new EllipseShape { X = 0, Y = 0, Width = 100, Height = 100, Appearance = Filled };

        var result = Apply(With(ellipse), CutTool.Break((50, 0), 3));

        var path = Assert.IsType<PathShape>(Assert.Single(Shapes(result)));
        Assert.False(path.SubPaths[0].IsClosed);
        Assert.NotNull(path.Appearance.Fill);
    }

    [Fact]
    public void Apply_ScissorsOnAnOpenLine_GiveTwoObjects()
    {
        var line = Path(Outlined, Line(false, (0, 0), (100, 0)));

        var result = Apply(With(line), CutTool.Break((30, 1), 3));

        Assert.Equal(2, Shapes(result).Length);
    }

    [Fact]
    public void Apply_Scissors_TakeOnlyTheTopmostOutline()
    {
        var result = Apply(With(Box(), Box()), CutTool.Break((50, 0), 3));

        Assert.IsType<RectangleShape>(Shapes(result)[0]);
        Assert.IsType<PathShape>(Shapes(result)[1]);
    }

    [Fact]
    public void Apply_ScissorsOnALockedOutline_ChangeNothing()
    {
        var document = With(Box(), Box() with { IsLocked = true });

        Assert.Same(document, Apply(document, CutTool.Break((50, 0), 3)).Document);
    }
}
