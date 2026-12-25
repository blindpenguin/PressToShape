using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>What the editors of container objects (live shapes, generators, mirrors) do with the selection.</summary>
internal static class ContainerSelection
{
    /// <summary>Takes the sources out one after the other. A failure of one fails all, so nothing changes.</summary>
    public static PathOperationResult RemoveAll(Document document, IReadOnlyList<Guid> ids, Func<Document, Guid, PathOperationResult> remove)
    {
        var current = document;
        foreach (var id in ids)
        {
            var result = remove(current, id);
            if (!result.Succeeded)
            {
                return result;
            }

            current = result.Document!;
        }

        return PathOperationResult.Success(current, ids);
    }

    /// <summary>The one selected container that matches and the other selected shapes, or <c>null</c> without both.</summary>
    public static (Guid Container, IReadOnlyList<Guid> Others)? AddPlan(EditorState state, Func<GroupShape, bool> matches)
    {
        var containers = state.SelectedShapeIds.Where(id => state.Document.FindShape(id)?.Shape is GroupShape group && matches(group)).ToList();
        return containers.Count == 1 && state.SelectedShapeIds.Length >= 2
            ? (containers[0], state.SelectedShapeIds.Where(id => id != containers[0]).ToImmutableArray())
            : null;
    }
}
