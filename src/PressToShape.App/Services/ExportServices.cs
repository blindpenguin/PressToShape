using PressToShape.App.Settings;

namespace PressToShape.App.Services;

/// <summary>What export needs besides the file services: its dialog, the exporter and the settings for the last choices.</summary>
internal sealed record ExportServices(IExportDialogs Dialogs, IDocumentExporter Exporter, ISettingsStore Settings);
