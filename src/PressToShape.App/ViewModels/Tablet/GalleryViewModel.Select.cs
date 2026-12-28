using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Select mode: drawings are ticked, and the ticked ones are deleted together.</summary>
internal sealed partial class GalleryViewModel
{
    /// <summary>Whether a tap ticks a drawing instead of opening it.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSelect))]
    public partial bool IsSelecting { get; private set; }

    public bool CanSelect => !IsSelecting && !IsEmpty;

    public int SelectedCount => Items.Count(item => item.IsSelected);

    public string SelectionText => string.Format(Localizer.Culture, Localizer.T("{0} selected"), SelectedCount);

    [RelayCommand]
    private void Select() => SetSelecting(true);

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var item in Items)
        {
            item.IsSelected = true;
        }
    }

    [RelayCommand]
    private void CancelSelection() => SetSelecting(false);

    private bool HasSelected() => SelectedCount > 0;

    [RelayCommand(CanExecute = nameof(HasSelected))]
    private async Task DeleteSelectedAsync()
    {
        var chosen = Items.Where(item => item.IsSelected).ToList();
        var question = chosen.Count == 1
            ? MessageDialogViewModel.ForDeleteDrawing(Localizer, chosen[0].Name)
            : MessageDialogViewModel.ForDeleteDrawings(Localizer, chosen.Count);
        if (await _questions.ShowAsync(question) != 1)
        {
            return;
        }

        var ids = chosen.Select(item => item.Id).ToHashSet();
        SetSelecting(false);

        // Each one is tried, and the first failure is reported after the others.
        ExceptionDispatchInfo? failure = null;
        void Try(Action delete)
        {
            try
            {
                delete();
            }
            catch (Exception ex) when (IsStorageFailure(ex) || ex is InvalidDataException)
            {
                failure ??= ExceptionDispatchInfo.Capture(ex);
            }
        }

        var copies = _copies.Where(held => ids.Contains(held.Id)).ToList();
        foreach (var held in copies)
        {
            Try(() =>
            {
                held.Copy.Copy.Delete();
                held.Copy.Copy.Dispose();
                _copies.Remove(held);
            });
            ids.Remove(held.Id);
        }

        await ChangeLibraryAsync(() =>
        {
            foreach (var id in ids)
            {
                Try(() => _library.Delete(id));
            }

            failure?.Throw();
        });
    }

    partial void OnIsOpenChanged(bool value) => SetSelecting(false);

    private void SetSelecting(bool selecting)
    {
        IsSelecting = selecting;
        foreach (var item in Items)
        {
            item.IsSelecting = selecting;
            item.IsSelected = false;
        }

        NotifySelectionChanged();
    }

    private HashSet<Guid> TickedIds() => Items.Where(item => item.IsSelected).Select(item => item.Id).ToHashSet();

    // A listing while selecting, such as for a drawing another app sent, keeps the ticks.
    private void Show(GalleryItemViewModel item, HashSet<Guid> ticked)
    {
        item.IsSelecting = IsSelecting;
        item.IsSelected = ticked.Contains(item.Id);
        item.PropertyChanged += OnItemChanged;
        Items.Add(item);
    }

    private void OnItemChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GalleryItemViewModel.IsSelected))
        {
            NotifySelectionChanged();
        }
    }

    private void NotifyItemsChanged()
    {
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(CanSelect));
        NotifySelectionChanged();
    }

    private void NotifySelectionChanged()
    {
        OnPropertyChanged(nameof(SelectedCount));
        OnPropertyChanged(nameof(SelectionText));
        DeleteSelectedCommand.NotifyCanExecuteChanged();
    }
}
