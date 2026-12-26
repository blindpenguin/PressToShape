using PressToShape.Core.IO;

namespace PressToShape.App.Services;

/// <summary>Where the user wants a palette to be exported.</summary>
/// <param name="Path">The picked path or file reference.</param>
/// <param name="Format">The file type chosen in the dialog, or <c>null</c> if the platform does not tell it.</param>
internal sealed record PickedPaletteTarget(string Path, PaletteFormat? Format);
