using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>The reference picture of the active sketch layer: load or replace, place again, fade and remove.</summary>
internal sealed class SketchReferenceEditor
{
    // A placement of a reference draws no pixels, but the frame around it needs a picture to carry.
    private static readonly SketchPicture Empty = new(1, 1, new byte[4]);

    private readonly EditorState _state;

    public SketchReferenceEditor(EditorState state) => _state = state ?? throw new ArgumentNullException(nameof(state));

    /// <summary>Whether the active layer is a sketch layer that may be changed.</summary>
    public bool CanEdit => Active is { IsVisible: true, IsLocked: false };

    /// <summary>The reference picture of the active layer, or null.</summary>
    public ImageShape? Reference => _state.Document.Layers.FirstOrDefault(layer => layer.Id == _state.ActiveLayerId)?.Sketch?.Reference;

    /// <summary>Lets a new picture float, to place it as the reference. It takes the fade of the one it replaces.</summary>
    public void Load(PictureData picture)
    {
        ArgumentNullException.ThrowIfNull(picture);
        _state.ConfirmPlacement();
        if (!CanEdit)
        {
            return;
        }

        var image = ImageImport.Placed(picture, _state.Document, center: null, offset: 0);
        if (Reference is { } old)
        {
            image = image with { Appearance = image.Appearance with { Opacity = old.Appearance.Opacity } };
        }

        Float(image, HistoryStepType.SetReference);
    }

    /// <summary>Lets the reference be moved, resized and turned again.</summary>
    public void Adjust()
    {
        _state.ConfirmPlacement();
        if (CanEdit && Reference is { } image)
        {
            Float(image, HistoryStepType.SetReference);
        }
    }

    public void Remove()
    {
        _state.ConfirmPlacement();
        if (CanEdit && Reference is not null)
        {
            _state.UpdateLayer(_state.ActiveLayerId, layer => layer with { Sketch = layer.Sketch! with { Reference = null } }, HistoryStepType.RemoveReference);
        }
    }

    /// <summary>Fades the reference, 0 to 1, as one step.</summary>
    public void SetFade(double opacity)
    {
        _state.ConfirmPlacement();
        if (CanEdit)
        {
            _state.Edit(HistoryStepType.FadeReference, document => Faded(document, opacity));
        }
    }

    /// <summary>Shows this opacity without recording a step, while a slider moves. End it with <see cref="CommitFade"/>.</summary>
    public void PreviewFade(double opacity)
    {
        _state.ConfirmPlacement();
        if (CanEdit)
        {
            _state.Preview(Faded(_state.Document, opacity));
        }
    }

    public void CommitFade() => _state.Commit(HistoryStepType.FadeReference);

    private Layer? Active => _state.Document.Layers.FirstOrDefault(layer => layer.Id == _state.ActiveLayerId) is { Sketch: not null } layer ? layer : null;

    private Document Faded(Document document, double opacity) =>
        Reference is { } image && image.Appearance.Opacity != opacity
            ? document.UpdateLayer(_state.ActiveLayerId, layer => layer with
            {
                Sketch = layer.Sketch! with { Reference = image with { Appearance = image.Appearance with { Opacity = opacity } } },
            })
            : document;

    private void Float(ImageShape image, HistoryStepType step)
    {
        var raster = Active!.Sketch!.Raster;
        var box = new FloatingSketch(Empty, image.X, image.Y, image.Width, image.Height, image.Rotation);
        _state.BeginPlacement(new Placement(_state.ActiveLayerId, raster, raster, box, box, step) { Reference = image });
    }
}
