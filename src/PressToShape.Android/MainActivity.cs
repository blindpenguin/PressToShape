using System.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using Avalonia.Android;
using PressToShape.App;

namespace PressToShape.Android;

[Activity(
    Label = "PressToShape",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@mipmap/ic_launcher",
    MainLauncher = true,
    Exported = true,
    // One activity: a share goes to the drawing that is open, not to a second copy of the app.
    LaunchMode = LaunchMode.SingleTask,
    // The tablet layout is for landscape only. Large screens of Android 16 and later ignore this; the layout then asks to turn the tablet.
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
[IntentFilter([Intent.ActionSend], Categories = [Intent.CategoryDefault], DataMimeType = "image/*")]
[IntentFilter([Intent.ActionSendMultiple], Categories = [Intent.CategoryDefault], DataMimeType = "image/*")]
// "Open with" for drawings. Most file apps do not know the extension and call such a file an unknown one, so those are offered too.
[IntentFilter([Intent.ActionView], Categories = [Intent.CategoryDefault], DataScheme = "content", DataMimeType = "application/x-presstoshape")]
[IntentFilter([Intent.ActionView], Categories = [Intent.CategoryDefault], DataScheme = "content", DataMimeType = "application/octet-stream")]
// SVG files become drawings of their own.
[IntentFilter([Intent.ActionView], Categories = [Intent.CategoryDefault], DataScheme = "content", DataMimeType = "image/svg+xml")]
public class MainActivity : AvaloniaMainActivity
{
    private const string ResumeKey = "resume";
    private const int PhotoRequest = 0x5043;

    private TaskCompletionSource<SharedPicture?>? _photo;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        // Set before the layout is created, which reads it. Android has a saved state only when it ended the app or the activity itself.
        if (Avalonia.Application.Current is PressToShapeApp starting)
        {
            starting.ResumeState = savedInstanceState?.GetString(ResumeKey);
            // The layout also reads whether there is a camera.
            starting.TakePhoto = Camera.IsAvailable(this) ? TakePhotoAsync : null;
            starting.ShareText = Share;
        }

        base.OnCreate(savedInstanceState);

        // The only thing the app needs from this head: how to end the app. The layout calls it when the user leaves with the Back button.
        if (Avalonia.Application.Current is PressToShapeApp app)
        {
            app.ExitRequested = Finish;
        }

        // An intent is handled once: not again when the activity is created anew, or started from the list of recent apps.
        if (savedInstanceState is null && Intent is { } intent && !intent.Flags.HasFlag(ActivityFlags.LaunchedFromHistory) && !IsReplayedView(intent))
        {
            Receive(intent);
        }
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        if (intent is not null)
        {
            Receive(intent);
        }
    }

    // Some devices start the app again after an update with the request the task began with. The permission to read the file is gone
    // then, which a real "Open with" always brings along.
    private static bool IsReplayedView(Intent intent) =>
        intent.Action == Intent.ActionView && !intent.Flags.HasFlag(ActivityFlags.GrantReadUriPermission);

    // The share sheet of Android, with the text as it is.
    private bool Share(string text)
    {
        var send = new Intent(Intent.ActionSend);
        send.SetType("text/plain");
        send.PutExtra(Intent.ExtraText, text);
        try
        {
            StartActivity(Intent.CreateChooser(send, (string?)null));
            return true;
        }
        catch (ActivityNotFoundException)
        {
            return false;
        }
    }

    private Task<SharedPicture?> TakePhotoAsync()
    {
        _photo?.TrySetResult(null);
        _photo = new TaskCompletionSource<SharedPicture?>();
        var task = _photo.Task;
        Camera.Start(this, PhotoRequest);
        return task;
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        if (requestCode != PhotoRequest)
        {
            return;
        }

        var photo = Camera.Finish(this, resultCode);
        if (_photo is { } waiting)
        {
            _photo = null;
            waiting.TrySetResult(photo);
        }
        else if (photo is not null)
        {
            // Android ended the app while the camera was open: the photo arrives like a shared picture.
            (Avalonia.Application.Current as PressToShapeApp)?.ReceivePictures([photo]);
        }
    }

    // The permission to read is temporary, so the content is read at once, off the UI thread.
    private void Receive(Intent intent)
    {
        if (intent.Action == Intent.ActionView)
        {
            ReceiveDrawing(intent);
            return;
        }

        var uris = SharedFiles.UrisOf(intent);
        if (uris.Count == 0 || ContentResolver is not { } resolver)
        {
            return;
        }

        _ = Task.Run(() =>
        {
            // A shared SVG is opened like with "Open with", not put into the drawing as a picture.
            var svg = uris.Where(uri => SharedFiles.IsSvg(resolver, uri)).ToList();
            var drawings = svg.Select(uri => SharedFiles.ReadDrawing(resolver, uri)).ToList();
            var pictures = uris.Except(svg).Select(uri => SharedFiles.ReadPicture(resolver, uri)).ToList();
            RunOnUiThread(() =>
            {
                if (Avalonia.Application.Current is not PressToShapeApp app)
                {
                    return;
                }

                if (drawings.Count > 0)
                {
                    app.ReceiveDrawings(drawings);
                }

                if (pictures.Count > 0)
                {
                    app.ReceivePictures(pictures);
                }
            });
        });
    }

    private void ReceiveDrawing(Intent intent)
    {
        if (intent.Data is not { } uri || ContentResolver is not { } resolver)
        {
            return;
        }

        _ = Task.Run(() =>
        {
            var drawing = SharedFiles.ReadDrawing(resolver, uri);
            RunOnUiThread(() => (Avalonia.Application.Current as PressToShapeApp)?.ReceiveDrawings([drawing]));
        });
    }

    protected override void OnSaveInstanceState(Bundle outState)
    {
        base.OnSaveInstanceState(outState);
        if ((Avalonia.Application.Current as PressToShapeApp)?.CaptureResumeState?.Invoke() is { } text)
        {
            outState.PutString(ResumeKey, text);
        }
    }

    // Android shows the system bars again after some dialogs, the keyboard and a switch of apps, so they are hidden on every return.
    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus)
        {
            HideSystemBars();
        }
    }

    // Fullscreen: no status bar, navigation bar or taskbar. A swipe from the edge shows them for a moment, for example to reach Back.
    private void HideSystemBars()
    {
        if (Window is not { } window || WindowCompat.GetInsetsController(window, window.DecorView) is not { } controller)
        {
            return;
        }

        controller.SystemBarsBehavior = WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
        controller.Hide(WindowInsetsCompat.Type.SystemBars());
    }
}
