using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;

namespace PressToShape.App.Workspace;

/// <summary>What a recovery copy says about its drawing.</summary>
/// <param name="WrittenAt">When the copy was written.</param>
/// <param name="Path">The document's file, or <c>null</c> when it has none that can be used again.</param>
/// <param name="Name">The name of the document's file, or <c>null</c> for an untitled drawing.</param>
/// <param name="FileHash">The SHA-256 of the document's file as it was last read or written, or <c>null</c>.</param>
internal sealed record RecoveryHeader(DateTimeOffset WrittenAt, string? Path = null, string? Name = null, string? FileHash = null);

/// <summary>A parsed recovery copy. A copy without a document is unreadable; its header may still be there.</summary>
internal sealed record RecoveryContent(RecoveryHeader? Header, Document? Document);

/// <summary>
/// The format of a recovery copy: one line of JSON with the header, a newline, then the bytes of a project file. The content is untrusted.
/// </summary>
internal static class RecoveryFile
{
    private const string FormatName = "PressToShape.Recovery";
    private const int Version = 1;
    private const int MaxHeaderBytes = 64 * 1024;

    /// <summary>The largest copy that is read.</summary>
    public const long MaxBytes = MaxHeaderBytes + 1 + ProjectFile.MaxBytes;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Writes a copy. A reference to a picked file is left out, because it does not survive a restart; its name is kept.</summary>
    public static byte[] Write(Document document, RecoveryHeader header)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(header);

        var path = header.Path is { } file && StorageFileRegistry.IsReference(file) ? null : header.Path;
        var line = JsonSerializer.SerializeToUtf8Bytes(
            new HeaderDto(FormatName, Version, header.WrittenAt, path, header.Name, header.FileHash), Options);
        var project = ProjectFile.TryWrite(document) ?? throw new InvalidDataException("The drawing is too large.");

        var bytes = new byte[line.Length + 1 + project.Length];
        line.CopyTo(bytes, 0);
        bytes[line.Length] = (byte)'\n';
        project.CopyTo(bytes, line.Length + 1);
        return bytes;
    }

    /// <summary>Reads a copy. Never throws for bad content.</summary>
    public static RecoveryContent Read(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);

        var end = Array.IndexOf(bytes, (byte)'\n');
        if (end < 0 || end > MaxHeaderBytes)
        {
            return new RecoveryContent(null, null);
        }

        HeaderDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<HeaderDto>(bytes.AsSpan(0, end), Options);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            return new RecoveryContent(null, null);
        }

        if (dto is not { Format: FormatName, Version: >= 1 })
        {
            return new RecoveryContent(null, null);
        }

        var header = new RecoveryHeader(dto.WrittenAt, dto.Path, dto.Name, dto.FileHash);
        return dto.Version > Version
            ? new RecoveryContent(header, null)
            : new RecoveryContent(header, ProjectFile.Read(bytes.AsMemory(end + 1)).Document);
    }

    private sealed record HeaderDto(string? Format, int Version, DateTimeOffset WrittenAt, string? Path, string? Name, string? FileHash);
}
