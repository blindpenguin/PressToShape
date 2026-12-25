using System;
using System.IO;
using Android.App;
using Android.Content;
using Android.Provider;
using AndroidX.Core.Content;
using PressToShape.App;

namespace PressToShape.Android;

/// <summary>
/// A photo by the camera app, which writes it into a file in the cache. The app declares no camera permission, and needs none for this.
/// </summary>
internal static class Camera
{
    private const string PhotoName = "photo.jpg";

    public static bool IsAvailable(Context context) =>
        context.PackageManager is { } packages && new Intent(MediaStore.ActionImageCapture).ResolveActivity(packages) is not null;

    /// <summary>Opens the camera app. The result arrives in the activity result.</summary>
    public static void Start(Activity activity, int requestCode)
    {
        var file = FileOf(activity);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.Delete(file);
        var uri = FileProvider.GetUriForFile(activity, activity.PackageName + ".photos", new Java.IO.File(file))!;
        var intent = new Intent(MediaStore.ActionImageCapture);
        intent.PutExtra(MediaStore.ExtraOutput, uri);
        // The clip carries the permission to write to the camera app.
        intent.ClipData = ClipData.NewRawUri(string.Empty, uri);
        intent.AddFlags(ActivityFlags.GrantReadUriPermission | ActivityFlags.GrantWriteUriPermission);
        activity.StartActivityForResult(intent, requestCode);
    }

    /// <summary>Reads the photo and removes its file. <c>null</c> if the user cancelled.</summary>
    public static SharedPicture? Finish(Context context, Result result)
    {
        var file = FileOf(context);
        try
        {
            if (result != Result.Ok)
            {
                return null;
            }

            var length = new FileInfo(file).Length;
            return length > PressToShapeApp.MaxPictureBytes
                ? new SharedPicture(PhotoName, null, IsTooLarge: true)
                : new SharedPicture(PhotoName, File.ReadAllBytes(file));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new SharedPicture(PhotoName, null);
        }
        finally
        {
            File.Delete(file);
        }
    }

    private static string FileOf(Context context) => Path.Combine(context.CacheDir!.AbsolutePath, "photos", PhotoName);
}
