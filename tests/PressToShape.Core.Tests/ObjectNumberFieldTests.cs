using System;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class ObjectNumberFieldTests
{
    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer 1");
        return document.UpdateLayer(document.Layers[0].Id, layer => layer with { Shapes = [shape] });
    }

    [Fact]
    public void Number_Negative_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new RectangleShape { Number = -1 });

    [Fact]
    public void ProjectFile_NumberedShape_KeepsItsNumber()
    {
        var document = With(new GroupShape { Number = 2, Children = [new EllipseShape { Number = 7, Width = 1, Height = 1 }, new RectangleShape { Width = 1, Height = 1 }] });

        var read = ProjectFile.Read(ProjectFile.Write(document)).Document!;

        var group = Assert.IsType<GroupShape>(read.Layers[0].Shapes[0]);
        Assert.Equal(2, group.Number);
        Assert.Equal(7, group.Children[0].Number);
        Assert.Equal(0, group.Children[1].Number);
    }

    [Fact]
    public void ProjectFile_NegativeNumber_IsInvalid()
    {
        var json = ProjectFileContent.Json(ProjectFile.Write(With(new RectangleShape { Number = 3, Width = 1, Height = 1 })));

        var result = ProjectFile.Read(ProjectFileContent.Pack(json.Replace("\"number\": 3", "\"number\": -3")));

        Assert.Equal(ProjectFileError.InvalidValue, result.Error);
    }

    [Fact]
    public void Reidentify_Group_CopiesHaveNoNumbers()
    {
        var group = new GroupShape { Number = 2, Children = [new EllipseShape { Number = 7 }, new EllipseShape { Number = 8 }] };

        var copy = Assert.IsType<GroupShape>(ShapeTree.Reidentify(group, Guid.NewGuid));

        Assert.Equal(0, copy.Number);
        Assert.All(copy.Children, child => Assert.Equal(0, child.Number));
    }

    [Theory]
    [InlineData(false, ObjectType.Group)]
    [InlineData(true, ObjectType.LiveShape)]
    public void ObjectTypes_Group_TellsLiveFromPlain(bool live, ObjectType expected) =>
        Assert.Equal(expected, ObjectTypes.Of(new GroupShape { IsLive = live, Children = [new EllipseShape(), new EllipseShape()] }));
}
