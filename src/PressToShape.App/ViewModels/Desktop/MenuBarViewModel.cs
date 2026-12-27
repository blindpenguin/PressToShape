using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Desktop;

/// <summary>
/// The complete menu structure. The File actions, the Edit actions, the group, arrange, lock and hide items, the Layer menu, Quit, the zoom items, the Window items the languages and, where the layout passes them, the Help items have behavior.
/// Everything else has no command and is therefore disabled until its feature exists.
/// </summary>
internal sealed class MenuBarViewModel : ViewModelBase
{
    public MenuBarViewModel(
        EditorState state,
        IAppShutdown shutdown,
        ILocalizer localizer,
        Action<InspectorTab> showTab,
        PanelPreferences panels,
        Action fitToWindow,
        FileMenuCommands files,
        EditMenuCommands edit,
        ObjectMenuCommands objects,
        LayerMenuCommands layers,
        PathMenuCommands paths,
        RecentFiles recent,
        ICommand undo,
        ICommand redo,
        ICommand? preferences = null,
        LiveShapeMenuCommands? liveShapes = null,
        GeneratorMenuCommands? generators = null, GeneratorBarPreferences? bar = null, MirrorMenuCommands? mirrors = null, MaskMenuCommands? masks = null, HelpMenuCommands? help = null)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(shutdown);
        ArgumentNullException.ThrowIfNull(showTab);
        ArgumentNullException.ThrowIfNull(panels);
        ArgumentNullException.ThrowIfNull(fitToWindow);
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(edit);
        ArgumentNullException.ThrowIfNull(objects);
        ArgumentNullException.ThrowIfNull(layers);
        ArgumentNullException.ThrowIfNull(paths);
        liveShapes ??= LiveShapeMenuCommands.Disabled;
        generators ??= GeneratorMenuCommands.Disabled;
        mirrors ??= MirrorMenuCommands.Disabled;
        masks ??= MaskMenuCommands.Disabled;
        ArgumentNullException.ThrowIfNull(recent);
        ArgumentNullException.ThrowIfNull(undo);
        ArgumentNullException.ThrowIfNull(redo);

        var quit = new RelayCommand(shutdown.Shutdown);
        var zoomIn = new RelayCommand(state.ZoomIn);
        var zoomOut = new RelayCommand(state.ZoomOut);
        var actualSize = new RelayCommand(state.ZoomToActualSize);
        var fit = new RelayCommand(fitToWindow);
        RelayCommand ShowTab(InspectorTab tab) => new(() => showTab(tab));

        // Local helpers so the menu definition below stays compact. Every header is a message id marked with N(...).
        MenuItemViewModel Item(string header, string? gesture = null, ICommand? command = null) =>
            MenuItemViewModel.Item(localizer, header, gesture, command);
        MenuItemViewModel Submenu(string header, params MenuItemViewModel[] children) =>
            MenuItemViewModel.Submenu(localizer, header, children);
        MenuItemViewModel Separator() => MenuItemViewModel.Separator(localizer);

        // The switches of the View menu read the user settings and toggle them. They follow changes made elsewhere, such as the status bar.
        var snapping = state.Snapping;
        MenuItemViewModel Toggle(string header, string? gesture, Action toggle, Func<bool> isChecked) =>
            MenuItemViewModel.Toggle(localizer, header, gesture, new RelayCommand(toggle), isChecked);
        var showRulersItem = Toggle(N("Show _Rulers"), "Ctrl+R", () => snapping.ShowRulers = !snapping.ShowRulers, () => snapping.ShowRulers);
        var showGridItem = Toggle(N("Show _Grid"), null, () => snapping.ShowGrid = !snapping.ShowGrid, () => snapping.ShowGrid);
        var snapToGridItem = Toggle(N("_Snap to Grid"), null, () => snapping.SnapToGrid = !snapping.SnapToGrid, () => snapping.SnapToGrid);
        var snapToObjectsItem = Toggle(N("Snap to Ob_jects"), null, () => snapping.SnapToObjects = !snapping.SnapToObjects, () => snapping.SnapToObjects);
        var smartGuidesItem = Toggle(N("S_mart Guides"), null, () => snapping.SmartGuides = !snapping.SmartGuides, () => snapping.SmartGuides);
        var showGuidesItem = Toggle(N("Show G_uides"), null, () => snapping.ShowGuides = !snapping.ShowGuides, () => snapping.ShowGuides);
        var penOnlyItem = Toggle(N("Draw with the _Pen Only"), null, () => state.Pen.PenOnly = !state.Pen.PenOnly, () => state.Pen.PenOnly);
        state.Pen.Changed += (_, _) => penOnlyItem.RefreshChecked();
        MenuItemViewModel[] switches = [showRulersItem, showGridItem, snapToGridItem, snapToObjectsItem, smartGuidesItem, showGuidesItem];
        snapping.Changed += (_, _) =>
        {
            foreach (var item in switches)
            {
                item.RefreshChecked();
            }
        };

