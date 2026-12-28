using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// Pictures dropped onto the canvas.
internal sealed partial class CanvasAreaViewModel
{
    /// <summary>Imports dropped pictures. The shell sets it. Without one nothing can be dropped.</summary>
    public ImageImport? Images { get; set; }

    public bool CanDropPictures => Images is { CanImport: true };

    /// <summary>The document point in the middle of the canvas area, or of the artboard before the area has a size.</summary>
    public (double X, double Y) ViewCenter => ViewportWidth > 0 && ViewportHeight > 0
        ? (ToDocumentX(ViewportWidth / 2), ToDocumentY(ViewportHeight / 2))
        : (_state.Document.ArtboardWidth / 2, _state.Document.ArtboardHeight / 2);

    /// <summary>Imports the dropped files centered on the drop point, given in screen pixels of the canvas area.</summary>
    public async Task DropPicturesAsync(IReadOnlyList<PictureSource> sources, double screenX, double screenY)
    {
        if (Images is { } images && sources.Count > 0)
        {
            var center = (ToDocumentX(screenX), ToDocumentY(screenY));
            _interaction.CommitTextEdit();
            await images.ImportAsync(sources, center);
        }
    }
}
