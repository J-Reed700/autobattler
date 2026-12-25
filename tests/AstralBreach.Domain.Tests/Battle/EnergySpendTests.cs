using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class EnergySpendTests
{
    private const int OrderCost = 3;
    private static readonly CardInstanceId OrderId = new(1);

    [Fact]
    public void ACardEnergyRegeneratedToARoundingErrorShortOfItsCostPlaysAndSpendsItAll()
    {
        var order = new CardDefinition(new CardDefId("card_test_order"), "Test Order", "Test card", FactionTag.Neutral, new CardCost(OrderCost), new CardPlay(CardType.Order, CardTargetRule.None));
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [CardInstance.Unmodified(OrderId, order)], breachDepth: 0);
        battle.EnterRealtimeMode(0);
        // Sixty twentieths fall a rounding error short of three: regeneration's fractions do not sum to whole numbers.
        for (int i = 0; i < 60; i++)
        {
            battle.AddEnergy(0.05);
        }

        Assert.True(battle.Energy < OrderCost, $"Energy {battle.Energy:R} is not short of {OrderCost}.");
        Assert.True(OrderCost - battle.Energy < 1e-12, $"Energy {battle.Energy:R} is more than a rounding error short of {OrderCost}.");

        CardPlayOutcome outcome = new CardPlayService(new EffectExecutor()).PlayCard(battle, OrderId, null);

        Assert.True(outcome.Succeeded, $"The play failed with {outcome.Error}.");
        Assert.Equal(0.0, battle.Energy);
    }

    [Fact]
    public void ACardTheEnergyDoesNotCoverIsRefusedBeforeAnythingIsSpent()
    {
        var order = new CardDefinition(new CardDefId("card_test_order"), "Test Order", "Test card", FactionTag.Neutral, new CardCost(OrderCost), new CardPlay(CardType.Order, CardTargetRule.None));
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [CardInstance.Unmodified(OrderId, order)], breachDepth: 0);
        battle.EnterRealtimeMode(OrderCost - 1);
        Assert.Equal(OrderCost - 1, battle.Energy);

        CardPlayOutcome outcome = new CardPlayService(new EffectExecutor()).PlayCard(battle, OrderId, null);

        Assert.Equal(BattleCommandError.NotEnoughEnergy, outcome.Error);
        Assert.Equal(OrderCost - 1, battle.Energy);
        Assert.Contains(battle.Deck.Hand, c => c.Id == OrderId);
    }

    [Fact]
    public void ACostTheEnergyDoesNotCoverIsNotSpent()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.EnterRealtimeMode(OrderCost - 1);

        Assert.False(battle.TrySpendEnergy(OrderCost));
        Assert.Equal(OrderCost - 1, battle.Energy);
    }

    [Fact]
    public void ANegativeCostIsRefused()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.EnterRealtimeMode(OrderCost - 1);

        Assert.False(battle.TrySpendEnergy(-1));
        Assert.Equal(OrderCost - 1, battle.Energy);
    }

    [Fact]
    public void ANegativeEnergyDeltaThrows()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.EnterRealtimeMode(OrderCost - 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.AddEnergy(-100));
        Assert.Equal(OrderCost - 1, battle.Energy);
    }
}
