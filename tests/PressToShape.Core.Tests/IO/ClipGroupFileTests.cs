using System;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class ClipGroupFileTests
{
    private static RectangleShape Box(double x) => new() { X = x, Width = 10, Height = 10 };

    private static byte[] Written()
    {
        var document = Document.Create("Layer");
        var group = new GroupShape { Children = [Box(0), Box(5)], Mask = new MaskSettings { Type = MaskType.Base } };
        return ProjectFile.Write(document with { Layers = [document.Layers[0] with { Shapes = [group] }] });
    }

    [Fact]
    public void Write_ClipGroup_ReadsBack()
    {
        var group = Assert.IsType<GroupShape>(ProjectFile.Read(Written()).Document!.Layers[0].Shapes[0]);

        Assert.Equal(MaskType.Base, group.Mask!.Type);
        Assert.Equal(0, group.MaskChild.X);
    }

    [Theory]
    [InlineData("\"invert\": false", "\"invert\": true")]
    [InlineData("\"linked\": true", "\"linked\": false")]
    public void Read_InvertedOrUnlinked_Fails(string find, string replacement)
    {
        var json = ProjectFileContent.Json(Written());
        Assert.Contains(find, json, StringComparison.Ordinal);

        Assert.False(ProjectFile.Read(ProjectFileContent.Pack(json.Replace(find, replacement, StringComparison.Ordinal))).Succeeded);
    }
}
