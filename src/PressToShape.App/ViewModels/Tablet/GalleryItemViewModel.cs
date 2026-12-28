using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>One tile of the gallery: a drawing with its picture and what can be done with it.</summary>
internal sealed partial class GalleryItemViewModel : ViewModelBase
{
    private readonly ILocalizer _localizer;

    public GalleryItemViewModel(
        ILocalizer localizer,
        DrawingEntry entry,
        string name,
        Func<GalleryItemViewModel, Task> open,
        Func<GalleryItemViewModel, Task> rename,
        Func<GalleryItemViewModel, Task> duplicate,
        Func<GalleryItemViewModel, Task> saveCopy,
        Func<GalleryItemViewModel, Task> delete)
    {
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        ArgumentNullException.ThrowIfNull(entry);
        Id = entry.Id;
        ChangedAt = entry.ChangedAt;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        OpenCommand = new AsyncRelayCommand(() => open(this), () => IsReadable);
        RenameCommand = new AsyncRelayCommand(() => rename(this), () => IsReadable);
        DuplicateCommand = new AsyncRelayCommand(() => duplicate(this), () => IsReadable);
        SaveCopyCommand = new AsyncRelayCommand(() => saveCopy(this), () => IsReadable);
        DeleteCommand = new AsyncRelayCommand(() => delete(this));
        IsReadable = entry.IsReadable;
    }

    public Guid Id { get; }

    public DateTimeOffset ChangedAt { get; }

    public string Name { get; }

    /// <summary>The date and time of the last change, in the way of the chosen language.</summary>
    public string DateText => ChangedAt == default ? string.Empty : ChangedAt.ToLocalTime().ToString("g", _localizer.Culture);

    /// <summary>The thumbnail as PNG, or <c>null</c> while there is none.</summary>
    [ObservableProperty]
    public partial byte[]? Thumbnail { get; set; }

    /// <summary>A drawing that cannot be read can only be deleted.</summary>
    [ObservableProperty]
    public partial bool IsReadable { get; set; }

    /// <summary>Whether the gallery is in select mode, where a tile has no menu.</summary>
    [ObservableProperty]
    public partial bool IsSelecting { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AccessibleName))]
    public partial bool IsSelected { get; set; }

    /// <summary>What a screen reader says for the tile.</summary>
    public string AccessibleName => IsSelected ? string.Format(_localizer.Culture, _localizer.T("{0}, selected"), Name) : Name;

    public IAsyncRelayCommand OpenCommand { get; }

    public IAsyncRelayCommand RenameCommand { get; }

    public IAsyncRelayCommand DuplicateCommand { get; }

    public IAsyncRelayCommand SaveCopyCommand { get; }

    public IAsyncRelayCommand DeleteCommand { get; }

    /// <summary>The language changed: the date is written differently.</summary>
    public void RefreshTexts()
    {
        OnPropertyChanged(nameof(DateText));
        OnPropertyChanged(nameof(AccessibleName));
    }

    partial void OnIsReadableChanged(bool value)
    {
        OpenCommand.NotifyCanExecuteChanged();
        RenameCommand.NotifyCanExecuteChanged();
        DuplicateCommand.NotifyCanExecuteChanged();
        SaveCopyCommand.NotifyCanExecuteChanged();
    }
}
