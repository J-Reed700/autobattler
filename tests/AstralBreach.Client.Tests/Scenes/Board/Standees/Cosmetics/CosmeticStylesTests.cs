using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

/// <summary>That a frame look carries its style's code and the paint's colors.</summary>
public sealed class CosmeticStylesTests
{
    [Fact]
    public void AFrameLookCarriesItsStylesCodeAndThePaintsColors()
    {
        HeroCosmeticDefinition frame = ShippedContent.Catalog.Cosmetics.Values.First(cosmetic => cosmetic.Slot == CosmeticSlot.Frame);
        CosmeticPaint paint = CosmeticPaint.Of(frame);

        FrameCosmeticLook look = FrameCosmeticLook.Of(frame.Look.Style, paint);

        Assert.Equal(CosmeticShaderCodes.StyleCode(frame.Look.Style), look.StyleCode);
        Assert.Equal(paint.Primary, look.Primary);
        Assert.Equal(paint.Secondary, look.Secondary);
    }

    [Theory]
    [InlineData(CosmeticStyle.HaloTorus)]
    [InlineData(CosmeticStyle.HexShards)]
    [InlineData(CosmeticStyle.WingPinions)]
    public void AFrameLookRefusesAnyStyleOutsideTheFrameSlot(CosmeticStyle nonFrameStyle)
    {
        HeroCosmeticDefinition frame = ShippedContent.Catalog.Cosmetics.Values.First(cosmetic => cosmetic.Slot == CosmeticSlot.Frame);
        CosmeticPaint paint = CosmeticPaint.Of(frame);

        Assert.Throws<InvalidOperationException>(() => FrameCosmeticLook.Of(nonFrameStyle, paint));
    }
}
