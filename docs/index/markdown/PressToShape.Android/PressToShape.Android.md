# PressToShape.Android

Project: PressToShape.Android

## Application (class)

`public class Application : AvaloniaAndroidApplication<PressToShapeApp>`

Source: `src/PressToShape.Android/Application.cs:10-32`

_(no documentation)_

**Members**

- `protected Application(nint javaReference, JniHandleOwnership transfer)` - _(no documentation)_
- `public void OnCreate()` - _(no documentation)_
- `protected AppBuilder CustomizeAppBuilder(AppBuilder builder)` - _(no documentation)_

## Camera (class)

`internal static class Camera`

Source: `src/PressToShape.Android/Camera.cs:14-63`

A photo by the camera app, which writes it into a file in the cache. The app declares no camera permission, and needs none for this.

**Members**

- `public bool IsAvailable(Context context)` - _(no documentation)_
- `public void Start(Activity activity, int requestCode)` - Opens the camera app. The result arrives in the activity result.
- `public SharedPicture? Finish(Context context, Result result)` - Reads the photo and removes its file. null if the user cancelled.

## MainActivity (class)

`public class MainActivity : AvaloniaMainActivity`

Source: `src/PressToShape.Android/MainActivity.cs:13-210`

_(no documentation)_

**Members**

- `protected void OnCreate(Bundle? savedInstanceState)` - _(no documentation)_
- `protected void OnNewIntent(Intent? intent)` - _(no documentation)_
- `protected void OnActivityResult(int requestCode, Result resultCode, Intent? data)` - _(no documentation)_
- `protected void OnSaveInstanceState(Bundle outState)` - _(no documentation)_
- `public void OnWindowFocusChanged(bool hasFocus)` - _(no documentation)_

## Resource (class)

`public partial class Resource : ResourceConstant`

Source: `generated/__Microsoft.Android.Resource.Designer.cs:15-16`

Android Resource Designer class. Exposes the Android Resource designer assembly into the project Namespace.

## SharedFiles (class)

`internal static class SharedFiles`

Source: `src/PressToShape.Android/SharedFiles.cs:13-117`

Reads what another app shares with SEND or SEND_MULTIPLE, or asks to open with VIEW.

**Members**

- `public IReadOnlyList<Uri> UrisOf(Intent? intent)` - The shared files of the intent. Empty if it shares nothing.
- `public bool IsSvg(ContentResolver resolver, Uri uri)` - _(no documentation)_
- `public SharedPicture ReadPicture(ContentResolver resolver, Uri uri)` - _(no documentation)_
- `public SharedDrawing ReadDrawing(ContentResolver resolver, Uri uri)` - _(no documentation)_
