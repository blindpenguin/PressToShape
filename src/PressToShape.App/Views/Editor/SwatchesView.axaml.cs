using Avalonia.Controls;

namespace PressToShape.App.Views.Editor;

/// <summary>The fill and stroke swatches with the swap and reset buttons. Used by the desktop tool column.</summary>
public partial class SwatchesView : UserControl
{
    public SwatchesView()
    {
        InitializeComponent();
    }

    private void OnFillFlyoutOpened(object? sender, System.EventArgs e) => FillPicker.Open();

    private void OnFillFlyoutClosed(object? sender, System.EventArgs e)
    {
        FillPicker.Close();
        CanvasFocus.RestoreAfterFlyout(FillSquare);
    }

    private void OnFillCloseRequested(object? sender, System.EventArgs e) => FillSquare.Flyout?.Hide();

    private void OnStrokeFlyoutOpened(object? sender, System.EventArgs e) => StrokePicker.Open();

    private void OnStrokeFlyoutClosed(object? sender, System.EventArgs e)
    {
        StrokePicker.Close();
        CanvasFocus.RestoreAfterFlyout(StrokeSquare);
    }

    private void OnStrokeCloseRequested(object? sender, System.EventArgs e) => StrokeSquare.Flyout?.Hide();
}