        var propertiesItem = Toggle(N("_Properties"), "F4", () => panels.ShowProperties = !panels.ShowProperties, () => panels.ShowProperties);
        panels.Changed += (_, _) => propertiesItem.RefreshChecked();
        var showProperties = new RelayCommand(() => panels.ShowProperties = true);
        var barItem = bar is null ? Item(N("Generator _Bar")) : Toggle(N("Generator _Bar"), null, () => bar.ShowBar = !bar.ShowBar, () => bar.ShowBar);
        if (bar is not null)
        {
            bar.Changed += (_, _) => barItem.RefreshChecked();
        }

        var recentItems = new ObservableCollection<MenuItemViewModel>();
        void RebuildRecent()
        {
            recentItems.Clear();
            foreach (var path in recent.Paths)
            {
                recentItems.Add(MenuItemViewModel.Fixed(localizer, FileNameOf(path), files.OpenRecent(path), Path.GetDirectoryName(path)));
            }

            if (recentItems.Count == 0)
            {
                recentItems.Add(Item(N("(No recent files)")));
            }
        }

        RebuildRecent();
        recent.Changed += (_, _) => RebuildRecent();

        Menus =
        [
            Submenu(N("_File"),
                Item(N("_New"), "Ctrl+N", files.New),
                Item(N("_Open…"), "Ctrl+O", files.Open),
                MenuItemViewModel.Submenu(localizer, N("Open _Recent"), recentItems),
                Separator(),
                Item(N("_Save"), "Ctrl+S", files.Save),
                Item(N("Save _As…"), "Ctrl+Shift+S", files.SaveAs),
                Item(N("Import _Image…"), null, files.ImportImage),
                Item(N("_Export…"), "Ctrl+E", files.Export),
                Separator(),
                Item(N("_Document Settings…"), command: files.DocumentSettings),
                Separator(),
                Item(N("_Quit"), "Ctrl+Q", quit)),
            Submenu(N("_Edit"),
                Item(N("_Undo"), "Ctrl+Z", undo),
                Item(N("_Redo"), "Ctrl+Shift+Z", redo),
                Separator(),
                Item(N("Cu_t"), "Ctrl+X", edit.Cut),
                Item(N("_Copy"), "Ctrl+C", edit.Copy),
                Item(N("_Paste"), "Ctrl+V", edit.Paste),
                Item(N("Paste in Plac_e"), "Ctrl+Shift+V", edit.PasteInPlace),
                Item(N("Cop_y Appearance"), "Ctrl+Alt+C", edit.CopyAppearance),
                Item(N("Paste Appeara_nce"), "Ctrl+Alt+V", edit.PasteAppearance),
                Item(N("_Duplicate"), "Ctrl+D", edit.Duplicate),
                Item(N("De_lete"), "Delete", edit.Delete),
                Separator(),
                Item(N("Select _All"), "Ctrl+A", edit.SelectAll),
                Item(N("De_select"), "Ctrl+Shift+A", edit.Deselect),
                Separator(),
                Item(N("Pre_ferences…"), command: preferences)),
            Submenu(N("_Object"),
                Submenu(N("_Transform"),
                    Item(N("Rotate 90° _Clockwise"), "Ctrl+]", objects.RotateClockwise),
                    Item(N("Rotate 90° C_ounterclockwise"), "Ctrl+[", objects.RotateCounterclockwise),
                    Item(N("Flip _Horizontal"), "Ctrl+Shift+H", objects.FlipHorizontal),
                    Item(N("Flip _Vertical"), command: objects.FlipVertical)),
                Submenu(N("Alig_n"),
                    Item(N("Align _Left"), command: objects.AlignLeft),
                    Item(N("Align _Center"), command: objects.AlignCenter),
                    Item(N("Align _Right"), command: objects.AlignRight),
                    Item(N("Align _Top"), command: objects.AlignTop),
                    Item(N("Align _Middle"), command: objects.AlignMiddle),
                    Item(N("Align _Bottom"), command: objects.AlignBottom),
                    Separator(),
                    Item(N("Distribute _Horizontally"), command: objects.DistributeHorizontally),
                    Item(N("Distribute _Vertically"), command: objects.DistributeVertically)),
                Submenu(N("_Arrange"),
                    Item(N("Bring to _Front"), "Home", objects.BringToFront),
                    Item(N("Bring F_orward"), "PageUp", objects.BringForward),
                    Item(N("Send _Backward"), "PageDown", objects.SendBackward),
                    Item(N("Send to Bac_k"), "End", objects.SendToBack)),
                Separator(),
                Item(N("Crop _Image"), null, objects.CropImage),
                Separator(),
                Item(N("_Group"), "Ctrl+G", objects.Group),
                Item(N("_Ungroup"), "Ctrl+Shift+G", objects.Ungroup),
                Separator(),
                Item(N("_Lock"), "Ctrl+2", objects.Lock),
                Item(N("Unloc_k All"), "Ctrl+Alt+2", objects.UnlockAll),
                Item(N("_Hide"), "Ctrl+3", objects.Hide),
                Item(N("_Show All"), "Ctrl+Alt+3", objects.ShowAll),
                Separator(),
                Submenu(N("_Mask"),
                    Item(N("Make _Clipping Mask"), command: masks.MakeClipping),
                    Item(N("Make _Opacity Mask"), command: masks.MakeOpacity),
                    Item(N("Clip to _Bottom Shape"), command: masks.MakeClipGroup),
                    Separator(),
                    Item(N("_Add to Mask"), command: masks.Add),
                    Item(N("_Remove from Mask"), command: masks.Remove),
                    Separator(),
                    Item(N("Re_lease Mask"), command: masks.Release))),
            Submenu(N("_Layer"),
                Item(N("_Add Layer"), command: layers.Add),
                Item(N("Add S_ketch Layer"), command: layers.AddSketch),
                Item(N("Dupli_cate Layer"), command: layers.Duplicate),
                Item(N("_Delete Layer"), command: layers.Delete),
                Separator(),
                Item(N("_Merge Down"), command: layers.MergeDown),
                Item(N("Merge _Visible"), command: layers.MergeVisible),
                Separator(),
                Item(N("Move _Up"), command: layers.MoveUp),
                Item(N("Move Do_wn"), command: layers.MoveDown),
                Separator(),
                Submenu(N("Move _Selection"),
                    Item(N("To Layer _Above"), command: layers.MoveSelectionUp),
                    Item(N("To Layer _Below"), command: layers.MoveSelectionDown))),
            Submenu(N("_Path"),
                Item(N("_Convert Object to Path"), "Ctrl+Shift+O", paths.ConvertToPath),
                Separator(),
                Item(N("Com_bine"), command: paths.Combine),
                Item(N("Break _Apart"), command: paths.BreakApart),
                Submenu(N("Merge _Nodes"),
                    Item(N("At _First"), command: paths.MergeAtFirst),
                    Item(N("In the _Middle"), command: paths.MergeInMiddle),
                    Item(N("At _Last"), command: paths.MergeAtLast)),
                Separator(),
                Item(N("_Union"), command: paths.Union),
                Item(N("_Difference"), command: paths.Difference),
                Item(N("_Intersection"), command: paths.Intersection),
                Item(N("E_xclusion"), command: paths.Exclusion),
                Separator(),
                Submenu(N("_Live Shape"),
                    Submenu(N("_Make"),
                        Item(N("_Union"), command: liveShapes.MakeUnion),
                        Item(N("_Difference"), command: liveShapes.MakeDifference),
                        Item(N("_Intersection"), command: liveShapes.MakeIntersection),
                        Item(N("E_xclusion"), command: liveShapes.MakeExclusion)),
                    Submenu(N("_Add to"),
                        Item(N("_Union"), command: liveShapes.AddUnion),
                        Item(N("_Difference"), command: liveShapes.AddDifference),
                        Item(N("_Intersection"), command: liveShapes.AddIntersection),
                        Item(N("E_xclusion"), command: liveShapes.AddExclusion)),
                    Item(N("_Remove"), command: liveShapes.Remove),
                    Item(N("_Expand"), command: liveShapes.Expand),
                    Item(N("Re_lease"), command: liveShapes.Release)),
                Separator(),
                Item(N("_Reverse Direction"), command: paths.ReverseDirection),
                Item(N("Si_mplify"), command: paths.Simplify)),
            Submenu(N("_Generator"),
                Item(N("_Make Generator"), command: generators.Make),
                Item(N("_Add to Generator"), command: generators.Add),
                Item(N("_Remove from Generator"), command: generators.Remove),
                Separator(),
                Item(N("_Shuffle"), command: generators.Shuffle),
                Separator(),
                Item(N("_Expand Generator"), command: generators.Expand),
                Item(N("Re_lease Generator"), command: generators.Release)),
            Submenu(N("Mi_rror"),
                Item(N("_Mirror"), command: mirrors.Make),
                Item(N("Mirror at _Center"), command: mirrors.MakeCentered),
                Item(N("_Add to Mirror"), command: mirrors.Add),
                Item(N("_Remove from Mirror"), command: mirrors.Remove),
                Separator(),
                Item(N("Swap Side (Axis _1)"), command: mirrors.SwapFirst),
                Item(N("Swap Side (Axis _2)"), command: mirrors.SwapSecond),
                Separator(),
                Item(N("_Expand Mirror"), command: mirrors.Expand),
                Item(N("Re_lease Mirror"), command: mirrors.Release)),
            Submenu(N("_Text"),
                Item(N("Convert Text to _Path"), command: paths.ConvertTextToPath),
                Item(N("_Stroke to Path"), command: paths.StrokeToPath),
                Separator(),
                Item(N("_Font…"), command: showProperties),
                Item(N("_Character Panel"), command: showProperties)),
            Submenu(N("_View"),
                Item(N("Zoom _In"), "Ctrl++", zoomIn),
                Item(N("Zoom _Out"), "Ctrl+-", zoomOut),
                Item(N("_Fit Artboard in Window"), "Ctrl+0", fit),
                Item(N("_Actual Size (100%)"), "Ctrl+1", actualSize),
                Separator(),
                showRulersItem,
                showGridItem,
                snapToGridItem,
                snapToObjectsItem,
                smartGuidesItem,
                showGuidesItem,
                penOnlyItem,
                Separator(),
                Submenu(N("_Language"), MenuItemViewModel.LanguageItems(localizer))),
            Submenu(N("_Window"),
                propertiesItem,
                barItem,
                Item(N("_Layers"), command: ShowTab(InspectorTab.Layers)),
                Item(N("_History"), command: ShowTab(InspectorTab.History))),
            Submenu(N("_Help"),
                Item(N("User _Manual"), "F1", help?.UserManual),
                Item(N("_Keyboard Shortcuts"), command: help?.Shortcuts),
                Item(N("_About PressToShape"), command: help?.About)),
        ];
    }

    public IReadOnlyList<MenuItemViewModel> Menus { get; }

    // Both separators, so a path from another platform still gives a readable name.
    private static string FileNameOf(string path) => path[(path.LastIndexOfAny(['/', '\\']) + 1)..];
}
