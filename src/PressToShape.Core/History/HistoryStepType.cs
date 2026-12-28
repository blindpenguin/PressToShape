namespace PressToShape.Core.History;

/// <summary>What a step of the history did. The app turns each value into a translated name.</summary>
public enum HistoryStepType
{
    /// <summary>A rectangle was drawn.</summary>
    DrawRectangle,

    /// <summary>An ellipse was drawn.</summary>
    DrawEllipse,

    /// <summary>A shape was moved.</summary>
    MoveShape,

    /// <summary>A shape was deleted.</summary>
    DeleteShape,

    /// <summary>A layer was hidden.</summary>
    HideLayer,

    /// <summary>A layer was shown.</summary>
    ShowLayer,

    /// <summary>A layer was locked.</summary>
    LockLayer,

    /// <summary>A layer was unlocked.</summary>
    UnlockLayer,

    /// <summary>Shapes were resized.</summary>
    ResizeShapes,

    /// <summary>Shapes were rotated.</summary>
    RotateShapes,

    /// <summary>Shapes were moved with the arrow keys.</summary>
    NudgeShapes,

    /// <summary>Shapes were pasted.</summary>
    PasteShapes,

    /// <summary>Shapes were cut.</summary>
    CutShapes,

    /// <summary>Shapes were duplicated.</summary>
    DuplicateShapes,

    /// <summary>The rotation of shapes was reset.</summary>
    ResetTransform,

    /// <summary>The position of shapes was typed in.</summary>
    ChangePosition,

    /// <summary>The size of shapes was typed in.</summary>
    ChangeSize,

    /// <summary>The rotation of shapes was typed in.</summary>
    ChangeRotation,

    /// <summary>The fill of shapes was changed.</summary>
    ChangeFill,

    /// <summary>The stroke of shapes was changed.</summary>
    ChangeStroke,

    /// <summary>The stroke width of shapes was changed.</summary>
    ChangeStrokeWidth,

    /// <summary>A copied appearance was given to shapes.</summary>
    PasteAppearance,

    /// <summary>The stroke cap of shapes was changed.</summary>
    ChangeStrokeCap,

    /// <summary>The stroke join of shapes was changed.</summary>
    ChangeStrokeJoin,

    /// <summary>The opacity of shapes was changed.</summary>
    ChangeOpacity,

    /// <summary>The opacity of a layer was changed.</summary>
    ChangeLayerOpacity,

    /// <summary>A colour was added to the palette.</summary>
    AddSwatch,

    /// <summary>A colour was removed from the palette.</summary>
    RemoveSwatch,

    /// <summary>Shapes were grouped.</summary>
    GroupShapes,

    /// <summary>Groups were ungrouped.</summary>
    UngroupShapes,

    /// <summary>Shapes were brought to the front.</summary>
    BringToFront,

    /// <summary>Shapes were brought forward.</summary>
    BringForward,

    /// <summary>Shapes were sent backward.</summary>
    SendBackward,

    /// <summary>Shapes were sent to the back.</summary>
    SendToBack,

    /// <summary>A shape was moved to another place in the stacking order, for example by dragging it in the object list.</summary>
    ReorderShape,

    /// <summary>Shapes were locked.</summary>
    LockShapes,

    /// <summary>Shapes were unlocked.</summary>
    UnlockShapes,

    /// <summary>Shapes were hidden.</summary>
    HideShapes,

    /// <summary>Shapes were shown.</summary>
    ShowShapes,

    /// <summary>Every shape was unlocked.</summary>
    UnlockAll,

    /// <summary>Every shape was shown.</summary>
    ShowAll,

    /// <summary>A shape was renamed.</summary>
    RenameShape,

    /// <summary>A path was drawn with the Pen.</summary>
    DrawPath,

    /// <summary>A point was added to a path.</summary>
    AddPathNode,

    /// <summary>A point was deleted from a path.</summary>
    DeletePathNode,

