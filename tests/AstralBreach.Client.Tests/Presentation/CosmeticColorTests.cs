using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CosmeticColorTests
{
    [Fact]
    public void EverySlotSetRarityAndStyleMapsWithoutThrowing()
    {
        Assert.All(Enum.GetValues<CosmeticSlot>(), slot => Assert.InRange(CosmeticColor.SlotIndex(slot), 0, 3));
        Assert.All(Enum.GetValues<CosmeticStyle>(), style => Assert.InRange(CosmeticColor.StyleVariant(style), 0, 5));
        Assert.All(Enum.GetValues<CosmeticSetId>(), setId => CosmeticColor.ForSet(setId));
        Assert.All(Enum.GetValues<CosmeticRarity>(), rarity =>
        {
            CosmeticColor.ForRarity(rarity);
            Assert.InRange(CosmeticColor.RarityBoost(rarity), 0.0f, 1.0f);
        });
    }

    [Fact]
    public void UnknownEnumValuesThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.SlotIndex((CosmeticSlot)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.StyleVariant((CosmeticStyle)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.ForSet((CosmeticSetId)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.ForRarity((CosmeticRarity)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.RarityBoost((CosmeticRarity)99));
    }

    [Fact]
    public void HexColorConvertsExactlyToGodotColor()
    {
        Color converted = CosmeticColor.FromHex(HexColor.Parse("#FF8000"));
        Assert.Equal(1.0f, converted.R, 3);
        Assert.Equal(128.0f / 255.0f, converted.G, 3);
        Assert.Equal(0.0f, converted.B, 3);
        Assert.Equal(1.0f, converted.A, 3);
    }
}
