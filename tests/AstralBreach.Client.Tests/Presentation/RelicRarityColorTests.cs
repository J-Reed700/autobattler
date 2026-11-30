using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class RelicRarityColorTests
{
    [Fact]
    public void GivesEachRarityItsPaletteAccent()
    {
        Assert.Equal(AstralPalette.TextDim, RelicRarityColor.For(RelicRarity.Starter));
        Assert.Equal(AstralPalette.TextSecondary, RelicRarityColor.For(RelicRarity.Common));
        Assert.Equal(AstralPalette.PlayerAccent, RelicRarityColor.For(RelicRarity.Rare));
        Assert.Equal(AstralPalette.AccentBrass, RelicRarityColor.For(RelicRarity.Boss));
    }

    [Fact]
    public void RejectsAnUndefinedRarity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RelicRarityColor.For((RelicRarity)99));
    }
}
