using PressToShape.App.Services;
using PressToShape.App.Settings;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the Palettes page of the settings needs from the outside.</summary>
internal sealed record PaletteSettingsServices(IPaletteStore Store, IFileStore Files, IFileDialogs Dialogs, IMessageDialogs Messages);
