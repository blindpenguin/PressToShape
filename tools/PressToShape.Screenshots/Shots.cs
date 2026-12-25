using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.ViewModels.Desktop;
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
        new("appearance-gradient", "gradient.p2s", Select(Tool.Gradient, "Sky")),
        new("organizing-align", "overlap.p2s", Select("Window", "Band", "Dot")),
        new("booleans-live-shape", "landscape.p2s", Select("Cloud")),
        new("masks-clip-group", "clip-group.p2s", shell => shell.State.SetSelection(shell.State.Document.Layers[0].Shapes.Select(shape => shape.Id))),
        new("mirrors", "landscape.p2s", Select("Balloon")),
        new("generators", "landscape.p2s", Select("Left trees")),
    ];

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
