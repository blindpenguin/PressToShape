using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// What ending a text edit does to a document. The commit of the edit and the recovery copy of a running edit both use it, so they cannot
/// differ.
/// </summary>
internal static class TextEditResult
{
    /// <summary>
    /// The document with the edited text in it: a new text added to the layer, the content of an existing one replaced, or an emptied one
    /// removed. Returns the same instance when the edit changes nothing, also when the layer cannot take a new text.
    /// </summary>
    public static Document Apply(Document document, TextEditSession session, Guid activeLayerId, ITextMeasurer? measurer)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(session);

        var text = session.Text;
        Document WithMeasuredBox(Document changed) =>
            measurer is null ? changed : TextOperations.ApplyLayout(changed, text.Id, measurer.Layout(text));

        return session.Outcome switch
        {
            TextEditOutcome.Create when document.Layers.FirstOrDefault(l => l.Id == activeLayerId) is { IsVisible: true, IsLocked: false, Sketch: null } =>
                WithMeasuredBox(TextOperations.Create(document, activeLayerId, text)),
            TextEditOutcome.Update => WithMeasuredBox(Restyled(TextOperations.SetText(document, text.Id, text.Text), session)),
            TextEditOutcome.Delete => document.RemoveShapes(new HashSet<Guid> { text.Id }),
            _ => document,
        };
    }

    // Only a format or color that was changed while editing is taken over, so a content edit leaves the rest of the text alone.
    private static Document Restyled(Document document, TextEditSession session) =>
        session.IsRestyled ? document.UpdateShape(session.TextId, shape => session.WithStyleOf((TextShape)shape)) : document;

    /// <summary>
    /// The drawing as it would be kept now: the last recorded step, so a drag or preview that is still going on is left out, with a running
    /// text edit applied. Neither the state nor its history changes.
    /// </summary>
    public static Document Snapshot(EditorState state, ITextMeasurer? measurer)
    {
        ArgumentNullException.ThrowIfNull(state);

        var document = state.WithPlacement(state.History.Current);
        return state.TextEdit is { } session ? Apply(document, session, state.ActiveLayerId, measurer) : document;
    }
}
