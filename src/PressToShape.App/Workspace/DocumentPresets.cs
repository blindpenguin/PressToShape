using System.Collections.Generic;
using PressToShape.App.Localization;

namespace PressToShape.App.Workspace;

/// <summary>A predefined document size in px. The name is the English text, translated when it is shown.</summary>
internal sealed record DocumentPreset(string Name, double Width, double Height);

/// <summary>A titled group of presets. The name is the English text, translated when it is shown.</summary>
internal sealed record PresetGroup(string Name, IReadOnlyList<DocumentPreset> Presets);

/// <summary>The predefined sizes of the new document dialog, in px at 96 dpi.</summary>
internal static class DocumentPresets
{
    public static IReadOnlyList<PresetGroup> Groups { get; } =
    [
        new(Localizer.N("Paper"),
        [
            new(Localizer.N("A0"), 3179, 4494),
            new(Localizer.N("A1"), 2245, 3179),
            new(Localizer.N("A2"), 1587, 2245),
            new(Localizer.N("A3"), 1123, 1587),
            new(Localizer.N("A4"), 794, 1123),
            new(Localizer.N("A5"), 559, 794),
            new(Localizer.N("A6"), 397, 559),
            new(Localizer.N("A7"), 280, 397),
            new(Localizer.N("A8"), 197, 280),
            new(Localizer.N("B4"), 945, 1334),
            new(Localizer.N("B5"), 665, 945),
            new(Localizer.N("B6"), 472, 665),
            new(Localizer.N("DL"), 416, 831),
            new(Localizer.N("C5"), 612, 866),
            new(Localizer.N("C6"), 431, 612),
            new(Localizer.N("SRA3"), 1209, 1701),
            new(Localizer.N("Letter"), 816, 1056),
        ]),
        new(Localizer.N("Screen"),
        [
            new(Localizer.N("HD"), 1280, 720),
            new(Localizer.N("Full HD"), 1920, 1080),
            new(Localizer.N("4K"), 3840, 2160),
        ]),
        new(Localizer.N("Square"),
        [
            new(Localizer.N("Square 1024"), 1024, 1024),
            new(Localizer.N("Square 512"), 512, 512),
            new(Localizer.N("Square 64"), 64, 64),
        ]),
        new(Localizer.N("Device"),
        [
            new(Localizer.N("Phone"), 1080, 1920),
            new(Localizer.N("Tablet"), 2560, 1600),
        ]),
    ];
}
