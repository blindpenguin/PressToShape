using System;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.Core.Documents;

namespace PressToShape.App.Tests;

/// <summary>Stands in for the renderer, which must only be used on the thread of the headless UI.</summary>
internal sealed class FakeThumbnails : IDocumentExporter
{
    public int Count { get; private set; }

    public Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default)
    {
        Count++;
        return Task.FromResult(new byte[] { 1 });
    }

    public Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default) =>
        throw new NotSupportedException();
}
