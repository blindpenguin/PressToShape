using System;
using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskLayersViewModelTests
{
    private readonly RectangleShape _content = new() { Width = 40, Height = 40 };
    private readonly EllipseShape _mask = new() { Width = 20, Height = 20 };

    private (LayersViewModel List, ObjectEditor Editor, ObjectRowViewModel Group) Create(MaskType type)
    {
        var group = new GroupShape { Children = [_content, _mask], Mask = new MaskSettings { Type = type } };
        var document = Document.Create("Layer");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [group]));
        var editor = new ObjectEditor(state);
        var list = new LayersViewModel(state, editor, FakeLocalizer.Create());
        var row = list.Rows.Single(r => r.Id == group.Id);
        list.SetExpanded(row, true);
        return (list, editor, row);
    }

    private static ObjectRowViewModel Row(LayersViewModel list, Guid id) => list.Rows.Single(r => r.Id == id);

    [Theory]
    [InlineData(MaskType.Clipping, "Clipping Mask")]
    [InlineData(MaskType.Opacity, "Opacity Mask")]
    public void Rows_MaskGroup_HasTypeNameAndMarkedMask(MaskType type, string name)
    {
        var (list, _, group) = Create(type);

        Assert.Equal(name + " 1", group.Name);
        Assert.Equal(type == MaskType.Clipping, group.IsClippingMask);
        Assert.True(group.HasChildren);
        Assert.True(Row(list, _mask.Id).IsMask);
        Assert.False(Row(list, _content.Id).IsMask);
    }

    [Fact]
    public void CanReorder_FromOrAboveTheMask_IsFalse()
    {
        var (list, _, _) = Create(MaskType.Clipping);
        var mask = Row(list, _mask.Id);
        var content = Row(list, _content.Id);
        var layer = list.Rows[0];

        Assert.False(list.CanReorder(mask, content));
        Assert.False(list.CanReorder(content, mask));
        Assert.False(list.CanReorder(mask, layer));
        Assert.True(list.CanReorder(content, layer));
    }
}
