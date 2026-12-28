using System;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>What the settings bar is about.</summary>
internal enum BarContentType
{
    None,
    Node,
    Brush,
    Sketch,
    Eraser,
    Knife,
    Text,
    Object,
    NextShape,
}

/// <summary>
/// The settings bar of the tablet: the few settings that fit what is selected or which tool is active. Values and rules are those of the
/// <see cref="PropertiesViewModel"/> and the <see cref="NodeEditor"/>; this class only decides what is shown.
/// </summary>
internal sealed partial class SettingsBarViewModel : ViewModelBase
{
    private readonly EditorState _state;
    private readonly TabletPanelViewModel _panel;
    private readonly CanvasAreaViewModel _canvas;
    private readonly NodeEditor _nodes;

    public SettingsBarViewModel(EditorState state, PropertiesViewModel properties, TabletPanelViewModel panel, CanvasAreaViewModel canvas)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        Properties = properties ?? throw new ArgumentNullException(nameof(properties));
        _panel = panel ?? throw new ArgumentNullException(nameof(panel));
        _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        _nodes = new NodeEditor(state);

        StrokeWidth = new BarNumberViewModel(properties, properties.StrokeWidth, SliderTargetType.StrokeWidth, 0, 100, " px");
        Opacity = new BarNumberViewModel(properties, properties.OpacityPercent, SliderTargetType.Opacity, 0, 100, " %");
        FontSize = new BarNumberViewModel(properties, properties.FontSize, SliderTargetType.FontSize, 6, 200, string.Empty);
        BrushWidth = new BarNumberViewModel(properties, properties.BarBrushWidth, SliderTargetType.BrushWidth, BrushPreferences.MinWidth, BrushPreferences.MaxWidth, " px");
        Smoothing = new BarNumberViewModel(properties, properties.BrushSmoothing, SliderTargetType.BrushSmoothing, 0, BrushPreferences.MaxSmoothing, " %");

        EraserSize = new BarNumberViewModel(properties, properties.EraserSize, SliderTargetType.EraserSize, CutPreferences.MinWidth, CutPreferences.MaxWidth, " px");
        KnifeGap = new BarNumberViewModel(properties, properties.KnifeGap, SliderTargetType.KnifeGap, 0, CutPreferences.MaxGap, " px");
        SketchSize = new BarNumberViewModel(properties, properties.SketchSize, SliderTargetType.SketchSize, SketchPreferences.MinSize, SketchPreferences.MaxPencilSize, " px");

        // The bar lives as long as the shell, so the subscriptions are never removed.
        _state.PropertyChanged += OnStateChanged;
        _canvas.PropertyChanged += (_, e) => RefreshOn(e, nameof(CanvasAreaViewModel.IsPointerDown));
        if (_canvas.Ring is { } ring)
        {
            ring.PropertyChanged += (_, e) => RefreshOn(e, nameof(RingMenuViewModel.IsOpen));
        }

        if (_canvas.SimplifyBar is { } simplify)
        {
            simplify.PropertyChanged += (_, _) => Refresh();
        }

