using System;
using System.Collections.Generic;
using System.IO;
using PressToShape.App.Services;

namespace PressToShape.App.Tests;

/// <summary>Recovery copies in memory.</summary>
internal sealed class FakeRecoveryStore : IRecoveryStore
{
    public List<FakeOrphan> Orphans { get; } = [];

    public FakeSlot Slot { get; } = new();

    public IRecoverySlot CreateSlot() => Slot;

    public IReadOnlyList<IOrphanedCopy> ClaimOrphans() => [.. Orphans];
}

internal sealed class FakeSlot : IRecoverySlot
{
    public byte[]? Copy { get; private set; }

    public int WriteCount { get; private set; }

    public bool Disposed { get; private set; }

    public Exception? Failure { get; set; }

    public void Write(byte[] bytes)
    {
        if (Failure is not null)
        {
            throw Failure;
        }

        WriteCount++;
        Copy = bytes;
    }

    public void Delete() => Copy = null;

    public void Dispose() => Disposed = true;
}

internal sealed class FakeOrphan(byte[] bytes) : IOrphanedCopy
{
    public bool Deleted { get; private set; }

    public bool Disposed { get; private set; }

    public bool TooLarge { get; set; }

    public byte[] Read() => TooLarge ? throw new InvalidDataException("Too large") : bytes;

    public void Delete() => Deleted = true;

    public void Dispose() => Disposed = true;
}
