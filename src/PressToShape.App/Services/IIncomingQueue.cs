using System;
using System.Collections.Generic;

namespace PressToShape.App.Services;

/// <summary>What the platform hands to the app, for example files shared by another app. It waits here until the layout takes it.</summary>
internal interface IIncomingQueue<T>
{
    /// <summary>Raised when something was added.</summary>
    event EventHandler? Arrived;

    /// <summary>Whether something is waiting.</summary>
    bool HasItems { get; }

    /// <summary>Removes and returns what is waiting, the oldest first.</summary>
    IReadOnlyList<T> Take();
}
