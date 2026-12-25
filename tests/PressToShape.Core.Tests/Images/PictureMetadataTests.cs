using System;
using System.Linq;
using System.Text;
using PressToShape.Core.Images;
using Xunit;
using static PressToShape.Core.Tests.Images.TestPictures;

namespace PressToShape.Core.Tests.Images;

public class PictureMetadataTests
{
    private const string Secret = "secret-place";

    private static readonly byte[] SecretBytes = Encoding.ASCII.GetBytes(Secret);

    private static bool Holds(byte[] file, string text) => Encoding.Latin1.GetString(file).Contains(text, StringComparison.Ordinal);

    public static TheoryData<byte[], PictureFormat> Plain => new()
    {
        { Png(40, 30), PictureFormat.Png },
        { Jpeg(40, 30), PictureFormat.Jpeg },
        { Webp(Lossless(40, 30)), PictureFormat.Webp },
    };

    [Theory]
    [MemberData(nameof(Plain))]
    public void Read_PlainFile_GivesFormatAndSize(byte[] file, PictureFormat format)
    {
        Assert.Equal(new PictureHeader(format, 40, 30, 1), PictureMetadata.Read(file));
    }

    [Theory]
    [MemberData(nameof(Plain))]
    public void Strip_PlainFile_KeepsEveryByte(byte[] file, PictureFormat format)
    {
        _ = format;

        Assert.Equal(file, PictureMetadata.Strip(file));
    }

    [Fact]
    public void Strip_PngWithTextAndExif_LeavesThemOut()
    {
        var file = Png(40, 30, Chunk("tEXt", SecretBytes), Chunk("eXIf", Exif(6)), Chunk("sRGB", [0]));

        Assert.Equal(6, PictureMetadata.Read(file)!.Value.Orientation);
        Assert.Equal(Png(40, 30, Chunk("sRGB", [0])), PictureMetadata.Strip([.. file, .. SecretBytes]));
    }

    [Fact]
    public void Strip_JpegWithDescriptionsAndTrailingData_KeepsOnlyThePicture()
    {
        var profile = Segment(0xE2, "ICC_PROFILE\0", [1, 2]);
        var file = Jpeg(
            40,
            30,
            Segment(0xE1, "Exif\0\0", [.. Exif(8), .. SecretBytes]),
            Segment(0xE1, "http://ns.adobe.com/xap/1.0/\0", SecretBytes),
            Segment(0xED, "Photoshop 3.0\0", SecretBytes),
            Segment(0xE2, "MPF\0", SecretBytes),
            Segment(0xFE, SecretBytes),
            profile);

        Assert.Equal(new PictureHeader(PictureFormat.Jpeg, 40, 30, 8), PictureMetadata.Read(file));
        Assert.Equal(Jpeg(40, 30, profile), PictureMetadata.Strip([.. file, .. SecretBytes]));
    }

    [Fact]
    public void Strip_WebpWithExifAndXmp_LeavesThemOutAndClearsTheirFlags()
    {
        byte[] extended = [0x2C, 0, 0, 0, 39, 0, 0, 29, 0, 0];
        var file = Webp(WebpChunk("VP8X", extended), Lossless(40, 30), WebpChunk("EXIF", [.. Exif(3), .. SecretBytes]), WebpChunk("XMP ", SecretBytes));

        Assert.Equal(new PictureHeader(PictureFormat.Webp, 40, 30, 3), PictureMetadata.Read(file));
        var stripped = PictureMetadata.Strip(file)!;

        extended[0] = 0x20;
        Assert.Equal(Webp(WebpChunk("VP8X", extended), Lossless(40, 30)), stripped);
        Assert.False(Holds(stripped, Secret));
    }

    [Theory]
    [MemberData(nameof(Plain))]
    public void Read_CutOrChangedFile_NeverThrows(byte[] file, PictureFormat format)
    {
        _ = format;
        for (var length = 0; length < file.Length; length++)
        {
            PictureMetadata.Strip(file.AsSpan(0, length));
        }

        for (var at = 0; at < file.Length; at++)
        {
            foreach (var value in new byte[] { 0x00, 0x7F, 0xFF })
            {
                var changed = file.ToArray();
                changed[at] = value;
                PictureMetadata.Strip(changed);
            }
        }
    }

    [Fact]
    public void Read_OtherContent_GivesNull()
    {
        Assert.Null(PictureMetadata.Read("GIF89a and more"u8));
        Assert.Null(PictureMetadata.Read([]));
        Assert.Null(PictureMetadata.Read(Png(0, 30)));
    }

    [Fact]
    public void TryCreate_SameBytes_AreEqual()
    {
        var first = PictureData.TryCreate(Png(40, 30))!;
        var second = PictureData.TryCreate(Png(40, 30))!;

        Assert.Equal(first, second);
        Assert.Equal(64, first.Hash.Length);
        Assert.Equal((40, 30), (first.Width, first.Height));
    }

    [Fact]
    public void TryCreate_LargerThanTheLimitOrUnreadable_GivesNull()
    {
        Assert.Null(PictureData.TryCreate(Png(PictureData.MaxSide + 1, 30)));
        Assert.Null(PictureData.TryCreate([1, 2, 3]));
    }
}
