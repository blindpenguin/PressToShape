using System;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.History;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class AppearanceEditorTests
{
    private static readonly Appearance Look = new()
    {
        Fill = new LinearGradientPaint { Stops = [new(0, Color.FromRgb(255, 0, 0)), new(1, Color.FromRgb(0, 0, 255))], Start = new(0, 0), End = new(1, 1) },
        Stroke = null,
        StrokeWidth = 7,
        StrokeCap = StrokeCapType.Round,
        StrokeJoin = StrokeJoinType.Bevel,
        Opacity = 0.5,
    };

    private readonly EditorState _state = new();
    private readonly AppearanceEditor _editor;

    public AppearanceEditorTests() => _editor = new AppearanceEditor(_state);

    [Fact]
    public void Paste_SeveralShapes_GivesThemAllValuesInOneStep()
    {
        Copy(Rect(Look));
        var ids = Add(Rect(), Rect());
        var steps = _state.History.Steps.Count;

        _editor.Paste();

        Assert.All(ids, id => Assert.Equal(Look, Appearance(id)));
        Assert.Equal(steps + 1, _state.History.Steps.Count);
        Assert.Equal(HistoryStepType.PasteAppearance, _state.History.Steps[^1]);
    }

    [Fact]
    public void Paste_ShapesHaveItAlready_RecordsNoStep()
    {
        Copy(Rect(Look));
        Add(Rect(Look));
        var steps = _state.History.Steps.Count;

        _editor.Paste();

        Assert.Equal(steps, _state.History.Steps.Count);
    }

    [Fact]
    public void CanCopy_SeveralShapesOrAContainer_IsFalse()
    {
        Add(Rect(), Rect());
        Assert.False(_editor.CanCopy);

        Add(new GroupShape { Children = [Rect()] });
        Assert.False(_editor.CanCopy);

        Add(new GroupShape { Children = [Rect()], Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 20 } });
        Assert.False(_editor.CanCopy);

        Add(new GroupShape { Children = [Rect()], Mirror = new MirrorSettings { X = 40 } });
        Assert.False(_editor.CanCopy);
    }

    [Fact]
    public void Copy_LiveGroup_TakesItsOwnAppearance()
    {
        Add(new GroupShape { Children = [Rect(), Rect()], IsLive = true, Appearance = Look });

        _editor.Copy();

        Assert.Equal(Look, _state.CopiedAppearance);
    }

    [Fact]
    public void Paste_GroupGeneratorAndMirror_ReachTheShapesInside()
    {
        Copy(Rect(Look));
        var grouped = Rect();
        var source = Rect();
        var mirrored = Rect();
        Add(
            new GroupShape { Children = [grouped] },
            new GroupShape { Children = [source], Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 20 } },
            new GroupShape { Children = [mirrored], Mirror = new MirrorSettings { X = 40 } });

        _editor.Paste();

        Assert.All(new[] { grouped.Id, source.Id, mirrored.Id }, id => Assert.Equal(Look, Appearance(id)));
    }

    [Fact]
    public void Paste_HiddenOrLockedShapesInAGroup_StayAsTheyAre()
    {
        Copy(Rect(Look));
        var hidden = Rect() with { IsVisible = false };
        var locked = Rect() with { IsLocked = true };
        var inLocked = Rect();
        var free = Rect();
        Add(new GroupShape { Children = [hidden, locked, new GroupShape { Children = [inLocked], IsLocked = true }, free] });

        _editor.Paste();

        Assert.Equal(Look, Appearance(free.Id));
        Assert.All(new[] { hidden.Id, locked.Id, inLocked.Id }, id => Assert.Equal(PressToShape.Core.Shapes.Appearance.Default, Appearance(id)));
    }

    [Fact]
    public void CanPaste_NothingCopiedOrNothingSelected_IsFalse()
    {
        Add(Rect());
        Assert.False(_editor.CanPaste);

        _editor.Copy();
        _state.ClearSelection();

        Assert.False(_editor.CanPaste);
    }

    [Fact]
    public void Copy_Shape_LeavesTheDocumentAndTheObjectClipboardAlone()
    {
        Add(Rect(Look));
        var document = _state.Document;

        _editor.Copy();

        Assert.Same(document, _state.Document);
        Assert.True(_state.Clipboard.IsEmpty);
    }

    private static RectangleShape Rect(Appearance? appearance = null) =>
        new() { Id = Guid.NewGuid(), Width = 10, Height = 10, Appearance = appearance ?? PressToShape.Core.Shapes.Appearance.Default };

    private void Copy(Shape shape)
    {
        Add(shape);
        _editor.Copy();
    }

    private Guid[] Add(params Shape[] shapes)
    {
        _state.Edit(HistoryStepType.DrawRectangle, d => shapes.Aggregate(d, (doc, s) => doc.AddShape(_state.ActiveLayerId, s)));
        var ids = shapes.Select(s => s.Id).ToArray();
        _state.SetSelection(ids);
        return ids;
    }

    private Appearance Appearance(Guid id) => _state.Document.FindShape(id)!.Shape.Appearance;
}
