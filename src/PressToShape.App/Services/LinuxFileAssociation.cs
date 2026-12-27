using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressToShape.App.Services;

/// <summary>
/// The registration on Linux, after the freedesktop.org rules: a launcher, a file type for <c>*.p2s</c> and two icons under the user's data
/// folder. The launcher is the only application of the new type, so no default application has to be set, and removing the files is enough.
/// </summary>
/// <param name="dataFolder">The user's data folder, usually <c>~/.local/share</c>.</param>
/// <param name="programPath">The file that starts the app, or <c>null</c> if it is not known.</param>
internal sealed class LinuxFileAssociation(IUserFiles files, IProcessRunner processes, string dataFolder, string? programPath) : IFileAssociation
{
    private const string Id = "de.limeonfire.presstoshape";
    private const string MimeType = "application/x-presstoshape";

    private const string TypeDefinition = """
        <?xml version="1.0" encoding="UTF-8"?>
        <mime-info xmlns="http://www.freedesktop.org/standards/shared-mime-info">
          <mime-type type="application/x-presstoshape">
            <comment>PressToShape drawing</comment>
            <comment xml:lang="de">PressToShape-Zeichnung</comment>
            <sub-class-of type="application/zip"/>
            <glob pattern="*.p2s"/>
          </mime-type>
        </mime-info>

        """;

    private string Applications => Path.Combine(dataFolder, "applications");

    private string Mime => Path.Combine(dataFolder, "mime");

    private string Icons => Path.Combine(dataFolder, "icons", "hicolor");

    private string Launcher => Path.Combine(Applications, Id + ".desktop");

    private string TypeFile => Path.Combine(Mime, "packages", Id + ".xml");

    private string AppIcon => Path.Combine(Icons, "256x256", "apps", "presstoshape.png");

    private string TypeIcon => Path.Combine(Icons, "256x256", "mimetypes", "application-x-presstoshape.png");

    /// <summary>The user's data folder by the XDG rules: <c>XDG_DATA_HOME</c> if it is a full path.</summary>
    public static string DataFolder(Func<string, string?> environment, string home) =>
        environment("XDG_DATA_HOME") is { } folder && Path.IsPathRooted(folder) ? folder : Path.Combine(home, ".local", "share");

    public bool IsRegistered => files.Exists(Launcher);

    public Task<bool> RegisterAsync() => Task.Run(() =>
    {
        if (TryWrite())
        {
            return true;
        }

        TryRemove();
        return false;
    });

    public Task<bool> UnregisterAsync() => Task.Run(TryRemove);

    public Task RefreshAsync() => Task.Run(() =>
    {
        try
        {
            if (programPath is null || !files.Exists(Launcher) || ExecLine(Encoding.UTF8.GetString(files.Read(Launcher))) == ExecLine(LauncherText(programPath)))
            {
                return;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("Could not read the launcher: {0}", ex.Message);
            return;
        }

        // A failure keeps what is there: an old registration is better than none.
        TryWrite();
    });

    private bool TryWrite()
    {
        // A line break would end the Exec line of the launcher.
        if (programPath is null || programPath.Any(char.IsControl))
        {
            return false;
        }

        try
        {
            var icon = Resource("presstoshape.png");
            files.Write(TypeFile, Encoding.UTF8.GetBytes(TypeDefinition));
            files.Write(AppIcon, icon);
            files.Write(TypeIcon, icon);
            files.Write(Launcher, Encoding.UTF8.GetBytes(LauncherText(programPath)));
            return UpdateCaches();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("Could not register the file type: {0}", ex.Message);
            return false;
        }
    }

    private bool TryRemove()
    {
        try
        {
            // The launcher first: without it the app counts as not registered.
            foreach (var path in new[] { Launcher, TypeFile, AppIcon, TypeIcon })
            {
                files.Delete(path);
            }

            UpdateCaches();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning("Could not remove the registration: {0}", ex.Message);
            return false;
        }
    }

    // The type database is required, the file managers know the type only from it. The other two only speed things up.
    private bool UpdateCaches()
    {
        var typesUpdated = processes.Run("update-mime-database", [Mime]);
        processes.Run("update-desktop-database", [Applications]);

        // A cache that is not there is not made: it would stay behind, and would have to be kept up to date from then on.
        if (files.Exists(Path.Combine(Icons, "icon-theme.cache")))
        {
            processes.Run("gtk-update-icon-cache", ["--force", "--ignore-theme-index", Icons]);
        }

        return typesUpdated;
    }

    // The launcher of the packaging, with the full path of the program and the file type.
    private static string LauncherText(string program)
    {
        var lines = Encoding.UTF8.GetString(Resource("presstoshape.desktop")).ReplaceLineEndings("\n").TrimEnd('\n').Split('\n')
            .Select(line => line.StartsWith("Exec=", StringComparison.Ordinal) ? $"Exec={Quoted(program)} %F" : line);
        return string.Join('\n', lines) + $"\nMimeType={MimeType};\n";
    }

    // Two rounds of escaping, as the desktop entry rules ask: first inside the quotes of Exec, then as a text value of the file.
    private static string Quoted(string program)
    {
        var quoted = program.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("`", "\\`").Replace("$", "\\$");
        return "\"" + quoted.Replace("\\", "\\\\").Replace("%", "%%") + "\"";
    }

    private static string? ExecLine(string launcher) =>
        launcher.ReplaceLineEndings("\n").Split('\n').FirstOrDefault(line => line.StartsWith("Exec=", StringComparison.Ordinal));

    private static byte[] Resource(string name)
    {
        using var stream = typeof(LinuxFileAssociation).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The resource {name} is missing.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
