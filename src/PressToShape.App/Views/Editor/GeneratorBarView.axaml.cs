using System;
using Avalonia.Controls;
using Avalonia.Input;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

/// <summary>The floating bar of a generator. It reports its size and keeps its pointer input from the canvas under it.</summary>
public partial class GeneratorBarView : UserControl
{
    public GeneratorBarView()
    {
        InitializeComponent();
        SizeChanged += (_, _) => Report();
        DataContextChanged += (_, _) => Report();
        PointerPressed += OnPointerHandled;
        PointerReleased += OnPointerHandled;
        PointerMoved += OnPointerHandled;
    }

    private void Report()
    {
        if (DataContext is GeneratorBarViewModel bar && Bounds.Width > 0)
        {
            bar.SetSize(Bounds.Width, Bounds.Height);
        }
    }

    private static void OnPointerHandled(object? sender, PointerEventArgs e) => e.Handled = true;
}