    /// <summary>A path was opened or closed, or its fill rule was changed.</summary>
    ChangePath,

    /// <summary>Points of a path were moved, with a drag, the arrow keys or typed numbers.</summary>
    MovePathPoints,

    /// <summary>A handle of a path point was moved.</summary>
    MovePathHandle,

    /// <summary>The type of path points was changed (corner, smooth, symmetric).</summary>
    ChangeNodeType,

    /// <summary>A segment of a path was bent by dragging it.</summary>
    BendSegment,

    /// <summary>A segment of a path was made straight or curved.</summary>
    ChangeSegment,

    /// <summary>Points of a path were merged, or the ends of lines were closed or joined.</summary>
    MergeNodes,

    /// <summary>Points were deleted from a path.</summary>
    DeletePathPoints,

    /// <summary>The corner radius of a rectangle was changed, by a field or by dragging a radius handle.</summary>
    ChangeCornerRadius,

    /// <summary>A layer was added.</summary>
    AddLayer,

    /// <summary>A layer was deleted.</summary>
    DeleteLayer,

    /// <summary>A layer was renamed.</summary>
    RenameLayer,

    /// <summary>A layer was moved to another place in the stacking order of the layers.</summary>
    ReorderLayer,

    /// <summary>A layer was duplicated.</summary>
    DuplicateLayer,

    /// <summary>A layer was merged into the layer below it.</summary>
    MergeLayers,

    /// <summary>Shapes were moved to another layer.</summary>
    MoveToLayer,

    /// <summary>Shapes were combined with the union operation into one path.</summary>
    Union,

    /// <summary>Shapes were combined with the difference operation into one path.</summary>
    Difference,

    /// <summary>Shapes were combined with the intersection operation into one path.</summary>
    Intersection,

    /// <summary>Shapes were combined with the exclusion operation into one path.</summary>
    Exclusion,

    /// <summary>Paths were joined into one compound path.</summary>
    Combine,

    /// <summary>A compound path was split into one path for each sub-path.</summary>
    BreakApart,

    /// <summary>Rectangles and ellipses were converted to paths.</summary>
    ConvertToPath,

    /// <summary>The direction of paths was reversed.</summary>
    ReverseDirection,

    /// <summary>A guide was dragged out of a ruler.</summary>
    CreateGuide,

    /// <summary>A guide was moved.</summary>
    MoveGuide,

    /// <summary>A guide was deleted.</summary>
    DeleteGuide,

    /// <summary>A text was created with its content.</summary>
    CreateText,

    /// <summary>The content of a text was edited.</summary>
    EditText,

    /// <summary>The font, size, style, alignment or spacing of texts was changed.</summary>
    FormatText,

    /// <summary>Texts were converted to paths.</summary>
    ConvertTextToPath,
    /// <summary>Shapes were made into a live shape.</summary>
    MakeLiveShape,

    /// <summary>Shapes were added to a live shape.</summary>
    AddToLiveShape,

    /// <summary>A child was taken out of a live shape.</summary>
    RemoveFromLiveShape,

    /// <summary>A live shape was turned into a plain path.</summary>
    ExpandLiveShape,

    /// <summary>A live shape was released into its children.</summary>
    ReleaseLiveShape,

    /// <summary>The operation of a child of a live shape was changed.</summary>
    ChangeLiveOperation,

    /// <summary>Shapes were turned by 90 degrees.</summary>
    RotateQuarter,

    /// <summary>Shapes were mirrored.</summary>
    Flip,

    /// <summary>Shapes were aligned to each other or to the artboard.</summary>
    AlignShapes,

    /// <summary>Shapes were spaced evenly.</summary>
    DistributeShapes,

    /// <summary>Shapes were made into a generator.</summary>
    MakeGenerator,

    /// <summary>Sources were added to a generator.</summary>
    AddToGenerator,

