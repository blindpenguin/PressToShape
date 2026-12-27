using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;

namespace PressToShape.App.ViewModels.Tablet;

// Pictures that another app shared. They go into the open drawing, or become one new drawing. They wait while the layout is starting,
// a dialog is open, a drawing is being switched or something is being dragged.
internal sealed partial class TabletShellViewModel
{
    private IIncomingQueue<PictureSource>? _incoming;
    private IIncomingQueue<SharedDrawing>? _incomingDrawings;
    private IPictureImporter _importer = null!;
    private readonly ICamera? _camera;
    private bool _ready;

    /// <summary>Done when the pictures that arrived last were dealt with, or are left waiting.</summary>
    public Task Receiving { get; private set; } = Task.CompletedTask;

    private bool CanTakePhoto() => Images.CanImport;

    // The photo goes into the open drawing like an imported picture.
    [RelayCommand(CanExecute = nameof(CanTakePhoto))]
    private Task<bool> TakePhotoAsync() =>
        GuardAsync(async () =>
        {
            Canvas.CommitTextEditCommand.Execute(null);
            State.CancelCrop();
            if (_camera is not null && await _camera.TakePhotoAsync() is { } photo && !Gallery.IsOpen)
            {
                await Images.ImportAsync([photo with { Name = _localizer.T("Photo") }]);
            }

            return false;
        });

    private void AttachIncoming(IIncomingQueue<PictureSource>? incoming, IPictureImporter? importer)
    {
        _incoming = incoming;
        _importer = importer ?? new PictureImporter();
        if (incoming is not null)
        {
            incoming.Arrived += OnIncomingArrived;
        }

        // The hosts and the state live as long as the shell. The queue may live longer, see ReleaseAutosave.
        foreach (var host in new INotifyPropertyChanged[] { Dialogs, SettingsHost, NewDocumentHost, ExportHost, DocumentSettingsHost, Gallery.RenameHost })
        {
            host.PropertyChanged += (_, _) => ReceiveWaiting();
        }

        State.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(EditorState.IsDragInProgress))
            {
                ReceiveWaiting();
            }
        };
    }

    private void AttachIncomingDrawings(IIncomingQueue<SharedDrawing>? drawings)
    {
        _incomingDrawings = drawings;
        if (drawings is not null)
        {
            drawings.Arrived += OnIncomingArrived;
        }
    }

    private void DetachIncoming()
    {
        if (_incomingDrawings is not null)
        {
            _incomingDrawings.Arrived -= OnIncomingArrived;
            _incomingDrawings = null;
        }


        if (_incoming is not null)
        {
            _incoming.Arrived -= OnIncomingArrived;
            _incoming = null;
        }
    }

    private void OnIncomingArrived(object? sender, EventArgs e) => ReceiveWaiting();

    private bool CanReceive =>
        _ready && !_switching && !State.IsDragInProgress
        && !Dialogs.IsOpen && !SettingsHost.IsOpen && !NewDocumentHost.IsOpen && !ExportHost.IsOpen && !DocumentSettingsHost.IsOpen
        && !Gallery.RenameHost.IsOpen;

    private void ReceiveWaiting()
    {
        if (!CanReceive)
        {
            return;
        }

        // Drawings first. Pictures that wait too are taken after the switch, and go into the drawing that is open then.
        if (_incomingDrawings is { HasItems: true } drawings)
        {
            Receiving = ReceiveDrawingsAsync(drawings.Take());
        }
        else if (_incoming is { HasItems: true } pictures)
        {
            Receiving = ReceiveAsync(pictures.Take());
        }
    }

    // Each file becomes a copy in the gallery, as with Import, and the first one is opened.
    private Task<bool> ReceiveDrawingsAsync(IReadOnlyList<SharedDrawing> drawings) =>
        GuardAsync(async () =>
        {
            await SwitchAsync(async () =>
            {
                Actions.Close();
                Panel.Close();
                State.CancelCrop();

                // False if the open drawing cannot be saved and the user stays with it. The copies are made all the same.
                var canLeave = await SaveAndStopAsync();
                (Guid Id, string Name)? first = null;
                foreach (var drawing in drawings)
                {
                    var added = await Gallery.AddSharedDrawingAsync(drawing);
                    first ??= added;
                }

                if (!canLeave)
                {
                    return;
                }

                if (first is { } opened)
                {
                    await LoadDrawingAsync(opened.Id, opened.Name);
                }
                else
                {
                    Gallery.IsOpen = true;
                    await Gallery.RefreshAsync();
                }
            });
            return false;
        });

    private Task<bool> ReceiveAsync(IReadOnlyList<PictureSource> sources) =>
        GuardAsync(async () =>
        {
            await SwitchAsync(() => Gallery.IsOpen ? StartDrawingOfAsync(sources) : AddToDrawingAsync(sources));
            return false;
        });

    private async Task AddToDrawingAsync(IReadOnlyList<PictureSource> sources)
    {
        Canvas.CommitTextEditCommand.Execute(null);
        State.CancelCrop();
        Actions.Close();
        if (!Images.CanImport)
        {
            await _messages!.ShowErrorAsync(_localizer.T("The pictures were not added, because the active layer is locked or hidden."));
            return;
        }

        await Images.ImportAsync(sources);
    }

    // One drawing in the size of the first picture, with all of them, named after it.
    private async Task StartDrawingOfAsync(IReadOnlyList<PictureSource> sources)
    {
        var pictures = new List<PictureData>();
        var failures = new List<string>();
        Document? drawing = null;
        string? wanted = null;
        foreach (var source in sources)
        {
            var (picture, reason) = await ReadAsync(source);
            if (picture is null)
            {
                failures.Add($"{ImageImport.NameOf(_localizer, source)}: {reason}");
                continue;
            }

            var candidate = PaletteLibrary.ForNewDrawing(PictureDrawing.Create(_localizer.T("Layer 1"), [.. pictures, picture]), _palettes, _localizer);
            if (!await Task.Run(() => ProjectFile.Fits(candidate)))
            {
                failures.Add($"{ImageImport.NameOf(_localizer, source)}: {_localizer.T("The drawing would get too large to be saved.")}");
                continue;
            }

            pictures.Add(picture);
            drawing = candidate;
            wanted ??= Path.GetFileNameWithoutExtension(source.Name);
        }

        if (drawing is not null)
        {
            var name = string.IsNullOrWhiteSpace(wanted) ? Gallery.NextUntitledName() : Gallery.UniqueName(wanted);
            var id = await Task.Run(() => _library.Create(name, ProjectFile.Write(drawing)));
            FileService.Show(drawing);
            ShowDrawing(id, name);
        }

        if (failures.Count > 0)
        {
            await _messages!.ShowErrorAsync(_localizer.T("These pictures were not imported:") + "\n\n" + string.Join("\n", failures));
        }
    }

    private async Task<(PictureData? Picture, string? Reason)> ReadAsync(PictureSource source)
    {
        byte[] content;
        try
        {
            content = await source.Read();
        }
        catch (InvalidDataException)
        {
            return (null, ImageImport.ReasonOf(_localizer, PictureImportError.TooLarge));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            return (null, _localizer.T("The file cannot be read."));
        }

        var result = await _importer.ImportAsync(content);
        return result.Picture is { } picture ? (picture, null) : (null, ImageImport.ReasonOf(_localizer, result.Error!.Value));
    }
}