        Refresh();
    }

    /// <summary>Raised when the bar is about something else, so an open popup no longer fits.</summary>
    public event EventHandler? ContextChanged;

    public PropertiesViewModel Properties { get; }

    public BarNumberViewModel StrokeWidth { get; }

    public BarNumberViewModel Opacity { get; }

    public BarNumberViewModel FontSize { get; }

    public BarNumberViewModel BrushWidth { get; }

    public BarNumberViewModel Smoothing { get; }

    public BarNumberViewModel SketchSize { get; }

    public BarNumberViewModel EraserSize { get; }

    public BarNumberViewModel KnifeGap { get; }

    [ObservableProperty] public partial BarContentType Content { get; private set; }

    [ObservableProperty] public partial bool IsVisible { get; private set; }

    /// <summary>Whether the buttons can be used: not while a task on the canvas runs.</summary>
    [ObservableProperty] public partial bool IsEnabled { get; private set; }

    // The color buttons at the bottom of the tool column. They are set in Refresh, so they hold still with the column.
    [ObservableProperty] public partial bool ShowFillColor { get; private set; }

    [ObservableProperty] public partial bool ShowStrokeColor { get; private set; }

    [ObservableProperty] public partial bool ShowBrushColor { get; private set; }

    [ObservableProperty] public partial bool ShowSketchColor { get; private set; }

    public bool ShowNode => Content == BarContentType.Node;

    public bool ShowBrush => Content == BarContentType.Brush;

    public bool ShowText => Content == BarContentType.Text;

    public bool ShowSketch => Content == BarContentType.Sketch;

    public bool ShowEraser => Content == BarContentType.Eraser;

    public bool ShowKnife => Content == BarContentType.Knife;

    public bool ShowStrokeWidth => Content is BarContentType.Object or BarContentType.NextShape && OffersColors;

    public bool ShowOpacity => Content == BarContentType.Object && Properties.ShowAppearance;

    public bool IsCorner => _nodes.TypeOfSelection == NodeType.Corner;

    public bool IsSmooth => _nodes.TypeOfSelection == NodeType.Smooth;

    public bool IsSymmetric => _nodes.TypeOfSelection == NodeType.Symmetric;

    private bool OffersColors => Properties.ShowAppearance && Properties.ShowFillAndStroke;

    private bool HasNodes => _nodes.HasEditableNodes;

    private bool CanChangeSegment => _nodes.CanChangeSegment;

    /// <summary>Whether the selected nodes can be merged, which the Merge button opens its choices for.</summary>
    public bool CanMerge => _nodes.CanMerge;

    [RelayCommand(CanExecute = nameof(CanMerge))]
    private void MergeAtFirst() => _nodes.Merge(MergeTargetType.First);

    [RelayCommand(CanExecute = nameof(CanMerge))]
    private void MergeInMiddle() => _nodes.Merge(MergeTargetType.Middle);

    [RelayCommand(CanExecute = nameof(CanMerge))]
    private void MergeAtLast() => _nodes.Merge(MergeTargetType.Last);

    /// <summary>Opens the panel at the section that has the rest of what the bar shows.</summary>
    [RelayCommand]
    private void More()
    {
        var section = Content switch
        {
            BarContentType.Node => PropertiesSection.Node,
            BarContentType.Brush => PropertiesSection.Brush,
            BarContentType.Sketch => PropertiesSection.Sketch,
            BarContentType.Eraser => PropertiesSection.Eraser,
            BarContentType.Knife => PropertiesSection.Knife,
            BarContentType.Text => PropertiesSection.Text,
            _ => PropertiesSection.Appearance,
        };
        _panel.Open(InspectorTab.Properties);
        Properties.Reveal(section);
    }

    [RelayCommand(CanExecute = nameof(HasNodes))]
    private void MakeCorner() => _nodes.SetType(NodeType.Corner);

    [RelayCommand(CanExecute = nameof(HasNodes))]
    private void MakeSmooth() => _nodes.SetType(NodeType.Smooth);

    [RelayCommand(CanExecute = nameof(HasNodes))]
    private void MakeSymmetric() => _nodes.SetType(NodeType.Symmetric);

    [RelayCommand(CanExecute = nameof(CanChangeSegment))]
    private void Straighten() => _nodes.StraightenSelectedSegment();

    [RelayCommand(CanExecute = nameof(CanChangeSegment))]
    private void Curve() => _nodes.CurveSelectedSegment();

    [RelayCommand(CanExecute = nameof(HasNodes))]
    private void DeleteNodes() => _nodes.DeleteSelected();

    partial void OnContentChanged(BarContentType value) => ContextChanged?.Invoke(this, EventArgs.Empty);

    private void RefreshOn(PropertyChangedEventArgs e, string property)
    {
        if (e.PropertyName == property)
        {
            Refresh();
        }
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorState.ActiveTool):
            case nameof(EditorState.SelectedShapeIds):
                Refresh();
                ContextChanged?.Invoke(this, EventArgs.Empty);
                break;
            case nameof(EditorState.Document):
            case nameof(EditorState.SelectedNodes):
            case nameof(EditorState.TextEdit):
            case nameof(EditorState.Crop):
            case nameof(EditorState.IsDragInProgress):
            case nameof(EditorState.IsSketchLayerActive):
                Refresh();
                break;
        }
    }

    private BarContentType Fitting()
    {
        var tool = _state.ActiveTool;
        if (tool is Tool.Node or Tool.DirectSelect && _nodes.HasEditableNodes)
        {
            return BarContentType.Node;
        }

        if (tool == Tool.Brush)
        {
            return BarContentType.Brush;
        }

        if (tool == Tool.Eraser)
        {
            return BarContentType.Eraser;
        }

        if (tool == Tool.Knife)
        {
            return BarContentType.Knife;
        }

        if (tool is Tool.Pencil or Tool.SketchEraser or Tool.Fill)
        {
            return BarContentType.Sketch;
        }

        var leaves = SelectionQueries.SelectedLeaves(_state.Document, _state.SelectedShapeIds).ToList();
        if (_state.TextEdit is not null || (tool == Tool.Text && !_state.HasSelection) || (leaves.Count > 0 && leaves.All(shape => shape is TextShape)))
        {
            return BarContentType.Text;
        }

        if (_state.HasSelection)
        {
            return BarContentType.Object;
        }

        return tool is Tool.Rectangle or Tool.Ellipse or Tool.Pen ? BarContentType.NextShape : BarContentType.None;
    }

    // The tool comes first, the content second.
    private void RefreshColors()
    {
        var tool = _state.ActiveTool;
        var isSketch = tool is Tool.Pencil or Tool.Fill || (tool is Tool.Lasso or Tool.Hand && _state.IsSketchLayerActive);
        var isVector = !isSketch && tool is not (Tool.Brush or Tool.SketchEraser) && Properties.ColorsApply;

        ShowBrushColor = tool == Tool.Brush;
        ShowSketchColor = isSketch;
        ShowFillColor = isVector;
        ShowStrokeColor = isVector && Content != BarContentType.Text;
    }

    // Whether the column would hold more than the More button. A child of a live shape, for one, has no setting.
    private bool HasSettings() => Content switch
    {
        BarContentType.None => false,
        BarContentType.Sketch => Properties.ShowSketchSize,
        BarContentType.Object => Properties.ShowAppearance,
        BarContentType.NextShape => OffersColors,
        _ => true,
    };

    private void Refresh()
    {
        IsEnabled = _state.Crop is null && _canvas.SimplifyBar?.IsVisible != true && _canvas.Ring?.IsOpen != true;

        // Nothing may blink or move while the user draws or drags, so the bar catches up afterwards.
        if (_canvas.IsPointerDown || _state.IsDragInProgress)
        {
            return;
        }

        Content = Fitting();

        RefreshColors();
        IsVisible = HasSettings();

        foreach (var name in (string[])[nameof(ShowNode), nameof(ShowBrush), nameof(ShowSketch), nameof(ShowEraser), nameof(ShowKnife), nameof(ShowText), nameof(ShowStrokeWidth), nameof(ShowOpacity),
            nameof(IsCorner), nameof(IsSmooth), nameof(IsSymmetric), nameof(CanMerge)])
        {
            OnPropertyChanged(name);
        }

        MakeCornerCommand.NotifyCanExecuteChanged();
        MakeSmoothCommand.NotifyCanExecuteChanged();
        MakeSymmetricCommand.NotifyCanExecuteChanged();
        StraightenCommand.NotifyCanExecuteChanged();
        CurveCommand.NotifyCanExecuteChanged();
        DeleteNodesCommand.NotifyCanExecuteChanged();
        MergeAtFirstCommand.NotifyCanExecuteChanged();
        MergeInMiddleCommand.NotifyCanExecuteChanged();
        MergeAtLastCommand.NotifyCanExecuteChanged();
    }
}
