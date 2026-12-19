using System;
using System.Text;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class RecoveryFileTests
{
    private static readonly DateTimeOffset Time = new(2026, 12, 19, 15, 0, 0, TimeSpan.Zero);

    private static Document Document_ => Document.Create("Layer").WithArtboardSize(123, 45);

    [Fact]
    public void Read_WrittenCopy_GivesHeaderAndDocument()
    {
        var header = new RecoveryHeader(Time, "/a/logo.p2s", "logo.p2s", "AB");

        var content = RecoveryFile.Read(RecoveryFile.Write(Document_, header));

        Assert.Equal(header, content.Header);
        Assert.Equal(123, content.Document!.ArtboardWidth);
    }

    [Fact]
    public void Write_PickedFileReference_LeavesThePathOut()
    {
        var bytes = RecoveryFile.Write(Document_, new RecoveryHeader(Time, "storage:1/logo.p2s", "logo.p2s"));

        var header = RecoveryFile.Read(bytes).Header!;

        Assert.Null(header.Path);
        Assert.Equal("logo.p2s", header.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("no newline")]
    [InlineData("not json\n{}")]
    [InlineData("null\n{}")]
    [InlineData("{\"format\":\"Other\",\"version\":1}\n{}")]
    public void Read_DamagedHeader_IsUnreadableWithoutHeader(string text)
    {
        var content = RecoveryFile.Read(Encoding.UTF8.GetBytes(text));

        Assert.Null(content.Header);
        Assert.Null(content.Document);
    }

    [Theory]
    [InlineData(1, "{ damaged")]
    [InlineData(2, "{}")]
    public void Read_DamagedProjectOrNewerVersion_KeepsTheHeader(int version, string project)
    {
        var text = $"{{\"format\":\"PressToShape.Recovery\",\"version\":{version},\"writtenAt\":\"2026-12-19T15:00:00+00:00\"}}\n{project}";

        var content = RecoveryFile.Read(Encoding.UTF8.GetBytes(text));

        Assert.Equal(Time, content.Header!.WrittenAt);
        Assert.Null(content.Document);
    }
}
