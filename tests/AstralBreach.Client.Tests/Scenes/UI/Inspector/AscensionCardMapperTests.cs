using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class AscensionCardMapperTests
{
    private static readonly UnlockedTierBonuses VeteranOnly = new(VeteranBonus.For(MovementArchetype.Skirmisher), Apex: null);
    private static readonly UnlockedTierBonuses Both = VeteranOnly with { Apex = ApexBonus.Standard };

    [Fact]
    public void ATierOneDeployableUnitPreviewsBothTiersFromDomainRules()
    {
        string expected = $"{TierBonusText.Veteran(VeteranBonus.For(MovementArchetype.Skirmisher))}\n{TierBonusText.Apex(ApexBonus.Standard)}";
        Assert.Equal(
            new DossierSubCardModel("PROMOTION PREVIEW", expected, AstralPalette.TextSecondary),
            Map(tier: 1, unlocked: UnlockedTierBonuses.None, UnitClass.Champion, MovementArchetype.Skirmisher));
    }

    [Fact]
    public void ATierOneCommanderShowsNoPromotionPreview() =>
        Assert.Null(Map(tier: 1, unlocked: UnlockedTierBonuses.None, UnitClass.Commander, MovementArchetype.Bulwark));

    [Fact]
    public void AVeteranShowsWhatItsTierUnlockedAndWhatApexAddsNext() => Assert.Equal(
        new DossierSubCardModel(
            "★★ VETERAN TIER",
            $"{TierBonusText.Veteran(VeteranBonus.For(MovementArchetype.Skirmisher))}\nNext (★★★ Apex): {TierBonusText.ApexBody(ApexBonus.Standard)}",
            AstralPalette.ForgeMoltenGold),
        Map(tier: 2, unlocked: VeteranOnly, UnitClass.Champion, MovementArchetype.Skirmisher));

    [Fact]
    public void AnApexUnitShowsWhatItsTierUnlocked() => Assert.Equal(
        new DossierSubCardModel(
            "★★★ APEX TIER",
            $"{TierBonusText.Veteran(VeteranBonus.For(MovementArchetype.Skirmisher))} | {TierBonusText.Apex(ApexBonus.Standard)}",
            AstralPalette.TierApexGold),
        Map(tier: 3, unlocked: Both, UnitClass.Champion, MovementArchetype.Skirmisher));

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    public void APromotedUnitWithNoTierSummaryUnlockedIsABrokenUnit(int tier) =>
        Assert.Throws<InvalidOperationException>(() => Map(tier, unlocked: UnlockedTierBonuses.None, UnitClass.Champion, MovementArchetype.Skirmisher));

    [Fact]
    public void AUnitPastApexShowsWhatItsPromotionsUnlockedAsApexTier() =>
        Assert.Equal("★★★ APEX TIER", Map(tier: 5, unlocked: Both, UnitClass.Champion, MovementArchetype.Skirmisher)?.Title);

    private static DossierSubCardModel? Map(int tier, UnlockedTierBonuses unlocked, UnitClass unitClass, MovementArchetype archetype) =>
        AscensionCardMapper.Map(DossierUnits.Ally.Loadout with { Tier = tier, UnlockedTierBonuses = unlocked }, unitClass, archetype);
}
