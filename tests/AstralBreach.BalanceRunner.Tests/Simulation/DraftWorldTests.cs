using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class DraftWorldTests
{
    [Fact]
    public void EveryFightOfTheCampaignHasEncountersInIdOrder()
    {
        DraftWorld world = DraftWorld.Create(ShippedContent.Catalog);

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
        string[] slot = [.. ShippedContent.Catalog.Encounters.Values
            .Where(e => e.ActNumber == fight.Act && e.Tier == fight.Tier)
            .Select(e => e.Id.Value)];
        DraftWorld world = DraftWorld.Create(new ModifiedCatalog(ShippedContent.Catalog, slot));

        KeyNotFoundException error = Assert.Throws<KeyNotFoundException>(() => world.EncountersFor(fight));

        Assert.Contains(fight.Tier.ToString(), error.Message, StringComparison.Ordinal);
        Assert.Contains($"act {fight.Act}", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRewardRelicsAreEveryRelicInIdOrder()
    {
        DraftWorld world = DraftWorld.Create(ShippedContent.Catalog);

        Assert.Equal(ShippedContent.Catalog.Relics.Count, world.RewardRelics.Length);
        Assert.Equal(world.RewardRelics.OrderBy(relic => relic.Id.Value, StringComparer.Ordinal), world.RewardRelics);
    }
}
