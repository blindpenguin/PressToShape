using System;
using System.Collections.Generic;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The "..." menu of the tablet toolbar: the file actions, the edit actions, group, arrange, the path operations, lock and hide, the preferences and the language. It uses the same texts as the desktop menus
/// (so the translations are shared) and the same commands, shown without Alt keys and shortcut texts through <see cref="MenuItemViewModel.PlainHeader"/>.
/// There is no Quit (an Android app is left with the Back button) and no list of recent files (their references do not survive a restart).
/// An item without a command, or whose command cannot run, is disabled.
/// </summary>
internal sealed class OverflowMenuViewModel : ViewModelBase
{
    public OverflowMenuViewModel(ILocalizer localizer, FileMenuCommands files, EditMenuCommands edit, ObjectMenuCommands objects, PathMenuCommands paths, ICommand? preferences = null, LiveShapeMenuCommands? liveShapes = null, GeneratorMenuCommands? generators = null, GeneratorBarPreferences? bar = null, MirrorMenuCommands? mirrors = null, MaskMenuCommands? masks = null)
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

        Items =
        [
            Item(N("_New"), files.New),
            Item(N("_Open…"), files.Open),
            Item(N("_Save"), files.Save),
            Item(N("Save _As…"), files.SaveAs),
            Item(N("_Export…"), files.Export),
            Item(N("_Document Settings…"), files.DocumentSettings),
            MenuItemViewModel.Separator(localizer),
            Item(N("Cu_t"), edit.Cut),
            Item(N("_Copy"), edit.Copy),
            Item(N("_Paste"), edit.Paste),
            Item(N("Paste in Plac_e"), edit.PasteInPlace),
            Item(N("_Duplicate"), edit.Duplicate),
            Item(N("De_lete"), edit.Delete),
            Item(N("Select _All"), edit.SelectAll),
            Item(N("De_select"), edit.Deselect),
            MenuItemViewModel.Separator(localizer),
            Item(N("_Group"), objects.Group),
            Item(N("_Ungroup"), objects.Ungroup),
            MenuItemViewModel.Submenu(
                localizer,
                N("_Arrange"),
                Item(N("Bring to _Front"), objects.BringToFront),
                Item(N("Bring F_orward"), objects.BringForward),
                Item(N("Send _Backward"), objects.SendBackward),
                Item(N("Send to Bac_k"), objects.SendToBack)),
            MenuItemViewModel.Submenu(
                localizer,
                N("_Path"),
                Item(N("_Convert Object to Path"), paths.ConvertToPath),
                Item(N("Convert Text to _Path"), paths.ConvertTextToPath),
                Item(N("_Stroke to Path"), paths.StrokeToPath),
                MenuItemViewModel.Separator(localizer),
                Item(N("Com_bine"), paths.Combine),
                Item(N("Break _Apart"), paths.BreakApart),
                MenuItemViewModel.Separator(localizer),
                Item(N("_Union"), paths.Union),
                Item(N("_Difference"), paths.Difference),
                Item(N("_Intersection"), paths.Intersection),
                Item(N("E_xclusion"), paths.Exclusion),
                MenuItemViewModel.Separator(localizer),
                MenuItemViewModel.Submenu(
                    localizer,
                    N("_Live Shape"),
                    MenuItemViewModel.Submenu(
                        localizer,
                        N("_Make"),
                        Item(N("_Union"), liveShapes.MakeUnion),
                        Item(N("_Difference"), liveShapes.MakeDifference),
                        Item(N("_Intersection"), liveShapes.MakeIntersection),
                        Item(N("E_xclusion"), liveShapes.MakeExclusion)),
                    MenuItemViewModel.Submenu(
                        localizer,
                        N("_Add to"),
                        Item(N("_Union"), liveShapes.AddUnion),
                        Item(N("_Difference"), liveShapes.AddDifference),
                        Item(N("_Intersection"), liveShapes.AddIntersection),
                        Item(N("E_xclusion"), liveShapes.AddExclusion)),
                    Item(N("_Remove"), liveShapes.Remove),
                    Item(N("_Expand"), liveShapes.Expand),
                    Item(N("Re_lease"), liveShapes.Release)),
                MenuItemViewModel.Separator(localizer),
                Item(N("_Reverse Direction"), paths.ReverseDirection),
                Item(N("Si_mplify"), paths.Simplify)),
            MenuItemViewModel.Submenu(
                localizer,
                N("_Generator"),
                Item(N("_Make Generator"), generators.Make),
                Item(N("_Add to Generator"), generators.Add),
                Item(N("_Remove from Generator"), generators.Remove),
                Item(N("_Shuffle"), generators.Shuffle),
                Item(N("_Expand Generator"), generators.Expand),
                Item(N("Re_lease Generator"), generators.Release)),
            MenuItemViewModel.Submenu(
                localizer,
                N("Mi_rror"),
                Item(N("_Mirror"), mirrors.Make),
                Item(N("_Add to Mirror"), mirrors.Add),
                Item(N("_Remove from Mirror"), mirrors.Remove),
                Item(N("Swap Side (Axis _1)"), mirrors.SwapFirst),
                Item(N("Swap Side (Axis _2)"), mirrors.SwapSecond),
                Item(N("_Expand Mirror"), mirrors.Expand),
                Item(N("Re_lease Mirror"), mirrors.Release)),
            MenuItemViewModel.Submenu(
                localizer,
                N("_Mask"),
                Item(N("Make _Clipping Mask"), masks.MakeClipping),
                Item(N("Make _Opacity Mask"), masks.MakeOpacity),
                Item(N("Clip to _Bottom Shape"), masks.MakeClipGroup),
                Item(N("_Add to Mask"), masks.Add),
                Item(N("_Remove from Mask"), masks.Remove),
                Item(N("Re_lease Mask"), masks.Release)),
            Item(N("_Lock"), objects.Lock),
            Item(N("Unloc_k All"), objects.UnlockAll),
            Item(N("_Hide"), objects.Hide),
            Item(N("_Show All"), objects.ShowAll),
            barItem,
            MenuItemViewModel.Separator(localizer),
            Item(N("Pre_ferences…"), preferences),
            MenuItemViewModel.Submenu(localizer, N("_Language"), MenuItemViewModel.LanguageItems(localizer)),
        ];
    }

    /// <summary>The items in the order they are shown, with separators between the groups.</summary>
    public IReadOnlyList<MenuItemViewModel> Items { get; }
}
