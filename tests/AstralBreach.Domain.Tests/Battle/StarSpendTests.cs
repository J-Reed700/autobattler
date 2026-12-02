using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class StarSpendTests
{
    [Fact]
    public void SpendingMoreStarsThanThePlayerHasIsRefusedAndSpendsNone()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.AddStars(1);
        Assert.Equal(1, battle.Stars);

        Assert.False(battle.TrySpendStars(2));

        Assert.Equal(1, battle.Stars);
    }

    [Fact]
    public void ANegativeStarCostIsRefused()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.AddStars(1);

        Assert.False(battle.TrySpendStars(-1));

        Assert.Equal(1, battle.Stars);
    }
}
