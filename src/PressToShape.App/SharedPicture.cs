namespace PressToShape.App;

/// <summary>A picture that another app shared, as a platform head read it.</summary>
/// <param name="Name">The file name, or an empty text if there is none.</param>
/// <param name="Content">The content of the file, or <c>null</c> if it could not be read.</param>
/// <param name="IsTooLarge">Whether it was not read because it is larger than <see cref="PressToShapeApp.MaxPictureBytes"/>.</param>
public sealed record SharedPicture(string Name, byte[]? Content, bool IsTooLarge = false);
