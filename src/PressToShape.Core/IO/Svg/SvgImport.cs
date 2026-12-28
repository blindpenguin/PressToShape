using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace PressToShape.Core.IO.Svg;

/// <summary>
/// Reads SVG files and texts into layers of shapes. Nothing but the given bytes is read: no other file, no network, and no script runs.
/// What cannot be read is left out and noted.
/// </summary>
public static class SvgImport
{
    /// <summary>The most XML that is read, after unpacking.</summary>
    public const int MaxBytes = 32 * 1024 * 1024;

    public const int MaxObjects = 20_000;

    public const int MaxNodes = 200_000;

    public const int MaxDepth = 64;

    /// <summary>Reads an SVG file, plain or compressed.</summary>
    public static async Task<SvgImportResult> ReadAsync(byte[] file, SvgImportOptions options, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(options);

        XDocument document;
        try
        {
            if (Unpacked(file) is not { } xml)
            {
                return SvgImportResult.Failure(SvgImportError.TooLarge);
            }

            document = Load(xml);
        }
        catch (Exception ex) when (ex is XmlException or InvalidDataException)
        {
            return SvgImportResult.Failure(SvgImportError.NotSvg);
        }

        if (document.Root is not { } root || !IsRoot(root))
        {
            return SvgImportResult.Failure(SvgImportError.NotSvg);
        }

        var reading = new SvgReading(options, root);
        await reading.LoadPicturesAsync(cancellation).ConfigureAwait(false);
        return reading.Read();
    }

    /// <summary>Whether the bytes are an SVG file, plain or compressed. Only the start is looked at.</summary>
    public static bool IsSvg(byte[] file)
    {
        ArgumentNullException.ThrowIfNull(file);

        try
        {
            using var stream = Open(file);
            using var reader = XmlReader.Create(stream, Settings());
            reader.MoveToContent();
            return reader.NodeType == XmlNodeType.Element && reader.LocalName == "svg";
        }
        catch (Exception ex) when (ex is XmlException or InvalidDataException)
        {
            return false;
        }
    }

    private static bool IsRoot(XElement root) =>
        root.Name.LocalName == "svg" && root.Name.NamespaceName is "" or SvgReading.SvgNamespace;

    private static MemoryStream Plain(byte[] file) => new(file, writable: false);

    private static bool IsCompressed(byte[] file) => file is [0x1F, 0x8B, ..];

    private static Stream Open(byte[] file) => IsCompressed(file) ? new GZipStream(Plain(file), CompressionMode.Decompress) : Plain(file);

    // Null if it is over the limit. The size is checked while unpacking, so that a small file cannot fill the memory.
    private static byte[]? Unpacked(byte[] file)
    {
        if (!IsCompressed(file))
        {
            return file.Length <= MaxBytes ? file : null;
        }

        using var source = Open(file);
        using var result = new MemoryStream();
        var buffer = new byte[81920];
        int read;
        while ((read = source.Read(buffer)) > 0)
        {
            if (result.Length + read > MaxBytes)
            {
                return null;
            }

            result.Write(buffer, 0, read);
        }

        return result.ToArray();
    }

    // A document type is read for the entities some editors define, but nothing outside the file is loaded and entities cannot grow large.
    private static XmlReaderSettings Settings() => new()
    {
        DtdProcessing = DtdProcessing.Parse,
        XmlResolver = null,
        MaxCharactersFromEntities = 1_000_000,
        MaxCharactersInDocument = MaxBytes,
    };

    private static XDocument Load(byte[] xml)
    {
        using var stream = Plain(xml);
        using var reader = XmlReader.Create(stream, Settings());

        // Depth is checked before the tree is built, which takes stack with every level.
        using (var probe = XmlReader.Create(Plain(xml), Settings()))
        {
            while (probe.Read())
            {
                if (probe.Depth > MaxDepth * 2)
                {
                    throw new InvalidDataException("The elements are nested too deeply.");
                }
            }
        }

        return XDocument.Load(reader, LoadOptions.PreserveWhitespace);
    }
}
