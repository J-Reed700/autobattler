using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class BreachDepthEnemyScalingTests
{
    [Theory]
    [InlineData(EncounterTier.Elite)]
    [InlineData(EncounterTier.Boss)]
    public void DepthFiveQuickensEliteAndBossEnemyAttacks(EncounterTier tier)
    {
        double standardHaste = SpawnedEnemy(tier, breachDepth: 0).Stats.Offense.Haste;
        double deepHaste = SpawnedEnemy(tier, breachDepth: 5).Stats.Offense.Haste;

        Assert.True(deepHaste > standardHaste, $"Expected depth 5 haste above {standardHaste}, got {deepHaste}.");
    }

    [Fact]
    public void DepthFiveLeavesSkirmishEnemyAttacksUnchanged()
    {
        double standardHaste = SpawnedEnemy(EncounterTier.Skirmish, breachDepth: 0).Stats.Offense.Haste;
        double deepHaste = SpawnedEnemy(EncounterTier.Skirmish, breachDepth: 5).Stats.Offense.Haste;

        Assert.Equal(standardHaste, deepHaste);
    }

    private static Unit SpawnedEnemy(EncounterTier tier, int breachDepth) =>
        Assert.Single(TestBattles.AgainstOneEnemy(tier, [], breachDepth).GetAliveUnits(Faction.Enemy));
}
