using System;
using System.Collections.Generic;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The actions panel of the tablet layout, opened by the "..." button: six tabs with headings and buttons that run the commands of the
/// desktop menus. There is no Open and Save (the drawings are kept in the gallery), no Quit (an Android app is left with the Back button) and no list of recent files (their references do not
/// survive a restart). The tab that was used last is kept while the app runs.
/// </summary>
internal sealed partial class ActionsPanelViewModel : ViewModelBase
{
    public ActionsPanelViewModel(ILocalizer localizer, FileMenuCommands files, EditMenuCommands edit, ObjectMenuCommands objects, PathMenuCommands paths, ICommand? preferences = null, LiveShapeMenuCommands? liveShapes = null, GeneratorMenuCommands? generators = null, GeneratorBarPreferences? bar = null, MirrorMenuCommands? mirrors = null, MaskMenuCommands? masks = null, LayerMenuCommands? layers = null, ICommand? saveCopy = null, ICommand? takePhoto = null)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(edit);
        ArgumentNullException.ThrowIfNull(objects);
        ArgumentNullException.ThrowIfNull(paths);
        liveShapes ??= LiveShapeMenuCommands.Disabled;
        generators ??= GeneratorMenuCommands.Disabled;
        mirrors ??= MirrorMenuCommands.Disabled;
        masks ??= MaskMenuCommands.Disabled;

        MenuItemViewModel Item(string header, ICommand? command) => MenuItemViewModel.Item(localizer, header, null, command);

        var barItem = bar is null
            ? Item(N("Generator _Bar"), null)
            : MenuItemViewModel.Toggle(localizer, N("Generator _Bar"), null, new RelayCommand(() => bar.ShowBar = !bar.ShowBar), () => bar.ShowBar);
        if (bar is not null)
        {
            bar.Changed += (_, _) => barItem.RefreshChecked();
        }

        // Offered only where there is a camera.
        MenuItemViewModel[] photo = takePhoto is null ? [] : [Item(N("Take _Photo"), takePhoto)];

        ActionsTabViewModel Tab(Func<ILocalizer, string> title, params ActionsSectionDefinition[] sections) => new(localizer, title, Close, sections);

