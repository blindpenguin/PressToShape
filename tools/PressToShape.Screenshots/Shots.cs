using PressToShape.Core.History;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;

namespace PressToShape.Screenshots;

/// <summary>Every picture of the manual. A page may only use images listed here, and each one must be used (checked by a test).</summary>
internal static class Shots
{
    public static IReadOnlyList<Shot> All { get; } =
    [
        new("window", "landscape.p2s"),
        new("getting-started", "getting-started.p2s", Select("Sun")),
        new("drawing-nodes", "landscape.p2s", Select(Tool.Node, "Hill")),
        new("drawing-brush", "landscape.p2s", Select(Tool.Brush, [])),
        new("drawing-width", "landscape.p2s", shell =>
        {
            Select(Tool.Width, "Hill")(shell);

            // Thick enough to show in the picture.
            var id = shell.State.SelectedShapeIds[0];
            var hill = shell.State.Document.FindShape(id)!.Shape;
            shell.State.Edit(HistoryStepType.ChangeStrokeWidth, document => document.UpdateShapes(
                new Dictionary<Guid, Shape> { [id] = hill with { Appearance = hill.Appearance with { StrokeWidth = 24 } } }));
            shell.State.ApplyWidthPreset(WidthPresetType.Nib, 45);
            shell.State.SelectedWidthPoint = new WidthPointRef(shell.State.SelectedShapeIds[0], 0, 1);
        }),
        new("drawing-cut", "landscape.p2s", shell =>
        {
            shell.State.ActiveTool = Tool.Eraser;
            shell.State.CutTrail = new CutTrail(
                [.. Enumerable.Range(0, 40).Select(i => (260 + i * 14.0, 430 + 60 * Math.Sin(i / 8.0)))], shell.State.Cut.EraserWidth);
        }),
        new("sketching", "landscape.p2s", Sketch),
        new("appearance-gradient", "gradient.p2s", Select(Tool.Gradient, "Sky")),
        new("organizing-align", "overlap.p2s", Select("Window", "Band", "Dot")),
        new("booleans-live-shape", "landscape.p2s", Select("Cloud")),
        new("masks-clip-group", "clip-group.p2s", shell => shell.State.SetSelection(shell.State.Document.Layers[0].Shapes.Select(shape => shape.Id))),
        new("mirrors", "landscape.p2s", Select("Balloon")),
        new("generators", "landscape.p2s", Select("Left trees")),
        new("files-export", "landscape.p2s", Dialog: ExportDialog),
        new("drawing-simplify", "landscape.p2s", shell =>
        {
            // A line with many nodes, as the Brush draws them.
            var line = PathShape.Create([.. Enumerable.Range(0, 80).Select(i => new DocumentNode(100 + i * 13, 180 + 70 * Math.Sin(i / 9.0)))]) with
            {
                Appearance = Appearance.Default with { Fill = null, StrokeWidth = 6 },
            };
            shell.State.Edit(HistoryStepType.DrawBrush, document => document.AddShape(shell.State.ActiveLayerId, line));
            shell.State.SetSelection([line.Id]);
            _ = shell.Simplification.StartAsync();
        }),
        new("files-document-settings", "landscape.p2s", Dialog: DocumentSettingsDialog),
        new("images-crop", "image.p2s", shell =>
        {
            Select("Photo")(shell);
            shell.State.BeginCrop();
            shell.State.SetCropFrame(new ImageCrop(0.15, 0.1, 0.9, 0.85));
        }),
    ];

    // A few pencil lines on a sketch layer: a house with a roof, drawn by hand.
    private static void Sketch(DesktopShellViewModel shell)
    {
        var state = shell.State;
        new LayerEditor(state, LocalizationHost.Localizer).AddSketch();
        foreach (var layer in state.Document.Layers.Where(layer => layer.Sketch is null).ToList())
        {
            state.Edit(HistoryStepType.ChangeLayerOpacity, document => document.SetLayerOpacity(layer.Id, 0.15));
        }

        state.ActiveTool = Tool.Pencil;
        state.Sketch.PencilSize = 12;
        var interaction = new CanvasInteraction(state);
        foreach (var line in new (double X, double Y)[][]
        {
            [(300, 520), (305, 320), (520, 300), (530, 515), (300, 520)],
            [(270, 340), (410, 190), (560, 315)],
            [(380, 515), (385, 420), (445, 415), (450, 510)],
        })
        {
            interaction.PointerPressed(line[0].X, line[0].Y);
            // Many points along each side, as a hand gives them, so that the corners stay.
            foreach (var (from, to) in line.Zip(line.Skip(1)))
            {
                for (var step = 1; step <= 40; step++)
                {
                    interaction.PointerMoved(from.X + (to.X - from.X) * step / 40, from.Y + (to.Y - from.Y) * step / 40);
                }
            }

            interaction.PointerReleased(line[^1].X, line[^1].Y);
        }
    }

    private static ExportWindow ExportDialog(DesktopShellViewModel shell) => new ExportWindow
    {
        // No waiting before the preview: the picture must not depend on time.
        DataContext = new ExportViewModel(
            LocalizationHost.Localizer,
            new ScreenshotRenderer.FixedSettingsStore(),
            new DocumentExporter(new AvaloniaTextMeasurer()),
            shell.State.Document,
            (_, _) => Task.CompletedTask),
    };

    private static DocumentSettingsWindow DocumentSettingsDialog(DesktopShellViewModel shell) => new DocumentSettingsWindow
    {
        DataContext = new DocumentSettingsViewModel(
            LocalizationHost.Localizer,
            new ScreenshotRenderer.FixedSettingsStore(),
            shell.State.Document.ArtboardWidth,
            shell.State.Document.ArtboardHeight),
    };

    private static Action<DesktopShellViewModel> Select(params string[] names) => Select(Tool.Select, names);

    private static Action<DesktopShellViewModel> Select(Tool tool, params string[] names) => shell =>
    {
        shell.State.ActiveTool = tool;
        var shapes = shell.State.Document.Layers.SelectMany(layer => layer.Shapes).ToList();
        shell.State.SetSelection(names.Select(name => IdOf(shapes, name)));
    };

    private static Guid IdOf(IEnumerable<Shape> shapes, string name) =>
        shapes.FirstOrDefault(shape => shape.Name == name)?.Id
            ?? throw new System.IO.InvalidDataException($"The sample has no object named '{name}'.");
}
