using System;
using System.Collections.Generic;

namespace PressToShape.App.Services;

/// <summary>Where the recovery copies are kept. Lets autosave be tested without a real file system.</summary>
internal interface IRecoveryStore
{
    /// <summary>The place for the copy of one running instance. Nothing is created until it is written to.</summary>
    IRecoverySlot CreateSlot();

    /// <summary>
    /// The copies whose instance no longer runs. Each one is held for the caller until it is disposed, so a second instance that starts
    /// meanwhile does not get it. Returns nothing when the store cannot be read.
    /// </summary>
    IReadOnlyList<IOrphanedCopy> ClaimOrphans();
}

/// <summary>The recovery copy of one instance. Disposing it releases the hold and keeps the copy. Safe to use from any thread.</summary>
internal interface IRecoverySlot : IDisposable
{
    /// <summary>Replaces the copy. A failed write leaves the previous copy as it was.</summary>
    /// <exception cref="System.IO.IOException">The copy cannot be written.</exception>
    /// <exception cref="UnauthorizedAccessException">The copy cannot be written.</exception>
    void Write(byte[] bytes);

    /// <summary>Removes the copy. A copy that cannot be removed is left behind without an error.</summary>
    void Delete();
}

/// <summary>A copy left behind by an instance that no longer runs.</summary>
internal interface IOrphanedCopy : IDisposable
{
    /// <summary>Reads the copy.</summary>
    /// <exception cref="System.IO.InvalidDataException">The copy is too large.</exception>
    /// <exception cref="System.IO.IOException">The copy cannot be read.</exception>
    byte[] Read();

    /// <summary>Removes the copy.</summary>
    void Delete();
}
