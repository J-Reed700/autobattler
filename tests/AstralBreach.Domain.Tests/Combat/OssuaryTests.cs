using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.EnchantmentContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class OssuaryTests
{
    private readonly EnchantmentFixture _fixture = new();

    private static readonly HexCoord AllyHex = HexCoord.FromOffset(1, 3);

    [Fact]
    public void SacrificeCardIsRejectedWhenItTargetsTheCommanderAndChangesNothing()
    {
        (BattleAggregate battle, _, CardInstance sacrificeCard, Unit ally) = DeployReformingAlly();
        Unit lowEnemy = EnchantmentFixture.UnitAt(battle, 5, 2);
        HexCoord commanderHex = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        double energyBeforeReject = battle.Energy;

        // CardPlayService MUST reject targeting Player Commander with sacrifice card.
        CardPlayOutcome rejected = new CardPlayService(new EffectExecutor()).PlayCard(battle, sacrificeCard.Id, commanderHex);

        Assert.False(rejected.Succeeded);
        Assert.Equal(BattleCommandError.CannotSacrificeCommander, rejected.Error);
        Assert.Equal(energyBeforeReject, battle.Energy, precision: 6);
        Assert.True(battle.PlayerCommander.IsAlive);
        Assert.Equal(100, battle.PlayerCommander.CurrentHp);
        Assert.True(ally.IsAlive);
        Assert.Equal(80, lowEnemy.CurrentHp);
        Assert.Equal(0, lowEnemy.Statuses.GetStacks(StatusType.Blight));
        Assert.Contains(sacrificeCard, battle.Deck.Hand);
    }

    [Fact]
    public void SacrificingAReformingAllyKillsItAndRecyclesItsCardToTheDiscardPile()
    {
        (BattleAggregate battle, CardInstance swarmCard, CardInstance sacrificeCard, Unit deployedAlly) = DeployReformingAlly();

        CardPlayOutcome sacOutcome = new CardPlayService(new EffectExecutor()).PlayCard(battle, sacrificeCard.Id, AllyHex);
        Assert.True(sacOutcome.Succeeded);

        // Ally died, removed from grid, UnitDiedEvent emitted, and Reforming card recycled to DiscardPile.
        Assert.False(deployedAlly.IsAlive);
        Assert.Null(battle.Grid.GetUnitPosition(deployedAlly.Id));
        Assert.Contains(_fixture.Events.Events, e => e is UnitDiedEvent ud && ud.UnitId == deployedAlly.Id);
        Assert.DoesNotContain(swarmCard, battle.Deck.DeployedPile);
        Assert.DoesNotContain(swarmCard, battle.Deck.FracturedPile);
        Assert.Contains(swarmCard, battle.Deck.DiscardPile);
    }

    [Fact]
    public void SacrificingAnAllyHealsTheCommanderByTheCardsAmount()
    {
        (BattleAggregate battle, _, CardInstance sacrificeCard, _) = DeployReformingAlly();

        SacrificeAlly(battle, sacrificeCard);

        // Commander healed by Range (12): 100 -> 112.
        Assert.Equal(112, battle.PlayerCommander.CurrentHp);
    }

    [Fact]
    public void SacrificingAnAllyBurstsOnlyTheLowestHpEnemyWithFluxAndBlight()
    {
        (BattleAggregate battle, _, CardInstance sacrificeCard, _) = DeployReformingAlly();
        Unit lowEnemy = EnchantmentFixture.UnitAt(battle, 5, 2);
        Unit highEnemy = EnchantmentFixture.UnitAt(battle, 6, 4);

        SacrificeAlly(battle, sacrificeCard);

        // Lowest-HP enemy took 25 Flux damage (80 -> 55) + 2 Blight; higher-HP enemy untouched.
        Assert.Equal(80 - 25, lowEnemy.CurrentHp);
        Assert.Equal(2, lowEnemy.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(160, highEnemy.CurrentHp);
        Assert.Equal(0, highEnemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void BoneTideAnyHexSummonsUnitsNearClickedTargetHexNotNextToCommander()
    {
        var boneTideDef = new CardDefinition(
            new CardDefId("card_bone_tide"),
            "Bone Tide",
            "Summon 2 Bone Thralls near target hex.",
            FactionTags.Neutral,
            new CardCost(2),
            new CardPlay(CardType.Order, CardTargetRule.AnyHex, OrderEffects: [TestSteps.SummonNearSource(SwarmDefId, 2)]));

        var boneTideCard = CardInstance.Unmodified(new CardInstanceId(1), boneTideDef);
        BattleAggregate battle = _fixture.CreateBattle([boneTideCard]);
        battle.BeginCommandPhase();

        HexCoord commanderPos = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        HexCoord clickedTargetHex = HexCoord.FromOffset(5, 2);
        Assert.True(commanderPos.DistanceTo(clickedTargetHex) >= 4);

        var cardPlay = new CardPlayService(new EffectExecutor());
        CardPlayOutcome outcome = cardPlay.PlayCard(battle, boneTideCard.Id, clickedTargetHex);

        Assert.True(outcome.Succeeded);

        List<Unit> summoned = battle.GetAliveUnits(Faction.Player)
            .Where(u => u.Definition.Id == SwarmDefId)
            .ToList();

        Assert.Equal(2, summoned.Count);
        foreach (Unit thrall in summoned)
        {
            HexCoord? pos = battle.Grid.GetUnitPosition(thrall.Id);
            Assert.NotNull(pos);
            Assert.True(clickedTargetHex.DistanceTo(pos.Value) <= 1, $"Expected summon near {clickedTargetHex}, but placed at {pos.Value}.");
            Assert.True(commanderPos.DistanceTo(pos.Value) > 1, $"Summon at {pos.Value} should NOT be adjacent to Commander at {commanderPos}.");
        }

        // First summoned unit should occupy the clicked TargetHex itself since it was empty.
        Assert.True(battle.Grid.IsOccupied(clickedTargetHex));
        UnitId occupantId = battle.Grid.GetOccupant(clickedTargetHex)!.Value;
        Assert.Equal(SwarmDefId, battle.GetUnit(occupantId)!.Definition.Id);
    }

    private static void SacrificeAlly(BattleAggregate battle, CardInstance sacrificeCard) =>
        Assert.True(new CardPlayService(new EffectExecutor()).PlayCard(battle, sacrificeCard.Id, AllyHex).Succeeded);

    private (BattleAggregate Battle, CardInstance Swarm, CardInstance Sacrifice, Unit Ally) DeployReformingAlly()
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_sacrifice"),
            "Sacrifice Test",
            [
                new EnemySpawnSpec(EnemyGruntDefId, 5, 2, StartingTier: PromotionTiers.Base), // Lower HP: 80
                new EnemySpawnSpec(EnemyTankDefId, 6, 4, StartingTier: PromotionTiers.Base)   // Higher HP: 160
            ],
            BattlefieldLayout.Standard7x6);

        var swarmCard = CardInstance.Unmodified(new CardInstanceId(1), SwarmCardDef());
        var sacrificeCard = CardInstance.Unmodified(new CardInstanceId(2), SacrificeCardDef());

        BattleAggregate battle = _fixture.CreateBattle([swarmCard, sacrificeCard], encounter);
        battle.BeginCommandPhase();

        // Damage Commander so heal is observable (120 -> 100).
        battle.DealDamage(null, battle.PlayerCommanderId, 20, DamageType.True, DamageOrigin.Attack);
        battle.EventBus.Flush();
        Assert.Equal(100, battle.PlayerCommander.CurrentHp);

        // Deploy reforming Swarm ally.
        CardPlayOutcome deployOutcome = new CardPlayService(new EffectExecutor()).PlayCard(battle, swarmCard.Id, AllyHex);
        Assert.True(deployOutcome.Succeeded);
        Assert.Contains(swarmCard, battle.Deck.DeployedPile);
        return (battle, swarmCard, sacrificeCard, battle.GetUnit(deployOutcome.AffectedUnitId!.Value)!);
    }

    private static CardDefinition SwarmCardDef()
    {
        return new CardDefinition(
            new CardDefId("card_bone_thrall"),
            "Bone Thrall",
            "Reforming swarm",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: SwarmDefId));
    }

    private static CardDefinition SacrificeCardDef()
    {
        return new CardDefinition(
            new CardDefId("card_dark_ritual"),
            "Ossuary Offering",
            "Sacrifice ally, heal Commander, burst lowest-HP enemy.",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.AnyAlly,
                OrderEffects:
                [
                    TestSteps.SacrificeTargetAlly(commanderHeal: 12, burstDamage: 25, blight: 2)
                ]));
    }
}
