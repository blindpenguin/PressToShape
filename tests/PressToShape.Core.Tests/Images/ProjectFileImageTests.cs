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

    private static string Text(Document document) => ProjectFileContent.Json(ProjectFile.Write(document));

    private static string PictureEntry => $"pictures/{Picture.Hash}.png";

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

        var read = Assert.IsType<ImageShape>(ProjectFile.Read(ProjectFile.Write(Drawing(image))).Document!.Layers[0].Shapes[0]);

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

        var file = ProjectFile.Write(Drawing(Image(), group));

        Assert.Equal(["drawing.json", PictureEntry], ProjectFileContent.Entries(file).Select(entry => entry.Name));
        var read = ProjectFile.Read(file).Document!;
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
    public void Write_Picture_IsAFileOfItsOwnWithExactlyItsBytes()
    {
        var entry = ProjectFileContent.Entries(ProjectFile.Write(Drawing(Image()))).Single(found => found.Name == PictureEntry);

        Assert.Equal(Picture.Bytes.ToArray(), entry.Content);
        Assert.DoesNotContain(Picture.Base64, Text(Drawing(Image())), StringComparison.Ordinal);
    }

    private static byte[] Damaged(params (string Name, byte[] Content)[] pictures)
    {
        var drawing = Encoding.UTF8.GetBytes(Text(Drawing(Image() with { Crop = new ImageCrop(0.25, 0, 0.75, 1) })));
        return ProjectFileContent.Pack([("drawing.json", drawing), .. pictures]);
    }

    [Fact]
    public void Read_LostOrDamagedPicture_OpensWithAMissingPicture()
    {
        foreach (var file in new[]
        {
            Damaged(),
            Damaged((PictureEntry, [1, 2, 3])),
            Damaged((PictureEntry, TestPictures.Png(PictureData.MaxSide + 1, 10))),
            Damaged((PictureEntry, TestPictures.Png(40, 20))),
        })
        {
            var image = Assert.IsType<ImageShape>(ProjectFile.Read(file).Document!.Layers[0].Shapes[0]);

            Assert.True(image.Picture.IsMissing);
            Assert.Equal(Picture.Hash, image.Picture.Hash);
            Assert.Equal((10, 200, new ImageCrop(0.25, 0, 0.75, 1)), (image.X, image.Width, image.Crop));
        }
    }

    [Fact]
    public void Write_MissingPicture_KeepsTheImageWithoutData()
    {
        var read = ProjectFile.Read(Damaged()).Document!;

        var saved = ProjectFile.Write(read);

        Assert.Equal(["drawing.json"], ProjectFileContent.Entries(saved).Select(entry => entry.Name));
        Assert.True(Assert.IsType<ImageShape>(ProjectFile.Read(saved).Document!.Layers[0].Shapes[0]).Picture.IsMissing);
    }

    [Fact]
    public void Write_MissingAndWholeImageOfOnePicture_KeepsTheData()
    {
        var lost = (ImageShape)ProjectFile.Read(Damaged()).Document!.Layers[0].Shapes[0];

        var saved = ProjectFile.Write(Drawing(lost, Image()));

        Assert.Equal(Picture.Bytes.ToArray(), ProjectFileContent.Entries(saved).Single(entry => entry.Name == PictureEntry).Content);
    }

    [Fact]
    public void SvgExport_MissingPicture_DrawsNothingForIt()
    {
        var read = ProjectFile.Read(Damaged()).Document!;

        var svg = Encoding.UTF8.GetString(SvgExport.ToUtf8(read, new FakeTextMeasurer()));

        Assert.DoesNotContain("<image", svg, StringComparison.Ordinal);
    }

    [Fact]
    public void Read_ImageWithoutAListedPicture_GivesAnError()
    {
        var other = Text(Drawing(Image())).Replace($"\"image\": \"{Picture.Hash}\"", "\"image\": \"other\"", StringComparison.Ordinal);

        Assert.Equal(ProjectFileError.InvalidValue, ProjectFile.Read(ProjectFileContent.Pack(other)).Error);
    }

    [Fact]
    public void Read_BadCrop_GivesAnError()
    {
        var text = Text(Drawing(Image() with { Crop = new ImageCrop(0.25, 0, 0.75, 1) }));
        ProjectFileResult Read(string json) => ProjectFile.Read(ProjectFileContent.Pack(
            ("drawing.json", Encoding.UTF8.GetBytes(json)), (PictureEntry, Picture.Bytes.ToArray())));

        Assert.Equal(ProjectFileError.InvalidValue, Read(text.Replace("0.75", "0.25")).Error);
        Assert.Equal(ProjectFileError.InvalidValue, Read(text.Replace("0.75", "1.5")).Error);
    }
}
