using Avalonia;
using System;
using PressToShape.App;
using PressToShape.App.Services;

namespace PressToShape.Desktop;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // First, so that a crash while starting leaves a report too.
        CrashReporting.Install();
        BuildAvaloniaApp()
            .AfterSetup(builder => ((PressToShapeApp)builder.Instance!).StartArguments = args)
            .StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<PressToShapeApp>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}