using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Content;

public sealed class RelicAndProfileDefaultsTests
{
    [Fact]
    public void ARelicStatedWithoutModifiersHoldsTheNoneValue()
    {
        var relic = new RelicDefinition(new RelicDefId("r"), "R", "", FactionTags.Neutral);

        Assert.Equal(RelicPassiveModifiers.None, relic.Modifiers);
    }

    [Fact]
    public void AUnitProfileHasATraitOnlyWhenItListsIt()
    {
        var profile = new UnitProfile(UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest, [UnitTrait.Chrono], Footprint: UnitFootprint.Single);

        Assert.True(profile.HasTrait(UnitTrait.Chrono));
        Assert.False(profile.HasTrait(UnitTrait.Reaper));
    }

    [Theory]
    [InlineData(EncounterTier.Skirmish, false, false)]
    [InlineData(EncounterTier.Elite, false, true)]
    [InlineData(EncounterTier.Boss, true, true)]
    public void AnEncountersTierDecidesWhetherItIsABossAndWhetherItIsEliteOrBoss(EncounterTier tier, bool boss, bool eliteOrBoss)
    {
        var encounter = new EncounterDefinition(new EncounterDefId("e"), "E", [], BattlefieldLayout.Standard7x6, tier);

        Assert.Equal((boss, eliteOrBoss), (encounter.IsBoss, encounter.IsEliteOrBoss));
    }

    [Theory]
    [InlineData(CardRarity.Starter, true)]
    [InlineData(CardRarity.Common, false)]
    public void OnlyAStarterRarityCardIsAStarter(CardRarity rarity, bool starter)
    {
        var card = new CardDefinition(
            new CardDefId("c"), "C", "", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None), Rarity: rarity);

        Assert.Equal(starter, card.IsStarter);
    }
}
