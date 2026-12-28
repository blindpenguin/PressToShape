using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.Core.Cutting;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Cutting with the eraser, the knife and the scissors.</summary>
internal sealed partial class EditorState
{
    /// <summary>The trail of the eraser or knife drag in progress.</summary>
    [ObservableProperty] public partial CutTrail? CutTrail { get; set; }

    /// <summary>Raised once for a cut that left some types of objects as they are.</summary>
    public event EventHandler<IReadOnlyList<CutSkippedType>>? CutSkipped;

    /// <summary>Raised when a cut could not be computed. Nothing changed.</summary>
    public event EventHandler? CutFailed;

    /// <summary>The number of nodes above which a cut is computed off the UI thread.</summary>
    internal int CutBackgroundNodeLimit { get; set; } = BooleanEngine.BackgroundNodeLimit;

    /// <summary>Runs a cut off the UI thread. Tests pass their own to control when it ends.</summary>
    internal Func<Func<CutResult>, Task<CutResult>> CutInBackground { get; set; } = Task.Run;

    /// <summary>
    /// Cuts the document as one step. A large drawing is computed off the UI thread, and the result is dropped if the document
    /// changed in the meantime.
    /// </summary>
    public async Task CutAsync(CutTool tool)
    {
        ArgumentNullException.ThrowIfNull(tool);
        ConfirmPlacement();
        var document = Document;
        var selected = SelectedShapeIds;
        CutResult Work() => CutOperations.Apply(document, tool, selected, Guid.NewGuid);

        CutResult result;
        try
        {
            result = NodesOf(document) > CutBackgroundNodeLimit ? await CutInBackground(Work).ConfigureAwait(true) : Work();
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArithmeticException or ArgumentException)
        {
            result = new CutResult(document, [], [], IsFailed: true);
        }

        if (!ReferenceEquals(document, Document))
        {
            return;
        }

        if (result.IsFailed)
        {
            CutFailed?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (!ReferenceEquals(result.Document, document))
        {
            var type = tool.Type switch
            {
                CutType.Erase => HistoryStepType.Erase,
                CutType.Slice => HistoryStepType.Cut,
                _ => HistoryStepType.BreakPath,
            };
            Edit(type, _ => result.Document);

            // The pieces join a selection; without one nothing gets selected.
            SetSelection(selected.IsEmpty || tool.Type == CutType.Break ? selected : [.. selected, .. result.PieceIds]);
        }

        if (!result.Skipped.IsEmpty)
        {
            CutSkipped?.Invoke(this, result.Skipped);
        }
    }

    private static int NodesOf(Document document)
    {
        static int Of(Shape shape) => shape switch
        {
            PathShape path => path.SubPaths.Sum(subPath => subPath.Nodes.Length),
            GroupShape group => group.Children.Sum(Of),
            _ => 4,
        };

        return document.Layers.Sum(layer => layer.Shapes.Sum(Of));
    }
}
