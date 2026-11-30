using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class DraftWorldTests
{
    [Fact]
    public void EveryFightOfTheCampaignHasEncountersInIdOrder()
    {
        DraftWorld world = DraftWorld.Create(ShippedCatalog.Instance);

        foreach (CampaignFight fight in DraftCampaign.Fights)
        {
            var encounters = world.EncountersFor(fight);

            Assert.NotEmpty(encounters);
            Assert.All(encounters, e => Assert.True(e.ActNumber == fight.Act && e.Tier == fight.Tier));
            Assert.Equal(encounters.Select(e => e.Id.Value).Order(StringComparer.Ordinal), encounters.Select(e => e.Id.Value));
        }
    }

    [Fact]
    public void ASlotWithoutEncountersThrowsInsteadOfOfferingNone()
    {
        CampaignFight fight = DraftCampaign.Fights[0];
        string[] slot = [.. ShippedCatalog.Instance.Encounters.Values
            .Where(e => e.ActNumber == fight.Act && e.Tier == fight.Tier)
            .Select(e => e.Id.Value)];
        DraftWorld world = DraftWorld.Create(new CatalogWithout(ShippedCatalog.Instance, slot));

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => world.EncountersFor(fight));

        Assert.Contains(fight.Tier.ToString(), error.Message, StringComparison.Ordinal);
        Assert.Contains($"act {fight.Act}", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRewardRelicsAreTheBossAndRareRelicsInIdOrder()
    {
        DraftWorld world = DraftWorld.Create(ShippedCatalog.Instance);

        Assert.NotEmpty(world.RewardRelics.Boss);
        Assert.NotEmpty(world.RewardRelics.Rare);
        Assert.All(world.RewardRelics.Boss, id => Assert.Equal(RelicRarity.Boss, ShippedCatalog.Instance.GetRelic(id).Rarity));
        Assert.All(world.RewardRelics.Rare, id => Assert.Equal(RelicRarity.Rare, ShippedCatalog.Instance.GetRelic(id).Rarity));
    }
}
