using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>An enemy spawn enters at the promotion tier its <c>startingTier</c> key states, and at the base tier when it states none.</summary>
public sealed class EncounterStartingTierTests
{
    [Fact]
    public void ASpawnThatStatesNoStartingTierEntersAtTheBaseTier()
    {
        EncounterDefinition skirmish = ShippedContent.Catalog.Encounters[new EncounterDefId("enc_01_skirmish")];

        Assert.All(skirmish.Spawns, static spawn => Assert.Equal(PromotionTiers.Base, spawn.StartingTier));
    }

    [Theory]
    [InlineData(PromotionTiers.Veteran)]
    [InlineData(PromotionTiers.Apex)]
    public void ASpawnThatStatesAStartingTierEntersAtIt(int tier) =>
        Assert.Contains(ShippedContent.Catalog.Encounters.Values.SelectMany(static e => e.Spawns), spawn => spawn.StartingTier == tier);
}
