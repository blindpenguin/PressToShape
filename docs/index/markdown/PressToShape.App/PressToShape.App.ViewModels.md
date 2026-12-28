# PressToShape.App.ViewModels

Project: PressToShape.App

## LocalizedViewModel (class)

`internal abstract class LocalizedViewModel : ViewModelBase`

Source: `src/PressToShape.App/ViewModels/LocalizedViewModel.cs:12-32`

Base class for view models that show translated text. When the language changes it notifies that every property may have changed, so bindings to translated properties refresh. Only use it for view models that live as long as the application: it never unsubscribes from the localizer.

**Members**

- `protected LocalizedViewModel(ILocalizer localizer)` - _(no documentation)_
- `protected ILocalizer Localizer { get; }` - _(no documentation)_
- `protected void OnLanguageRefreshed()` - Called after the language changed, before property change notifications. Override to refresh cached text.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Inherited by `PressToShape.App.ViewModels.Desktop.MenuItemViewModel`
- Inherited by `PressToShape.App.ViewModels.Desktop.ToolbarButtonViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.AlignTargetViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.CropBarViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.DocumentAnchorViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.ExportViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.GeneratorColorsViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.GeneratorPanelViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.GeneratorVariationViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.HistoryItemViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.LayersViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.MaskPanelViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.MirrorPanelViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.NewDocumentPresetGroupViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.NewDocumentPresetViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.NewDocumentViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.NumberFieldViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.PalettesSettingsPageViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.PlacementBarViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.PropertiesViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.RecoveryViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.RingMenuViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.SettingsCategoryViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.SettingsViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.SimplifyBarViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.StatusBarViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.ToolItemViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.ZoomViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.ActionViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.ActionsSectionViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.ActionsTabViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.PanelButtonViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.TabletPanelViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.ToolMenuViewModel`
- Inherits `PressToShape.App.ViewModels.ViewModelBase`

## MessageDialogButtonViewModel (record)

`internal sealed record MessageDialogButtonViewModel : IEquatable<MessageDialogButtonViewModel>`

Source: `src/PressToShape.App/ViewModels/MessageDialogButtonViewModel.cs:11-11`

One button of a message dialog. Choosing it closes the dialog with Result.

**Members**

- `public MessageDialogButtonViewModel(string Text, int Result, bool IsDefault, bool IsCancel, ICommand Command)` - One button of a message dialog. Choosing it closes the dialog with Result.
- `public ICommand Command { get; init; }` - Chooses the button.
- `public bool IsCancel { get; init; }` - Whether Escape chooses this button.
- `public bool IsDefault { get; init; }` - Whether Enter chooses this button.
- `public int Result { get; init; }` - The value the dialog returns when this button is chosen.
- `public string Text { get; init; }` - The translated button text.

## MessageDialogViewModel (class)

`internal sealed class MessageDialogViewModel`

Source: `src/PressToShape.App/ViewModels/MessageDialogViewModel.cs:15-306`

The content of a small modal dialog: a title, a message and a row of buttons. It holds no window code. Choosing a button raises PressToShape.App.ViewModels.MessageDialogViewModel.CloseRequested with that button's result. The texts are translated once when the dialog is created, because the dialog is short-lived.

**Members**

