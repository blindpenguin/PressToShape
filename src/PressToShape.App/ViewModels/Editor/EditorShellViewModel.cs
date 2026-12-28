using System;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using PressToShape.Core.Cutting;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// What every layout shell needs. Creates the shared <see cref="EditorState"/> and the view model of every region that the layouts
/// share (tool column, canvas, inspector), and owns the file, edit, undo and redo commands, so the regions of a layout always agree.
/// The desktop and the tablet layout derive from it and add their own regions.
/// </summary>
internal abstract partial class EditorShellViewModel : ViewModelBase
{
    private readonly ILocalizer _localizer;
    private readonly DocumentSession _session;
    private readonly DocumentFileService _files;
    private readonly AppearanceEditor _appearance;
    private readonly ISettingsDialogs? _settingsDialogs;
    private readonly IDocumentSettingsDialogs? _documentSettingsDialogs;
    private readonly ISettingsStore _settings;
    private readonly bool _showRulersByDefault;
    private bool _initialFitDone;

    /// <summary>Whether the floating bar of a generator is shown.</summary>
    public GeneratorBarPreferences BarPreferences { get; }

    /// <param name="localizer">Translates the texts.</param>
    /// <param name="services">The file and settings services.</param>
    /// <param name="showRulersByDefault">Whether the rulers are shown until the user chooses otherwise. The desktop layout shows them, the tablet layout does not.</param>
    /// <param name="handleLayout">The layout the canvas handles are placed for. The tablet layout passes <see cref="HandleLayout.Touch"/>.</param>
    private protected EditorShellViewModel(
        ILocalizer localizer, FileServices services, bool showRulersByDefault = true, HandleLayout handleLayout = HandleLayout.Desktop)
    {
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        ArgumentNullException.ThrowIfNull(services);

        _settingsDialogs = services.SettingsDialogs;
        _documentSettingsDialogs = services.DocumentSettingsDialogs;
        _settings = services.Settings;
        _paletteSettings = services.Palettes is null ? null : new PaletteSettingsServices(services.Palettes, services.Files, services.Dialogs, services.Messages);
        _messages = services.Messages;
        TextMeasurer = services.TextMeasurer ?? new AvaloniaTextMeasurer();
        TextOutliner = services.TextOutliner ?? new AvaloniaTextOutliner();
        _showRulersByDefault = showRulersByDefault;
        State = new EditorState(PaletteLibrary.ForNewDrawing(Document.Create(localizer.T("Layer 1")), services.Palettes, localizer), new SnapPreferences(services.Settings, showRulersByDefault), new AlignPreferences(services.Settings), new BrushPreferences(services.Settings), new PenPreferences(services.Settings), new SketchPreferences(services.Settings), new CutPreferences(services.Settings));
        _session = new DocumentSession(State);
        Recent = new RecentFiles(services.Settings, services.RemembersRecentFiles);
        // Canvas is not null when this runs: it is created below, and nothing asks about unsaved changes before the constructor is done.
        _files = new DocumentFileService(State, _session, Recent, services.Files, services.Dialogs, services.Messages, localizer, FitToWindow, services.NewDocumentDialogs,
            () => Canvas!.CommitTextEditCommand.Execute(null),
            services.ExportDialogs is null ? null : new ExportServices(services.ExportDialogs, services.DocumentExporter ?? new DocumentExporter(TextMeasurer), services.Settings), services.Palettes);
        _paletteFiles = new PaletteFileService(State, services.Files, services.Dialogs, services.Messages, localizer,
            () => _files.SuggestedName(string.Empty), () => Canvas!.CommitTextEditCommand.Execute(null));
        _storedPalettes = new StoredPaletteActions(State, services.Palettes, services.Messages, localizer,
            () => _files.SuggestedName(string.Empty), () => Canvas!.CommitTextEditCommand.Execute(null));
        Autosave = new AutosavePreferences(services.Settings);
        _crashes = services.Crashes;
        _appLauncher = services.AppLauncher;
        _fileAssociation = services.FileAssociation;
        _svgAssociation = services.SvgAssociation;
        _recovery = services.Recovery;
        _recoveryDialogs = services.RecoveryDialogs;
        if (_recovery is not null)
        {
            _autosave = new AutosaveController(State, _session, _recovery.CreateSlot(), Autosave, TextMeasurer, services.Time ?? TimeProvider.System, services.Messages, localizer);
            _session.PropertyChanged += (_, _) =>
            {
                if (!_session.IsDirty)
                {
                    DeleteRestoredCopy();
                }
            };
        }
        Editor = new SelectionEditor(State);
        _appearance = new AppearanceEditor(State);
        Objects = new ObjectEditor(State);
        PathEditing = new PathEditor(State, services.Messages, localizer, textOutliner: TextOutliner);
        LiveShapes = new LiveShapeEditor(State, services.Messages, localizer);
        Generators = new GeneratorEditor(State, services.Messages, localizer);
        Mirrors = new MirrorEditor(State, services.Messages, localizer);
        Masks = new MaskEditor(State, services.Messages, localizer);
        LayerEditing = new LayerEditor(State, localizer, messages: services.Messages);
        _svg = new SvgLoader(TextMeasurer, services.PictureImporter ?? new PictureImporter(), localizer);
        Images = new ImageImport(State, services.PictureImporter ?? new PictureImporter(), services.Messages, localizer, _svg);
        _imageFiles = services.Files;
        _imageDialogs = services.Dialogs;
        _systemClipboard = services.SystemClipboard;
        var ring = new RingMenuViewModel(localizer);
        BarPreferences = new GeneratorBarPreferences(services.Settings);
        Simplification = new SimplifySession(State);
        Canvas = new CanvasAreaViewModel(State, Editor, ring: ring, localizer: localizer, textMeasurer: TextMeasurer, generators: Generators, bar: BarPreferences, simplify: Simplification, handleLayout: handleLayout) { Images = Images };
        Canvas.PenQuestion = new PenQuestion(State.Pen, services.Messages);
        PathCommands = new PathMenuCommands(
            UnionShapesCommand,
            DifferenceShapesCommand,
            IntersectShapesCommand,
            ExcludeShapesCommand,
            CombinePathsCommand,
            BreakApartPathCommand,
            ConvertShapesToPathsCommand,
            ReversePathDirectionCommand,
            ConvertTextToPathCommand,
            StrokeToPathCommand,
            SimplifyCommand,
            MergeNodesAtFirstCommand,
            MergeNodesInMiddleCommand,
            MergeNodesAtLastCommand);
        ObjectCommands = new ObjectMenuCommands(
            GroupCommand,
            UngroupCommand,
            BringToFrontCommand,
            BringForwardCommand,
            SendBackwardCommand,
            SendToBackCommand,
            LockCommand,
            UnlockAllCommand,
            HideCommand,
            ShowAllCommand,
            RotateClockwiseCommand,
            RotateCounterclockwiseCommand,
            FlipHorizontalCommand,
            FlipVerticalCommand,
            AlignLeftCommand,
            AlignCenterCommand,
            AlignRightCommand,
            AlignTopCommand,
            AlignMiddleCommand,
            AlignBottomCommand,
            DistributeHorizontallyCommand,
            DistributeVerticallyCommand,
            CropImageCommand);

        MaskCommands = new MaskMenuCommands(
            MakeClippingMaskCommand,
            MakeOpacityMaskCommand,
            MakeClipGroupCommand,
            AddToMaskCommand,
            RemoveFromMaskCommand,
            ReleaseMaskCommand);

        Inspector = new InspectorViewModel(State, localizer, Editor, Objects, LayerEditing, PathCommands, TextMeasurer, services.FontCatalog ?? new AvaloniaFontCatalog(), LiveShapes, ObjectCommands, Generators, Mirrors, Masks, MaskCommands,
            new PaletteMenuCommands(ImportPaletteCommand, ExportPaletteCommand, LoadPaletteCommand, SavePaletteCommand, () => _storedPalettes.Names));
        Toolbox = new ToolboxViewModel(State, localizer, new SwatchesViewModel(Inspector.Properties));
        FileCommands = new FileMenuCommands(
            NewCommand,
            OpenCommand,
            SaveCommand,
            SaveAsCommand,
            ExportCommand,
            DocumentSettingsCommand,
            path => new AsyncRelayCommand(() => _files.OpenRecentAsync(path)),
            ImportImageCommand);
        EditCommands = new EditMenuCommands(
            CutCommand,
            CopyCommand,
            PasteCommand,
            PasteInPlaceCommand,
            CopyAppearanceCommand,
            PasteAppearanceCommand,
            DuplicateCommand,
            DeleteCommand,
            SelectAllCommand,
            DeselectCommand);


        LiveShapeCommands = new LiveShapeMenuCommands(
            MakeLiveUnionCommand,
            MakeLiveDifferenceCommand,
            MakeLiveIntersectionCommand,
            MakeLiveExclusionCommand,
            AddLiveUnionCommand,
            AddLiveDifferenceCommand,
            AddLiveIntersectionCommand,
            AddLiveExclusionCommand,
            RemoveFromLiveShapeCommand,
            ExpandLiveShapeCommand,
            ReleaseLiveShapeCommand);

        GeneratorCommands = new GeneratorMenuCommands(
            MakeGeneratorCommand,
            AddToGeneratorCommand,
            RemoveFromGeneratorCommand,
            ShuffleGeneratorCommand,
            ExpandGeneratorCommand,
            ReleaseGeneratorCommand);
        MirrorCommands = new MirrorMenuCommands(
            MakeMirrorCommand,
            MakeCenteredMirrorCommand,
            AddToMirrorCommand,
            RemoveFromMirrorCommand,
            SwapMirrorFirstCommand,
            SwapMirrorSecondCommand,
            ExpandMirrorCommand,
            ReleaseMirrorCommand);

        LayerCommands = new LayerMenuCommands(LayerEditing);

        ring.Content = RingMenuContent.Create(ObjectCommands, EditCommands);

        PathEditing.BusyChanged += (_, _) => NotifyObjectCommands();
        LiveShapes.BusyChanged += (_, _) => NotifyObjectCommands();
        State.Align.Changed += (_, _) => NotifyTransformCommands();
        State.LiveResults.Failed += (_, _) => _ = ShowLiveShapeFailureAsync();
        Canvas.PropertyChanged += OnCanvasPropertyChanged;
        _session.PropertyChanged += (_, _) => NotifyDocumentNameChanged();
        State.PropertyChanged += OnStateHistoryAvailabilityChanged;
        State.Clipboard.Changed += OnObjectsCopied;
        State.FillFailed += (_, _) => _ = services.Messages.ShowErrorAsync(localizer.T("There is not enough memory to fill this area."));
        State.ShapesRefused += (_, _) => _ = services.Messages.ShowErrorAsync(localizer.T("A sketch layer holds no shapes. Select another layer first."));
        State.CutFailed += (_, _) => _ = services.Messages.ShowErrorAsync(localizer.T("These shapes cannot be cut. Nothing was changed."));
        State.CutSkipped += (_, types) => _ = services.Messages.ShowErrorAsync(
            string.Format(localizer.Culture, localizer.T("Not cut: {0}."), string.Join(", ", types.Select(type => localizer.T(NameOf(type))))));
        State.ReferenceRequested += (_, _) => _ = LoadReferenceAsync();
        localizer.LanguageChanged += (_, _) => NotifyDocumentNameChanged();
    }

