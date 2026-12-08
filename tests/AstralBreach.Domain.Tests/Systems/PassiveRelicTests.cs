using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class PassiveRelicTests
{
    [Fact]
    public void ExecutionDynamoBanksEnergyOnFirstEnemyKillPerPulseOnlyAndResetsNextPulse()
    {
        var dynamo = new RelicDefinition(
            new RelicDefId("execution_dynamo"),
            "Execution Dynamo",
            "First enemy kill each Clash Pulse banks +1 Energy.",
            Modifiers: new RelicPassiveModifiers(new RelicCommandModifiers(FirstKillEnergyBankPerPulse: 1)), FactionTag: FactionTags.Neutral);

        BattleAggregate battle = SystemsBattle.Create(new()
        {
            Encounter = EnemiesAt("enc_three_dummies", (5, 1), (5, 2), (5, 3), (5, 4)),
            Relics = [dynamo]
        });
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        List<Unit> enemies = battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id).ToList();

        // First kill in Pulse 1 banks +1 Energy.
        battle.DealDamage(battle.PlayerCommanderId, enemies[0].Id, 500, DamageType.True, DamageOrigin.Attack);
        Assert.Equal(1, battle.BankedEnergyForNextPhase);

        // Second kill in Pulse 1 must NOT bank additional Energy.
        battle.DealDamage(battle.PlayerCommanderId, enemies[1].Id, 500, DamageType.True, DamageOrigin.Attack);
        Assert.Equal(1, battle.BankedEnergyForNextPhase);

        // Transition to Pulse 2 Command Phase -> Energy is 4 + 1 = 5, Banked resets to 0.
        battle.EndClashPulse();
        Assert.Equal(5.0, battle.Energy);
        Assert.Equal(0, battle.BankedEnergyForNextPhase);

        // Start Pulse 2 -> first kill in Pulse 2 banks +1 Energy again.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, enemies[2].Id, 500, DamageType.True, DamageOrigin.Attack);
        Assert.Equal(1, battle.BankedEnergyForNextPhase);
    }

    [Fact]
    public void PrismaticLensRefundsOneEnergyAndDrawsOneCardOnTheFirstAugment()
    {
        (BattleAggregate battle, HexCoord commanderPos) = BattleHoldingAugmentCards();

        Assert.Equal(5.0, battle.Energy);
        Assert.Equal(6, battle.Deck.Hand.Count);
        Assert.False(battle.FirstAugmentRefundUsed);

        // First Augment (cost 2): spends 2 (3 left), refunds +1 (4 left), draws +1 card (6 - 1 + 1 = 6 in hand).
        CardPlayOutcome first = SystemsBattle.CardPlay().PlayCard(battle, battle.Deck.Hand[0].Id, commanderPos);
        Assert.True(first.Succeeded);
        Assert.True(battle.FirstAugmentRefundUsed);
        Assert.Equal(4.0, battle.Energy);
        Assert.Equal(6, battle.Deck.Hand.Count);
    }

    [Fact]
    public void PrismaticLensRefundsAndDrawsNothingOnTheSecondAugment()
    {
        (BattleAggregate battle, HexCoord commanderPos) = BattleHoldingAugmentCards();
        CardPlayService cardPlay = SystemsBattle.CardPlay();
        cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, commanderPos);

        // Second Augment (cost 2): spends 2 (2 left), NO refund, NO draw (6 - 1 = 5 in hand).
        CardPlayOutcome second = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, commanderPos);

        Assert.True(second.Succeeded);
        Assert.Equal(2.0, battle.Energy);
        Assert.Equal(5, battle.Deck.Hand.Count);
    }

    [Fact]
    public void AegisAetherCellGrantsStartingCommanderShieldAtBattleStart()
    {
        var aetherCell = new RelicDefinition(
            new RelicDefId("aegis_aether_cell"),
            "Aegis Aether-Cell",
            "Commander starts battle with 20 Shield.",
            Modifiers: new RelicPassiveModifiers(Battle: new RelicBattleModifiers(StartingCommanderShield: 20)), FactionTag: FactionTags.Neutral);

        BattleAggregate battle = SystemsBattle.Create(new() { Relics = [aetherCell] });

        // Only 1 Aegis unit (Commander) is on board, so Aegis Tier 1 is not active -> exact 20 Shield.
        Assert.Equal(20, battle.PlayerCommander.Shield);
    }

    private static (BattleAggregate Battle, HexCoord CommanderPos) BattleHoldingAugmentCards()
    {
        var lens = new RelicDefinition(
            new RelicDefId("prismatic_lens"),
            "Prismatic Lens",
            "First Augment played each battle refunds 1 Energy and draws 1 card.",
            Modifiers: new RelicPassiveModifiers(new RelicCommandModifiers(RefundFirstAugmentPerBattle: true)), FactionTag: FactionTags.Neutral);

        var augId = new AugmentDefId("aug_test_shell");
        var augTrigger = new TriggerDefinition(augId, "Test Shell", "Test", new TriggerReaction(DomainEventKinds.For<PulseStartedEvent>(), TriggerPriority.Augment, TriggerScope.Any, [], AfterActivations: 1, FireOnce: false), new TriggerAttachment());
        var augCardDef = new CardDefinition(
            new CardDefId("card_aug_test"),
            "Test Shell",
            "Attach augment",
            FactionTags.Neutral,
            new CardCost(Energy: 2),
            new CardPlay(CardType.Augment, CardTargetRule.AnyAlly, AugmentDefId: augId));

        List<CardInstance> cards = Enumerable.Range(1, 10)
            .Select(i => CardInstance.Unmodified(new CardInstanceId(i), augCardDef))
            .ToList();

        BattleAggregate battle = SystemsBattle.Create(new()
        {
            Cards = cards,
            AugmentCatalog = new Dictionary<AugmentDefId, TriggerDefinition> { [augId] = augTrigger },
            Relics = [lens]
        });
        battle.BeginCommandPhase();
        return (battle, battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value);
    }
}
