using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;
using Avalonia;
using Avalonia.Android;
using PressToShape.App;

namespace PressToShape.Android;

[Activity(
    Label = "PressToShape",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // The only thing the app needs from this head: how to end the app. The layout calls it when the user leaves with the Back button.
        if (Avalonia.Application.Current is PressToShapeApp app)
        {
            app.ExitRequested = Finish;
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
