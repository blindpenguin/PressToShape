namespace PressToShape.App.Services;

/// <summary>Plain file access in the user's folders. Failures are thrown.</summary>
internal interface IUserFiles
{
    bool Exists(string path);

    byte[] Read(string path);

    /// <summary>Writes the file and creates its folder.</summary>
    void Write(string path, byte[] bytes);

    /// <summary>Deletes the file. A missing one is not a failure.</summary>
    void Delete(string path);
}
