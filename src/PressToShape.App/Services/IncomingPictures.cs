using System;
using System.Collections.Generic;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>The queue of the incoming pictures. Used from the UI thread only.</summary>
internal sealed class IncomingPictures : IIncomingPictures
{
    private readonly List<PictureSource> _waiting = [];

    public event EventHandler? Arrived;

    public bool HasPictures => _waiting.Count > 0;

    public void Add(IReadOnlyList<PictureSource> pictures)
    {
        ArgumentNullException.ThrowIfNull(pictures);
        if (pictures.Count == 0)
        {
            return;
        }

        _waiting.AddRange(pictures);
        Arrived?.Invoke(this, EventArgs.Empty);
    }

    public IReadOnlyList<PictureSource> Take()
    {
        PictureSource[] taken = [.. _waiting];
        _waiting.Clear();
        return taken;
    }
}
