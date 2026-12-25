using System;
using System.Collections.Generic;
using System.IO;
using Android.Content;
using Android.Provider;
using AndroidX.Core.Content;
using PressToShape.App;
using AndroidUri = Android.Net.Uri;

namespace PressToShape.Android;

/// <summary>Reads what another app shares with <c>SEND</c> or <c>SEND_MULTIPLE</c>.</summary>
internal static class SharedPictures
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

    /// <summary>
    /// Reads the file. Only content of another app's provider is taken: a <c>file</c> address could name a file of this app.
    /// </summary>
    public static SharedPicture Read(ContentResolver resolver, AndroidUri uri)
    {
        var name = string.Empty;
        try
        {
            if (uri.Scheme != ContentResolver.SchemeContent)
            {
                return new SharedPicture(name, null);
            }

            name = NameOf(resolver, uri);
            using var stream = resolver.OpenInputStream(uri);
            if (stream is null)
            {
                return new SharedPicture(name, null);
            }

            using var content = new MemoryStream();
            var buffer = new byte[81920];
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (content.Length + read > PressToShapeApp.MaxPictureBytes)
                {
                    return new SharedPicture(name, null, IsTooLarge: true);
                }

                content.Write(buffer, 0, read);
            }

            return new SharedPicture(name, content.ToArray());
        }
        catch (Exception ex) when (ex is IOException or Java.IO.IOException or Java.Lang.SecurityException or Java.Lang.IllegalArgumentException or Java.Lang.UnsupportedOperationException)
        {
            return new SharedPicture(name, null);
        }
    }

    // The provider may not tell a name. The last part of the address is a number as often as not.
    private static string NameOf(ContentResolver resolver, AndroidUri uri)
    {
        using var cursor = resolver.Query(uri, [IOpenableColumns.DisplayName], null, null, null);
        return cursor is not null && cursor.MoveToFirst() && cursor.GetString(0) is { } name ? name : string.Empty;
    }
}