    public EditorState State { get; }

    private static string NameOf(CutSkippedType type) => type switch
    {
        CutSkippedType.Text => Localizer.N("text"),
        CutSkippedType.Picture => Localizer.N("pictures"),
        CutSkippedType.LiveShape => Localizer.N("live shapes"),
        _ => Localizer.N("generators"),
    };

    /// <summary>Measures texts. The canvas and the SVG export use it, so they all lay a text out the same way.</summary>
    internal ITextMeasurer TextMeasurer { get; }

    /// <summary>Gives the glyph contours of texts for "Convert Text to Path".</summary>
    internal ITextOutliner TextOutliner { get; }

    public ToolboxViewModel Toolbox { get; }

    /// <summary>The selection edits (copy, paste, nudge, property changes). One instance, shared by the canvas, the inspector and the menus.</summary>
    public SelectionEditor Editor { get; }

    /// <summary>The edits of the structure: group, arrange, lock, hide, rename. One instance, shared by the menus and the object list.</summary>
    public ObjectEditor Objects { get; }

    /// <summary>The path operations (boolean operations, Combine, Break Apart) on the selection. One instance, shared by the menus.</summary>
    public PathEditor PathEditing { get; }

    public SimplifySession Simplification { get; }

    /// <summary>The editor for the layers. The Layers panel and the Layer menu share it.</summary>
    public LayerEditor LayerEditing { get; }

