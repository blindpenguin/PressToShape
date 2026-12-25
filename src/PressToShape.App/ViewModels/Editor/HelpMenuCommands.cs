using System.Windows.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the Help menu items do. A layout without them leaves the items disabled.</summary>
internal sealed record HelpMenuCommands(ICommand UserManual, ICommand Shortcuts, ICommand About);