- `public EventHandler<int>? CloseRequested` - Raised when a button was chosen. The value is the button's result.
- `public string Title { get; }` - _(no documentation)_
- `public string Message { get; }` - _(no documentation)_
- `public IReadOnlyList<MessageDialogButtonViewModel> Buttons { get; }` - _(no documentation)_
- `public bool HasText { get; private init; }` - Whether the dialog asks for a text.
- `public string Text { get; set; }` - The typed text of a dialog that asks for one.
- `public int CancelResult { get; private init; }` - The result that counts when the dialog is closed without choosing a button.
- `public MessageDialogViewModel ForUnsavedChanges(ILocalizer localizer, string documentName, bool escapeCancels = true)` - The question about unsaved changes. The results are the PressToShape.App.Services.UnsavedChoice values.
- `public MessageDialogViewModel ForChangedFile(ILocalizer localizer, string documentName, bool escapeCancels = true)` - The question about a file that changed. The results are the PressToShape.App.Services.OverwriteChoice values. No button is the default, so that Enter cannot replace a file by accident. escapeCancels is as for PressToShape.App.ViewModels.MessageDialogViewModel.ForUnsavedChanges.
- `public MessageDialogViewModel ForPaletteImport(ILocalizer localizer, bool escapeCancels = true, string? title = null)` - The question how to import a palette. The results are the PressToShape.App.Services.PaletteImportChoice values. Add is the default, because it keeps the swatches. escapeCancels is as for PressToShape.App.ViewModels.MessageDialogViewModel.ForUnsavedChanges.
- `public MessageDialogViewModel ForPaletteName(ILocalizer localizer, string title, string suggested, bool escapeCancels = true)` - The question for the name of a palette. The result is 1 for OK, which needs a name, and 0 for Cancel.
- `public MessageDialogViewModel ForPaletteClash(ILocalizer localizer, string name, bool canReplace, bool escapeCancels = true)` - The question about a palette name that is taken. The results are the PressToShape.App.Services.PaletteClashChoice values. No button replaces on Enter.
- `public MessageDialogViewModel ForPenOnly(ILocalizer localizer)` - The question at the first pen touch. The results are the PressToShape.App.Services.PenOnlyChoice values.
- `public MessageDialogViewModel ForReference(ILocalizer localizer, IReadOnlyList<string> layerNames, bool escapeCancels = true)` - The question which reference picture to keep. The result is the index of the layer, or -1 for Cancel.
- `public MessageDialogViewModel ForError(ILocalizer localizer, string message, bool escapeCancels = true)` - An error message with a single OK button. escapeCancels is as for PressToShape.App.ViewModels.MessageDialogViewModel.ForUnsavedChanges.
- `public MessageDialogViewModel ForDeleteDrawing(ILocalizer localizer, string name)` - The question before a drawing of the gallery is removed. The result is 1 for Delete and 0 for Cancel.
- `public MessageDialogViewModel ForDeleteDrawings(ILocalizer localizer, int count)` - The question before several drawings of the gallery are removed. The result is 1 for Delete and 0 for Cancel.
- `public MessageDialogViewModel ForLosingChanges(ILocalizer localizer, string name)` - The question when a drawing that is to be closed cannot be saved. The result is 1 to leave it and 0 to stay.

## ViewModelBase (class)

`internal abstract class ViewModelBase : ObservableObject`

Source: `src/PressToShape.App/ViewModels/ViewModelBase.cs:5-7`

_(no documentation)_

**Relationships**

- Inherited by `PressToShape.App.ViewModels.Desktop.AboutViewModel`
- Inherited by `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Inherited by `PressToShape.App.ViewModels.Desktop.ToolbarViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.CanvasAreaViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.CanvasSettingsPageViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.ColorFieldViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.CountStepperViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.CrashReportViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.EditorShellViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.GeneralSettingsPageViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.GradientViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.HistoryViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.ObjectRowViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.PaletteViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.RingSlotViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.SnappingSettingsPageViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.SwatchesViewModel`
- Inherited by `PressToShape.App.ViewModels.Editor.ToolboxViewModel`
- Inherited by `PressToShape.App.ViewModels.LocalizedViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.ActionsPanelViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.BarNumberViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.FavoriteToolsViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.GalleryItemViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.MessageDialogHost`
- Inherited by `PressToShape.App.ViewModels.Tablet.ModifierButtonsViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.OverlayDialogHost<TViewModel>`
- Inherited by `PressToShape.App.ViewModels.Tablet.RenameViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.SettingsBarViewModel`
- Inherited by `PressToShape.App.ViewModels.Tablet.TabletToolbarViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.SettingsCategoryViewModel`
