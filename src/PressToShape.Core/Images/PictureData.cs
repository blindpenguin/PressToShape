using System;
using System.Collections.Immutable;
using System.Security.Cryptography;

namespace PressToShape.Core.Images;

/// <summary>
/// An encoded picture as a drawing holds it. Immutable and shared by reference, so copies of an image and undo steps cost nothing.
/// Two instances with the same bytes are equal. Only the header is checked here: decoding is the app's work, and it can still fail.
/// </summary>
public sealed class PictureData : IEquatable<PictureData>
{
    /// <summary>The largest width or height of a stored picture in pixels.</summary>
    public const int MaxSide = 4096;

    private string? _base64;

    private PictureData(PictureHeader header, ImmutableArray<byte> bytes)
    {
        Format = header.Format;
        Width = header.Width;
        Height = header.Height;
        Bytes = bytes;
        Hash = Convert.ToHexStringLower(SHA256.HashData(bytes.AsSpan()));
    }

    /// <summary>The SHA-256 of <see cref="Bytes"/> in lower case hex.</summary>
    // A picture that a file named but did not hold.
    private PictureData(string hash)
    {
        Format = PictureFormat.Png;
        Width = 1;
        Height = 1;
        Bytes = [];
        Hash = hash;
        IsMissing = true;
    }

    /// <summary>
    /// Whether the data is lost: the file it came from had none, or damaged data. The image keeps its place and shows a placeholder.
    /// </summary>
    public bool IsMissing { get; }

    public string Hash { get; }

    public PictureFormat Format { get; }

    /// <summary>Width in pixels, 1 to <see cref="MaxSide"/>.</summary>
    public int Width { get; }

    /// <summary>Height in pixels, 1 to <see cref="MaxSide"/>.</summary>
    public int Height { get; }

    /// <summary>The picture file.</summary>
    public ImmutableArray<byte> Bytes { get; }

    /// <summary><see cref="Bytes"/> in base64, encoded once, because every save of a drawing needs it.</summary>
    public string Base64 => _base64 ??= Convert.ToBase64String(Bytes.AsSpan());

    /// <summary>
    /// The picture with a copy of these bytes, or <c>null</c> if they do not start like a picture of a known format or the picture is larger
    /// than <see cref="MaxSide"/>. The bytes are kept as they are, see <see cref="PictureMetadata.Strip"/>.
    /// </summary>
    public static PictureData? TryCreate(ReadOnlySpan<byte> bytes) =>
        PictureMetadata.Read(bytes) is { } header && header.Width <= MaxSide && header.Height <= MaxSide
            ? new PictureData(header, [.. bytes])
            : null;

    /// <summary>The picture of an image whose data is lost. It has no bytes and no real size.</summary>
    /// <param name="hash">The id the file gave the picture, which is kept when the drawing is saved.</param>
    public static PictureData Missing(string hash)
    {
        ArgumentNullException.ThrowIfNull(hash);
        return new PictureData(hash);
    }

    // A lost picture is not equal to the same picture with its data, which must not be replaced by it.
    public bool Equals(PictureData? other) => ReferenceEquals(this, other) || (other is not null && other.Hash == Hash && other.IsMissing == IsMissing);

    public override bool Equals(object? obj) => Equals(obj as PictureData);

    public override int GetHashCode() => Hash.GetHashCode(StringComparison.Ordinal);
}
