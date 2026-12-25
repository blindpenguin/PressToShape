using System;
using System.Threading.Tasks;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>Takes a photo with the camera app of the device.</summary>
internal interface ICamera
{
    /// <summary>Whether there is a camera app. Without one, taking a photo is not offered.</summary>
    bool IsAvailable { get; }

    /// <summary>The photo, or <c>null</c> if the user cancelled.</summary>
    Task<PictureSource?> TakePhotoAsync();
}
