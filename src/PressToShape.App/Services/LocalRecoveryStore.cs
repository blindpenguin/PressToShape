using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PressToShape.App.Workspace;

namespace PressToShape.App.Services;

/// <summary>
/// Recovery copies as files: <c>&lt;id&gt;.p2r</c> with the copy and <c>&lt;id&gt;.lock</c>, which the owner holds open without sharing
/// while it runs. A copy whose lock can be opened has no running owner.
/// </summary>
internal sealed class LocalRecoveryStore : IRecoveryStore
{
    private const string CopyExtension = ".p2r";
    private const string LockExtension = ".lock";

    private readonly string _folder;

    public LocalRecoveryStore(string folder)
    {
        _folder = string.IsNullOrWhiteSpace(folder) ? throw new ArgumentException("A folder is required.", nameof(folder)) : folder;
    }

    /// <summary>The folder in the user's local application data: PressToShape/recovery.</summary>
    public static string DefaultFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify), "PressToShape", "recovery");

    public IRecoverySlot CreateSlot() => new Slot(_folder, Guid.NewGuid().ToString("N"));

    public IReadOnlyList<IOrphanedCopy> ClaimOrphans()
    {
        var claimed = new List<IOrphanedCopy>();
        try
        {
            if (!Directory.Exists(_folder))
            {
                return claimed;
            }

            var files = Directory.GetFiles(_folder);
            var ids = files.Select(file => Path.GetFileName(file).Split('.')[0])
                .Where(id => Guid.TryParseExact(id, "N", out _))
                .Distinct(StringComparer.Ordinal);
            foreach (var id in ids)
            {
                if (TryLock(LockPath(_folder, id)) is not { } held)
                {
                    continue;
                }

                // Leftovers of writes that were cut off.
                foreach (var file in files.Where(f => Path.GetFileName(f).StartsWith(id, StringComparison.Ordinal) && f.EndsWith(".tmp", StringComparison.Ordinal)))
                {
                    TryDelete(file);
                }

                var copy = new Orphan(_folder, id, held);
                if (File.Exists(CopyPath(_folder, id)))
                {
                    claimed.Add(copy);
                }
                else
                {
                    copy.Dispose();
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // What could be claimed so far is offered, the rest at a later start.
        }

        return claimed;
    }

    private static string CopyPath(string folder, string id) => Path.Combine(folder, id + CopyExtension);

    private static string LockPath(string folder, string id) => Path.Combine(folder, id + LockExtension);

    private static FileStream? TryLock(string path)
    {
        try
        {
            return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // It stays behind and is looked at again at the next start.
        }
    }

    // Releases the lock, and removes the lock file when there is no copy that needs it.
    private static void Release(string folder, string id, FileStream held)
    {
        held.Dispose();
        if (!File.Exists(CopyPath(folder, id)))
        {
            TryDelete(LockPath(folder, id));
        }
    }

    private sealed class Slot(string folder, string id) : IRecoverySlot
    {
        private readonly object _gate = new();
        private FileStream? _held;
        private bool _disposed;

        public void Write(byte[] bytes)
        {
            ArgumentNullException.ThrowIfNull(bytes);

            lock (_gate)
            {
                if (_disposed)
                {
                    return;
                }

                if (_held is null)
                {
                    Directory.CreateDirectory(folder);
                    _held = new FileStream(LockPath(folder, id), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                }

                LocalFileStore.WriteAllBytesAtomic(CopyPath(folder, id), bytes);
            }
        }

        public void Delete()
        {
            lock (_gate)
            {
                TryDelete(CopyPath(folder, id));
            }
        }

        public void Dispose()
        {
            lock (_gate)
            {
                _disposed = true;
                if (_held is not null)
                {
                    Release(folder, id, _held);
                    _held = null;
                }
            }
        }
    }

    private sealed class Orphan(string folder, string id, FileStream held) : IOrphanedCopy
    {
        private bool _disposed;

        public byte[] Read()
        {
            using var stream = File.OpenRead(CopyPath(folder, id));
            if (stream.Length > RecoveryFile.MaxBytes)
            {
                throw new InvalidDataException($"The copy has {stream.Length} bytes, the limit is {RecoveryFile.MaxBytes}.");
            }

            var bytes = new byte[stream.Length];
            stream.ReadExactly(bytes);
            return bytes;
        }

        public void Delete() => TryDelete(CopyPath(folder, id));

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                Release(folder, id, held);
            }
        }
    }
}
