using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Tests;

/// <summary>A state with one mirror of a square from 10/10 to 30/20, whose vertical axis lies at x = 100.</summary>
internal sealed class MirrorFixture
{
    public static readonly RectangleShape Square = new() { X = 10, Y = 10, Width = 20, Height = 10 };

    private int _next;

    public MirrorFixture(MirrorSettings? settings = null, params Shape[] others)
    {
        var mirror = new GroupShape
        {
            Children = [Square],
            Mirror = settings ?? new MirrorSettings { X = 100, Y = 15, Keep1 = MirrorSide.Negative },
        };
        var document = Document.Create("x");
        State = new EditorState(document.AddShapes(document.Layers[0].Id, [mirror, .. others]));
        Id = mirror.Id;
        Messages = new FakeMessageDialogs();
        Editor = new MirrorEditor(State, Messages, FakeLocalizer.Create(), () => new Guid(++_next, 0, 0, new byte[8]));
        Canvas = new CanvasInteraction(State);
    }

    public EditorState State { get; }

    public FakeMessageDialogs Messages { get; }

    public MirrorEditor Editor { get; }

    public CanvasInteraction Canvas { get; }

    public Guid Id { get; }

    public IReadOnlyList<Shape> Shapes => State.Document.Layers[0].Shapes;

    public GroupShape Mirror => (GroupShape)State.Document.FindShape(Id)!.Shape;

    public MirrorSettings Settings => Mirror.Mirror!;

    public Shape Source => Mirror.Children.First();

    public void Select() => State.SetSelection([Id]);

    public void Enter() => State.EnterGroup(Id);
}
