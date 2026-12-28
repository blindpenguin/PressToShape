using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>
/// The clipboard of the system, as far as images and SVG texts need it. Copied objects stay in the app (<see cref="ShapeClipboard"/>). The system
/// clipboard only gets a marker then, so that a picture copied before does not count as the newest any more.
/// </summary>
internal interface ISystemClipboard
{
    /// <summary>Replaces the content by the marker of a copy of objects. A clipboard that cannot be written stays as it is.</summary>
    Task WriteMarkerAsync(string id);

    /// <summary>Replaces the content by a text. Returns <c>false</c> if the clipboard cannot be written.</summary>
    Task<bool> WriteTextAsync(string text);

    /// <summary>The text on the clipboard, or <c>null</c> if there is none or it cannot be read.</summary>
    Task<string?> ReadTextAsync();

    /// <summary>Whether a picture or picture files are on the clipboard. False if it cannot be read.</summary>
    Task<bool> HasPictureAsync();

    /// <summary>The picture or the picture files on the clipboard. Empty if there are none or it cannot be read.</summary>
    Task<IReadOnlyList<PictureSource>> ReadPicturesAsync();
}