    /// <summary>A source was taken out of a generator.</summary>
    RemoveFromGenerator,

    /// <summary>A setting of a generator was changed.</summary>
    ChangeGenerator,

    /// <summary>A generator got new random values.</summary>
    ShuffleGenerator,

    /// <summary>A generator was turned into a group of its copies.</summary>
    ExpandGenerator,

    /// <summary>A generator was released into its sources.</summary>
    ReleaseGenerator,

    /// <summary>A mirror was made from shapes.</summary>
    MakeMirror,

    /// <summary>Shapes were moved into a mirror.</summary>
    AddToMirror,

    /// <summary>A source was taken out of a mirror.</summary>
    RemoveFromMirror,

    /// <summary>The axes or settings of a mirror were changed.</summary>
    ChangeMirror,

    /// <summary>A mirror was expanded into shapes.</summary>
    ExpandMirror,

    /// <summary>A mirror was released into its sources.</summary>
    ReleaseMirror,

    /// <summary>A mask group was made from shapes.</summary>
    MakeMask,

    /// <summary>Shapes were moved into a mask group.</summary>
    AddToMask,

    /// <summary>A content shape was taken out of a mask group.</summary>
    RemoveFromMask,

    /// <summary>The settings of a mask were changed.</summary>
    ChangeMask,

    /// <summary>A mask group was released into its shapes.</summary>
    ReleaseMask,

    /// <summary>A clip group was made from shapes.</summary>
    MakeClipGroup,

    /// <summary>The stops or the direction of a gradient were changed.</summary>
    ChangeGradient,

    /// <summary>A stroke was drawn with the brush.</summary>
    DrawBrush,

    /// <summary>A line was drawn with the pencil on a sketch layer.</summary>
    DrawSketch,

    /// <summary>Pixels of a sketch layer were erased.</summary>
    EraseSketch,

    /// <summary>An area of a sketch layer was filled with color.</summary>
    FillSketch,

    /// <summary>A part of a sketch was moved, resized or turned.</summary>
    MoveSketchSelection,

    /// <summary>A part of a sketch was deleted.</summary>
    DeleteSketchSelection,

    /// <summary>A reference picture of a sketch layer was loaded or placed again.</summary>
    SetReference,

    /// <summary>A reference picture of a sketch layer was removed.</summary>
    RemoveReference,

    /// <summary>A reference picture of a sketch layer was faded.</summary>
    FadeReference,

    /// <summary>The size of the artboard was changed.</summary>
    ChangeArtboardSize,

    /// <summary>The dashes of strokes were changed.</summary>
    ChangeStrokeDash,
    StrokeToPath,
    SimplifyPath,

    /// <summary>Pictures were imported as images.</summary>
    ImportImage,

    /// <summary>The layers of an SVG file were added.</summary>
    ImportSvg,

    /// <summary>The visible part of an image was changed.</summary>
    CropImage,

    /// <summary>A width point was added to a line.</summary>
    AddWidthPoint,

    /// <summary>The width at a width point was changed.</summary>
    ChangeWidth,

    /// <summary>A width point was moved along its line.</summary>
    MoveWidthPoint,

    /// <summary>A width point was deleted.</summary>
    DeleteWidthPoint,

    /// <summary>A width preset was applied to lines.</summary>
    ApplyWidthPreset,

    /// <summary>Fill and stroke of shapes were exchanged.</summary>
    SwapColors,

    /// <summary>Fill and stroke of shapes were set back to the start colors.</summary>
    ResetColors,

    /// <summary>A palette file was imported into the swatches.</summary>
    ImportPalette,

    /// <summary>A stored palette was loaded into the swatches.</summary>
    LoadPalette,

    /// <summary>Shapes were cut with the eraser.</summary>
    Erase,

    /// <summary>Shapes were split with the knife.</summary>
    Cut,

    /// <summary>An outline was broken with the scissors.</summary>
    BreakPath,
}
