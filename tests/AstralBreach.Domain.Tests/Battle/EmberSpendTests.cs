using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class EmberSpendTests
{
    [Fact]
    public void SpendingMoreStarsThanThePlayerHasIsRefusedAndSpendsNone()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.AddEmbers(1);
        Assert.Equal(1, battle.Embers);

        Assert.False(battle.TrySpendEmbers(2));

        Assert.Equal(1, battle.Embers);
    }

    [Fact]
    public void ANegativeEmberCostIsRefused()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.AddEmbers(1);

        Assert.False(battle.TrySpendEmbers(-1));

        Assert.Equal(1, battle.Embers);
    }
}
