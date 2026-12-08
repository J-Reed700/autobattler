using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Battle;
using AstralBreach.Domain.Tests.Combat;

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

    [Fact]
    public void DarkPactHealthCostUsesHealthCostOriginAndDoesNotTriggerOverload()
    {
        Assert.False(DamageOrigin.HealthCost.IsAbility());
        Assert.False(DamageOrigin.HealthCost.CanCrit());

        CardDefinition darkPactDef = CreateDarkPactCard();
        var allyId = new UnitDefId("unit_dark_pact_ally");
        UnitDefinition allyDef = new UnitDefinitionBuilder().Named(allyId, "Pact Ally").Build();
        var card = CardInstance.Unmodified(new CardInstanceId(1), darkPactDef);
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(allyDef)
            .WithCards(card)
            .WithCommanderHp(20, null)
            .WithStatusHandlers([new OverloadHandler()])
            .Build();
        HexCoord adjacentHex = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value.GetNeighbors().First(battle.Grid.IsInBounds);
        Unit ally = battle.TryDeployUnitFromCard(allyId, Faction.Player, adjacentHex, new CardInstanceId(99), DeployedCardLoadouts.Plain)!;
        int allyHpBefore = ally.CurrentHp;
        battle.ApplyStatus(null, battle.PlayerCommanderId, StatusType.Overload, 2);

        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);
        battle.BeginCommandPhase();
        CardPlayOutcome outcome = SystemsBattle.CardPlay().PlayCard(battle, card.Id, null);

        Assert.True(outcome.Succeeded);
        DamageDealtEvent damageEvent = Assert.Single(events.Events.OfType<DamageDealtEvent>());
        Assert.Equal(battle.PlayerCommanderId, damageEvent.TargetId);
        Assert.Equal(DamageOrigin.HealthCost, damageEvent.Damage.Origin);
        Assert.False(damageEvent.Damage.IsAbilityDamage);
        Assert.Equal(2, battle.PlayerCommander.Statuses.GetStacks(StatusType.Overload));
        Assert.Equal(allyHpBefore, ally.CurrentHp);
    }

    private static CardDefinition CreateDarkPactCard() => new(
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

    private static (BattleAggregate Battle, CardPlayOutcome Outcome) PlayDarkPactAt(int commanderHp)
    {
        CardDefinition darkPactDef = CreateDarkPactCard();

        List<CardInstance> cards = Enumerable.Range(1, 8)
            .Select(i => CardInstance.Unmodified(new CardInstanceId(i), darkPactDef))
            .ToList();

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = cards, CommanderStartingHp = commanderHp });
        battle.BeginCommandPhase();
        return (battle, SystemsBattle.CardPlay().PlayCard(battle, battle.Deck.Hand[0].Id, null));
    }
}
