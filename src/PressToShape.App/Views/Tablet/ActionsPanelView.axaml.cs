using System;
using System.ComponentModel;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Views.Tablet;

/// <summary>The actions panel. The only thing it does itself is to scroll back to the top when it is opened or another tab is chosen.</summary>
public partial class ActionsPanelView : UserControl
{
    private INotifyPropertyChanged? _model;

    public ActionsPanelView() => InitializeComponent();

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (_model is not null)
        {
            _model.PropertyChanged -= OnModelChanged;
        }

        _model = DataContext as ActionsPanelViewModel;
        if (_model is not null)
        {
            _model.PropertyChanged += OnModelChanged;
        }
    }

    private void OnModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ActionsPanelViewModel.CurrentTab) or nameof(ActionsPanelViewModel.IsOpen))
        {
            Scroller.Offset = default;
        }
    }
}
