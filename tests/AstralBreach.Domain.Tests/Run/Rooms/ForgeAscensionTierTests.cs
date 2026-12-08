using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>The tier a unit ascends to, the loadout's starting relic and a card's upgrade, as the forge asks them.</summary>
public sealed class ForgeAscensionTierTests
{
    [Fact]
    public void AUnitAscendsOneTierAtATimeUpToApex()
    {
        Assert.Equal(PromotionTiers.Veteran, PromotionTiers.AscendedFrom(PromotionTiers.Base));
        Assert.Equal(PromotionTiers.Apex, PromotionTiers.AscendedFrom(PromotionTiers.Veteran));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(PromotionTiers.Apex)]
    [InlineData(PromotionTiers.PastApex)]
    public void ATierNoDeckUnitAscendsFromIsRefused(int tier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.AscendedFrom(tier));
    }

    [Fact]
    public void OnlyTheApexTierIsApex()
    {
        Assert.True(PromotionTiers.IsApexTier(PromotionTiers.Apex));
        Assert.False(PromotionTiers.IsApexTier(PromotionTiers.Veteran));
        Assert.False(PromotionTiers.IsApexTier(PromotionTiers.PastApex));
    }

    [Fact]
    public void ACardKnowsTheTierItAscendsTo()
    {
        RunCardEntry card = RunCardEntry.Joining(new RunCardId(1), RestoreContent.StarterUnit, upgradeLevel: 0);

        Assert.Equal(PromotionTiers.Veteran, card.AscendedTier);
        Assert.Equal(PromotionTiers.Apex, (card with { StartingTier = PromotionTiers.Veteran }).AscendedTier);
    }

    [Fact]
    public void ACardIsUpgradedOnceItHasTakenItsUpgrade()
    {
        RunCardEntry card = RunCardEntry.Joining(new RunCardId(1), RestoreContent.StarterUnit, upgradeLevel: 0);

        Assert.False(card.IsUpgraded);
        Assert.True((card with { UpgradeLevel = CardUpgradeLevel.Upgraded }).IsUpgraded);
    }

    [Fact]
    public void TheStartingRelicIsTheFirstOwnedAndTheRestWereGained()
    {
        var starting = new RelicDefId("relic_starter");
        var found = new RelicDefId("relic_found");
        var other = new RelicDefId("relic_other");
        RunLoadout loadout = RunLoadout.Starting(starting, stash: []).Gaining(found).Gaining(other);

        Assert.Equal(starting, loadout.StartingRelic);
        Assert.Equal([found, other], loadout.RelicsGained.ToArray());
        Assert.Empty(RunLoadout.Starting(starting, stash: []).RelicsGained);
    }

    [Fact]
    public void ALoadoutWithoutRelicsHasNoStartingRelic()
    {
        var none = new RunLoadout([], [], []);

        Assert.Throws<InvalidOperationException>(() => none.StartingRelic);
    }
}
