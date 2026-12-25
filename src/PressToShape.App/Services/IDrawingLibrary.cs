using System;
using System.Collections.Generic;

namespace PressToShape.App.Services;

/// <summary>What the library knows about a drawing without reading it.</summary>
/// <param name="Id">The drawing.</param>
/// <param name="Name">Its name, or <c>null</c> when it was lost.</param>
/// <param name="ChangedAt">When the drawing was last written.</param>
/// <param name="IsThumbnailCurrent">Whether there is a thumbnail of the drawing as it is now.</param>
/// <param name="IsReadable">Whether there is a file that can be tried to open. Its content is only checked when it is read.</param>
internal sealed record DrawingEntry(Guid Id, string? Name, DateTimeOffset ChangedAt, bool IsThumbnailCurrent, bool IsReadable);

/// <summary>
/// The drawings that the app keeps itself, for the gallery. A drawing is a project file with a name and a thumbnail. Every write replaces a
/// file only once the new content is complete. The content is untrusted. Safe to use from any thread.
/// </summary>
/// <remarks>All members throw <see cref="System.IO.IOException"/> or <see cref="UnauthorizedAccessException"/> when the storage fails.</remarks>
internal interface IDrawingLibrary
{
    /// <summary>All drawings, in no particular order.</summary>
    IReadOnlyList<DrawingEntry> List();

    /// <summary>A mark that stays over a restart. It is set while a drawing is reopened, to notice a reopening that ended the app.</summary>
    bool HasReopenMarker { get; set; }

    /// <summary>The project file of a drawing.</summary>
    /// <exception cref="System.IO.InvalidDataException">The file is too large.</exception>
    byte[] Read(Guid id);

    /// <summary>Adds a drawing and returns its id.</summary>
    Guid Create(string name, byte[] bytes);

    /// <summary>Replaces the project file of a drawing and notes the time.</summary>
    void Write(Guid id, byte[] bytes);

    /// <summary>Renames a drawing. The time of the last change stays.</summary>
    void SetName(Guid id, string name);

    /// <summary>Adds a copy of a drawing, changed now, and returns its id.</summary>
    Guid Duplicate(Guid id, string name);

    /// <summary>Removes a drawing for good.</summary>
    void Delete(Guid id);

    /// <summary>The thumbnail as PNG, or <c>null</c> when there is none.</summary>
    byte[]? ReadThumbnail(Guid id);

    /// <summary>Stores the thumbnail of the drawing as it was at <paramref name="changedAt"/>.</summary>
    void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt);
}
