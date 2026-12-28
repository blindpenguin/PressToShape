using System.Linq;
using System.Threading.Tasks;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class SvgImportMaskTests
{
    [Fact]
    public async Task Read_ClipPath_IsAClippingMaskOnTop()
    {
        var group = await SvgReads.Single<GroupShape>(
            "<clipPath id='c'><circle cx='5' cy='5' r='5'/></clipPath><rect width='20' height='20' clip-path='url(#c)'/>");

        Assert.Equal(MaskType.Clipping, group.Mask!.Type);
        Assert.IsType<RectangleShape>(group.Children[0]);
        Assert.IsType<EllipseShape>(group.MaskChild);
    }

    [Fact]
    public async Task Read_ClipPathOfSeveralShapes_IsOnePath()
    {
        var group = await SvgReads.Single<GroupShape>(
            "<clipPath id='c' clipPathUnits='objectBoundingBox'><rect width='0.5' height='1'/><rect x='0.5' width='0.5' height='0.5'/></clipPath>" +
            "<g clip-path='url(#c)'><rect width='20' height='10'/><rect width='5' height='5'/></g>");

        Assert.Equal(3, group.Children.Length);
        var mask = Assert.IsType<PathShape>(group.MaskChild);
        SvgReads.Box(mask, 0, 0, 20, 10);
        Assert.Equal(2, mask.SubPaths.Length);
    }

    [Fact]
    public async Task Read_Mask_IsAnOpacityMask()
    {
        var group = await SvgReads.Single<GroupShape>("<mask id='m'><rect width='9' height='9' fill='white'/></mask><rect width='9' height='9' mask='url(#m)'/>");

        Assert.Equal(MaskType.Opacity, group.Mask!.Type);
    }

    [Fact]
    public async Task Read_EmptyOrMissingOrSelfReferringClip_Ends()
    {
        var result = await SvgReads.Body(
            "<clipPath id='empty'/><clipPath id='self'><rect width='1' height='1' clip-path='url(#self)'/></clipPath>" +
            "<rect width='1' height='1' clip-path='url(#empty)'/><rect width='1' height='1' clip-path='url(#gone)'/>" +
            "<rect width='1' height='1' clip-path='url(#self)'/>");

        var shapes = result.Layers[0].Shapes;
        Assert.Equal([false, true, true], shapes.Select(shape => shape.IsVisible));
        Assert.Equal(2, result.Count(SvgNoteType.DamagedElement));
    }
}
