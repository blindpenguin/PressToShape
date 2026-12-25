# PressToShape.Core.Images

Project: PressToShape.Core

## PictureData (class)

`public sealed class PictureData : IEquatable<PictureData>`

Source: `src/PressToShape.Core/Images/PictureData.cs:11-83`

An encoded picture as a drawing holds it. Immutable and shared by reference, so copies of an image and undo steps cost nothing. Two instances with the same bytes are equal. Only the header is checked here: decoding is the app's work, and it can still fail.

**Members**

- `public int MaxSide` - The largest width or height of a stored picture in pixels.
- `public bool IsMissing { get; }` - Whether the data is lost: the file it came from had none, or damaged data. The image keeps its place and shows a placeholder.
- `public string Hash { get; }` - _(no documentation)_
- `public PictureFormat Format { get; }` - _(no documentation)_
- `public int Width { get; }` - Width in pixels, 1 to PressToShape.Core.Images.PictureData.MaxSide.
- `public int Height { get; }` - Height in pixels, 1 to PressToShape.Core.Images.PictureData.MaxSide.
- `public ImmutableArray<byte> Bytes { get; }` - The picture file.
- `public string Base64 { get; }` - PressToShape.Core.Images.PictureData.Bytes in base64, encoded once, because every save of a drawing needs it.
- `public PictureData? TryCreate(ReadOnlySpan<byte> bytes)` - The picture with a copy of these bytes, or null if they do not start like a picture of a known format or the picture is larger than PressToShape.Core.Images.PictureData.MaxSide. The bytes are kept as they are, see PressToShape.Core.Images.PictureMetadata.Strip.
- `public PictureData Missing(string hash)` - The picture of an image whose data is lost. It has no bytes and no real size.
- `public bool Equals(PictureData? other)` - _(no documentation)_
- `public bool Equals(object? obj)` - _(no documentation)_
- `public int GetHashCode()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Images.PictureHeader`
- Injected into `PressToShape.App.Services.PictureImportResult`
- Injected into `PressToShape.App.Workspace.ScreenImage`

## PictureFormat (enum)

`public enum PictureFormat`

Source: `src/PressToShape.Core/Images/PictureFormat.cs:4-9`

The picture file formats a drawing can hold.

**Members**

- `public Png` - _(no documentation)_
- `public Jpeg` - _(no documentation)_
- `public Webp` - _(no documentation)_

## PictureHeader (record)

`public readonly record PictureHeader : IEquatable<PictureHeader>`

Source: `src/PressToShape.Core/Images/PictureHeader.cs:8-8`

What the start of a picture file says about the picture.

**Members**

- `public PictureHeader(PictureFormat Format, int Width, int Height, int Orientation)` - What the start of a picture file says about the picture.
- `public PictureFormat Format { get; init; }` - The file format, by content.
- `public int Height { get; init; }` - Height of the stored pixels, at least 1. The orientation is not applied.
- `public int Orientation { get; init; }` - The EXIF orientation, 1 to 8. 1 means the stored pixels are upright.
- `public int Width { get; init; }` - Width of the stored pixels, at least 1. The orientation is not applied.

**Relationships**

- Injected into `PressToShape.Core.Images.PictureData`

## PictureMetadata (class)

`public partial static class PictureMetadata`

Source: `src/PressToShape.Core/Images/PictureMetadata.Jpeg.cs:7-134`

Reads the header of PNG, JPEG and WebP files and removes what describes the picture without being part of it, such as the location and the camera. Nothing is decoded or compressed again. The content is untrusted: no length in it is believed before it is checked.

Removing works with a list of what stays: the parts a decoder needs for the pixels and the color profile. Everything else is left out, and so is anything after the end of the picture, where phones put further pictures and videos.

**Members**

- `public PictureHeader? Read(ReadOnlySpan<byte> bytes)` - The header, or null if the content is not a whole enough PNG, JPEG or WebP file.
- `public byte[]? Strip(ReadOnlySpan<byte> bytes)` - The same picture file without descriptive data, or null if PressToShape.Core.Images.PictureMetadata.Read would give null.
