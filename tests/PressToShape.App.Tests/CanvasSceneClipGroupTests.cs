using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasSceneClipGroupTests
{
    private static readonly Color Line = Color.FromRgb(1, 2, 3);

    private static RectangleShape Box(bool visible = true) => new()
    {
        Width = 10,
        Height = 10,
        IsVisible = visible,
        Appearance = Appearance.Default with { Stroke = Line, StrokeWidth = 2 },
    };

    private static ScreenShape[] Scene(Shape bottom, params Shape[] content)
    {
        var document = Document.Create("Layer");
        var group = new GroupShape { Children = [bottom, .. content], Mask = new MaskSettings { Type = MaskType.Base } };
        document = document with { Layers = [document.Layers[0] with { Shapes = [group] }] };
        return [.. CanvasScene.Build(document, 100, 0, 0)];
    }

    [Fact]
    public void Build_ClipGroup_SplitsTheBaseAroundTheContent()
    {
        var masked = Scene(Box(), Box()).Single().Masked!;

        var under = Assert.Single(masked.Under);
        Assert.NotNull(under.Fill);
        Assert.Null(under.Stroke);
        var over = Assert.Single(masked.Over);
        Assert.Null(over.Fill);
        Assert.NotNull(over.Stroke);
        Assert.Equal(Color.FromRgb(255, 255, 255), Assert.Single(masked.Mask!).Fill);
        Assert.NotNull(Assert.Single(masked.Content).Stroke);
    }

    [Fact]
    public void Build_GroupBase_SplitsEveryPart()
    {
        var masked = Scene(new GroupShape { Children = [Box(), Box()] }, Box()).Single().Masked!;

        Assert.Equal(2, masked.Under.Count);
        Assert.All(masked.Over, entry => Assert.Null(entry.Fill));
    }

    [Fact]
    public void Build_HiddenContent_StillDrawsTheBase() => Assert.Single(Scene(Box(), Box(visible: false)).Single().Masked!.Under);

    [Fact]
    public void Build_HiddenBase_GivesNoEntry() => Assert.Empty(Scene(Box(visible: false), Box()));
}
