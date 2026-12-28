using System;
using System.Collections.Generic;
using System.IO;
using Android.Content;
using Android.Provider;
using AndroidX.Core.Content;
using PressToShape.App;
using AndroidUri = Android.Net.Uri;

namespace PressToShape.Android;

/// <summary>Reads what another app shares with <c>SEND</c> or <c>SEND_MULTIPLE</c>, or asks to open with <c>VIEW</c>.</summary>
internal static class SharedFiles
{
    /// <summary>The shared files of the intent. Empty if it shares nothing.</summary>
    public static IReadOnlyList<AndroidUri> UrisOf(Intent? intent)
    {
        var uris = new List<AndroidUri>();
        var type = Java.Lang.Class.FromType(typeof(AndroidUri));
        switch (intent?.Action)
        {
            case Intent.ActionSend:
                if (IntentCompat.GetParcelableExtra(intent, Intent.ExtraStream, type) is AndroidUri single)
                {
                    uris.Add(single);
                }

                break;
            case Intent.ActionSendMultiple:
                if (IntentCompat.GetParcelableArrayListExtra(intent, Intent.ExtraStream, type) is { } several)
                {
                    foreach (var item in several)
                    {
                        if (item is AndroidUri uri)
                        {
                            uris.Add(uri);
                        }
                    }
                }

                break;
        }

        return uris;
    }

    public static bool IsSvg(ContentResolver resolver, AndroidUri uri)
    {
        try
        {
            return resolver.GetType(uri) is { } type && type.StartsWith("image/svg", StringComparison.OrdinalIgnoreCase);
        }
        catch (Java.Lang.SecurityException)
        {
            // Reading it fails too, which the user is then told.
            return false;
        }
    }

    public static SharedPicture ReadPicture(ContentResolver resolver, AndroidUri uri)
    {
        var (name, content, isTooLarge) = Read(resolver, uri, PressToShapeApp.MaxPictureBytes);
        return new SharedPicture(name, content, isTooLarge);
    }

    public static SharedDrawing ReadDrawing(ContentResolver resolver, AndroidUri uri)
    {
        var (name, content, isTooLarge) = Read(resolver, uri, PressToShapeApp.MaxDrawingBytes);
        return new SharedDrawing(name, content, isTooLarge);
    }

    // Only content of another app's provider is taken: a file address could name a file of this app. No content means it could not be read.
    private static (string Name, byte[]? Content, bool IsTooLarge) Read(ContentResolver resolver, AndroidUri uri, long limit)
    {
        var name = string.Empty;
        try
        {
            if (uri.Scheme != ContentResolver.SchemeContent)
            {
                return (name, null, false);
            }

            name = NameOf(resolver, uri);
            using var stream = resolver.OpenInputStream(uri);
            if (stream is null)
            {
                return (name, null, false);
            }

            using var content = new MemoryStream();
            var buffer = new byte[81920];
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (content.Length + read > limit)
                {
                    return (name, null, true);
                }

                content.Write(buffer, 0, read);
            }

            return (name, content.ToArray(), false);
        }
        catch (Exception ex) when (ex is IOException or Java.IO.IOException or Java.Lang.SecurityException or Java.Lang.IllegalArgumentException or Java.Lang.UnsupportedOperationException)
        {
            return (name, null, false);
        }
    }

    // The provider may not tell a name. The last part of the address is a number as often as not.
    private static string NameOf(ContentResolver resolver, AndroidUri uri)
    {
        using var cursor = resolver.Query(uri, [IOpenableColumns.DisplayName], null, null, null);
        return cursor is not null && cursor.MoveToFirst() && cursor.GetString(0) is { } name ? name : string.Empty;
    }
}
