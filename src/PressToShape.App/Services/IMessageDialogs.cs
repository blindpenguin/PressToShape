using System.Collections.Generic;
using System.Threading.Tasks;

namespace PressToShape.App.Services;

/// <summary>The questions and messages shown to the user. The texts are translated by the caller.</summary>
internal interface IMessageDialogs
{
    /// <summary>Asks whether unsaved changes of the named document should be saved. Closing the question counts as Cancel.</summary>
    Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName);

    /// <summary>Asks what to do when the named file has changed since the restored drawing was based on it. Closing counts as Cancel.</summary>
    Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName);

    /// <summary>
    /// Asks whether new colors are added to the swatches or replace them. Closing counts as Cancel. The title is that of an import unless
    /// another is given.
    /// </summary>
    Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null);

    /// <summary>Asks for the name of a palette. <c>null</c> if the user cancels.</summary>
    Task<string?> AskPaletteNameAsync(string title, string suggested);

    /// <summary>Asks what to do about a palette name that is taken. Closing counts as Cancel.</summary>
    Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace);

    /// <summary>Asks whether only the pen shall draw. Closing the question counts as no answer.</summary>
    Task<PenOnlyChoice> AskPenOnlyAsync();

    /// <summary>
    /// Asks which reference picture a merge of sketch layers keeps. The result is the index of the chosen layer, or <c>null</c> for Cancel,
    /// which closing the question counts as.
    /// </summary>
    Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames);

    /// <summary>Shows an error message and returns when the user has dismissed it.</summary>
    Task ShowErrorAsync(string message);
}
