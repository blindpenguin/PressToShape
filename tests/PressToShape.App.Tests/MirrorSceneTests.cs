using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorSceneTests
{
    private static System.Collections.Generic.IReadOnlyList<ScreenShape> Scene(MirrorFixture fixture) =>
        CanvasScene.Build(fixture.State.Document, 100, 0, 0, fixture.State.EnteredGroupId);

    [Fact]
    public void Build_Mirror_DrawsTheResult()
    {
        var fixture = new MirrorFixture();

        Assert.Equal(2, Scene(fixture).Count);
    }

    [Fact]
    public void Build_EnteredMirror_IsNotDimmedAndOtherShapesAre()
    {
        var fixture = new MirrorFixture(others: new EllipseShape { X = 300, Width = 10, Height = 10 });
        fixture.Enter();

        var scene = Scene(fixture);

        Assert.Equal([false, false, true], scene.Select(shape => shape.IsDimmed));
    }

    [Fact]
    public void Build_FadedMirror_PutsTheResultInOneLayer()
    {
        var fixture = new MirrorFixture();
        var faded = fixture.Mirror with { Appearance = Appearance.Default with { Opacity = 0.4 } };
        var document = fixture.State.Document.UpdateShapes(new System.Collections.Generic.Dictionary<Guid, Shape> { [fixture.Id] = faded });

        var scene = CanvasScene.Build(document, 100, 0, 0);

        Assert.Equal(0.4, scene[0].Layer!.Opacity);
        Assert.All(scene, shape => Assert.Same(scene[0].Layer, shape.Layer));
    }

    [Fact]
    public void Outlines_EnteredMirror_ShowTheSources()
    {
        var fixture = new MirrorFixture();
        Assert.Empty(LiveChildOutlines.Build(fixture.State.Document, [fixture.Id], null, 100, 0, 0));

        var outlines = LiveChildOutlines.Build(fixture.State.Document, Array.Empty<Guid>(), fixture.Id, 100, 0, 0);

        Assert.Single(outlines);
    }
}
