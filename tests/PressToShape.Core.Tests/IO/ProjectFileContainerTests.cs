using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.Core.Tests.IO;

public class ProjectFileContainerTests
{
    private static string Json(int version) =>
        "{\"format\":\"PressToShape\",\"version\":" + version + ",\"artboard\":{\"width\":10,\"height\":10},\"layers\":[" +
        "{\"id\":\"6f9619ff-8b86-d011-b42d-00cf4fc964ff\",\"name\":\"L\",\"visible\":true,\"locked\":false,\"shapes\":[]}]}";

    private static ProjectFileResult Plain(int version) => ProjectFile.Read(Encoding.UTF8.GetBytes(Json(version)));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Read_PlainFileOfAnOlderVersion_Opens(int version) => Assert.True(Plain(version).Succeeded);

    [Theory]
    [InlineData(3, ProjectFileError.UnsupportedFormat)]
    [InlineData(4, ProjectFileError.NotProjectFile)]
    [InlineData(5, ProjectFileError.NotProjectFile)]
    [InlineData(6, ProjectFileError.NewerVersion)]
    public void Read_PlainFileOfALaterVersion_Fails(int version, ProjectFileError expected) => Assert.Equal(expected, Plain(version).Error);

    [Theory]
    [InlineData(2, ProjectFileError.NotProjectFile)]
    [InlineData(3, ProjectFileError.NotProjectFile)]
    [InlineData(6, ProjectFileError.NewerVersion)]
    public void Read_ContainerOfAnotherVersion_Fails(int version, ProjectFileError expected) =>
        Assert.Equal(expected, ProjectFile.Read(ProjectFileContent.Pack(Json(version))).Error);

    [Fact]
    public void Read_Container_Opens() => Assert.True(ProjectFile.Read(ProjectFileContent.Pack(Json(4))).Succeeded);

    [Fact]
    public void Read_BrokenOrForeignArchive_IsNotAProjectFile()
    {
        var whole = ProjectFile.Write(Document.Create("L"));

        Assert.Equal(ProjectFileError.NotProjectFile, ProjectFile.Read(whole.AsMemory(0, whole.Length / 2)).Error);
        Assert.Equal(ProjectFileError.NotProjectFile, ProjectFile.Read("PK and nothing else"u8.ToArray()).Error);
        Assert.Equal(ProjectFileError.NotProjectFile, ProjectFile.Read(ProjectFileContent.Pack(("other.txt", [1]))).Error);
    }

    [Theory]
    [InlineData("../drawing.json")]
    [InlineData("folder/drawing.json")]
    [InlineData("DRAWING.JSON")]
    public void Read_OnlyTheExactNameCounts(string name) =>
        Assert.Equal(ProjectFileError.NotProjectFile, ProjectFile.Read(ProjectFileContent.Pack((name, Encoding.UTF8.GetBytes(Json(4))))).Error);

    [Fact]
    public void Read_ContentThatExpandsBeyondTheLimit_IsTooLarge()
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            using var target = archive.CreateEntry("drawing.json", CompressionLevel.Fastest).Open();
            var block = new byte[1024 * 1024];
            Array.Fill(block, (byte)' ');
            for (var written = 0L; written <= ProjectFile.MaxUnpackedBytes; written += block.Length)
            {
                target.Write(block);
            }
        }

        Assert.Equal(ProjectFileError.TooLarge, ProjectFile.Read(stream.ToArray()).Error);
    }

    [Fact]
    public void Read_TooManyEntries_IsTooLarge()
    {
        var entries = Enumerable.Range(0, 10_001).Select(i => ($"{i}", Array.Empty<byte>())).ToArray();

        Assert.Equal(ProjectFileError.TooLarge, ProjectFile.Read(ProjectFileContent.Pack(entries)).Error);
    }

    [Fact]
    public void Write_EqualDrawings_GiveEqualBytes()
    {
        var document = Document.Create("L");

        var first = ProjectFile.Write(document);
        var second = ProjectFile.Write(document);

        Assert.Equal(first, second);
        Assert.True(ProjectFile.Fits(document));
    }
}
