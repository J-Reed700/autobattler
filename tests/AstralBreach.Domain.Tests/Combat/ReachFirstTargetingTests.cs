using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// A unit ranks enemies by its targeting role among those it can already strike, so it fights what is in front of it
/// instead of turning its back to chase a role pick out of reach. Only a Commander Hunter walks past them.
/// </summary>
public sealed class ReachFirstTargetingTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Theory]
    [InlineData(TargetingPriority.Furthest)]
    [InlineData(TargetingPriority.LowestHp)]
    [InlineData(TargetingPriority.HighestMana)]
    public void AMeleeUnitFightsTheEnemyBesideItRatherThanWalkingToItsRolePick(TargetingPriority priority)
    {
        Unit actor = NewUnit(1, Faction.Player).Targeting(priority).WithRange(1).Build();
        // Every role ranks the enemy beside the actor below the far one: it is nearer, healthier and has no mana.
        Unit beside = NewUnit(2, Faction.Enemy).WithHp(200, 200).WithMaxMana(100).Build();
        Unit rolePick = NewUnit(3, Faction.Enemy).WithHp(200, 20).WithMaxMana(100).Build();
        rolePick.AddMana(60);

        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new(actor, HexCoord.FromOffset(2, 2)),
            [new(beside, HexCoord.FromOffset(3, 2)), new(rolePick, HexCoord.FromOffset(6, 2))]));

        Assert.Equal(beside.Id, picked?.Target.Unit.Id);
        Assert.Equal(TargetReason.Role, picked?.Reason);
    }

    [Theory]
    [InlineData(TargetingPriority.Furthest)]
    [InlineData(TargetingPriority.LowestHp)]
    [InlineData(TargetingPriority.HighestMana)]
    public void TheRoleStillRanksTheEnemiesInReach(TargetingPriority priority)
    {
        Unit actor = NewUnit(1, Faction.Player).Targeting(priority).WithRange(3).Build();
        // Each enemy is better by every role than the one before it; only the last is out of reach.
        Unit near = NewUnit(2, Faction.Enemy).WithHp(200, 200).WithMaxMana(100).Build();
        Unit edgeOfReach = NewUnit(3, Faction.Enemy).WithHp(200, 60).WithMaxMana(100).Build();
        Unit outOfReach = NewUnit(4, Faction.Enemy).WithHp(200, 20).WithMaxMana(100).Build();
        edgeOfReach.AddMana(40);
        outOfReach.AddMana(80);

        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new(actor, HexCoord.FromOffset(1, 2)),
            [new(near, HexCoord.FromOffset(2, 2)), new(edgeOfReach, HexCoord.FromOffset(4, 2)), new(outOfReach, HexCoord.FromOffset(6, 2))]));

        Assert.Equal(edgeOfReach.Id, picked?.Target.Unit.Id);
    }

    [Theory]
    [InlineData(TargetingPriority.Furthest)]
    [InlineData(TargetingPriority.LowestHp)]
    [InlineData(TargetingPriority.HighestMana)]
    public void WithNothingInReachTheRolePicksFromTheWholeField(TargetingPriority priority)
    {
        Unit actor = NewUnit(1, Faction.Player).Targeting(priority).WithRange(1).Build();
        Unit nearer = NewUnit(2, Faction.Enemy).WithHp(200, 200).WithMaxMana(100).Build();
        Unit rolePick = NewUnit(3, Faction.Enemy).WithHp(200, 20).WithMaxMana(100).Build();
        rolePick.AddMana(60);

        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new(actor, HexCoord.FromOffset(1, 2)),
            [new(nearer, HexCoord.FromOffset(3, 2)), new(rolePick, HexCoord.FromOffset(6, 2))]));

        Assert.Equal(rolePick.Id, picked?.Target.Unit.Id);
        Assert.Equal(TargetReason.Role, picked?.Reason);
    }

    [Fact]
    public void ACommanderHunterWalksPastTheEnemyBesideItToTheCommander()
    {
        Unit hunter = NewUnit(1, Faction.Enemy).Targeting(TargetingPriority.CommanderHunter).WithRange(1).Build();
        Unit defender = NewUnit(2, Faction.Player).Build();
        Unit commander = NewUnit(3, Faction.Player).OfClass(UnitClass.Commander).Build();

        TargetSelection? picked = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new(hunter, HexCoord.FromOffset(4, 2)),
            [new(defender, HexCoord.FromOffset(3, 2)), new(commander, HexCoord.FromOffset(0, 2))]));

        Assert.Equal(commander.Id, picked?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderHunt, picked?.Reason);
    }

    [Fact]
    public void AFurthestPhaseStalkerFightsTheEnemyItDoveAtInsteadOfLeavingForTheNowFurthestOne()
    {
        BattleAggregate battle = BuildDiveBattle(out Unit stalker, out Unit backliner);
        battle.BeginClashPulse(BattleTempo.Ticks(60));
        var tickService = new CombatTickService(
            new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());

        while (!stalker.HasPerformedOpeningBlink)
        {
            tickService.StepTick(battle);
        }

        HexCoord landed = battle.Grid.GetUnitPosition(stalker.Id)!.Value;
        Assert.Equal(1, landed.DistanceTo(BacklinerHex));
        while (backliner.IsAlive)
        {
            tickService.StepTick(battle);
            Assert.Equal(BattlePhase.ClashPulse, battle.Phase);
            Assert.Equal(landed, battle.Grid.GetUnitPosition(stalker.Id));
        }
    }

    private const int BacklinerCol = 6;
    private const int BacklinerRow = 0;
    private static readonly HexCoord BacklinerHex = HexCoord.FromOffset(BacklinerCol, BacklinerRow);

    /// <summary>
    /// A player Phase Stalker that targets the furthest enemy, facing an immobile backliner in the far corner and an
    /// immobile frontliner. Once the stalker has blinked beside the backliner, the frontliner is the furthest enemy.
    /// </summary>
    private static BattleAggregate BuildDiveBattle(out Unit stalker, out Unit backliner)
    {
        UnitDefinition cmdDef = new UnitDefinitionBuilder().Named(new UnitDefId("cmd"), "Cmd").OfClass(UnitClass.Commander).WithMaxHp(200).WithAttack(0).WithMaxMana(0).Build();
        UnitDefinition stalkerDef = new UnitDefinitionBuilder().Named(new UnitDefId("stk"), "Stalker").Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.Furthest).WithMaxHp(400).WithAttack(15).WithRange(1).WithMaxMana(0).Build();
        UnitDefinition backDef = new UnitDefinitionBuilder().Named(new UnitDefId("back"), "Backliner").Moving(MovementArchetype.Anchor).WithMaxHp(90).WithAttack(4).WithRange(1).WithMaxMana(0).Build();
        UnitDefinition frontDef = new UnitDefinitionBuilder().Named(new UnitDefId("front"), "Frontliner").Moving(MovementArchetype.Anchor).WithMaxHp(200).WithAttack(0).WithRange(1).WithMaxMana(0).Build();

        var rng = new DeterministicRng(42UL);
        var units = new Dictionary<UnitDefId, UnitDefinition> { [cmdDef.Id] = cmdDef, [stalkerDef.Id] = stalkerDef, [backDef.Id] = backDef, [frontDef.Id] = frontDef };
        var battle = new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                new EncounterDefinition(
                    new EncounterDefId("e_dive"),
                    "Dive",
                    [
                        new EnemySpawnSpec(backDef.Id, BacklinerCol, BacklinerRow, StartingTier: PromotionTiers.Base),
                        new EnemySpawnSpec(frontDef.Id, 4, 5, StartingTier: PromotionTiers.Base)
                    ],
                    BattlefieldLayout.Standard7x6,
                    EncounterTier.Skirmish),
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmdDef, 200, 200, []),
                [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));

        stalker = battle.TryDeployUnitFromCard(stalkerDef.Id, Faction.Player, HexCoord.FromOffset(2, 4), new CardInstanceId(1), DeployedCardLoadouts.Plain)!;
        backliner = battle.GetAliveUnits(Faction.Enemy).Single(u => u.Definition.Id == backDef.Id);
        return battle;
    }
}
