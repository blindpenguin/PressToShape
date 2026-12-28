using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The Properties tab: the position, size, rotation and appearance of the selected shapes, and the section expansion.
/// The fields show the current values (updated in place while shapes are dragged or edited elsewhere) and every committed
/// edit is one undo step.
/// </summary>
internal sealed partial class PropertiesViewModel : LocalizedViewModel
{
    private const double MaxCoordinate = 10_000_000;
    private const double MaxStrokeWidth = 1000;

    private readonly EditorState _state;
    private readonly SelectionEditor _editor;
    private readonly ObjectEditor _objects;
    private readonly PathMenuCommands _paths;
    private readonly ObjectMenuCommands _objectCommands;
    private readonly RecentColors _recentColors = new();

    // While a color or the opacity slider is previewed, the preview is built on this document so every update starts from the same shapes.
    private Document? _previewBase;
    private bool _opacityDragging;

    // Whether the running pick from the canvas is for the color of the Brush, or of the sketch tools.
    private bool _pickForBrush;
    private bool _pickForSketch;

    /// <param name="objects">The editor behind the Group and Ungroup buttons. Without one the view model makes its own.</param>
    /// <param name="paths">The commands behind the buttons of the Path Operations section. The shell passes the ones it shares with the menus. Without them the buttons cannot run.</param>
    /// <param name="textMeasurer">Measures texts, so a point text follows a change of its font. Without one its box stays as it is.</param>
    /// <param name="fonts">The font families to choose from. Without one the font list is empty.</param>
    /// <param name="liveShapes">The editor behind the mode buttons of a child of a live shape. Without one they cannot run.</param>
    /// <param name="objectCommands">The commands behind the rotate, flip, align and distribute buttons. The shell passes the ones it shares with the menus. Without them the buttons cannot run.</param>
    public PropertiesViewModel(
        EditorState state,
        SelectionEditor editor,
        ILocalizer localizer,
        ObjectEditor? objects = null,
        PathMenuCommands? paths = null,
        ITextMeasurer? textMeasurer = null,
        IFontCatalog? fonts = null,
        LiveShapeEditor? liveShapes = null,
        ObjectMenuCommands? objectCommands = null,
        GeneratorEditor? generators = null,
        MirrorEditor? mirrors = null,
        MaskEditor? masks = null,
        MaskMenuCommands? maskCommands = null,
        PaletteMenuCommands? paletteCommands = null)
        : base(localizer)
    {
        _liveShapes = liveShapes;
        _textMeasurer = textMeasurer;
        _fonts = fonts;
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
        _objects = objects ?? new ObjectEditor(_state);
        _paths = paths ?? PathMenuCommands.Disabled;
        _objectCommands = objectCommands ?? ObjectMenuCommands.Disabled;

        X = new NumberFieldViewModel(localizer, -MaxCoordinate, MaxCoordinate, value => Transform(HistoryStepType.ChangePosition, (shapes, frame) => SelectionTransforms.SetPosition(shapes, frame, value, null)));
        Y = new NumberFieldViewModel(localizer, -MaxCoordinate, MaxCoordinate, value => Transform(HistoryStepType.ChangePosition, (shapes, frame) => SelectionTransforms.SetPosition(shapes, frame, null, value)));
        Width = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => Transform(HistoryStepType.ChangeSize, (shapes, frame) => SelectionTransforms.SetSize(shapes, frame, value, null, KeepProportions)));
        Height = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => Transform(HistoryStepType.ChangeSize, (shapes, frame) => SelectionTransforms.SetSize(shapes, frame, null, value, KeepProportions)));
        Rotation = new NumberFieldViewModel(localizer, -MaxCoordinate, MaxCoordinate, value => Transform(HistoryStepType.ChangeRotation, (shapes, frame) => SelectionTransforms.SetRotation(shapes, frame, value)));
        StrokeWidth = new NumberFieldViewModel(localizer, 0, MaxStrokeWidth, SetStrokeWidth);
        DashLength = new NumberFieldViewModel(localizer, StrokeDash.MinLength, StrokeDash.MaxLength, value => SetDashLength(value, null));
        GapLength = new NumberFieldViewModel(localizer, StrokeDash.MinLength, StrokeDash.MaxLength, value => SetDashLength(null, value));
        OpacityPercent = new NumberFieldViewModel(localizer, 0, 100, value => _editor.Apply(HistoryStepType.ChangeOpacity, shape => shape with { Appearance = shape.Appearance with { Opacity = value / 100 } }));

        LinkedRadius = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => SetRadius(null, value));
        TopLeftRadius = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => SetRadius(Corner.TopLeft, value));
        TopRightRadius = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => SetRadius(Corner.TopRight, value));
        BottomRightRadius = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => SetRadius(Corner.BottomRight, value));
        BottomLeftRadius = new NumberFieldViewModel(localizer, 0, MaxCoordinate, value => SetRadius(Corner.BottomLeft, value));

        FontSize = new NumberFieldViewModel(localizer, TextShape.MinFontSize, TextShape.MaxFontSize, value => ApplyTextFormat(new TextFormatChange(FontSize: value)));
        LineSpacing = new NumberFieldViewModel(localizer, TextShape.MinLineSpacing, TextShape.MaxLineSpacing, value => ApplyTextFormat(new TextFormatChange(LineSpacing: value)));
        LetterSpacing = new NumberFieldViewModel(localizer, TextShape.MinLetterSpacing, TextShape.MaxLetterSpacing, value => ApplyTextFormat(new TextFormatChange(LetterSpacing: value)));

        NodeX = new NumberFieldViewModel(localizer, -MaxCoordinate, MaxCoordinate, value => Nodes.SetPosition(value, null));
        NodeY = new NumberFieldViewModel(localizer, -MaxCoordinate, MaxCoordinate, value => Nodes.SetPosition(null, value));

        Fill = new ColorFieldViewModel(
            color => PreviewColor(appearance => appearance with { Fill = color }),
            () => CommitColor(HistoryStepType.ChangeFill, Fill!),
            color => SetColorNow(HistoryStepType.ChangeFill, color, appearance => appearance with { Fill = color }));
        Stroke = new ColorFieldViewModel(
            color => PreviewColor(appearance => appearance with { Stroke = color }),
            () => CommitColor(HistoryStepType.ChangeStroke, Stroke!),
            color => SetColorNow(HistoryStepType.ChangeStroke, color, appearance => appearance with { Stroke = color }));

        Palette = new PaletteViewModel(_state, Fill, Stroke, paletteCommands);
        Gradient = new GradientViewModel(_state, localizer);

        Generator = generators is null ? null : new GeneratorPanelViewModel(_state, generators, localizer);
        Mirror = mirrors is null ? null : new MirrorPanelViewModel(_state, mirrors, localizer);
        Mask = masks is null ? null : new MaskPanelViewModel(_state, masks, localizer);
        MaskCommands = maskCommands ?? MaskMenuCommands.Disabled;

        BrushWidth = new NumberFieldViewModel(localizer, BrushPreferences.MinWidth, BrushPreferences.MaxWidth, value => _state.Brush.Width = value);
        BrushSmoothing = new NumberFieldViewModel(localizer, 0, BrushPreferences.MaxSmoothing, value => _state.Brush.Smoothing = value);
        PointWidth = new NumberFieldViewModel(localizer, 0, WidthPoint.MaxFactor * 100, SetPointWidth);
        NibAngle = new NumberFieldViewModel(localizer, -360, 360, SetNibAngle);
        BarBrushWidth = new NumberFieldViewModel(localizer, BrushPreferences.MinWidth, BrushPreferences.MaxWidth, SetBarBrushWidth);
        BrushColor = new ColorFieldViewModel(
            color => PreviewBrushColor(color),
            () => CommitColor(HistoryStepType.ChangeStroke, BrushColor!),
            SetBrushColorNow);
        BrushColor.SetEnabled(true);
        _state.Brush.Changed += (_, _) => RefreshBrushValues();
        SketchSize = new NumberFieldViewModel(localizer, SketchPreferences.MinSize, SketchPreferences.MaxEraserSize, SetSketchSize);
        EraserSize = new NumberFieldViewModel(localizer, CutPreferences.MinWidth, CutPreferences.MaxWidth, value => _state.Cut.EraserWidth = value);
        KnifeGap = new NumberFieldViewModel(localizer, 0, CutPreferences.MaxGap, value => _state.Cut.KnifeGap = value);
        _state.Cut.Changed += (_, _) => RefreshCutValues();
        SketchColor = new ColorFieldViewModel(PreviewSketchColor, CommitSketchColor, SetSketchColorNow);
        SketchColor.SetEnabled(true);
        _state.Sketch.Changed += (_, _) => RefreshSketchValues();

        _state.PropertyChanged += OnStateChanged;
        _state.ColorPicked += OnColorPicked;
        _state.PaintPicked += OnPaintPicked;
        AlignTo = new AlignTargetViewModel(_state.Align, localizer);
        RefreshValues();
        RefreshBrushValues();
        RefreshSketchValues();
        RefreshCutValues();
        RefreshWidthValues();
    }

    /// <summary>The section the view should bring into sight, or <c>null</c>. The view resets it when it has done so.</summary>
    [ObservableProperty] public partial PropertiesSection? SectionToReveal { get; set; }

    /// <summary>Expands the section and asks the view to bring it into sight.</summary>
    public void Reveal(PropertiesSection section)
    {
        IsNodeExpanded |= section == PropertiesSection.Node;
        IsBrushExpanded |= section == PropertiesSection.Brush;
        IsSketchExpanded |= section == PropertiesSection.Sketch;
        IsEraserExpanded |= section == PropertiesSection.Eraser;
        IsKnifeExpanded |= section == PropertiesSection.Knife;
        IsTextExpanded |= section == PropertiesSection.Text;
        IsAppearanceExpanded |= section == PropertiesSection.Appearance;
        SectionToReveal = section;
    }

    public NumberFieldViewModel X { get; }

    public NumberFieldViewModel Y { get; }

    public NumberFieldViewModel Width { get; }

    public NumberFieldViewModel Height { get; }

    /// <summary>The rotation in degrees. Disabled for several shapes.</summary>
    public NumberFieldViewModel Rotation { get; }

    public NumberFieldViewModel StrokeWidth { get; }

    /// <summary>The opacity from 0 to 100.</summary>
    public NumberFieldViewModel OpacityPercent { get; }

    /// <summary>The paint types and the gradient stops.</summary>
    public GradientViewModel Gradient { get; }

    public ColorFieldViewModel Fill { get; }

    public ColorFieldViewModel Stroke { get; }

    /// <summary>The swatches saved with the document.</summary>
    public PaletteViewModel Palette { get; }

    /// <summary>The colors picked lately, most recent first.</summary>
    public IReadOnlyList<Color> RecentColors => _recentColors.Items;

    /// <summary>
    /// Applies every number field that the user is still typing in, as if it had been left. For a layout that hides the fields without
    /// moving the focus first, so a typed value is not lost.
    /// </summary>
    public void CommitPendingEdits()
    {
        Generator?.CommitPendingEdits();
        Mirror?.CommitPendingEdits();
        foreach (var field in new[] { BrushWidth, BrushSmoothing, SketchSize, EraserSize, KnifeGap, PointWidth, NibAngle, X, Y, Width, Height, Rotation, StrokeWidth, DashLength, GapLength, OpacityPercent, FontSize, LineSpacing, LetterSpacing, NodeX, NodeY, LinkedRadius, TopLeftRadius, TopRightRadius, BottomRightRadius, BottomLeftRadius })
        {
            if (field.IsEditing)
            {
                field.IsEditing = false;
                field.Commit();
            }
        }
    }

    public bool HasSelection => _state.HasSelection;

    public bool ShowNothingSelectedHint => !_state.HasSelection;

    /// <summary>The settings of a selected generator. <c>null</c> without an editor for generators.</summary>
    public GeneratorPanelViewModel? Generator { get; }

    public bool ShowGenerator => Sections.HasFlag(PropertiesSection.Appearance) && Generator?.IsShown == true;

    /// <summary>The settings of a selected mirror. <c>null</c> without an editor for mirrors.</summary>
    public MirrorPanelViewModel? Mirror { get; }

    public bool ShowMirror => Sections.HasFlag(PropertiesSection.Appearance) && Mirror?.IsShown == true;

    /// <summary>The settings of a selected mask group. <c>null</c> without an editor for masks.</summary>
    public MaskPanelViewModel? Mask { get; }

    /// <summary>The mask commands behind the Mask button of the quick actions, shared with the menus.</summary>
    public MaskMenuCommands MaskCommands { get; }

    public bool ShowMask => Sections.HasFlag(PropertiesSection.Appearance) && Mask?.IsShown == true;

    /// <summary>
    /// A generator, a mirror or a mask group has its own opacity only: the fill and the stroke are those of the shapes in it. Images
    /// have neither.
    /// </summary>
    public bool ShowFillAndStroke => Generator?.IsShown != true && Mirror?.IsShown != true && Mask?.IsMaskGroupSelected != true && !HasOnlyImagesSelected;

    /// <summary>Whether fill and stroke mean something for the selection, or for the next shape, whichever tool is active.</summary>
    public bool ColorsApply => !HasLiveChildSelected && ShowFillAndStroke;

    private bool HasOnlyImagesSelected =>
        SelectedShapes() is { Count: > 0 } shapes && shapes.All(shape => shape.Leaves().All(leaf => leaf is ImageShape));

    public bool ShowTransform => Sections.HasFlag(PropertiesSection.Transform);

    public bool ShowAppearance => Sections.HasFlag(PropertiesSection.Appearance) && !HasLiveChildSelected;

    public bool ShowPath => Sections != PropertiesSection.None && (Sections.HasFlag(PropertiesSection.Path) || HasPathSelected);

    /// <summary>
    /// Whether the sections that only repeat commands (Align and Distribute, Path Operations, Quick Actions) are offered. The desktop layout
    /// turns this off, because its toolbar has them.
    /// </summary>
    public bool ShowCommandSections
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(ShowAlign));
                OnPropertyChanged(nameof(ShowQuickActions));
                OnPropertyChanged(nameof(ShowPathOperations));
            }
        }
    } = true;

    public bool ShowAlign => ShowCommandSections && Sections.HasFlag(PropertiesSection.Align);

    public bool ShowQuickActions => ShowCommandSections && Sections.HasFlag(PropertiesSection.QuickActions);

    /// <summary>Whether the Path Operations section is shown: the tool has it and two or more objects are selected.</summary>
    public bool ShowPathOperations => ShowCommandSections && Sections.HasFlag(PropertiesSection.PathOperations) && _state.SelectedCount >= 2;

    /// <summary>The commands of the buttons of the Path Operations section. Each can run only when the same item of the Path menu can.</summary>
    public PathMenuCommands PathOperations => _paths;

    /// <summary>The commands behind the rotate, flip, align and distribute buttons.</summary>
    public ObjectMenuCommands TransformCommands => _objectCommands;

    /// <summary>Whether the Crop button is shown: one image is selected.</summary>
    public bool ShowCrop => SelectedShapes() is [ImageShape];

    /// <summary>The "Align to" dropdown.</summary>
    public AlignTargetViewModel AlignTo { get; }

    /// <summary>Whether the selection header is shown: any tool that has at least one section.</summary>
    public bool ShowHeader => Sections != PropertiesSection.None;

    /// <summary>Whether the active tool has no properties, so a hint replaces the sections.</summary>
    public bool ShowNoPropertiesHint => Sections == PropertiesSection.None;

    private PropertiesSection Sections => PropertiesSections.For(_state.ActiveTool);

    /// <summary>"Nothing selected", "1 selected" or "N selected".</summary>
    public string Header => _state.SelectedCount switch
    {
        0 => Localizer.T(N("Nothing selected")),
        1 => Localizer.T(N("1 selected")),
        var count => string.Format(Localizer.Culture, Localizer.T("{0} selected"), count),
    };

    /// <summary>The value of the opacity slider, 0 to 100. Follows the shapes unless the slider is being dragged.</summary>
    [ObservableProperty] public partial double OpacitySliderValue { get; private set; } = 100;

    /// <summary>Whether changing the width or height changes the other one in the same ratio.</summary>
    [ObservableProperty] public partial bool KeepProportions { get; set; }

    [ObservableProperty] public partial bool IsTransformExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsAppearanceExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsPathExpanded { get; set; }

    [ObservableProperty] public partial bool IsLiveShapeExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsAlignExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsQuickActionsExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsPathOperationsExpanded { get; set; } = true;

    /// <summary>Groups the selected shapes (Quick Actions).</summary>
    [RelayCommand(CanExecute = nameof(CanGroup))]
    private void Group() => _objects.Group();

    /// <summary>Ungroups the selected groups (Quick Actions).</summary>
    [RelayCommand(CanExecute = nameof(CanUngroup))]
    private void Ungroup() => _objects.Ungroup();

    private bool CanGroup() => _objects.CanGroup;

    private bool CanUngroup() => _objects.CanUngroup;

    /// <summary>Sets the rotation of every selected shape to 0 as one step.</summary>
    [RelayCommand(CanExecute = nameof(CanResetTransform))]
    private void ResetTransform() => _editor.ApplyTransform(HistoryStepType.ResetTransform, SelectionTransforms.ResetRotation);

    /// <summary>Starts a pick from the canvas for the fill or the stroke. The next click on a shape sets that color.</summary>
    public void StartPick(ColorPickTarget target)
    {
        _pickForBrush = false;
        _pickForSketch = false;
        _state.BeginColorPick(target);
    }

    /// <summary>Starts a pick from the canvas for the color of the Brush.</summary>
    public void StartBrushPick()
    {
        StartPick(ColorPickTarget.Stroke);
        _pickForBrush = true;
    }

    /// <summary>Starts a pick from the canvas for the color of the sketch tools.</summary>
    public void StartSketchPick()
    {
        StartPick(ColorPickTarget.Fill);
        _pickForSketch = true;
    }

    /// <summary>The user started to move the opacity slider. The changes until <see cref="EndOpacityDrag"/> are one step.</summary>
    public void BeginOpacityDrag()
    {
        if (OpacityPercent.IsEnabled)
        {
            _opacityDragging = true;
        }
    }

    /// <summary>Shows the slider's opacity on the canvas. Ignored unless a drag began.</summary>
    public void PreviewOpacity(double percent)
    {
        if (!_opacityDragging || !double.IsFinite(percent))
        {
            return;
        }

        var opacity = Math.Clamp(percent, 0, 100) / 100;
        OpacitySliderValue = opacity * 100;
        Preview(shape => shape with { Appearance = shape.Appearance with { Opacity = opacity } });
    }

    /// <summary>The slider was let go. Records what was shown as one step, if the opacity changed.</summary>
    public void EndOpacityDrag()
    {
        if (_opacityDragging)
        {
            _opacityDragging = false;
            CommitPreview(HistoryStepType.ChangeOpacity);
        }
    }

    // A picked color is applied like one chosen in the picker: one step for a selection, the defaults without one.
    private void OnColorPicked(ColorPickTarget target, Color color)
    {
        if (target == ColorPickTarget.Stop)
        {
            Gradient.StopColor.SetColor(color);
            AddRecent(color);
            return;
        }

        if (_pickForSketch)
        {
            SetSketchColorNow(color);
            return;
        }

        var field = target != ColorPickTarget.Stroke ? Fill : _pickForBrush ? BrushColor : Stroke;
        // A gradient is replaced even by the color of its first stop, which the picker path would take for no change.
        if (field.Paint is GradientPaint)
        {
            field.SetColor(color);
            AddRecent(color);
            return;
        }

        field.BeginEdit();
        field.Update(color);
        field.EndEdit();
    }

    // Each selected shape gets the paint, fitted to its own box; without a selection it becomes the default.
    private void OnPaintPicked(ColorPickTarget target, Paint paint)
    {
        // The sketch tools have no gradients.
        if (_pickForSketch)
        {
            if (paint.FlatColor is { } flat)
            {
                SetSketchColorNow(flat);
            }

            return;
        }

        var toStroke = target == ColorPickTarget.Stroke;
        SetColorNow(
            toStroke ? HistoryStepType.ChangeStroke : HistoryStepType.ChangeFill,
            null,
            appearance => toStroke ? appearance with { Stroke = paint } : appearance with { Fill = paint });
    }

    // A group has no rotation of its own, and resetting would turn the shapes inside it, so a selection with a group cannot be reset.
    private bool CanResetTransform() => SelectedShapes() is var shapes && shapes.All(shape => shape is not GroupShape) && shapes.Any(shape => shape.Rotation != 0);

    private IReadOnlyList<Shape> SelectedShapes() => SelectionQueries.SelectedShapes(_state.Document, _state.SelectedShapeIds);

    private void Transform(HistoryStepType type, Func<IReadOnlyList<Shape>, SelectionFrame, IReadOnlyList<Shape>> change) =>
        _editor.ApplyTransformWithFrame(type, change);

    // With nothing selected, the color is the default for the next shapes: it changes no document and makes no history step.
    private void PreviewColor(Func<Appearance, Appearance> change)
    {
        if (RestyleDraft(change))
        {
            return;
        }

        if (_state.HasSelection)
        {
            Preview(shape => shape with { Appearance = change(shape.Appearance) });
        }
        else
        {
            _state.DefaultAppearance = change(_state.DefaultAppearance);
        }
    }

    // A preview of shapes (it has a base document) becomes one step. A preview of the defaults is already in effect.
    private void CommitColor(HistoryStepType type, ColorFieldViewModel field)
    {
        if (_previewBase is not null)
        {
            CommitPreview(type);
        }

        AddRecent(field.Color);
    }

    /// <summary>Exchanges fill and stroke of each selected object, or of the preset when nothing is selected.</summary>
    public void SwapColors() =>
        SetColorNow(HistoryStepType.SwapColors, null, appearance => appearance with { Fill = appearance.Stroke, Stroke = appearance.Fill });

    /// <summary>Gives the selection, or the preset, the start colors of the app. Width and line style stay.</summary>
    public void ResetColors() =>
        SetColorNow(HistoryStepType.ResetColors, null, appearance => appearance with { Fill = Appearance.Default.Fill, Stroke = Appearance.Default.Stroke });

    private void SetStrokeWidth(double width)
    {
        Func<Appearance, Appearance> change = appearance => appearance with { StrokeWidth = width };
        if (_state.HasSelection)
        {
            _editor.Apply(HistoryStepType.ChangeStrokeWidth, shape => shape with { Appearance = change(shape.Appearance) });
        }
        else
        {
            _state.DefaultAppearance = change(_state.DefaultAppearance);
        }
    }

    private void SetColorNow(HistoryStepType type, Color? color, Func<Appearance, Appearance> change)
    {
        if (!RestyleDraft(change))
        {
            if (_state.HasSelection)
            {
                _editor.Apply(type, shape => shape with { Appearance = change(shape.Appearance) });
            }
            else
            {
                _state.DefaultAppearance = change(_state.DefaultAppearance);
            }
        }

        if (color is { } value)
        {
            AddRecent(value);
        }
    }

    // While a text is edited, a color goes to its draft. A new text has nothing selected, so the color is also the default, as without
    // an edit.
    private bool RestyleDraft(Func<Appearance, Appearance> change)
    {
        if (_state.TextEdit is not { } edit)
        {
            return false;
        }

        edit.SetAppearance(change);
        if (!_state.HasSelection)
        {
            _state.DefaultAppearance = change(_state.DefaultAppearance);
        }

        _state.NotifyTextRestyled();
        return true;
    }

    private void ShowDraftColors()
    {
        if (_state.TextEdit is { } edit)
        {
            Fill.SetValue(edit.Text.Appearance.Fill, false);
            Stroke.SetValue(edit.Text.Appearance.Stroke, false);
        }
    }

    private void AddRecent(Color color)
    {
        _recentColors.Add(color);
        OnPropertyChanged(nameof(RecentColors));
    }

    // Shows a color on the canvas while the picker is open. Not a step yet: the picker closing records it.
    private void Preview(Func<Shape, Shape> change)
    {
        _previewBase ??= _state.Document;
        var changed = new Dictionary<Guid, Shape>();
        foreach (var shape in SelectionQueries.SelectedLeaves(_previewBase, _state.SelectedShapeIds))
        {
            var replacement = change(shape);
            if (!Equals(replacement, shape))
            {
                changed[shape.Id] = replacement;
            }
        }

        // A swatch added while the picker is open stays: the preview is built on the shapes of the base, not on its palette.
        var document = _previewBase.UpdateShapes(changed) with { Palette = _state.Document.Palette };
        _state.Preview(document);
    }

    private void CommitPreview(HistoryStepType type)
    {
        _previewBase = null;
        _state.Commit(type);
    }

    private void RefreshValues()
    {
        OnPropertyChanged(nameof(ShowGenerator));
        OnPropertyChanged(nameof(ShowMirror));
        OnPropertyChanged(nameof(ShowMask));
        OnPropertyChanged(nameof(ShowFillAndStroke));
        OnPropertyChanged(nameof(ShowCrop));
        RefreshLiveShapeValues();
        RefreshPathValues();
        RefreshNodeValues();
        RefreshCornerValues();
        RefreshTextValues();
        var shapes = SelectedShapes();
        var values = SelectionValues.From(shapes);
        if (values is null)
        {
            foreach (var field in new[] { X, Y, Width, Height, Rotation, OpacityPercent })
            {
                field.SetValue(null);
            }

            // Without a selection the color and stroke width fields edit the defaults for the next shapes.
            var defaults = _state.DefaultAppearance;
            StrokeWidth.SetValue(defaults.StrokeWidth);
            Fill.SetEnabled(true);
            Stroke.SetEnabled(true);
            Fill.SetValue(defaults.Fill, false);
            Stroke.SetValue(defaults.Stroke, false);
            ShowStrokeStyle(defaults.StrokeCap, defaults.StrokeJoin, defaults.Dash.Type, defaults.Dash.Dash, false, defaults.Dash.Gap, false);
            ResetTransformCommand.NotifyCanExecuteChanged();
            ShowDraftColors();
            return;
        }

        X.SetValue(values.X);
        Y.SetValue(values.Y);
        Width.SetValue(values.Width);
        Height.SetValue(values.Height);
        Rotation.SetValue(values.IsSingle ? values.Rotation : null);
        StrokeWidth.SetValue(values.StrokeWidth.Value, values.StrokeWidth.IsMixed);
        OpacityPercent.SetValue(values.Opacity.Value * 100, values.Opacity.IsMixed);
        if (!_opacityDragging)
        {
            OpacitySliderValue = values.Opacity.Value * 100;
        }
        Fill.SetEnabled(true);
        Stroke.SetEnabled(true);
        Fill.SetValue(values.Fill.Value, values.Fill.IsMixed);
        Stroke.SetValue(values.Stroke.Value, values.Stroke.IsMixed);
        ShowStrokeStyle(
            values.StrokeCap.IsMixed ? null : values.StrokeCap.Value,
            values.StrokeJoin.IsMixed ? null : values.StrokeJoin.Value,
            values.DashType.IsMixed ? null : values.DashType.Value,
            values.DashLength.Value,
            values.DashLength.IsMixed,
            values.GapLength.Value,
            values.GapLength.IsMixed);
        ResetTransformCommand.NotifyCanExecuteChanged();
        ShowDraftColors();
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorState.Document) or nameof(EditorState.SelectedShapeIds))
        {
            GroupCommand.NotifyCanExecuteChanged();
            UngroupCommand.NotifyCanExecuteChanged();
        }

        switch (e.PropertyName)
        {
            case nameof(EditorState.Document):
                RefreshValues();
                RefreshBarBrushValues();
                RefreshWidthValues();
                break;
            case nameof(EditorState.SelectedShapeIds):
                _previewBase = null;
                _sliderDrag = null;
                RefreshValues();
                RefreshBarBrushValues();
                RefreshWidthValues();
                break;
            case nameof(EditorState.SelectedWidthPoint):
                RefreshWidthValues();
                break;
            case nameof(EditorState.SelectedNodes):
                RefreshNodeValues();
                break;
            case nameof(EditorState.IsDragInProgress):
                // The mode can only be changed between drags, and the press that starts a drag selects the child first.
                OnPropertyChanged(nameof(LiveModeEnabled));
                NotifyLiveModeCommands();
                break;
            case nameof(EditorState.HasSelection):
                OnPropertyChanged(nameof(HasSelection));
                OnPropertyChanged(nameof(ShowNothingSelectedHint));
                break;
            case nameof(EditorState.ActiveTool):
                OnPropertyChanged(nameof(ShowTransform));
                OnPropertyChanged(nameof(ShowAppearance));
                OnPropertyChanged(nameof(ShowGenerator));
                OnPropertyChanged(nameof(ShowMirror));
                OnPropertyChanged(nameof(ShowMask));
                RefreshLiveShapeValues();
                OnPropertyChanged(nameof(ShowPath));
                OnPropertyChanged(nameof(ShowBrush));
                OnPropertyChanged(nameof(ShowSketch));
                OnPropertyChanged(nameof(ShowEraser));
                OnPropertyChanged(nameof(ShowKnife));
                RefreshSketchValues();
                RefreshWidthValues();
                OnPropertyChanged(nameof(ShowCorners));
                OnPropertyChanged(nameof(ShowText));
                RefreshTextValues();
                OnPropertyChanged(nameof(ShowNode));
                OnPropertyChanged(nameof(ShowNodeTypeTools));
                OnPropertyChanged(nameof(ShowAlign));
                OnPropertyChanged(nameof(ShowQuickActions));
                OnPropertyChanged(nameof(ShowPathOperations));
                OnPropertyChanged(nameof(ShowHeader));
                OnPropertyChanged(nameof(ShowNoPropertiesHint));
                break;
            case nameof(EditorState.DefaultAppearance):
                RefreshBrushValues();
                if (!_state.HasSelection)
                {
                    RefreshValues();
                }

                break;
            case nameof(EditorState.SelectedCount):
                OnPropertyChanged(nameof(Header));
                OnPropertyChanged(nameof(ShowPathOperations));
                break;
            case nameof(EditorState.LinkCornerRadii):
                OnPropertyChanged(nameof(LinkCorners));
                break;
            case nameof(EditorState.TextDefaults):
                RefreshTextValues();
                break;
            case nameof(EditorState.TextEdit):
                RefreshValues();
                break;
        }
    }
}
