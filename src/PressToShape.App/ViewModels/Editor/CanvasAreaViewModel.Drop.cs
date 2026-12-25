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
