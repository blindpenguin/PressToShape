using System.Threading;
using System.Threading.Tasks;
using PressToShape.Core.Images;

namespace PressToShape.App.Services;

/// <summary>Why a file cannot become a picture of a drawing.</summary>
internal enum PictureImportError
{
    /// <summary>The content is not a PNG, JPEG or WebP file.</summary>
    Unsupported,

    /// <summary>The content starts like a picture but cannot be decoded.</summary>
    Damaged,

    /// <summary>The file or the picture is larger than the app accepts, or there is not enough memory for it.</summary>
    TooLarge,
}

/// <summary>A picture, or why there is none.</summary>
internal readonly record struct PictureImportResult(PictureData? Picture, PictureImportError? Error)
{
    public static PictureImportResult Success(PictureData picture) => new(picture, null);

    public static PictureImportResult Failure(PictureImportError error) => new(null, error);
}

/// <summary>Turns the content of a file into a picture as a drawing stores it.</summary>
internal interface IPictureImporter
{
    /// <summary>
    /// The picture of the file: upright, at most <see cref="PictureData.MaxSide"/> pixels on a side and without descriptive data. The work
    /// runs on a pool thread.
    /// </summary>
    Task<PictureImportResult> ImportAsync(byte[] file, CancellationToken cancellation = default);
}
