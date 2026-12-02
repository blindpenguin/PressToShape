namespace PressToShape.App.ViewModels.Editor;

/// <summary>How the new document dialog ended.</summary>
internal enum NewDocumentOutcome
{
    /// <summary>The user closed the dialog without a choice.</summary>
    Cancelled,

    /// <summary>The user chose a size. The size is in <see cref="NewDocumentViewModel.CreatedWidth"/> and <see cref="NewDocumentViewModel.CreatedHeight"/>.</summary>
    Created,

    /// <summary>A file was opened from the dialog. The document is already loaded.</summary>
    Opened,
}
