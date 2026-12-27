using System.IO;

namespace PressToShape.App.Services;

/// <summary>The real files.</summary>
internal sealed class LocalUserFiles : IUserFiles
{
    public bool Exists(string path) => File.Exists(path);

    public byte[] Read(string path) => File.ReadAllBytes(path);

    public void Write(string path, byte[] bytes) => LocalFileStore.WriteAllBytesAtomic(path, bytes);

    public void Delete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
