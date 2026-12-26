using System;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>State of the inspector: the selected tab and the view models of its tabs.</summary>
internal sealed partial class InspectorViewModel : ViewModelBase
{
    /// <param name="state">The editor state.</param>
    /// <param name="localizer">The translator.</param>
    /// <param name="editor">The editor for the Properties tab. The shell passes the one it shares with the menus and the canvas.</param>
    /// <param name="objects">The editor for the objects of the Layers tab. The shell passes the one it shares with the menus.</param>
    /// <param name="layers">The editor for the layers of the Layers tab. The shell passes the one it shares with the menus.</param>
    /// <param name="textMeasurer">Measures texts, so a point text follows a change of its font. Without one its box stays as it is.</param>
    /// <param name="fonts">The font families to choose from. Without one the font list is empty.</param>
    /// <param name="paths">The commands behind the Path Operations buttons of the Properties tab. The shell passes the ones it shares with the menus.</param>
    /// <param name="liveShapes">The editor for the mode of a child of a live shape. The shell passes the one it shares with the menus.</param>
    /// <param name="objectCommands">The commands behind the rotate, flip, align and distribute buttons of the Properties tab. The shell passes the ones it shares with the menus.</param>
    /// <param name="maskCommands">The commands behind the Mask button of the Properties tab. The shell passes the ones it shares with the menus.</param>
    public InspectorViewModel(EditorState state, ILocalizer localizer, SelectionEditor? editor = null, ObjectEditor? objects = null, LayerEditor? layers = null, PathMenuCommands? paths = null, ITextMeasurer? textMeasurer = null, IFontCatalog? fonts = null, LiveShapeEditor? liveShapes = null, ObjectMenuCommands? objectCommands = null, GeneratorEditor? generators = null, MirrorEditor? mirrors = null, MaskEditor? masks = null, MaskMenuCommands? maskCommands = null, PaletteMenuCommands? paletteCommands = null)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(localizer);

        Properties = new PropertiesViewModel(state, editor ?? new SelectionEditor(state), localizer, objects, paths, textMeasurer, fonts, liveShapes, objectCommands, generators, mirrors, masks, maskCommands, paletteCommands);
        Layers = new LayersViewModel(state, objects ?? new ObjectEditor(state), localizer, layers);
        History = new HistoryViewModel(state, localizer);
    }

    public PropertiesViewModel Properties { get; }

    public LayersViewModel Layers { get; }

    public HistoryViewModel History { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedTabIndex))]
    public partial InspectorTab SelectedTab { get; set; } = InspectorTab.Properties;

    /// <summary>
    /// The selected tab as an index, for binding to the tab strip of the desktop inspector, which starts at Layers: Properties has its own panel there.
    /// Out-of-range values are ignored.
    /// </summary>
    public int SelectedTabIndex
    {
        get => Math.Max(0, (int)SelectedTab - (int)InspectorTab.Layers);
        set
        {
            var tab = InspectorTab.Layers + value;
            if (value >= 0 && Enum.IsDefined(tab))
            {
                SelectedTab = tab;
            }
        }
    }

    public void ShowTab(InspectorTab tab) => SelectedTab = tab;
}
