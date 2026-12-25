using System.IO;

namespace PressToShape.Screenshots;

/// <summary>Finds <c>docs/manual</c> from a folder inside the repository.</summary>
internal static class ManualFolder
{
    public static string? Find(string start)
    {
        for (var directory = new DirectoryInfo(start); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "PressToShape.sln")))
            {
                return Path.Combine(directory.FullName, "docs", "manual");
            }
        }

        return null;
    }
}
