using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class UnitForgeAssetPathsTests
{
    [Theory]
    [InlineData(1, "standard")]
    [InlineData(2, "elite")]
    [InlineData(3, "champion")]
    public void TierNameMapsValidTiers(int tier, string expected)
    {
        Assert.Equal(expected, UnitForgeAssetPaths.TierName(tier));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(9)]
    public void TierNameRejectsOutOfRangeTiers(int tier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitForgeAssetPaths.TierName(tier));
    }

    [Theory]
    [InlineData(PromotionStage.Base, "standard")]
    [InlineData(PromotionStage.Veteran, "elite")]
    [InlineData(PromotionStage.Apex, "champion")]
    [InlineData(PromotionStage.PastApex, "champion")]
    public void TierNameMapsPromotionStages(PromotionStage stage, string expected)
    {
        Assert.Equal(expected, UnitForgeAssetPaths.TierName(stage));
    }

    [Fact]
    public void TierNumberRejectsInvalidPromotionStage()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitForgeAssetPaths.TierNumber((PromotionStage)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitForgeAssetPaths.TierName((PromotionStage)99));
    }

    [Fact]
    public void PortraitAndStripResPathsUseExpectedConventions()
    {
        Assert.Equal("res://Assets/Units/forge_sunblade_duelist_standard.png", UnitForgeAssetPaths.PortraitResPath(" forge_sunblade_duelist ", 1));
        Assert.Equal("res://Assets/Units/forge_sunblade_duelist_elite.png", UnitForgeAssetPaths.PortraitResPath("forge_sunblade_duelist", 2));
        Assert.Equal("res://Assets/Units/forge_sunblade_duelist_champion.png", UnitForgeAssetPaths.PortraitResPath("forge_sunblade_duelist", 3));
        Assert.Equal("res://Assets/Units/forge_sunblade_duelist_champion.png", UnitForgeAssetPaths.PortraitResPath("forge_sunblade_duelist", PromotionStage.PastApex));
        Assert.Equal("res://Assets/Units/forge_sunblade_duelist_strip.png", UnitForgeAssetPaths.StripResPath("forge_sunblade_duelist"));
    }

    [Fact]
    public void OverrideFilePathSeparatesUnitforgeAndSdfKinds()
    {
        string dir = "/tmp/overrides";
        Assert.Equal(Path.Combine(dir, "forge_sunblade_duelist.pfo.json"), UnitForgeAssetPaths.OverrideFilePath(dir, "unitforge", "forge_sunblade_duelist"));
        Assert.Equal(Path.Combine(dir, "emblem_map_icon_shop.pfo.json"), UnitForgeAssetPaths.OverrideFilePath(dir, "emblem", "map_icon_shop"));
        Assert.Equal(Path.Combine(dir, "backdrop_SectorForge.pfo.json"), UnitForgeAssetPaths.OverrideFilePath(dir, "backdrop", "SectorForge"));
    }
}
