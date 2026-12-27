using System;
using System.Collections.Generic;

namespace PressToShape.App.Services;

/// <summary>The queue of what comes in. Used from the UI thread only.</summary>
internal sealed class IncomingQueue<T> : IIncomingQueue<T>
{
    private readonly List<T> _waiting = [];

    public event EventHandler? Arrived;

    public bool HasItems => _waiting.Count > 0;

    public void Add(IReadOnlyList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            return;
        }

        _waiting.AddRange(items);
        Arrived?.Invoke(this, EventArgs.Empty);
    }

    public IReadOnlyList<T> Take()
    {
        T[] taken = [.. _waiting];
        _waiting.Clear();
        return taken;
    }
}