    /// <summary>The commands of the boolean, Combine and Break Apart items of the Path menu.</summary>
    public PathMenuCommands PathCommands { get; }

    /// <summary>The commands on live shapes, for the Path menu.</summary>
    public LiveShapeMenuCommands LiveShapeCommands { get; }

    internal LiveShapeEditor LiveShapes { get; }

    /// <summary>The commands of the Layer menu.</summary>
    public LayerMenuCommands LayerCommands { get; }

    public CanvasAreaViewModel Canvas { get; }

    public InspectorViewModel Inspector { get; }

    /// <summary>The file name of the document, or the translated word for "Untitled" while it has none.</summary>
    public virtual string DocumentName => _session.Path is null ? _localizer.T("Untitled") : _session.DisplayName;

    /// <summary>Whether the document has changes that were not saved.</summary>
    public virtual bool IsDirty => _session.IsDirty;

    /// <summary>The window title: an asterisk while there are unsaved changes, the file name (or "Untitled") and the product name.</summary>
    public string WindowTitle => $"{(IsDirty ? "* " : string.Empty)}{DocumentName} — PressToShape";

    /// <summary>The recently used files, for layouts that list them.</summary>
    protected RecentFiles Recent { get; }

    /// <summary>The commands behind the file items of a menu.</summary>
    protected FileMenuCommands FileCommands { get; }

