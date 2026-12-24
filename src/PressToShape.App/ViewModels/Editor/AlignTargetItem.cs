using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>One entry of the "Align to" dropdown.</summary>
internal sealed record AlignTargetItem(AlignTarget Target, string Display);
