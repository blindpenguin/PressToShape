# Requirements Document

## Introduction

Import raster images (photos, screenshots, sketches) into a drawing, as references, for tracing and as part of the artwork. An image is an object like any other. Desktop and tablet.

## Alignment with Product Vision

Hobbyists trace sketches and photos and combine pictures with vector shapes. Images are placed, not edited, so "raster image editing" stays out of scope. `product.md` does not list image import yet; one line is added through the approval flow.

## Decisions Taken (confirmed with the owner, 2026-12-25)

- An image is a normal object on a layer and appears in exports. It has opacity, but no fill or stroke.
- The picture data is inside the drawing, stored once however often it is used.
- Desktop and tablet. Ways in: file picker, paste, drag and drop (desktop), share and camera (Android).
- Formats: PNG, JPEG, WebP. Larger than 4096 px on the long side is scaled down. Location and camera data are removed.
- First version: crop (a crop mode), masks, generators, mirrors, eyedropper. Several images in one go.

## Terms

- **Image:** the object that shows a picture.
- **Picture data:** the stored pixels an image shows. Several images can share it.

## Requirements

### R1: The image object
**User Story:** As a user, I want a picture to behave like my other objects, so that I can arrange it freely.

1. An image SHALL live on a layer and support selecting, moving, resizing, rotating, flipping, opacity, hiding, locking, naming, grouping, arranging, aligning, snapping, copying, duplicating and undo, like a shape.
2. An image SHALL have no fill and no stroke; those controls SHALL NOT apply to it.
3. WHEN a corner handle is dragged THEN the proportions SHALL be kept. Side handles SHALL stretch. On the desktop, holding Shift SHALL free the corner handles.
4. Transparent parts of the picture SHALL stay transparent. A tap anywhere inside the image's box SHALL select it.
5. Fill, stroke, node, path, boolean, Combine and live shape commands SHALL be unavailable for an image.

### R2: Import with the file picker
**User Story:** As a user, I want to add pictures from my files and photos.

1. WHEN the user runs "Import Image" THEN the system SHALL open the file or photo picker, which allows several pictures.
2. The system SHALL accept PNG, JPEG and WebP, decided by the content of the file and not by its name.
3. A picture SHALL be placed centered on the artboard at one picture pixel per drawing pixel, scaled down proportionally only if it is larger than the artboard, and selected.
4. WHEN several pictures are imported at once THEN each SHALL become its own image, offset from the one before, all selected, as one undo step.
5. A picture longer than 4096 px on its long side SHALL be scaled down to 4096 px. Smaller pictures SHALL keep their pixels.
6. A picture SHALL appear the right way up as its orientation data says. Location, camera and other descriptive data SHALL NOT be stored.
7. IF a file cannot be read or is not an accepted format THEN the system SHALL say which file and why, and SHALL import the others.
8. IF adding a picture would make the drawing file larger than its limit THEN the system SHALL NOT add it and SHALL say so.
9. The image SHALL go to the active layer. IF that layer is locked or hidden THEN the same rule as for drawing a new shape SHALL apply.

### R3: Tablet gallery, share and camera
**User Story:** As a tablet user, I want to start from a picture, whether it is in my files, another app or the camera.

1. WHEN the user picks an image with the gallery's Import THEN the system SHALL create a new drawing with the artboard in the picture's size, containing the image, named after the file.
2. WHEN several images are picked there THEN each SHALL become its own drawing.
3. WHEN pictures are shared to PressToShape and a drawing is open THEN they SHALL be added to it as in R2.
4. WHEN pictures are shared and no drawing is open THEN the system SHALL create one new drawing in the first picture's size, holding all of them.
5. The tablet SHALL offer "Take Photo" in an open drawing; the photo is added as in R2. Cancelling SHALL change nothing.
6. Sharing SHALL work whether the app was running or not.

### R4: Paste
**User Story:** As a user, I want to paste a copied picture or screenshot.

1. Paste SHALL insert whatever was copied last: the app's own objects, or a picture placed on the system clipboard afterwards.
2. A pasted picture SHALL be handled as in R2.3 and R2.5 to R2.9.
3. Paste SHALL be available when either clipboard has something to paste.
4. Pasting text into a text object SHALL behave as before.

### R5: Drag and drop (desktop)
1. WHEN image files are dropped onto the canvas THEN they SHALL be imported as in R2, centered on the drop point.
2. Dropped files that are not images SHALL be reported as in R2.7.

### R6: Crop
**User Story:** As a user, I want to show only part of a picture without losing the rest.

1. WHEN exactly one image is selected THEN a Crop command SHALL be available and start crop mode.
2. In crop mode the whole picture SHALL be visible, with the cut-off part dimmed, and the frame's edges and corners SHALL be draggable by mouse, touch and stylus. The frame SHALL stay inside the picture and at least 1 picture pixel wide and high.
3. Confirming SHALL apply the frame as one undo step. Cancelling, Escape or Back SHALL change nothing.
4. A later crop SHALL be able to show the whole picture again. The visible part SHALL NOT move or change size on screen when cropping.
5. Cropping SHALL work on rotated and flipped images.

### R7: Masks, generators and mirrors
1. An image SHALL work as content of clipping and opacity masks, and as an opacity mask by its brightness and transparency. As a clipping mask its area is its visible box.
2. An image SHALL work as a source of generators and in mirrors. Generator colors SHALL NOT recolor it.

### R8: Eyedropper
1. WHEN the eyedropper is used on an image THEN it SHALL take the color of the picture at that point.
2. IF the picture is fully transparent there THEN it SHALL behave as for what lies below.

### R9: Saving and export
1. The picture data SHALL be saved inside the drawing file, so the file works on another device without other files.
2. Identical picture data SHALL be stored once per drawing, whether it comes from duplicating, generators or importing again.
3. Picture data no longer used by any image SHALL NOT be written to the file. Undo SHALL still bring a deleted image back.
4. Images SHALL appear in PNG, JPEG, WebP, SVG and PDF export, cropped, transformed and masked as on the canvas. SVG SHALL embed the picture data.
5. Gallery thumbnails SHALL show images.
6. A drawing with images opened in an older version SHALL be refused as made by a newer version, not opened with images missing. Drawings without images SHALL stay readable by older versions.

## Non-Goals

- Auto-tracing into paths (a later spec).
- Changing pixels: filters, adjustments, painting, background removal.
- SVG import, HEIC, GIF, BMP, animation.
- Linked (external) image files.
- A special reference layer or an "exclude from export" switch.
- Using a picture as a fill or stroke paint.
- Camera, share on the desktop.

## Non-Functional Requirements

### Code Architecture and Modularity
- The document model and file format stay UI-independent; decoding and platform access sit behind interfaces.

### Performance
- Panning, zooming and moving SHALL stay responsive with several 4096 px images on the tablet.
- Importing and scaling SHALL NOT freeze the app; a busy indicator is shown when it takes noticeable time.
- Undo history SHALL NOT copy picture data per step.

### Security
- Picture data from files, clipboard, share and drawing files is untrusted: size and dimension limits are checked before decoding, and damaged data SHALL NOT crash the app. A damaged picture in a drawing shows as a placeholder.

### Reliability
- A failed import SHALL leave the drawing unchanged.

### Usability
- All new texts in English and German. Touch targets of at least 48 dp.
