using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using PressToShape.Core.Documents;

namespace PressToShape.App.Services;

/// <summary>How an export would look, and how large its file would be.</summary>
internal sealed record ExportPreview(Bitmap? Picture, long FileSize);

/// <summary>Turns a document into the bytes of an exported file. Call it on the UI thread.</summary>
internal interface IDocumentExporter
{
    /// <summary>The file with the artboard.</summary>
    /// <exception cref="ExportFailedException">It cannot be made, for example because there is not enough memory.</exception>
    Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default);

    /// <exception cref="ExportFailedException">It cannot be made.</exception>
    Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default);
}

/// <summary>An export could not be made.</summary>
internal sealed class ExportFailedException : Exception
{
    public ExportFailedException(Exception inner)
        : base("The export could not be made.", inner)
    {
    }
}
