using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using PressToShape.App.Localization;
using PressToShape.App.Services;

namespace PressToShape.App.Workspace;

/// <summary>A recovery copy that cannot be read. It stays where it is, held, until the user deletes it.</summary>
/// <param name="Copy">The copy.</param>
/// <param name="Name">The name of the drawing's file, or <c>null</c> when it is not known.</param>
/// <param name="WrittenAt">When the copy was written, or <c>null</c> when it is not known.</param>
internal sealed record UnreadableCopy(IOrphanedCopy Copy, string? Name, DateTimeOffset? WrittenAt);

/// <param name="Unreadable">The copies to show as drawings that can only be deleted.</param>
/// <param name="Failed">Whether a readable copy could not be stored. It is kept and tried again at the next start.</param>
internal sealed record MigrationResult(IReadOnlyList<UnreadableCopy> Unreadable, bool Failed);

/// <summary>Turns the recovery copies of earlier versions into drawings of the library. A copy is only removed once its drawing is stored.</summary>
internal static class RecoveryMigration
{
    private const string ProjectExtension = ".p2s";

    public static MigrationResult Run(IRecoveryStore store, IDrawingLibrary library, ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(library);
        ArgumentNullException.ThrowIfNull(localizer);

        var readable = new List<(IOrphanedCopy Copy, RecoveryHeader Header, byte[] Project)>();
        var unreadable = new List<UnreadableCopy>();
        foreach (var copy in store.ClaimOrphans())
        {
            try
            {
                var bytes = copy.Read();
                var content = RecoveryFile.Read(bytes);
                if (content is { Header: { } header, Document: not null })
                {
                    // The project file is what follows the header line. It is stored as it is.
                    readable.Add((copy, header, bytes[(Array.IndexOf(bytes, (byte)'\n') + 1)..]));
                }
                else
                {
                    unreadable.Add(new UnreadableCopy(copy, content.Header?.Name, content.Header?.WrittenAt));
                }
            }
            catch (Exception ex) when (IsStorageFailure(ex))
            {
                unreadable.Add(new UnreadableCopy(copy, null, null));
            }
        }

        var failed = false;

        // The oldest first, so that the last written one ends up first in the gallery.
        foreach (var (copy, header, project) in readable.OrderBy(entry => entry.Header.WrittenAt))
        {
            using (copy)
            {
                try
                {
                    var names = library.List().Select(entry => entry.Name).OfType<string>();
                    library.Create(DrawingNames.Unique(NameOf(header, localizer), names), project);
                    copy.Delete();
                }
                catch (Exception ex) when (IsStorageFailure(ex))
                {
                    failed = true;
                }
            }
        }

        return new MigrationResult(unreadable, failed);
    }

    private static string NameOf(RecoveryHeader header, ILocalizer localizer)
    {
        var name = header.Name ?? string.Empty;
        if (name.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^ProjectExtension.Length];
        }

        return string.IsNullOrWhiteSpace(name) ? localizer.T("Untitled") : name;
    }

    private static bool IsStorageFailure(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException or NotSupportedException or ArgumentException or SecurityException;
}
