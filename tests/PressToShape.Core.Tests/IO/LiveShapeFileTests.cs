using System;
using System.Linq;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class LiveShapeFileTests
{
    private const string LayerStart =
        "{\"format\":\"PressToShape\",\"version\":2,\"artboard\":{\"width\":100,\"height\":50},\"layers\":[{\"id\":\"aaaaaaaa-0000-0000-0000-000000000001\",\"name\":\"L\",\"visible\":true,\"locked\":false,\"shapes\":[";

    private const string LayerEnd = "]}]}";

    private static string Rect(string id, string extra = "") =>
        "{\"type\":\"rectangle\",\"id\":\"" + id + "\",\"x\":0,\"y\":0,\"width\":10,\"height\":10,\"fill\":\"#ff0000ff\",\"stroke\":null,\"strokeWidth\":1,\"opacity\":1" + extra + "}";

    private static string Live(string children, string extra = "") =>
        "{\"type\":\"group\",\"id\":\"cccccccc-0000-0000-0000-000000000001\",\"live\":true,\"fill\":\"#00ff00ff\",\"stroke\":\"#000000ff\",\"strokeWidth\":3,\"opacity\":0.5" + extra + ",\"children\":[" + children + "]}";

    private static ProjectFileResult ReadShape(string shapeJson) =>
        ProjectFile.Read(Encoding.UTF8.GetBytes(LayerStart + shapeJson + LayerEnd));

    private static Document Build(params Shape[] shapes)
    {
        var document = Document.Create("L");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static RectangleShape Square(double x, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Width = 10, Height = 10, LiveOperation = operation };

    [Fact]
    public void WriteThenRead_LiveShapeWithAllOperations_KeepsEverything()
    {
        var look = new Appearance { Fill = Color.FromRgb(1, 2, 3), Stroke = null, StrokeWidth = 4, Opacity = 0.25 };
        var children = new Shape[]
        {
            Square(0),
            new EllipseShape { X = 5, Y = 5, Width = 10, Height = 10, LiveOperation = PathOperationType.Difference, Name = "cut" },
            PathShape.Create([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(5, 8)], isClosed: true) with { LiveOperation = PathOperationType.Intersection },
            Square(30, PathOperationType.Exclusion),
        };
        var live = new GroupShape { IsLive = true, Appearance = look, Name = "Gear", IsLocked = true, Children = [.. children] };

        var result = ProjectFile.Read(ProjectFile.Write(Build(live)));

        Assert.True(result.Succeeded, result.Detail);
        var loaded = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.True(loaded.IsLive);
        Assert.Equal(look, loaded.Appearance);
        Assert.Equal("Gear", loaded.Name);
        Assert.True(loaded.IsLocked);
        Assert.Equal(live.Children.Select(child => child.Id), loaded.Children.Select(child => child.Id));
        Assert.Equal(live.Children.Select(child => child.LiveOperation), loaded.Children.Select(child => child.LiveOperation));
        Assert.Equal(live.Children.Select(child => child.GetType()), loaded.Children.Select(child => child.GetType()));
        Assert.Equal("cut", loaded.Children[1].Name);
    }

    [Fact]
    public void WriteThenRead_ChildrenKeepTheirOwnAppearance()
    {
        var childLook = new Appearance { Fill = Color.FromRgb(9, 9, 9), StrokeWidth = 7 };
        var live = new GroupShape { IsLive = true, Children = [Square(0) with { Appearance = childLook }, Square(5)] };

        var loaded = (GroupShape)ProjectFile.Read(ProjectFile.Write(Build(live))).Document!.Layers[0].Shapes[0];

        Assert.Equal(childLook, loaded.Children[0].Appearance);
    }

    [Fact]
    public void WriteThenRead_ResultOfTheLiveShape_IsTheSame()
    {
        var live = new GroupShape { IsLive = true, Children = [Square(0) with { Width = 100, Height = 100 }, Square(30, PathOperationType.Difference) with { Width = 40, Height = 40, Y = 30 }] };

        var loaded = (GroupShape)ProjectFile.Read(ProjectFile.Write(Build(live))).Document!.Layers[0].Shapes[0];

        var before = LiveShapeGeometry.ToPath(live)!;
        var after = LiveShapeGeometry.ToPath(loaded)!;
        Assert.Equal(before.SubPaths.Length, after.SubPaths.Length);
        Assert.Equal(before.Width, after.Width, 6);
        Assert.False(after.Contains(50, 50));
        Assert.True(after.Contains(10, 10));
    }

    [Fact]
    public void WriteThenRead_LiveShapeInsideAGroup_Works()
    {
        var live = new GroupShape { IsLive = true, Children = [Square(0), Square(5, PathOperationType.Difference)] };
        var outer = new GroupShape { Children = [live, Square(50)] };

        var loaded = (GroupShape)ProjectFile.Read(ProjectFile.Write(Build(outer))).Document!.Layers[0].Shapes[0];

        Assert.False(loaded.IsLive);
        Assert.True(Assert.IsType<GroupShape>(loaded.Children[0]).IsLive);
    }

    [Fact]
    public void Write_UnionChildren_HaveNoOpAndNormalGroupHasNoLiveEntry()
    {
        var live = new GroupShape { IsLive = true, Children = [Square(0), Square(5, PathOperationType.Difference)] };

        var text = Encoding.UTF8.GetString(ProjectFile.Write(Build(live)));

        Assert.Equal(1, text.Split("\"op\"").Length - 1);
        Assert.Contains("\"op\": \"difference\"", text);
        Assert.Contains("\"live\": true", text);
    }

    [Fact]
    public void Write_NormalGroup_IsUnchangedAndWritesNoLiveOrOperations()
    {
        // A shape outside a live shape keeps no operation in the file, even if it has one in memory.
        var group = new GroupShape { Children = [Square(0, PathOperationType.Difference), Square(5)] };

        var text = Encoding.UTF8.GetString(ProjectFile.Write(Build(group)));

        Assert.DoesNotContain("\"live\"", text);
        Assert.DoesNotContain("\"op\"", text);
        Assert.DoesNotContain("\"fill\": \"#00ff00ff\"", text);
    }

    [Fact]
    public void Write_DocumentWithoutLiveShapes_HasNoNewEntries()
    {
        var text = Encoding.UTF8.GetString(ProjectFile.Write(Build(Square(0), new GroupShape { Children = [Square(5)] })));

        Assert.DoesNotContain("\"live\"", text);
        Assert.DoesNotContain("\"op\"", text);
    }

    [Fact]
    public void Read_OldGroupFile_LoadsAsNormalGroup()
    {
        var result = ReadShape("{\"type\":\"group\",\"id\":\"cccccccc-0000-0000-0000-000000000001\",\"children\":[" + Rect("bbbbbbbb-0000-0000-0000-000000000001") + "]}");

        Assert.True(result.Succeeded, result.Detail);
        Assert.False(Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]).IsLive);
    }

    [Fact]
    public void Read_LiveFalse_IsANormalGroup()
    {
        var result = ReadShape("{\"type\":\"group\",\"id\":\"cccccccc-0000-0000-0000-000000000001\",\"live\":false,\"children\":[" + Rect("bbbbbbbb-0000-0000-0000-000000000001") + "]}");

        Assert.True(result.Succeeded, result.Detail);
        Assert.False(Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]).IsLive);
    }

    [Fact]
    public void Read_HandWrittenLiveShape_Loads()
    {
        var result = ReadShape(Live(Rect("bbbbbbbb-0000-0000-0000-000000000001") + "," + Rect("bbbbbbbb-0000-0000-0000-000000000002", ",\"op\":\"exclusion\"")));

        Assert.True(result.Succeeded, result.Detail);
        var live = Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]);
        Assert.True(live.IsLive);
        Assert.Equal(3, live.Appearance.StrokeWidth);
        Assert.Equal(0.5, live.Appearance.Opacity);
        Assert.Equal(PathOperationType.Exclusion, live.Children[1].LiveOperation);
        Assert.Equal(PathOperationType.Union, live.Children[0].LiveOperation);
    }

    [Fact]
    public void Read_ExplicitUnionOperation_IsAccepted()
    {
        var result = ReadShape(Live(Rect("bbbbbbbb-0000-0000-0000-000000000001", ",\"op\":\"union\"")));

        Assert.True(result.Succeeded, result.Detail);
    }

    [Theory]
    [InlineData(",\"op\":\"subtract\"")]
    [InlineData(",\"op\":\"\"")]
    [InlineData(",\"op\":\"Difference\"")]
    public void Read_UnknownOperation_FailsWithInvalidValue(string extra)
    {
        var result = ReadShape(Live(Rect("bbbbbbbb-0000-0000-0000-000000000001") + "," + Rect("bbbbbbbb-0000-0000-0000-000000000002", extra)));

        Assert.Equal(ProjectFileError.InvalidValue, result.Error);
    }

    [Fact]
    public void Read_OperationOutsideALiveShape_FailsWithInvalidValue()
    {
        Assert.Equal(ProjectFileError.InvalidValue, ReadShape(Rect("bbbbbbbb-0000-0000-0000-000000000001", ",\"op\":\"difference\"")).Error);
        Assert.Equal(
            ProjectFileError.InvalidValue,
            ReadShape("{\"type\":\"group\",\"id\":\"cccccccc-0000-0000-0000-000000000001\",\"children\":[" + Rect("bbbbbbbb-0000-0000-0000-000000000001", ",\"op\":\"difference\"") + "]}").Error);
    }

    [Fact]
    public void Read_LiveEntryOnAShapeThatIsNotAGroup_FailsWithInvalidValue()
    {
        Assert.Equal(ProjectFileError.InvalidValue, ReadShape(Rect("bbbbbbbb-0000-0000-0000-000000000001", ",\"live\":true")).Error);
    }

    [Fact]
    public void Read_LiveShapeWithoutAppearance_FailsWithNotProjectFile()
    {
        var json = "{\"type\":\"group\",\"id\":\"cccccccc-0000-0000-0000-000000000001\",\"live\":true,\"children\":[" + Rect("bbbbbbbb-0000-0000-0000-000000000001") + "]}";

        Assert.Equal(ProjectFileError.NotProjectFile, ReadShape(json).Error);
    }

    [Fact]
    public void Read_LiveShapeWithBadColor_FailsWithInvalidValue()
    {
        var json = Live(Rect("bbbbbbbb-0000-0000-0000-000000000001")).Replace("#00ff00ff", "green");

        Assert.Equal(ProjectFileError.InvalidValue, ReadShape(json).Error);
    }

    [Fact]
    public void Read_LiveShapeWithNoChildren_FailsWithInvalidValue()
    {
        Assert.Equal(ProjectFileError.InvalidValue, ReadShape(Live(string.Empty)).Error);
    }

    [Fact]
    public void Read_LiveShapeWithForbiddenChildren_FailsWithInvalidValue()
    {
        var group = "{\"type\":\"group\",\"id\":\"dddddddd-0000-0000-0000-000000000001\",\"children\":[" + Rect("bbbbbbbb-0000-0000-0000-000000000002") + "]}";
        var text = "{\"type\":\"text\",\"id\":\"eeeeeeee-0000-0000-0000-000000000001\",\"x\":0,\"y\":0,\"width\":10,\"height\":10,\"fill\":\"#000000ff\",\"stroke\":null,\"strokeWidth\":0,\"opacity\":1,\"text\":\"A\"}";
        var open = "{\"type\":\"path\",\"id\":\"ffffffff-0000-0000-0000-000000000001\",\"x\":0,\"y\":0,\"width\":10,\"height\":10,\"fill\":\"#000000ff\",\"stroke\":null,\"strokeWidth\":0,\"opacity\":1,\"nodes\":[{\"x\":0,\"y\":0},{\"x\":1,\"y\":1}]}";
        var nested = Live(Rect("bbbbbbbb-0000-0000-0000-000000000003")).Replace("cccccccc-0000-0000-0000-000000000001", "cccccccc-0000-0000-0000-000000000009");

        foreach (var forbidden in new[] { group, text, open, nested })
        {
            var result = ReadShape(Live(Rect("bbbbbbbb-0000-0000-0000-000000000001") + "," + forbidden));

            Assert.Equal(ProjectFileError.InvalidValue, result.Error);
        }
    }

    [Fact]
    public void Read_LiveShapeWithTooManyChildren_FailsWithInvalidValue()
    {
        var children = string.Join(",", Enumerable.Range(0, GroupShape.MaxLiveChildren + 1).Select(i => Rect(new Guid(i + 1, 0, 0, new byte[8]).ToString())));

        Assert.Equal(ProjectFileError.InvalidValue, ReadShape(Live(children)).Error);
    }

    [Fact]
    public void Read_LiveShapeWithMaxChildren_Loads()
    {
        var children = string.Join(",", Enumerable.Range(0, GroupShape.MaxLiveChildren).Select(i => Rect(new Guid(i + 1, 0, 0, new byte[8]).ToString())));

        Assert.True(ReadShape(Live(children)).Succeeded);
    }

    [Fact]
    public void Read_LiveShapeWithTooManyNodesInItsChildren_FailsWithInvalidValue()
    {
        // Two closed paths with 60,000 nodes each are over the 100,000 nodes a live shape may have.
        string BigPath(string id)
        {
            var nodes = string.Join(",", Enumerable.Range(0, 60_000).Select(i => "{\"x\":" + (i % 100) + ",\"y\":" + (i / 600) + "}"));
            return "{\"type\":\"path\",\"id\":\"" + id + "\",\"x\":0,\"y\":0,\"width\":10,\"height\":10,\"fill\":\"#000000ff\",\"stroke\":null,\"strokeWidth\":0,\"opacity\":1,\"closed\":true,\"nodes\":[" + nodes + "]}";
        }

        var result = ReadShape(Live(BigPath("bbbbbbbb-0000-0000-0000-000000000001") + "," + BigPath("bbbbbbbb-0000-0000-0000-000000000002")));

        Assert.Equal(ProjectFileError.InvalidValue, result.Error);
        Assert.Contains("nodes", result.Detail);
    }

    [Fact]
    public void Read_DuplicateIdBetweenLiveShapeAndChild_FailsWithInvalidValue()
    {
        var json = Live(Rect("cccccccc-0000-0000-0000-000000000001"));

        Assert.Equal(ProjectFileError.InvalidValue, ReadShape(json).Error);
    }
}
