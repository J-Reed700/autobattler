using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class DarkPactTests
{
    private const int SelfDamage = 5;

    [Theory]
    [InlineData(5)] // exactly the self-damage
    [InlineData(3)] // below it
    public void DarkPactIsRejectedWhenCommanderHpIsNotAboveTheSelfDamage(int commanderHp)
    {
        (BattleAggregate battle, CardPlayOutcome outcome) = PlayDarkPactAt(commanderHp);

        // Rejected to prevent self-KO: nothing was paid.
        Assert.False(outcome.Succeeded);
        Assert.Equal(commanderHp, battle.PlayerCommander.CurrentHp);
        Assert.True(battle.PlayerCommander.IsAlive);
        Assert.Equal(5.0, battle.Energy);
    }

    [Fact]
    public void DarkPactSucceedsWhenCommanderHpExceedsTheSelfDamageLeavingOneHpAndGainingTwoEnergy()
    {
        (BattleAggregate battle, CardPlayOutcome outcome) = PlayDarkPactAt(6);

        Assert.True(outcome.Succeeded);
        Assert.Equal(1, battle.PlayerCommander.CurrentHp);
        Assert.Equal(7.0, battle.Energy);
    }

    private static (BattleAggregate Battle, CardPlayOutcome Outcome) PlayDarkPactAt(int commanderHp)
    {
        var darkPactDef = new CardDefinition(
            new CardDefId("card_dark_pact"),
            "Dark Pact",
            "Lose 5 Commander HP. Gain 2 Energy and draw 2 cards.",
            FactionTags.Neutral,
            new CardCost(Energy: 0),
            new CardPlay(
                CardType.Order,
                CardTargetRule.None,
                OrderEffects:
                [
                    new PayCommanderHealthStep(SelfDamage),
                    new GrantEnergyStep(2),
                    new DrawCardsStep(2)
                ]));

        List<CardInstance> cards = Enumerable.Range(1, 8)
            .Select(i => new CardInstance(new CardInstanceId(i), darkPactDef))
            .ToList();

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = cards, CommanderStartingHp = commanderHp });
        battle.BeginCommandPhase();
        return (battle, SystemsBattle.CardPlay().PlayCard(battle, battle.Deck.Hand[0].Id, null));
    }
}
