using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Media.Imaging;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;

namespace PressToShape.Screenshots;

/// <summary>Turns shots into PNG files.</summary>
internal static class ShotRenderer
{
    /// <summary>Opens the sample of the shot and returns the picture as a PNG.</summary>
    /// <exception cref="InvalidDataException">The sample is missing or cannot be read.</exception>
    public static byte[] RenderPng(Shot shot, string samplesFolder)
    {
        ArgumentNullException.ThrowIfNull(shot);
        ArgumentNullException.ThrowIfNull(samplesFolder);

        using var picture = shot switch
        {
            DesktopShot desktop => RenderDesktop(desktop, samplesFolder),
            TabletShot tablet => ScreenshotRenderer.RenderTablet(
                new SampleLibrary(samplesFolder), tablet.Sample.Length == 0 ? null : SampleLibrary.IdOf(tablet.Sample), tablet.Setup),
            _ => throw new InvalidOperationException($"Unknown shot: {shot.Name}"),
        };

        using var png = new MemoryStream();
        if (shot is DesktopShot { Crop: { } crop })
        {
            using var cropped = new RenderTargetBitmap(crop.Size);
            using (var context = cropped.CreateDrawingContext())
            {
                context.DrawImage(picture, crop.ToRect(1), new Rect(crop.Size.ToSize(1)));
            }

            cropped.Save(png, new PngBitmapEncoderOptions());
        }
        else
        {
            picture.Save(png, new PngBitmapEncoderOptions());
        }

        return png.ToArray();
    }

    /// <summary>
    /// Renders all shots and writes them to <paramref name="imagesFolder"/>, removing images that no shot produces. Nothing is written
    /// or removed unless every shot could be rendered.
    /// </summary>
    public static void Generate(IReadOnlyList<Shot> shots, string samplesFolder, string imagesFolder)
    {
        ArgumentNullException.ThrowIfNull(shots);
        ArgumentNullException.ThrowIfNull(imagesFolder);

        var images = shots.ToDictionary(shot => shot.Name + ".png", shot => RenderPng(shot, samplesFolder));

        Directory.CreateDirectory(imagesFolder);
        foreach (var file in Directory.EnumerateFiles(imagesFolder, "*.png"))
        {
            if (!images.ContainsKey(Path.GetFileName(file)))
            {
                File.Delete(file);
            }
        }

        foreach (var (name, png) in images)
        {
            File.WriteAllBytes(Path.Combine(imagesFolder, name), png);
        }
    }

    private static Bitmap RenderDesktop(DesktopShot shot, string samplesFolder)
    {
        var document = ReadSample(Path.Combine(samplesFolder, shot.Sample));
        return ScreenshotRenderer.Render(dialog: shot.Dialog, setup: shell =>
        {
            shell.State.ReplaceDocument(document);
            shell.FitToWindow();
            shot.Setup?.Invoke(shell);
        });
    }

    private static Document ReadSample(string path)
    {
        if (!File.Exists(path))
        {
            throw new InvalidDataException($"Sample not found: {path}");
        }

        var result = ProjectFile.Read(File.ReadAllBytes(path));
        return result.Document ?? throw new InvalidDataException($"Sample cannot be read: {path} ({result.Error}: {result.Detail})");
    }
}
