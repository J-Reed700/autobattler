using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// A card is refused when the Commander health it pays could kill the commander. A polarity step pays one side only,
/// and an earlier step can turn the polarity before it runs, so the side that pays more is the cost.
/// </summary>
public sealed class CommanderHealthCostTests
{
    private const int MostPaid = 5;
    private static readonly CardInstanceId CardId = new(1);

    [Theory]
    [InlineData(3, MostPaid)]
    [InlineData(MostPaid, 3)]
    public void ACardEitherSideOfWhichCouldKillTheCommanderIsRefused(int solar, int umbral)
    {
        BattleAggregate battle = BattleHolding(Order(Paying(solar, umbral)), commanderHp: MostPaid);

        CardPlayOutcome outcome = Play(battle);

        Assert.Equal(BattleCommandError.CommanderHpTooLow, outcome.Error);
        Assert.Equal(MostPaid, battle.PlayerCommander.CurrentHp);
    }

    /// <summary>The battle starts Solar, so only the Solar side is paid.</summary>
    [Theory]
    [InlineData(3, MostPaid)]
    [InlineData(MostPaid, 3)]
    public void ACardNeitherSideOfWhichCouldKillTheCommanderPaysOneSide(int solar, int umbral)
    {
        BattleAggregate battle = BattleHolding(Order(Paying(solar, umbral)), commanderHp: MostPaid + 1);

        CardPlayOutcome outcome = Play(battle);

        Assert.True(outcome.Succeeded, $"The play failed with {outcome.Error}.");
        Assert.Equal(MostPaid + 1 - solar, battle.PlayerCommander.CurrentHp);
    }

    /// <summary>The step before the polarity step turns the battle Umbral, so the Umbral side is the one paid.</summary>
    [Fact]
    public void AShiftEarlierInTheCardPaysTheOtherSide()
    {
        BattleAggregate battle = BattleHolding(Order(new ShiftPolarityStep(0), Paying(3, MostPaid)), commanderHp: MostPaid + 1);

        CardPlayOutcome outcome = Play(battle);

        Assert.True(outcome.Succeeded, $"The play failed with {outcome.Error}.");
        Assert.Equal(1, battle.PlayerCommander.CurrentHp);
    }

    [Fact]
    public void EveryPaymentOutsideAPolarityStepCounts()
    {
        CardDefinition card = Order(new PayCommanderHealthStep(2), Paying(1, 3), new PayCommanderHealthStep(4));

        Assert.Equal(2 + 3 + 4, card.Play.CommanderHealthCost());
    }

    [Theory]
    [InlineData(MostPaid, false)]
    [InlineData(MostPaid + 1, true)]
    public void TheCommanderPaysForACardOnlyWhileItsHealthStaysAboveTheCost(int commanderHp, bool canPay)
    {
        var card = CardInstance.Unmodified(CardId, Order(new PayCommanderHealthStep(MostPaid)));

        Assert.Equal(canPay, HealthAffordability.CanPayFor(commanderHp, card));
    }

    private static PolarityStep Paying(int solar, int umbral) =>
        new(new PayCommanderHealthStep(solar), new PayCommanderHealthStep(umbral));

    private static CardDefinition Order(params EffectStep[] effects) =>
        new(new CardDefId("card_test_pact"), "Test Pact", "Test card", FactionTags.Neutral, new CardCost(Energy: 0), new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: effects));

    private static BattleAggregate BattleHolding(CardDefinition card, int commanderHp)
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(
            EncounterTier.Skirmish, [CardInstance.Unmodified(CardId, card)], breachDepth: 0, commanderStartingHp: commanderHp);
        battle.EnterRealtimeMode(0);
        return battle;
    }

    private static CardPlayOutcome Play(BattleAggregate battle) => new CardPlayService(new EffectExecutor()).PlayCard(battle, CardId, null);
}