    /// <summary>The commands behind the edit items of a menu.</summary>
    protected EditMenuCommands EditCommands { get; }

    /// <summary>The commands behind the group, arrange, lock and hide items of a menu.</summary>
    public ObjectMenuCommands ObjectCommands { get; }

    /// <summary>Asks about unsaved changes before the window closes. Returns whether closing may go on.</summary>
    public async Task<bool> ConfirmCloseAsync()
    {
        var allowed = await _files.ConfirmDiscardAsync();
        if (allowed)
        {
            EndAutosave();
        }

        return allowed;
    }

    /// <summary>Zooms so the artboard fits the canvas area. Does nothing until the canvas has a size.</summary>
    public void FitToWindow() => State.ZoomToFit(Canvas.ViewportWidth, Canvas.ViewportHeight);

    private void NotifyDocumentNameChanged()
    {
        OnPropertyChanged(nameof(DocumentName));
        OnPropertyChanged(nameof(IsDirty));
        OnPropertyChanged(nameof(WindowTitle));
    }

    /// <summary>Fits the artboard once, as soon as the canvas area reports a real size, so the app opens at fit-to-window.</summary>
    private void OnCanvasPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_initialFitDone
            || (e.PropertyName != nameof(CanvasAreaViewModel.ViewportWidth) && e.PropertyName != nameof(CanvasAreaViewModel.ViewportHeight))
            || Canvas.ViewportWidth <= 0
            || Canvas.ViewportHeight <= 0)
        {
            return;
        }

        _initialFitDone = true;
        FitToWindow();
    }

    // File actions. The menu items, the keyboard shortcuts and the toolbar all use these commands. A command does not run twice at once.
    [RelayCommand]
    private Task NewAsync() => CreateDocumentAsync();

    /// <summary>What the New command does. A layout that keeps the drawings itself overrides it.</summary>
    protected virtual Task CreateDocumentAsync() => _files.NewAsync();

    /// <summary>The file actions, for a layout that has its own flows around them.</summary>
    private protected DocumentFileService FileService => _files;

    [RelayCommand]
    private Task OpenAsync() => _files.OpenAsync();

    [RelayCommand]
    private async Task SaveAsync() => await _files.SaveAsync();

    [RelayCommand]
    private async Task SaveAsAsync() => await _files.SaveAsAsync();

    [RelayCommand]
    private Task ExportAsync() => _files.ExportAsync();

    // Undo and redo. The menu items, the toolbar buttons and the keyboard shortcuts all use these commands.
    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo() => State.Undo();

    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo() => State.Redo();

    private bool CanUndo() => State.CanUndo;

    private bool CanRedo() => State.CanRedo;

    private void OnStateHistoryAvailabilityChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorState.SelectedShapeIds) or nameof(EditorState.Document) or nameof(EditorState.IsDragInProgress)
            or nameof(EditorState.TextEdit) or nameof(EditorState.CopiedAppearance))
        {
            CopyAppearanceCommand.NotifyCanExecuteChanged();
            PasteAppearanceCommand.NotifyCanExecuteChanged();
        }

        if (e.PropertyName is nameof(EditorState.SelectedNodes) or nameof(EditorState.Document))
        {
            MergeNodesAtFirstCommand.NotifyCanExecuteChanged();
            MergeNodesInMiddleCommand.NotifyCanExecuteChanged();
            MergeNodesAtLastCommand.NotifyCanExecuteChanged();
        }

        switch (e.PropertyName)
        {
            case nameof(EditorState.CanUndo):
                UndoCommand.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.CanRedo):
                RedoCommand.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.HasSelection):
                CutCommand.NotifyCanExecuteChanged();
                CopyCommand.NotifyCanExecuteChanged();
                DuplicateCommand.NotifyCanExecuteChanged();
                DeleteCommand.NotifyCanExecuteChanged();
                DeselectCommand.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.Document):
                // A layer may have been locked or hidden, and shapes may have come or gone.
                NotifyPasteCommands();
                SelectAllCommand.NotifyCanExecuteChanged();
                ExportPaletteCommand.NotifyCanExecuteChanged();
                SavePaletteCommand.NotifyCanExecuteChanged();
                NotifyObjectCommands();
                LayerCommands.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.SelectedShapeIds):
            case nameof(EditorState.IsDragInProgress):
                DocumentSettingsCommand.NotifyCanExecuteChanged();
                ImportImageCommand.NotifyCanExecuteChanged();
                NotifyPasteCommands();
                NotifyObjectCommands();
                LayerCommands.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.TextEdit):
                NotifyTransformCommands();
                CropImageCommand.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.Crop):
                CropImageCommand.NotifyCanExecuteChanged();
                break;
            case nameof(EditorState.ActiveLayerId):
                NotifyPasteCommands();
                LayerCommands.NotifyCanExecuteChanged();
                break;
        }
    }

    private void NotifyObjectCommands()
    {
        GroupCommand.NotifyCanExecuteChanged();
        UngroupCommand.NotifyCanExecuteChanged();
        BringToFrontCommand.NotifyCanExecuteChanged();
        BringForwardCommand.NotifyCanExecuteChanged();
        SendBackwardCommand.NotifyCanExecuteChanged();
        SendToBackCommand.NotifyCanExecuteChanged();
        LockCommand.NotifyCanExecuteChanged();
        UnlockAllCommand.NotifyCanExecuteChanged();
        HideCommand.NotifyCanExecuteChanged();
        ShowAllCommand.NotifyCanExecuteChanged();
        UnionShapesCommand.NotifyCanExecuteChanged();
        DifferenceShapesCommand.NotifyCanExecuteChanged();
        IntersectShapesCommand.NotifyCanExecuteChanged();
        ExcludeShapesCommand.NotifyCanExecuteChanged();
        CombinePathsCommand.NotifyCanExecuteChanged();
        BreakApartPathCommand.NotifyCanExecuteChanged();
        ConvertShapesToPathsCommand.NotifyCanExecuteChanged();
        ReversePathDirectionCommand.NotifyCanExecuteChanged();
        StrokeToPathCommand.NotifyCanExecuteChanged();
        SimplifyCommand.NotifyCanExecuteChanged();
        ConvertTextToPathCommand.NotifyCanExecuteChanged();
        MakeLiveUnionCommand.NotifyCanExecuteChanged();
        MakeLiveDifferenceCommand.NotifyCanExecuteChanged();
        MakeLiveIntersectionCommand.NotifyCanExecuteChanged();
        MakeLiveExclusionCommand.NotifyCanExecuteChanged();
        AddLiveUnionCommand.NotifyCanExecuteChanged();
        AddLiveDifferenceCommand.NotifyCanExecuteChanged();
        AddLiveIntersectionCommand.NotifyCanExecuteChanged();
        AddLiveExclusionCommand.NotifyCanExecuteChanged();
        RemoveFromLiveShapeCommand.NotifyCanExecuteChanged();
        ExpandLiveShapeCommand.NotifyCanExecuteChanged();
        ReleaseLiveShapeCommand.NotifyCanExecuteChanged();
        NotifyGeneratorCommands();
        NotifyMirrorCommands();
        NotifyMaskCommands();
        NotifyTransformCommands();
        CropImageCommand.NotifyCanExecuteChanged();
    }

    private void NotifyPasteCommands()
    {
        PasteCommand.NotifyCanExecuteChanged();
        PasteInPlaceCommand.NotifyCanExecuteChanged();

        // Both put shapes on the active layer.
        ImportImageCommand.NotifyCanExecuteChanged();
    }

    // Selection and clipboard actions. The Edit menu items and the keyboard shortcuts use these commands.
    [RelayCommand(CanExecute = nameof(CanCut))]
    private void Cut() => Editor.Cut();

    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void Copy() => Editor.Copy();

    [RelayCommand(CanExecute = nameof(CanCopyAppearance))]
    private void CopyAppearance() => _appearance.Copy();

    [RelayCommand(CanExecute = nameof(CanPasteAppearance))]
    private void PasteAppearance() => _appearance.Paste();

    private bool CanCopyAppearance() => _appearance.CanCopy;

    private bool CanPasteAppearance() => _appearance.CanPaste;

    [RelayCommand(CanExecute = nameof(CanDuplicate))]
    private void Duplicate() => Editor.Duplicate();

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Delete() => Canvas.DeleteSelection();

    [RelayCommand(CanExecute = nameof(HasSelectableShapes))]
    private void SelectAll() => Editor.SelectAll();

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Deselect() => Editor.Deselect();

    private bool CanCut() => Editor.CanCut;

    private bool CanCopy() => Editor.CanCopy;

    private bool CanDuplicate() => Editor.CanDuplicate;

    private bool HasSelection() => State.HasSelection;

    private bool HasSelectableShapes() => SelectionQueries.Selectable(State.Document).Count > 0;

    // Group, arrange, lock and hide. The Object menu items, the keyboard shortcuts and the tablet menu use these commands.
    [RelayCommand(CanExecute = nameof(CanGroup))]
    private void Group() => Objects.Group();

    [RelayCommand(CanExecute = nameof(CanUngroup))]
    private void Ungroup() => Objects.Ungroup();

    [RelayCommand(CanExecute = nameof(CanBringToFront))]
    private void BringToFront() => Objects.Arrange(ArrangeType.ToFront);

    [RelayCommand(CanExecute = nameof(CanBringForward))]
    private void BringForward() => Objects.Arrange(ArrangeType.Forward);

    [RelayCommand(CanExecute = nameof(CanSendBackward))]
    private void SendBackward() => Objects.Arrange(ArrangeType.Backward);

    [RelayCommand(CanExecute = nameof(CanSendToBack))]
    private void SendToBack() => Objects.Arrange(ArrangeType.ToBack);

    [RelayCommand(CanExecute = nameof(CanLock))]
    private void Lock() => Objects.LockSelection();

    [RelayCommand(CanExecute = nameof(CanUnlockAll))]
    private void UnlockAll() => Objects.UnlockAll();

    [RelayCommand(CanExecute = nameof(CanHide))]
    private void Hide() => Objects.HideSelection();

    [RelayCommand(CanExecute = nameof(CanShowAll))]
    private void ShowAll() => Objects.ShowAll();

    // The boolean operations, Combine and Break Apart. The Path menu items use these commands.
    [RelayCommand(CanExecute = nameof(CanBoolean))]
    private Task UnionShapes() => PathEditing.BooleanAsync(PathOperationType.Union);

    [RelayCommand(CanExecute = nameof(CanBoolean))]
    private Task DifferenceShapes() => PathEditing.BooleanAsync(PathOperationType.Difference);

    [RelayCommand(CanExecute = nameof(CanBoolean))]
    private Task IntersectShapes() => PathEditing.BooleanAsync(PathOperationType.Intersection);

    [RelayCommand(CanExecute = nameof(CanBoolean))]
    private Task ExcludeShapes() => PathEditing.BooleanAsync(PathOperationType.Exclusion);

    [RelayCommand(CanExecute = nameof(CanCombine))]
    private Task CombinePaths() => PathEditing.CombineAsync();

    [RelayCommand(CanExecute = nameof(CanBreakApart))]
    private Task BreakApartPath() => PathEditing.BreakApartAsync();

    [RelayCommand(CanExecute = nameof(CanConvert))]
    private void ConvertShapesToPaths() => PathEditing.ConvertToPath();

    [RelayCommand(CanExecute = nameof(CanStrokeToPath))]
    private Task StrokeToPath() => PathEditing.StrokeToPathAsync();

    [RelayCommand(CanExecute = nameof(CanSimplify))]
    private Task Simplify() => Simplification.StartAsync();

    private NodeEditor? _nodeMerge;

    private NodeEditor NodeMerge => _nodeMerge ??= new NodeEditor(State);

    private bool CanMergeNodes => NodeMerge.CanMerge;

    [RelayCommand(CanExecute = nameof(CanMergeNodes))]
    private void MergeNodesAtFirst() => NodeMerge.Merge(MergeTargetType.First);

    [RelayCommand(CanExecute = nameof(CanMergeNodes))]
    private void MergeNodesInMiddle() => NodeMerge.Merge(MergeTargetType.Middle);

    [RelayCommand(CanExecute = nameof(CanMergeNodes))]
    private void MergeNodesAtLast() => NodeMerge.Merge(MergeTargetType.Last);

    [RelayCommand(CanExecute = nameof(CanReverse))]
    private void ReversePathDirection() => PathEditing.ReverseDirection();

    // The live shape commands of the Path menu.
    [RelayCommand(CanExecute = nameof(CanMakeLive))]
    private Task MakeLiveUnion() => LiveShapes.MakeAsync(PathOperationType.Union);

    [RelayCommand(CanExecute = nameof(CanMakeLive))]
    private Task MakeLiveDifference() => LiveShapes.MakeAsync(PathOperationType.Difference);

    [RelayCommand(CanExecute = nameof(CanMakeLive))]
    private Task MakeLiveIntersection() => LiveShapes.MakeAsync(PathOperationType.Intersection);

    [RelayCommand(CanExecute = nameof(CanMakeLive))]
    private Task MakeLiveExclusion() => LiveShapes.MakeAsync(PathOperationType.Exclusion);

    [RelayCommand(CanExecute = nameof(CanAddLive))]
    private Task AddLiveUnion() => LiveShapes.AddAsync(PathOperationType.Union);

    [RelayCommand(CanExecute = nameof(CanAddLive))]
    private Task AddLiveDifference() => LiveShapes.AddAsync(PathOperationType.Difference);

    [RelayCommand(CanExecute = nameof(CanAddLive))]
    private Task AddLiveIntersection() => LiveShapes.AddAsync(PathOperationType.Intersection);

    [RelayCommand(CanExecute = nameof(CanAddLive))]
    private Task AddLiveExclusion() => LiveShapes.AddAsync(PathOperationType.Exclusion);

    [RelayCommand(CanExecute = nameof(CanRemoveFromLive))]
    private Task RemoveFromLiveShape() => LiveShapes.RemoveAsync();

    [RelayCommand(CanExecute = nameof(CanExpandLive))]
    private Task ExpandLiveShape() => LiveShapes.ExpandAsync();

    [RelayCommand(CanExecute = nameof(CanReleaseLive))]
    private Task ReleaseLiveShape() => LiveShapes.ReleaseAsync();

    private bool CanMakeLive() => LiveShapes.CanMake;

    private bool CanAddLive() => LiveShapes.CanAdd;

    private bool CanRemoveFromLive() => LiveShapes.CanRemove;

    private bool CanExpandLive() => LiveShapes.CanExpand;

    private bool CanReleaseLive() => LiveShapes.CanRelease;

    [RelayCommand(CanExecute = nameof(CanConvertText))]
    private void ConvertTextToPath() => PathEditing.ConvertTextToPath();

    private bool CanConvertText() => PathEditing.CanConvertText;

    private bool CanConvert() => PathEditing.CanConvert;

    private bool CanStrokeToPath() => PathEditing.CanStrokeToPath;

    private bool CanSimplify() => !PathEditing.IsBusy && Simplification.CanStart;

    private bool CanReverse() => PathEditing.CanReverse;

    // The result is asked for while the canvas draws, so the message waits until the drawing is over.
    private async Task ShowLiveShapeFailureAsync()
    {
        await Task.Yield();
        if (_messages is null)
        {
            return;
        }

        await _messages.ShowErrorAsync(_localizer.T("A live shape could not be computed. The last result stays.")).ConfigureAwait(true);
    }

    private bool CanBoolean() => PathEditing.CanBoolean;

    private bool CanCombine() => PathEditing.CanCombine;

    private bool CanBreakApart() => PathEditing.CanBreakApart;

    private bool CanGroup() => Objects.CanGroup;

    private bool CanUngroup() => Objects.CanUngroup;

    private bool CanBringToFront() => Objects.CanArrange(ArrangeType.ToFront);

    private bool CanBringForward() => Objects.CanArrange(ArrangeType.Forward);

    private bool CanSendBackward() => Objects.CanArrange(ArrangeType.Backward);

    private bool CanSendToBack() => Objects.CanArrange(ArrangeType.ToBack);

    private bool CanLock() => Objects.CanLockSelection;

    private bool CanUnlockAll() => Objects.CanUnlockAll;

    private bool CanHide() => Objects.CanHideSelection;

    private bool CanShowAll() => Objects.CanShowAll;
}
