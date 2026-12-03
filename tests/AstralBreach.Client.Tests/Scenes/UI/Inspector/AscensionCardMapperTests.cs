using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class AscensionCardMapperTests
{
    private static readonly UnlockedTierBonuses VeteranOnly = new(VeteranBonus.For(MovementArchetype.Skirmisher), Apex: null);
    private static readonly UnlockedTierBonuses Both = VeteranOnly with { Apex = ApexBonus.Standard };
    private static readonly UnitPromotionPath BothTiers = new(Tier2BonusSummary: "+1 Range", Tier3BonusSummary: "+2 Range");

    [Fact]
    public void ATierOneUnitPreviewsBothTiers() => Assert.Equal(
        new DossierSubCardModel("ASCENSION PREVIEW", "★★ Veteran: +1 Range\n★★★ Apex: +2 Range", AstralPalette.TextSecondary),
        Map(tier: 1, unlocked: UnlockedTierBonuses.None, BothTiers));

    [Fact]
    public void ATierOneUnitPreviewsOnlyTheTiersItsPathDescribes() =>
        Assert.Equal("★★★ Apex: +2 Range", Map(tier: 1, unlocked: UnlockedTierBonuses.None, new UnitPromotionPath(Tier2BonusSummary: " ", Tier3BonusSummary: "+2 Range"))?.Body);

    [Fact]
    public void ATierOneUnitWhosePathSaysNothingHasNoCard() => Assert.Null(Map(tier: 1, unlocked: UnlockedTierBonuses.None, default));

    [Fact]
    public void AVeteranShowsWhatItsTierUnlockedAndWhatApexAddsNext() => Assert.Equal(
        new DossierSubCardModel("★★ VETERAN ASCENSION", "Gained Overwatch\nNext (★★★ Apex): +2 Range", AstralPalette.ForgeMoltenGold),
        Map(tier: 2, unlocked: VeteranOnly, BothTiers with { Tier2BonusSummary = "Gained Overwatch" }));

    [Fact]
    public void AnApexUnitShowsWhatItsTierUnlocked() => Assert.Equal(
        new DossierSubCardModel("★★★ APEX ASCENSION", "Gained Overdrive | " + TierBonusText.Apex(ApexBonus.Standard), AstralPalette.TierApexGold),
        Map(tier: 3, unlocked: Both, new UnitPromotionPath(Tier2BonusSummary: "Gained Overdrive")));

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    public void APromotedUnitWithNoTierSummaryUnlockedIsABrokenUnit(int tier) =>
        Assert.Throws<InvalidOperationException>(() => Map(tier, unlocked: UnlockedTierBonuses.None, BothTiers));

    [Fact]
    public void AVeteransCardShowsNoApexNextWhenItsPathDescribesNoApex() =>
        Assert.Equal("Gained Overwatch", Map(tier: 2, unlocked: VeteranOnly, new UnitPromotionPath(Tier2BonusSummary: "Gained Overwatch"))?.Body);

    [Fact]
    public void AUnitPastApexShowsWhatItsPromotionsUnlockedAsApexAscension() =>
        Assert.Equal("★★★ APEX ASCENSION", Map(tier: 5, unlocked: Both, BothTiers)?.Title);

    private static DossierSubCardModel? Map(int tier, UnlockedTierBonuses unlocked, UnitPromotionPath promotion) =>
        AscensionCardMapper.Map(DossierUnits.Ally.Loadout with { Tier = tier, UnlockedTierBonuses = unlocked }, promotion);
}
