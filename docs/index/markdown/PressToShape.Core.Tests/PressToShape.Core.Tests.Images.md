# PressToShape.Core.Tests.Images

Project: PressToShape.Core.Tests

## ImageShapeTests (class)

`public class ImageShapeTests`

Source: `tests/PressToShape.Core.Tests/Images/ImageShapeTests.cs:13-148`

_(no documentation)_

**Members**

- `public void Appearance_FillAndStrokeSet_KeepsOnlyOpacity()` - _(no documentation)_
- `public void Contains_PointInTheBox_IsHit()` - _(no documentation)_
- `public void Crop_ThenBack_KeepsEveryPixelInPlace(double rotation, bool flipped)` - _(no documentation)_
- `public void Crop_LessThanOnePixel_Throws()` - _(no documentation)_
- `public void ImageCrop_EmptyOrOutside_Throws()` - _(no documentation)_
- `public void SetCrop_SameCrop_GivesTheSameDocument()` - _(no documentation)_
- `public void Reflect_Image_FlipsThePicture()` - _(no documentation)_
- `public void PathAndLiveCommands_Image_IsNotEligible()` - _(no documentation)_
- `public void Of_ImageInAGenerator_CopiesKeepThePictureAndGetNoColor()` - _(no documentation)_

## PictureMetadataTests (class)

`public class PictureMetadataTests`

Source: `tests/PressToShape.Core.Tests/Images/PictureMetadataTests.cs:10-128`

_(no documentation)_

**Members**

- `public TheoryData<byte[], PictureFormat> Plain { get; }` - _(no documentation)_
- `public void Read_PlainFile_GivesFormatAndSize(byte[] file, PictureFormat format)` - _(no documentation)_
- `public void Strip_PlainFile_KeepsEveryByte(byte[] file, PictureFormat format)` - _(no documentation)_
- `public void Strip_PngWithTextAndExif_LeavesThemOut()` - _(no documentation)_
- `public void Strip_JpegWithDescriptionsAndTrailingData_KeepsOnlyThePicture()` - _(no documentation)_
- `public void Strip_WebpWithExifAndXmp_LeavesThemOutAndClearsTheirFlags()` - _(no documentation)_
- `public void Read_CutOrChangedFile_NeverThrows(byte[] file, PictureFormat format)` - _(no documentation)_
- `public void Read_OtherContent_GivesNull()` - _(no documentation)_
- `public void TryCreate_SameBytes_AreEqual()` - _(no documentation)_
- `public void TryCreate_LargerThanTheLimitOrUnreadable_GivesNull()` - _(no documentation)_

## ProjectFileImageTests (class)

`public class ProjectFileImageTests`

Source: `tests/PressToShape.Core.Tests/Images/ProjectFileImageTests.cs:13-158`

_(no documentation)_

**Members**

- `public void WriteThenRead_Image_KeepsEverything()` - _(no documentation)_
- `public void Write_SamePictureTwiceAlsoInAGroup_StoresItOnce()` - _(no documentation)_
- `public void Write_RemovedImage_LeavesItsPictureOut()` - _(no documentation)_
- `public void Write_Picture_IsAFileOfItsOwnWithExactlyItsBytes()` - _(no documentation)_
- `public void Read_LostOrDamagedPicture_OpensWithAMissingPicture()` - _(no documentation)_
- `public void Write_MissingPicture_KeepsTheImageWithoutData()` - _(no documentation)_
- `public void Write_MissingAndWholeImageOfOnePicture_KeepsTheData()` - _(no documentation)_
- `public void SvgExport_MissingPicture_DrawsNothingForIt()` - _(no documentation)_
- `public void Read_ImageWithoutAListedPicture_GivesAnError()` - _(no documentation)_
- `public void Read_BadCrop_GivesAnError()` - _(no documentation)_

## SvgExportImageTests (class)

`public class SvgExportImageTests`

Source: `tests/PressToShape.Core.Tests/Images/SvgExportImageTests.cs:14-103`

_(no documentation)_

**Members**

- `public void ToUtf8_Image_ShowsThePictureThroughItsCrop()` - _(no documentation)_
- `public void ToUtf8_FlippedAndTurned_TransformsTheImage()` - _(no documentation)_
- `public void ToUtf8_PictureUsedTwice_IsWrittenOnce()` - _(no documentation)_
- `public void ToUtf8_HiddenImage_LeavesItsPictureOut()` - _(no documentation)_
- `public void ToUtf8_ImageAsClippingMask_ClipsToItsBox()` - _(no documentation)_
- `public void ToUtf8_ImageInAnInvertedOpacityMask_UsesTheInvertFilter()` - _(no documentation)_
- `public void ToUtf8_WithoutImages_HasNoXlinkNamespace()` - _(no documentation)_

## TestPictures (class)

`internal static class TestPictures`

Source: `tests/PressToShape.Core.Tests/Images/TestPictures.cs:9-66`

_(no documentation)_

**Members**

- `public byte[] Png(int width, int height, params byte[][] extra)` - _(no documentation)_
- `public byte[] Chunk(string type, byte[] data)` - _(no documentation)_
- `public byte[] Jpeg(int width, int height, params byte[][] extra)` - _(no documentation)_
- `public byte[] Segment(byte marker, byte[] data)` - _(no documentation)_
- `public byte[] Segment(byte marker, string identifier, byte[] data)` - _(no documentation)_
- `public byte[] Webp(params byte[][] chunks)` - _(no documentation)_
- `public byte[] WebpChunk(string type, byte[] data)` - _(no documentation)_
- `public byte[] Lossless(int width, int height)` - _(no documentation)_
- `public byte[] Exif(int orientation)` - _(no documentation)_
