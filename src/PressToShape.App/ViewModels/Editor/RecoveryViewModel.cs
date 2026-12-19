using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>A copy that can be offered: the hold on it and what was read from it.</summary>
internal sealed record RecoveryCandidate(IOrphanedCopy Copy, RecoveryContent Content);

/// <summary>One row of the recovery dialog.</summary>
internal sealed class RecoveryEntryViewModel(
    string name, string writtenAt, bool isReadable, Action restore, Action discard)
{
    /// <summary>The file name of the drawing, or the word for "Untitled".</summary>
    public string Name { get; } = name;

    /// <summary>When the copy was written, or an empty text if that is not known.</summary>
    public string WrittenAt { get; } = writtenAt;

    /// <summary>Whether the copy can be restored. An unreadable one can only be discarded.</summary>
    public bool IsReadable { get; } = isReadable;

    public IRelayCommand RestoreCommand { get; } = new RelayCommand(restore, () => isReadable);

    public IRelayCommand DiscardCommand { get; } = new RelayCommand(discard);
}

/// <summary>
/// The content of the recovery dialog: the copies that are waiting, newest first. It ends with a chosen copy, with nothing when no
/// restorable copy is left, or abandoned when the app is left while it is open.
/// </summary>
internal sealed partial class RecoveryViewModel : LocalizedViewModel
{
    private readonly List<RecoveryCandidate> _candidates;

    public RecoveryViewModel(ILocalizer localizer, IEnumerable<RecoveryCandidate> candidates)
        : base(localizer)
    {
        ArgumentNullException.ThrowIfNull(candidates);

        _candidates = [.. candidates.OrderByDescending(c => c.Content.Header?.WrittenAt ?? DateTimeOffset.MinValue)];
        Fill();
    }

    /// <summary>Raised when the dialog should close.</summary>
    public event EventHandler? CloseRequested;

    public ObservableCollection<RecoveryEntryViewModel> Entries { get; } = [];

    /// <summary>The copy to restore, or <c>null</c>.</summary>
    public RecoveryCandidate? Chosen { get; private set; }

    /// <summary>Whether the app is being left, so nothing else is to happen.</summary>
    public bool IsAbandoned { get; private set; }

    /// <summary>Whether the dialog may be closed: nothing that could be restored is left.</summary>
    public bool CanClose => _candidates.All(c => c.Content.Document is null);

    /// <summary>Whether the dialog may go away now.</summary>
    public bool IsDone => CanClose || Chosen is not null || IsAbandoned;

    /// <summary>Ends the dialog because the app is left. Every copy stays.</summary>
    public void Abandon()
    {
        IsAbandoned = true;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand(CanExecute = nameof(CanClose))]
    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);

    protected override void OnLanguageRefreshed() => Fill();

    private void Fill()
    {
        Entries.Clear();
        foreach (var candidate in _candidates)
        {
            var header = candidate.Content.Header;
            Entries.Add(new RecoveryEntryViewModel(
                header?.Name ?? Localizer.T("Untitled"),
                header?.WrittenAt.ToLocalTime().ToString("g", Localizer.Culture) ?? string.Empty,
                candidate.Content.Document is not null,
                () => Restore(candidate),
                () => Discard(candidate)));
        }
    }

    private void Restore(RecoveryCandidate candidate)
    {
        Chosen = candidate;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Discard(RecoveryCandidate candidate)
    {
        candidate.Copy.Delete();
        _candidates.Remove(candidate);
        Fill();
        OnPropertyChanged(nameof(CanClose));
        CloseCommand.NotifyCanExecuteChanged();
        if (_candidates.Count == 0)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
