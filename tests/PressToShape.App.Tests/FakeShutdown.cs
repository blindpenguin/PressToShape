using PressToShape.App.Services;

namespace PressToShape.App.Tests;

/// <summary>Counts the requests to close the app.</summary>
internal sealed class FakeShutdown : IAppShutdown
{
    public int Calls { get; private set; }

    public void Shutdown() => Calls++;
}
