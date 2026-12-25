using System.IO;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>Picture sources for files that the system hands over as objects: from the clipboard or a drop.</summary>
internal static class PickedPictures
{
    public static PictureSource Source(IStorageFile file) => new(file.Name, () => ReadAsync(file));

    // Not more than the importer takes is read.
    private static async Task<byte[]> ReadAsync(IStorageFile file)
    {
        await using var stream = await file.OpenReadAsync();
        using var buffer = new MemoryStream();
        var chunk = new byte[1 << 16];
        int read;
        while ((read = await stream.ReadAsync(chunk)) > 0)
        {
            if (buffer.Length + read > PictureImporter.MaxFileBytes)
            {
                throw new InvalidDataException("The file is too large.");
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}
