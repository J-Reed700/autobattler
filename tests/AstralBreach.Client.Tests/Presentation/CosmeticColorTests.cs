using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CosmeticColorTests
{
    [Fact]
    public void EverySetAndRarityHasAColor()
    {
        Assert.All(Enum.GetValues<CosmeticSetId>(), setId => CosmeticColor.ForSet(setId));
        Assert.All(Enum.GetValues<CosmeticRarity>(), rarity => CosmeticColor.ForRarity(rarity));
    }

    [Fact]
    public void EachRarityHasItsOwnColor()
    {
        Assert.Equal(AstralPalette.PlayerAccent, CosmeticColor.ForRarity(CosmeticRarity.Uncommon));
        Assert.Equal(AstralPalette.EclipseViolet, CosmeticColor.ForRarity(CosmeticRarity.Rare));
        Assert.Equal(AstralPalette.TierApexGold, CosmeticColor.ForRarity(CosmeticRarity.Mythic));
    }

    [Fact]
    public void UnknownEnumValuesThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.ForSet((CosmeticSetId)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticColor.ForRarity((CosmeticRarity)99));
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
