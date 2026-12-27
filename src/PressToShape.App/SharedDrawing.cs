namespace PressToShape.App;

/// <summary>A drawing that another app asked this app to open.</summary>
/// <param name="Name">The file name, or an empty text if the other app did not tell it.</param>
/// <param name="Content">The file, or <c>null</c> if it could not be read.</param>
/// <param name="IsTooLarge">Whether it was not read because it is larger than a drawing may be.</param>
public sealed record SharedDrawing(string Name, byte[]? Content, bool IsTooLarge = false);
