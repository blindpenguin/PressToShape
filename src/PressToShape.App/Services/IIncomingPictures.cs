using System;
using System.Collections.Generic;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>Pictures that the platform hands to the app, for example ones shared by another app. They wait here until the layout takes them.</summary>
internal interface IIncomingPictures
{
    /// <summary>Raised when pictures were added.</summary>
    event EventHandler? Arrived;

    /// <summary>Whether pictures are waiting.</summary>
    bool HasPictures { get; }

    /// <summary>Removes and returns the waiting pictures, the oldest first.</summary>
    IReadOnlyList<PictureSource> Take();
}
