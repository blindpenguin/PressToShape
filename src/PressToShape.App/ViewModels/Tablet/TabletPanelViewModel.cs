using System;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The panel of the tablet layout, which floats over the canvas and shows one of the inspector's tabs (Properties, Layers or History) while
/// it is open. A toolbar icon toggles it. The shown tab is kept in <see cref="InspectorViewModel.SelectedTab"/>, as on the desktop.
/// </summary>
internal sealed partial class TabletPanelViewModel : LocalizedViewModel, ICanvasPressGuard
{
    public TabletPanelViewModel(InspectorViewModel inspector, ILocalizer localizer)
        : base(localizer)
    {
        Inspector = inspector ?? throw new ArgumentNullException(nameof(inspector));
    }

    public InspectorViewModel Inspector { get; }

    /// <summary>The tab that is open, or nothing while the panel is closed.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOpen))]
    [NotifyPropertyChangedFor(nameof(IsShown))]
    [NotifyPropertyChangedFor(nameof(ShowsProperties))]
    [NotifyPropertyChangedFor(nameof(ShowsLayers))]
    [NotifyPropertyChangedFor(nameof(ShowsHistory))]
    [NotifyPropertyChangedFor(nameof(Title))]
    public partial InspectorTab? OpenTab { get; private set; }

    /// <summary>Whether the view should be built ahead. The view does it when the drawing is on the screen.</summary>
    [ObservableProperty] public partial bool IsPrepareRequested { get; private set; }

    /// <summary>Whether the Properties view is being laid out ahead: it is visible to the layout, but not to the eye or a finger.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsShown))]
    [NotifyPropertyChangedFor(nameof(ShowsProperties))]
    public partial bool IsPreparing { get; private set; }

    public bool IsOpen => OpenTab is not null;

    /// <summary>Whether the view is laid out: while open and while it is built ahead.</summary>
    public bool IsShown => IsOpen || IsPreparing;

    public bool ShowsProperties => IsPreparing || OpenTab == InspectorTab.Properties;

    public bool ShowsLayers => OpenTab == InspectorTab.Layers;

    public bool ShowsHistory => OpenTab == InspectorTab.History;

    private bool _prepared;

    /// <summary>The translated name of the open tab.</summary>
    public string Title => OpenTab switch
    {
        InspectorTab.Properties => Localizer.T(N("Properties")),
        InspectorTab.Layers => Localizer.T(N("Layers")),
        InspectorTab.History => Localizer.T(N("History")),
        _ => string.Empty,
    };

    // With these tools a press on the canvas adds something, so while the panel is open it only closes the panel. The other tools work on
    // what is there and are used together with the panel.
    public bool Claims(Tool tool) => IsOpen && tool is Tool.Pen or Tool.Brush or Tool.Rectangle or Tool.Ellipse or Tool.Text
        or Tool.Pencil or Tool.SketchEraser or Tool.Fill
        or Tool.Eraser or Tool.Knife or Tool.Scissors;

    void ICanvasPressGuard.Dismiss() => Close();

    /// <summary>The icon of a tab was tapped. The panel opens with that tab, shows it if another one was open, or closes if it was the open one.</summary>
    public void Toggle(InspectorTab tab)
    {
        if (OpenTab == tab)
        {
            Close();
            return;
        }

        Open(tab);
    }

    /// <summary>Opens the panel with a tab, or shows that tab if another one is open. Unlike <see cref="Toggle"/> it never closes.</summary>
    public void Open(InspectorTab tab)
    {
        EndPrepare();
        Inspector.ShowTab(tab);
        OpenTab = tab;
    }

    /// <summary>Asks for the Properties view to be built before it is first opened. It is built once while the app runs.</summary>
    public void RequestPrepare()
    {
        if (!_prepared)
        {
            IsPrepareRequested = true;
        }
    }

    /// <summary>Starts building ahead, if it was asked for. Nothing happens while the panel is open.</summary>
    public void BeginPrepare()
    {
        if (IsPrepareRequested && !IsOpen)
        {
            IsPreparing = true;
        }
    }

    /// <summary>The view was laid out.</summary>
    public void EndPrepare()
    {
        if (!IsPreparing)
        {
            return;
        }

        IsPreparing = false;
        IsPrepareRequested = false;
        _prepared = true;
    }

    /// <summary>Closes the panel. A number field that is still being typed in is applied first.</summary>
    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        Inspector.Properties.CommitPendingEdits();
        OpenTab = null;
    }
}
