using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Images;

public class ProjectFileImageTests
{
    private static readonly PictureData Picture = PictureData.TryCreate(TestPictures.Png(400, 200))!;

    private static ImageShape Image(PictureData? picture = null) => new() { Picture = picture ?? Picture, X = 10, Y = 20, Width = 200, Height = 100 };

    private static Document Drawing(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static string Text(Document document) => Encoding.UTF8.GetString(ProjectFile.Write(document));

    private static ProjectFileResult Read(string text) => ProjectFile.Read(Encoding.UTF8.GetBytes(text));

    private static int Count(string text, string part) => text.Split(part).Length - 1;

    [Fact]
    public void WriteThenRead_Image_KeepsEverything()
    {
        var image = Image() with
        {
            Crop = new ImageCrop(0.1, 0.2, 0.8, 0.9),
            IsFlipped = true,
            Rotation = 30,
            Name = "Sketch",
            Appearance = Appearance.Default with { Opacity = 0.4 },
        };

        var read = Assert.IsType<ImageShape>(Read(Text(Drawing(image))).Document!.Layers[0].Shapes[0]);

        Assert.Equal(image.Picture, read.Picture);
        Assert.Equal(image.Picture.Bytes.ToArray(), read.Picture.Bytes.ToArray());
        Assert.Equal(image.Crop, read.Crop);
        Assert.True(read.IsFlipped);
        Assert.Equal((image.X, image.Width, image.Rotation, image.Name), (read.X, read.Width, read.Rotation, read.Name));
        Assert.Equal(0.4, read.Appearance.Opacity);
        Assert.Null(read.Appearance.Fill);
    }

    [Fact]
    public void Write_SamePictureTwiceAlsoInAGroup_StoresItOnce()
    {
        var group = new GroupShape { Children = [Image(PictureData.TryCreate(TestPictures.Png(400, 200))!), new RectangleShape()] };

        var text = Text(Drawing(Image(), group));

        Assert.Equal(1, Count(text, "\"data\""));
        var read = Read(text).Document!;
        var first = (ImageShape)read.Layers[0].Shapes[0];
        var second = (ImageShape)((GroupShape)read.Layers[0].Shapes[1]).Children[0];
        Assert.Same(first.Picture, second.Picture);
    }

    [Fact]
    public void Write_RemovedImage_LeavesItsPictureOut()
    {
        var image = Image();
        var document = Drawing(image).RemoveShapes(new HashSet<Guid> { image.Id });

        Assert.DoesNotContain("\"images\"", Text(document), StringComparison.Ordinal);
    }

    [Fact]
    public void Write_VersionFollowsFromTheImages()
    {
        Assert.Contains("\"version\": 2", Text(Drawing(new RectangleShape())), StringComparison.Ordinal);
        Assert.Contains("\"version\": 3", Text(Drawing(Image())), StringComparison.Ordinal);
        Assert.Equal(ProjectFileError.NewerVersion, Read(Text(Drawing(Image())).Replace("\"version\": 3", "\"version\": 4")).Error);
    }

    [Fact]
    public void Read_DamagedImageData_GivesAnError()
    {
        var text = Text(Drawing(Image()));

        foreach (var damaged in new[]
        {
            text.Replace($"\"image\": \"{Picture.Hash}\"", "\"image\": \"other\""),
            text.Replace(Picture.Base64, "not base64!"),
            text.Replace(Picture.Base64, Convert.ToBase64String([1, 2, 3])),
            text.Replace(Picture.Base64, Convert.ToBase64String(TestPictures.Png(PictureData.MaxSide + 1, 10))),
            text.Replace(Picture.Base64, Convert.ToBase64String(TestPictures.Png(40, 20))),
        })
        {
            Assert.NotEqual(text, damaged);
            Assert.Equal(ProjectFileError.InvalidValue, Read(damaged).Error);
        }
    }

    [Fact]
    public void Read_BadCrop_GivesAnError()
    {
        var text = Text(Drawing(Image() with { Crop = new ImageCrop(0.25, 0, 0.75, 1) }));

        Assert.Equal(ProjectFileError.InvalidValue, Read(text.Replace("0.75", "0.25")).Error);
        Assert.Equal(ProjectFileError.InvalidValue, Read(text.Replace("0.75", "1.5")).Error);
    }
}
