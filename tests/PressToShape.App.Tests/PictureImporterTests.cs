using System;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.Core.Images;
using SkiaSharp;
using Xunit;

namespace PressToShape.App.Tests;

public class PictureImporterTests
{
    private static readonly PictureImporter Importer = new();

    // A white picture with a red block in the top left corner.
    private static byte[] Picture(SKEncodedImageFormat format, int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            using var paint = new SKPaint { Color = SKColors.Red };
            canvas.DrawRect(0, 0, width / 4f, height / 4f, paint);
        }

        using var data = bitmap.Encode(format, 100);
        return data.ToArray();
    }

    // The JPEG with an EXIF block that holds this orientation and a text.
    private static byte[] Oriented(byte[] jpeg, int orientation)
    {
        byte[] exif = [.. "Exif\0\0"u8, (byte)'I', (byte)'I', 42, 0, 8, 0, 0, 0, 1, 0, 0x12, 0x01, 3, 0, 1, 0, 0, 0, (byte)orientation, 0, 0, 0, 0, 0, 0, 0, .. "secret-place"u8];
        return [0xFF, 0xD8, 0xFF, 0xE1, 0, (byte)(exif.Length + 2), .. exif, .. jpeg[2..]];
    }

    private static bool IsRed(SKBitmap bitmap, int x, int y) => bitmap.GetPixel(x, y) is { Red: > 200, Green: < 80, Blue: < 80 };

    [Theory]
    [InlineData(SKEncodedImageFormat.Png, PictureFormat.Png)]
    [InlineData(SKEncodedImageFormat.Jpeg, PictureFormat.Jpeg)]
    [InlineData(SKEncodedImageFormat.Webp, PictureFormat.Webp)]
    public async Task ImportAsync_SmallUprightPicture_KeepsItsBytes(SKEncodedImageFormat encoded, PictureFormat format)
    {
        var file = Picture(encoded, 80, 40);

        var picture = (await Importer.ImportAsync(file)).Picture!;

        Assert.Equal(format, picture.Format);
        Assert.Equal((80, 40), (picture.Width, picture.Height));
        Assert.Equal(PictureMetadata.Strip(file), picture.Bytes.ToArray());
    }

    // Where the red block of the top left corner is after turning: left or right, top or bottom.
    [Theory]
    [InlineData(2, 80, 40, true, false)]
    [InlineData(3, 80, 40, true, true)]
    [InlineData(4, 80, 40, false, true)]
    [InlineData(5, 40, 80, false, false)]
    [InlineData(6, 40, 80, true, false)]
    [InlineData(7, 40, 80, true, true)]
    [InlineData(8, 40, 80, false, true)]
    public async Task ImportAsync_TurnedPhoto_IsStoredUprightWithoutItsData(int orientation, int width, int height, bool right, bool bottom)
    {
        var picture = (await Importer.ImportAsync(Oriented(Picture(SKEncodedImageFormat.Jpeg, 80, 40), orientation))).Picture!;

        Assert.Equal((width, height), (picture.Width, picture.Height));
        Assert.Equal(1, PictureMetadata.Read(picture.Bytes.AsSpan())!.Value.Orientation);
        Assert.DoesNotContain("secret-place", System.Text.Encoding.Latin1.GetString(picture.Bytes.ToArray()), StringComparison.Ordinal);
        using var bitmap = SKBitmap.Decode(picture.Bytes.ToArray());
        Assert.True(IsRed(bitmap, right ? width - 4 : 3, bottom ? height - 4 : 3));
    }

    [Theory]
    [InlineData(SKEncodedImageFormat.Png, 5000, 100, 4096, 82)]
    [InlineData(SKEncodedImageFormat.Jpeg, 100, 9000, 46, 4096)]
    public async Task ImportAsync_LargePicture_IsScaledDown(SKEncodedImageFormat format, int width, int height, int storedWidth, int storedHeight)
    {
        var picture = (await Importer.ImportAsync(Picture(format, width, height))).Picture!;

        Assert.Equal((storedWidth, storedHeight), (picture.Width, picture.Height));
    }

    [Fact]
    public async Task ImportAsync_OtherOrDamagedContent_GivesTheReason()
    {
        var png = Picture(SKEncodedImageFormat.Png, 80, 40);

        Assert.Equal(PictureImportError.Unsupported, (await Importer.ImportAsync("GIF89a"u8.ToArray())).Error);

        // The structure is whole, the compressed pixels are not.
        var broken = png.ToArray();
        broken.AsSpan(broken.AsSpan().IndexOf("IDAT"u8) + 4, 16).Fill(0xFF);
        Assert.Equal(PictureImportError.Damaged, (await Importer.ImportAsync(broken)).Error);
        Assert.Equal(PictureImportError.Unsupported, (await Importer.ImportAsync(png[..(png.Length / 2)])).Error);
        Assert.Equal(PictureImportError.TooLarge, (await Importer.ImportAsync(new byte[PictureImporter.MaxFileBytes + 1])).Error);

        var huge = png.ToArray();
        huge[18] = 0x7F;
        Assert.Equal(PictureImportError.TooLarge, (await Importer.ImportAsync(huge)).Error);
    }
}
