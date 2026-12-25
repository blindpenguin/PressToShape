using System;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Ends an event subscription when it is disposed.</summary>
internal sealed class EventSubscription(Action unsubscribe) : IDisposable
{
    public void Dispose() => unsubscribe();
}
