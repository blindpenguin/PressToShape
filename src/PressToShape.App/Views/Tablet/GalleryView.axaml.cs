using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The gallery of the tablet layout. The code-behind has view-only jobs: the "⋮" button opens the menu that a long press opens too, and the
/// release that ends a long press does not open the drawing.
/// </summary>
public partial class GalleryView : UserControl
{
    private bool _menuOpenedByPress;

    public GalleryView()
    {
        InitializeComponent();

        AddHandler(PointerPressedEvent, (_, _) => _menuOpenedByPress = false, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(ContextRequestedEvent, (_, _) => _menuOpenedByPress = true, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    private void OnTileClick(object? sender, RoutedEventArgs e)
    {
        if (!_menuOpenedByPress && sender is Control { DataContext: GalleryItemViewModel item } && item.OpenCommand.CanExecute(null))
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