        Tabs =
        [
            Tab(
                l => l.T("_File"),
                new(
                    l => l.T("Document"),
                    [Item(N("_New"), files.New),
                    Item(N("Save a _Copy…"), saveCopy),
                    Item(N("Import _Image…"), files.ImportImage),
                    .. photo,
                    Item(N("_Export…"), files.Export),
                    Item(N("_Document Settings…"), files.DocumentSettings)]),
                new(l => l.T("App"), Item(N("Pre_ferences…"), preferences)),
                new(l => l.T("Language"), MenuItemViewModel.LanguageItems(localizer))),
            Tab(
                l => l.T("_Edit"),
                new(
                    l => l.T("Clipboard"),
                    Item(N("Cu_t"), edit.Cut),
                    Item(N("_Copy"), edit.Copy),
                    Item(N("_Paste"), edit.Paste),
                    Item(N("Paste in Plac_e"), edit.PasteInPlace),
                    Item(N("Cop_y Appearance"), edit.CopyAppearance),
                    Item(N("Paste Appeara_nce"), edit.PasteAppearance),
                    Item(N("_Duplicate"), edit.Duplicate),
                    Item(N("De_lete"), edit.Delete)),
                new(
                    l => l.T("Selection"),
                    Item(N("Select _All"), edit.SelectAll),
                    Item(N("De_select"), edit.Deselect))),
            Tab(
                l => l.T("_Object"),
                new(
                    l => l.TC("heading", "Group"),
                    Item(N("_Group"), objects.Group),
                    Item(N("_Ungroup"), objects.Ungroup)),
                new(
                    l => l.T("_Arrange"),
                    Item(N("Bring to _Front"), objects.BringToFront),
                    Item(N("Bring F_orward"), objects.BringForward),
                    Item(N("Send _Backward"), objects.SendBackward),
                    Item(N("Send to Bac_k"), objects.SendToBack)),
                new(
                    l => l.T("Move to layer"),
                    Item(N("To Layer _Above"), layers?.MoveSelectionUp),
                    Item(N("To Layer _Below"), layers?.MoveSelectionDown)),
                new(
                    l => l.T("Lock and hide"),
                    Item(N("_Lock"), objects.Lock),
                    Item(N("Unloc_k All"), objects.UnlockAll),
                    Item(N("_Hide"), objects.Hide),
                    Item(N("_Show All"), objects.ShowAll))),
            Tab(
                l => l.T("_Path"),
                new(
                    l => l.T("Convert"),
                    Item(N("_Convert Object to Path"), paths.ConvertToPath),
                    Item(N("Convert Text to _Path"), paths.ConvertTextToPath),
                    Item(N("_Stroke to Path"), paths.StrokeToPath)),
                new(
                    l => l.T("Boolean"),
                    Item(N("_Union"), paths.Union),
                    Item(N("_Difference"), paths.Difference),
                    Item(N("_Intersection"), paths.Intersection),
                    Item(N("E_xclusion"), paths.Exclusion)),
                new(
                    l => l.T("Combine"),
                    Item(N("Com_bine"), paths.Combine),
                    Item(N("Break _Apart"), paths.BreakApart)),
                new(
                    l => l.T("Edit path"),
                    Item(N("_Reverse Direction"), paths.ReverseDirection),
                    Item(N("Si_mplify"), paths.Simplify))),
            Tab(
                l => l.T("Shapes & Masks"),
                new(
                    l => l.T("Live Shape: Make"),
                    Item(N("_Union"), liveShapes.MakeUnion),
                    Item(N("_Difference"), liveShapes.MakeDifference),
                    Item(N("_Intersection"), liveShapes.MakeIntersection),
                    Item(N("E_xclusion"), liveShapes.MakeExclusion)),
                new(
                    l => l.T("Live Shape: Add to"),
                    Item(N("_Union"), liveShapes.AddUnion),
                    Item(N("_Difference"), liveShapes.AddDifference),
                    Item(N("_Intersection"), liveShapes.AddIntersection),
                    Item(N("E_xclusion"), liveShapes.AddExclusion)),
                new(
                    l => l.T("_Live Shape"),
                    Item(N("_Remove"), liveShapes.Remove),
                    Item(N("_Expand"), liveShapes.Expand),
                    Item(N("Re_lease"), liveShapes.Release)),
                new(
                    l => l.T("_Mask"),
                    Item(N("Make _Clipping Mask"), masks.MakeClipping),
                    Item(N("Make _Opacity Mask"), masks.MakeOpacity),
                    Item(N("Clip to _Bottom Shape"), masks.MakeClipGroup),
                    Item(N("_Add to Mask"), masks.Add),
                    Item(N("_Remove from Mask"), masks.Remove),
                    Item(N("Re_lease Mask"), masks.Release))),
            Tab(
                l => l.T("Patterns"),
                new(
                    l => l.T("_Generator"),
                    Item(N("_Make Generator"), generators.Make),
                    Item(N("_Add to Generator"), generators.Add),
                    Item(N("_Remove from Generator"), generators.Remove),
                    Item(N("_Shuffle"), generators.Shuffle),
                    Item(N("_Expand Generator"), generators.Expand),
                    Item(N("Re_lease Generator"), generators.Release),
                    barItem),
                new(
                    l => l.T("Mi_rror"),
                    Item(N("_Mirror"), mirrors.Make),
                    Item(N("Mirror at _Center"), mirrors.MakeCentered),
                    Item(N("_Add to Mirror"), mirrors.Add),
                    Item(N("_Remove from Mirror"), mirrors.Remove),
                    Item(N("Swap Side (Axis _1)"), mirrors.SwapFirst),
                    Item(N("Swap Side (Axis _2)"), mirrors.SwapSecond),
                    Item(N("_Expand Mirror"), mirrors.Expand),
                    Item(N("Re_lease Mirror"), mirrors.Release))),
        ];

        CurrentTab = Tabs[0];
        CurrentTab.IsCurrent = true;
    }

    public IReadOnlyList<ActionsTabViewModel> Tabs { get; }

    /// <summary>The tab that is shown.</summary>
    [ObservableProperty]
    public partial ActionsTabViewModel CurrentTab { get; private set; }

    [ObservableProperty]
    public partial bool IsOpen { get; private set; }

    /// <summary>Closes the panel. Nothing happens if it is not open.</summary>
    public void Close() => IsOpen = false;

    [RelayCommand]
    private void Toggle() => IsOpen = !IsOpen;

    [RelayCommand]
    private void SelectTab(ActionsTabViewModel tab)
    {
        ArgumentNullException.ThrowIfNull(tab);

        CurrentTab.IsCurrent = false;
        tab.IsCurrent = true;
        CurrentTab = tab;
    }
}
