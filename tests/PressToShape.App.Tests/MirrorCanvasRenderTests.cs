using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class MirrorCanvasRenderTests
{
    // The headless tests draw without pixels, so this only checks that a faded mirror, with its layer, can be drawn.
    [Fact]
    public void Render_FadedMirror_DoesNotThrow() => HeadlessUi.Run(() =>
    {
        var fixture = new MirrorFixture();
        var faded = fixture.Mirror with { Appearance = Appearance.Default with { Opacity = 0.4 } };
        var document = fixture.State.Document.UpdateShapes(new Dictionary<Guid, Shape> { [fixture.Id] = faded });
        var control = new DocumentCanvasControl { Document = document, Width = 400, Height = 300 };
        var window = new Window { Content = control, Width = 400, Height = 300 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        using var bitmap = new RenderTargetBitmap(new PixelSize(400, 300));
        bitmap.Render(control);
        window.Close();
    });
}
