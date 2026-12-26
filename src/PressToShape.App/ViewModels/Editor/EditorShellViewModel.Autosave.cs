using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>Autosave and recovery of the shell.</summary>
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The autosave controller is disposed by the shell when it releases autosave.")]
internal abstract partial class EditorShellViewModel
{
    private readonly IRecoveryStore? _recovery;
    private readonly IRecoveryDialogs? _recoveryDialogs;
    private readonly AutosaveController? _autosave;

    // The restored copy, while this instance has no copy of its own that could take its place.
    private IOrphanedCopy? _restoredCopy;
    private bool _autosaveFailed;

    /// <summary>The autosave switch.</summary>
    internal AutosavePreferences Autosave { get; }

    /// <summary>Looks for changes to protect. The view calls this about once a second; no failure escapes.</summary>
    public virtual async Task AutosaveTickAsync()
    {
        try
        {
            if (_autosave is not null)
            {
                await _autosave.TickAsync();
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (!_autosaveFailed)
            {
                _autosaveFailed = true;
                await ReportFailureAsync();
            }
        }
    }

    /// <summary>Writes the recovery copy before returning, for when the system may end the app. No failure escapes.</summary>
    public virtual void FlushAutosave()
    {
        try
        {
            _autosave?.FlushNow();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // There is no time and no place to show anything.
            Trace.TraceWarning("Could not write the recovery copy: {0}", ex.Message);
        }
    }

    /// <summary>Lets go of the recovery copy and keeps it, when this shell is replaced by another one in the same process.</summary>
    public virtual void ReleaseAutosave()
    {
        _autosave?.Dispose();
        _restoredCopy?.Dispose();
        _restoredCopy = null;
    }

    // The drawing is saved or given up, so nothing is left to recover.
    private void EndAutosave()
    {
        _autosave?.Stop();
        DeleteRestoredCopy();
    }

    private void DeleteRestoredCopy()
    {
        _restoredCopy?.Delete();
        _restoredCopy?.Dispose();
        _restoredCopy = null;
    }

    // Returns whether the start is done: a drawing was restored, or the app was left. A failure never blocks the start.
    private async Task<bool> TryRecoverAsync()
    {
        if (_recovery is null || _recoveryDialogs is null)
        {
            return false;
        }

        var candidates = new List<RecoveryCandidate>();
        try
        {
            candidates = await Task.Run(() => _recovery.ClaimOrphans().Select(Load).ToList());
            if (candidates.Count == 0)
            {
                return false;
            }

            var viewModel = new RecoveryViewModel(_localizer, candidates);
            await _recoveryDialogs.ShowAsync(viewModel);
            if (viewModel.Chosen is not { Content.Document: { } document } chosen)
            {
                return viewModel.IsAbandoned;
            }

            var header = chosen.Content.Header;
            _files.Restore(document, header?.Path, header?.FileHash);
            _restoredCopy = chosen.Copy;

            // The old copy goes only once the new one holds the drawing, so the work is never without one.
            if (_autosave is not null && await _autosave.WriteNowAsync())
            {
                DeleteRestoredCopy();
            }

            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await ReportFailureAsync();
            return false;
        }
        finally
        {
            foreach (var candidate in candidates.Where(c => c.Copy != _restoredCopy))
            {
                candidate.Copy.Dispose();
            }
        }
    }

    private static RecoveryCandidate Load(IOrphanedCopy copy)
    {
        try
        {
            return new RecoveryCandidate(copy, RecoveryFile.Read(copy.Read()));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            return new RecoveryCandidate(copy, new RecoveryContent(null, null));
        }
    }
}
