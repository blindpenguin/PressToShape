namespace PressToShape.App.Workspace;

internal sealed partial class EditorState
{
    /// <summary>What the Align commands align to. It is a user setting: changing it is no edit of the document and no step of the history.</summary>
    public AlignPreferences Align { get; }
}
