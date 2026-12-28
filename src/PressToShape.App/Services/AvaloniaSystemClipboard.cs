using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>The clipboard of the window or view that <paramref name="owner"/> gives.</summary>
internal sealed class AvaloniaSystemClipboard(Func<TopLevel?> owner, ILocalizer localizer) : ISystemClipboard
{
    private static readonly DataFormat<string> Marker = DataFormat.CreateStringApplicationFormat("presstoshape.copy");

    public async Task WriteMarkerAsync(string id)
    {
        if (owner()?.Clipboard is not { } clipboard)
        {
            return;
        }

        try
        {
            var item = new DataTransferItem();
            item.Set(Marker, id);
            var data = new DataTransfer();
            data.Add(item);
            await clipboard.SetDataAsync(data);
        }
        catch (Exception ex)
        {
            Report(ex);
        }
    }

    public async Task<bool> WriteTextAsync(string text)
    {
        if (owner()?.Clipboard is not { } clipboard)
        {
            return false;
        }

        try
        {
            await clipboard.SetTextAsync(text);
            return true;
        }
        catch (Exception ex)
        {
            Report(ex);
            return false;
        }
    }

    public async Task<string?> ReadTextAsync()
    {
        if (owner()?.Clipboard is not { } clipboard)
        {
            return null;
        }

        try
        {
            return await clipboard.TryGetTextAsync();
        }
        catch (Exception ex)
        {
            Report(ex);
            return null;
        }
    }

    public async Task<bool> HasPictureAsync() => (await ReadPicturesAsync()).Count > 0;

    // The content of a picture is only read when the source is asked for it.
    public async Task<IReadOnlyList<PictureSource>> ReadPicturesAsync()
    {
        if (owner()?.Clipboard is not { } clipboard)
        {
            return [];
        }

        try
        {
            var data = await clipboard.TryGetDataAsync();
            if (data is null)
            {
                return [];
            }

            if (data.Formats.Contains(DataFormat.Bitmap))
            {
                return [new PictureSource(localizer.T("Clipboard picture"), () => ReadBitmapAsync(data))];
            }

            var files = await data.TryGetFilesAsync();
            return files is null ? [] : [.. files.OfType<IStorageFile>().Where(file => IsPicture(file.Name)).Select(PickedPictures.Source)];
        }
        catch (Exception ex)
        {
            // The clipboard belongs to other programs, and the platforms report its problems with exceptions of several types.
            Report(ex);
            return [];
        }
    }

    private static bool IsPicture(string name) =>
        Path.GetExtension(name).ToUpperInvariant() is ".PNG" or ".JPG" or ".JPEG" or ".WEBP";

    // A bitmap has no file format of its own, so it is stored as PNG.
    private static async Task<byte[]> ReadBitmapAsync(IAsyncDataTransfer data)
    {
        try
        {
            using var bitmap = await data.TryGetBitmapAsync() ?? throw new IOException("The clipboard has no picture any more.");
            using var stream = new MemoryStream();
            bitmap.Save(stream, new PngBitmapEncoderOptions());
            return stream.ToArray();
        }
        catch (Exception ex) when (ex is not IOException)
        {
            throw new IOException("The picture of the clipboard cannot be read.", ex);
        }
    }

    private static void Report(Exception ex) => Trace.TraceWarning("The clipboard cannot be used: {0}", ex.Message);
}
