using System.Linq;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

// Files dropped onto the canvas. The view only passes the files and the point on, the view model decides.
public partial class CanvasAreaView
{
    private void AttachDrop()
    {
        DragDrop.SetAllowDrop(Viewport, true);
        Viewport.AddHandler(DragDrop.DragOverEvent, OnViewportDragOver);
        Viewport.AddHandler(DragDrop.DropEvent, OnViewportDrop);
    }

    private void OnViewportDragOver(object? sender, DragEventArgs e)
    {
        var accepts = e.DataTransfer.Contains(DataFormat.File) && DataContext is CanvasAreaViewModel { CanDropPictures: true };
        e.DragEffects = accepts ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    // Every file is passed on, so that what is no picture is named to the user.
    private async void OnViewportDrop(object? sender, DragEventArgs e)
    {
        e.Handled = true;
        if (DataContext is not CanvasAreaViewModel viewModel || e.DataTransfer.TryGetFiles() is not { } items)
        {
            return;
        }

        var position = e.GetPosition(Viewport);
        var sources = items.OfType<IStorageFile>().Select(PickedPictures.Source).ToList();
        await viewModel.DropPicturesAsync(sources, position.X, position.Y);
    }
}
