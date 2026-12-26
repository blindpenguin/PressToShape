using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.Core.Brush;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Which line the next brush stroke can carry on.</summary>
internal partial class EditorState
{
    /// <summary>
    /// The path the last brush stroke made or extended. It is forgotten when another object is selected, the path is gone or another
    /// document takes its place. Choosing a tool keeps it.
    /// </summary>
    [ObservableProperty] public partial Guid? BrushTargetId { get; set; }

    /// <summary>The path a stroke is carrying on right now. It is not shown, the draft stands for it.</summary>
    [ObservableProperty] public partial Guid? BrushContinuedId { get; set; }

    /// <summary>
    /// The line a brush stroke carries on if it starts at one of its ends: the one selected path, or with nothing selected the one of
    /// the last stroke. Only a single open line that can be seen and changed counts, and none while extending is switched off.
    /// </summary>
    public PathShape? BrushTarget
    {
        get
        {
            if (!Brush.ExtendStrokes)
            {
                return null;
            }

            var id = SelectedShapeIds.IsEmpty ? BrushTargetId : SelectedShapeId;
            return id is { } target
                && Document.FindShape(target)?.Shape is PathShape path
                && PathExtension.IsSimpleOpen(path)
                && SelectionQueries.SelectableWithParents(Document, new HashSet<Guid> { target }).ContainsKey(target)
                ? path
                : null;
        }
    }
}
