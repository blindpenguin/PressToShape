using Android.App;
using Android.Runtime;
using PressToShape.App;
using PressToShape.App.Services;
using Avalonia;
using Avalonia.Android;

namespace PressToShape.Android;

[Application]
public class Application : AvaloniaAndroidApplication<PressToShapeApp>
{
    protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
    {
    }

    public override void OnCreate()
    {
        // First, so that a crash while starting leaves a report too. Errors in calls from Java arrive on a way of their own.
        CrashReporting.Install();
        AndroidEnvironment.UnhandledExceptionRaiser += (_, e) => CrashReporting.Crashed(e.Exception);
        base.OnCreate();
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base.CustomizeAppBuilder(builder)
        .WithInterFont()
        // A picture of 4096 pixels is some 60 MB as a texture. With the small default cache every frame uploads it again.
        .With(new SkiaOptions { MaxGpuResourceSizeBytes = 384L * 1024 * 1024 });
    }
}
