using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PressToShape.App.Views;

/// <summary>The message and the buttons of a message dialog. Shown in a window on the desktop and over the layout on a platform without windows.</summary>
public partial class MessageDialogView : UserControl
{
    public MessageDialogView()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (Input.IsVisible)
        {
            Input.Focus();
            Input.SelectAll();
        }
    }
}
