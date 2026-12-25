using System.IO;
using System.IO.Compression;
using System.Text;

namespace PressToShape.Core.Tests;

/// <summary>The JSON inside a written project file, and a project file around a changed JSON.</summary>
internal static class ProjectFileContent
{
    public static string Json(byte[] file)
    {
        using var archive = new ZipArchive(new MemoryStream(file), ZipArchiveMode.Read);
        using var reader = new StreamReader(archive.GetEntry("drawing.json")!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    public static (string Name, byte[] Content)[] Entries(byte[] file)
    {
        using var archive = new ZipArchive(new MemoryStream(file), ZipArchiveMode.Read);
        var entries = new (string, byte[])[archive.Entries.Count];
        for (var i = 0; i < entries.Length; i++)
        {
            using var source = archive.Entries[i].Open();
            using var content = new MemoryStream();
            source.CopyTo(content);
            entries[i] = (archive.Entries[i].FullName, content.ToArray());
        }

        return entries;
    }

    public static byte[] Pack(string json) => Pack(("drawing.json", Encoding.UTF8.GetBytes(json)));

    public static byte[] Pack(params (string Name, byte[] Content)[] entries)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in entries)
            {
                using var target = archive.CreateEntry(name).Open();
                target.Write(content);
            }
        }

        return stream.ToArray();
    }
}
