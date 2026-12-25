using System;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Crop mode: the image that is being cropped and the part of its picture that would be shown.</summary>
internal sealed record CropSession(Guid ImageId, ImageCrop Frame);

// Crop mode. The document only changes when the crop is confirmed. A change of the document, the selection or the tool discards it.
internal sealed partial class EditorState
{
    /// <summary>The crop that is going on, or <c>null</c>.</summary>
    [ObservableProperty] public partial CropSession? Crop { get; private set; }

    /// <summary>Whether exactly one image is selected, shown and not locked, and nothing else is going on.</summary>
    public bool CanCrop => Crop is null && !IsDragInProgress && TextEdit is null && SelectedImage() is not null;

    /// <summary>The image that is being cropped, as the document has it.</summary>
    public ImageShape? CroppedImage => Crop is { } session ? Document.FindShape(session.ImageId)?.Shape as ImageShape : null;

    /// <summary>Starts crop mode for the selected image. Does nothing when <see cref="CanCrop"/> is false.</summary>
    public void BeginCrop()
    {
        if (!CanCrop || SelectedImage() is not { } image)
        {
            return;
        }

        ActiveTool = Tool.Select;
        Crop = new CropSession(image.Id, image.Crop);
    }

    /// <summary>Shows another part while cropping.</summary>
    public void SetCropFrame(ImageCrop frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        if (Crop is { } session)
        {
            Crop = session with { Frame = frame };
        }
    }

    /// <summary>Applies the crop as one step and ends crop mode. No step if the frame is the one the image has.</summary>
    public void ConfirmCrop()
    {
        if (Crop is not { } session || IsDragInProgress)
        {
            return;
        }

        Crop = null;
        if (Document.FindShape(session.ImageId)?.Shape is ImageShape image && image.Crop != session.Frame)
        {
            Edit(HistoryStepType.CropImage, document => ImageOperations.SetCrop(document, session.ImageId, session.Frame));
        }
    }

    /// <summary>Ends crop mode without a change.</summary>
    public void CancelCrop() => Crop = null;

    private ImageShape? SelectedImage() =>
        SelectedShapeIds is [var id] && SelectionQueries.SelectedSelectable(Document, SelectedShapeIds) is [ImageShape { Picture.IsMissing: false } image] && image.Id == id
            ? image
            : null;
}
