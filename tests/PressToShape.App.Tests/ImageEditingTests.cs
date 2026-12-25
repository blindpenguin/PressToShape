using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class ImageEditingTests
{
    private static ImageShape Image(double x = 0, double y = 0, double width = 100, double height = 50)
    {
        return new ImageShape { Picture = PictureData.TryCreate(ImageImportTests.Png(100, 50))!, X = x, Y = y, Width = width, Height = height };
    }

    private static readonly RectangleShape Box = new() { X = 200, Y = 0, Width = 100, Height = 50 };

    // Drags the bottom right corner or the right side of the selection to the point.
    private static SelectionFrame Resized(IReadOnlyList<Shape> shapes, HandleType handle, bool shift, double x, double y)
    {
        var frame = SelectionGeometry.FrameOf(shapes)!;
        var proportional = SelectionTransforms.KeepsProportions(shapes, handle, shift);
        return SelectionGeometry.FrameOf(SelectionTransforms.Resize(shapes, frame, handle, x, y, proportional, fromCenter: false))!;
    }

    public static TheoryData<IReadOnlyList<Shape>> WithImage => new()
    {
        new Shape[] { Image() },
        new Shape[] { Image(), Box },
        new Shape[] { new GroupShape { Children = [Image(), Box] } },
    };

    [Theory]
    [MemberData(nameof(WithImage))]
    public void Resize_CornerOfSelectionWithImage_KeepsProportionsUnlessShift(IReadOnlyList<Shape> shapes)
    {
        var before = SelectionGeometry.FrameOf(shapes)!;

        var kept = Resized(shapes, HandleType.BottomRight, shift: false, before.Width * 2, before.Height);
        var freed = Resized(shapes, HandleType.BottomRight, shift: true, before.Width * 2, before.Height);

        Assert.Equal(before.Width / before.Height, kept.Width / kept.Height, 6);
        Assert.Equal((before.Width * 2, before.Height), (freed.Width, freed.Height));
    }

    [Theory]
    [MemberData(nameof(WithImage))]
    public void Resize_SideOfSelectionWithImage_Stretches(IReadOnlyList<Shape> shapes)
    {
        var before = SelectionGeometry.FrameOf(shapes)!;

        var after = Resized(shapes, HandleType.Right, shift: false, before.Width * 2, before.Height / 2);

        Assert.Equal((before.Width * 2, before.Height), (after.Width, after.Height));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void KeepsProportions_WithoutImage_FollowsShift(bool shift, bool expected) =>
        Assert.Equal(expected, SelectionTransforms.KeepsProportions([Box], HandleType.BottomRight, shift));

    [Theory]
    [MemberData(nameof(WithImage))]
    public void SetSize_SelectionWithImage_KeepsProportions(IReadOnlyList<Shape> shapes)
    {
        var frame = SelectionGeometry.FrameOf(shapes)!;

        var after = SelectionGeometry.FrameOf(SelectionTransforms.SetSize(shapes, frame, frame.Width * 2, null, keepProportions: false))!;

        Assert.Equal((frame.Width * 2, frame.Height * 2), (after.Width, after.Height));
    }

    [Fact]
    public void SelectionValues_ImageAndShape_TakeFillFromTheShapeOnly()
    {
        var values = SelectionValues.From([Image(), Box])!;

        Assert.False(values.Fill.IsMixed);
        Assert.Equal(Box.Appearance.Fill, values.Fill.Value);
        Assert.False(values.Stroke.IsMixed);
    }

    [Fact]
    public void PasteAppearance_ImageThatLooksTheSame_AddsNoStep()
    {
        var state = new EditorState();
        var image = Image();
        state.Edit(PressToShape.Core.History.HistoryStepType.ImportImage, document => document.AddShapes(state.ActiveLayerId, [image]));
        state.SetSelection([image.Id]);
        state.CopiedAppearance = Box.Appearance;
        var before = state.Document;

        new AppearanceEditor(state).Paste();

        Assert.Same(before, state.Document);
    }

    [Fact]
    public void ShapeCommands_ForImages_AreUnavailable()
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        ImageShape[] images = [Image(), Image(20)];
        shell.State.Edit(PressToShape.Core.History.HistoryStepType.ImportImage, document => document.AddShapes(shell.State.ActiveLayerId, images));
        shell.State.SetSelection(images.Select(image => image.Id));
        ICommand[] commands =
        [
            shell.UnionShapesCommand, shell.DifferenceShapesCommand, shell.IntersectShapesCommand, shell.ExcludeShapesCommand,
            shell.CombinePathsCommand, shell.BreakApartPathCommand, shell.ConvertShapesToPathsCommand, shell.ReversePathDirectionCommand,
            shell.ConvertTextToPathCommand, shell.StrokeToPathCommand, shell.SimplifyCommand,
            shell.MakeLiveUnionCommand, shell.MakeLiveDifferenceCommand, shell.MakeLiveIntersectionCommand, shell.MakeLiveExclusionCommand,
        ];

        Assert.All(commands, command => Assert.False(command.CanExecute(null)));
        Assert.False(shell.Inspector.Properties.ShowFillAndStroke);
    }
}
