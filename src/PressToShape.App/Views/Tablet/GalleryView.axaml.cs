using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The gallery of the tablet layout. The code-behind has view-only jobs: the "⋮" button opens the menu that a long press opens too, the
/// release that ends a long press does not open the drawing, and in select mode a tap ticks a tile, which then has no menu.
/// </summary>
public partial class GalleryView : UserControl
{
    private bool _menuOpenedByPress;

    public GalleryView()
    {
        InitializeComponent();

        AddHandler(PointerPressedEvent, (_, _) => _menuOpenedByPress = false, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(ContextRequestedEvent, OnContextRequested, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    // Handled here, on the way down, the tile never opens its menu.
    private void OnContextRequested(object? sender, ContextRequestedEventArgs e)
    {
        if (DataContext is GalleryViewModel { IsSelecting: true })
        {
            e.Handled = true;
        }
        else
        {
            _menuOpenedByPress = true;
        }
    }

    private void OnTileClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: GalleryItemViewModel item })
        {
            return;
        }

        if (item.IsSelecting)
        {
            item.IsSelected = !item.IsSelected;
        }
        else if (!_menuOpenedByPress && item.OpenCommand.CanExecute(null))
        {
            item.OpenCommand.Execute(null);
        }
    }

    private void OnMoreClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { Parent: Control { ContextFlyout: { } menu } } button)
        {
            menu.ShowAt(button);
        }
    }
}
