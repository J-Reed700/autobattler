using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class AscensionCardMapperTests
{
    private static readonly UnitPromotionPath BothTiers = new(Tier2BonusSummary: "+1 Range", Tier3BonusSummary: "+2 Range");

    [Fact]
    public void ATierOneUnitPreviewsBothTiers() => Assert.Equal(
        new DossierSubCardModel("ASCENSION PREVIEW", "★★ Veteran: +1 Range\n★★★ Apex: +2 Range", AstralPalette.TextSecondary),
        Map(tier: 1, unlocked: null, BothTiers));

    [Fact]
    public void ATierOneUnitPreviewsOnlyTheTiersItsPathDescribes() =>
        Assert.Equal("★★★ Apex: +2 Range", Map(tier: 1, unlocked: null, new UnitPromotionPath(Tier2BonusSummary: " ", Tier3BonusSummary: "+2 Range"))?.Body);

    [Fact]
    public void ATierOneUnitWhosePathSaysNothingHasNoCard() => Assert.Null(Map(tier: 1, unlocked: null, default));

    [Fact]
    public void AVeteranShowsWhatItsTierUnlockedAndWhatApexAddsNext() => Assert.Equal(
        new DossierSubCardModel("★★ VETERAN ASCENSION", "Gained Overwatch\nNext (★★★ Apex): +2 Range", AstralPalette.ForgeMoltenGold),
        Map(tier: 2, unlocked: "Gained Overwatch", BothTiers));

    [Fact]
    public void AVeteranWithoutWordsOfItsOwnShowsItsPathsVeteranSummary() =>
        Assert.Equal("+1 Range\nNext (★★★ Apex): +2 Range", Map(tier: 2, unlocked: null, BothTiers)?.Body);

    [Fact]
    public void AVeteranWhosePathOnlyDescribesApexShowsApexNext() => Assert.Equal(
        new DossierSubCardModel("NEXT ASCENSION · ★★★ APEX", "+2 Range", AstralPalette.TierApexGold),
        Map(tier: 2, unlocked: null, new UnitPromotionPath(Tier3BonusSummary: "+2 Range")));

    [Fact]
    public void AVeteranWhosePathSaysNothingHasNoCard() => Assert.Null(Map(tier: 2, unlocked: null, default));

    [Fact]
    public void AnApexUnitShowsWhatItsTierUnlocked() => Assert.Equal(
        new DossierSubCardModel("★★★ APEX ASCENSION", "Gained Overdrive", AstralPalette.TierApexGold),
        Map(tier: 3, unlocked: "Gained Overdrive", BothTiers));

    [Fact]
    public void AnApexUnitWithoutWordsOfItsOwnShowsItsPathsApexSummaryElseItsVeteranOne()
    {
        Assert.Equal("+2 Range", Map(tier: 3, unlocked: null, BothTiers)?.Body);
        Assert.Equal("+1 Range", Map(tier: 3, unlocked: null, new UnitPromotionPath(Tier2BonusSummary: "+1 Range"))?.Body);
    }

    private static DossierSubCardModel? Map(int tier, string? unlocked, UnitPromotionPath promotion) =>
        AscensionCardMapper.Map(new UnitLoadoutSnapshot(tier, unlocked, AttachedAugments: [], EquippedItemIds: []), promotion);
}
