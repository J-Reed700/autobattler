using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Mutant-killing coverage for multi-phase boss transitions, live stance swaps, hybrid early wave surges,
/// aggro wipes, squad focus orders, Bulwark Taunt precedence, and transition effects.
/// </summary>
public sealed class BossPhaseTests
{
    private static readonly UnitDefId CmdId = new("cmd_test");
    private static readonly UnitDefId BossId = new("boss_test");
    private static readonly UnitDefId AllyAId = new("ally_a");
    private static readonly UnitDefId AllyBId = new("ally_b");
    private static readonly UnitDefId EscortId = new("escort_a");
    private static readonly UnitDefId Wave2Id = new("wave2_unit");
    private static readonly UnitDefId Wave3Id = new("wave3_unit");

    [Fact]
    public void ThresholdCrossingAdvancesPhaseOnceAndDoesNotRetriggerAfterHealing()
    {
        List<BossPhaseDefinition> phases = [Phase("Lockdown", 0.60, MovementArchetype.Anchor, TargetingPriority.HighestMana)];
        BattleAggregate battle = BuildBattle(phases, waveSpawns: [BossSpawn()], out SynchronousDomainEventBus bus);
        Unit boss = FindBoss(battle);
        Unit cmd = battle.PlayerCommander;

        var collector = new PhaseShiftCollector();
        bus.RegisterListener(collector);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        battle.DealDamage(cmd.Id, boss.Id, 40, DamageType.True, DamageOrigin.Ability);
        bus.Flush();

        BossPhaseShiftedEvent ev = Assert.Single(collector.Events);
        Assert.Equal(2, ev.PhaseNumber);
        Assert.Equal("Lockdown", ev.PhaseName);
        Assert.Equal(1, boss.ActivePhaseIndex);

        battle.HealUnit(boss.Id, boss.Id, 30);
        battle.DealDamage(cmd.Id, boss.Id, 35, DamageType.True, DamageOrigin.Ability);
        bus.Flush();
        Assert.Single(collector.Events);
    }

    [Fact]
    public void StanceSwapUpdatesMovementArchetypeTargetingAndImmobilityAndSupportsPhaseStalkerBlink()
    {
        List<BossPhaseDefinition> phases = [Phase("Shadow Hunt", 0.60, MovementArchetype.PhaseStalker, TargetingPriority.CommanderHunter)];
        BattleAggregate battle = BuildBattle(phases, waveSpawns: [BossSpawn(5, 2)], out _);
        Unit boss = FindBoss(battle);
        Unit tank = DeployAlly(battle, AllyAId, new HexCoord(2, 2));

        Assert.Equal(MovementArchetype.Bulwark, boss.MovementArchetype);
        Assert.Equal(TargetingPriority.Nearest, boss.TargetingPriority);
        Assert.False(boss.IsImmobile);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(tank.Id, boss.Id, 45, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(MovementArchetype.PhaseStalker, boss.MovementArchetype);
        Assert.Equal(TargetingPriority.CommanderHunter, boss.TargetingPriority);

        var tick = new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());
        for (int i = 0; i < 12 && !boss.HasPerformedOpeningBlink; i++)
        {
            tick.StepTick(battle);
        }

        Assert.True(boss.HasPerformedOpeningBlink);
        Assert.True(boss.IsRecoveringFromBlink);
        HexCoord bossPos = battle.Grid.GetUnitPosition(boss.Id)!.Value;
        HexCoord tankPos = battle.Grid.GetUnitPosition(tank.Id)!.Value;
        Assert.Equal(1, bossPos.DistanceTo(tankPos));
    }

    [Fact]
    public void AnchorStanceMakesBossImmobile()
    {
        List<BossPhaseDefinition> phases = [Phase("Lock", 0.60, MovementArchetype.Anchor, TargetingPriority.HighestMana)];
        BattleAggregate battle = BuildBattle(phases, waveSpawns: [BossSpawn(5, 2)], out _);
        Unit boss = FindBoss(battle);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 45, DamageType.True, DamageOrigin.Ability);

        Assert.True(boss.IsImmobile);
    }

    [Fact]
    public void HybridWaveSurgeSpawnsNextWaveImmediatelyWithoutDoubleSpawningOnItsScheduledPulse()
    {
        List<BossPhaseDefinition> phases =
        [
            Phase("Surge", 0.65, MovementArchetype.Vanguard, TargetingPriority.LowestHp, new(true, false, BossSquadOrder.None))
        ];
        EnemySpawnSpec[] spawns =
        [
            BossSpawn(5, 2),
            new(Wave2Id, 4, 1, StartingTier: PromotionTiers.Base, SpawnPulse: 2),
            new(Wave3Id, 4, 3, StartingTier: PromotionTiers.Base, SpawnPulse: 3)
        ];
        BattleAggregate battle = BuildBattle(phases, spawns, out _);
        Unit boss = FindBoss(battle);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(1, battle.CurrentWave);
        Assert.Equal(2, battle.PendingWaveSpawns.Count);

        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 40, DamageType.True, DamageOrigin.Ability);
        Assert.Equal(2, battle.CurrentWave);
        Assert.Single(battle.PendingWaveSpawns);
        Assert.Single(battle.GetAliveUnits(Faction.Enemy), u => u.Definition.Id == Wave2Id);

        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Single(battle.GetAliveUnits(Faction.Enemy), u => u.Definition.Id == Wave2Id);
        Assert.Single(battle.PendingWaveSpawns);
    }

    [Fact]
    public void StallingPastWavePulseSpawnsNormallyOnClockAndPhaseShiftSkipsEmptyPendingWaves()
    {
        List<BossPhaseDefinition> phases =
        [
            Phase("Late Break", 0.65, MovementArchetype.Vanguard, TargetingPriority.Nearest, new(true, false, BossSquadOrder.None))
        ];
        BattleAggregate battle = BuildBattle(phases, [BossSpawn(5, 2), new(Wave2Id, 4, 1, StartingTier: PromotionTiers.Base, SpawnPulse: 2)], out SynchronousDomainEventBus bus);
        Unit boss = FindBoss(battle);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Empty(battle.PendingWaveSpawns);
        Assert.Single(battle.GetAliveUnits(Faction.Enemy), u => u.Definition.Id == Wave2Id);

        var collector = new PhaseShiftCollector();
        bus.RegisterListener(collector);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 45, DamageType.True, DamageOrigin.Ability);
        bus.Flush();

        Assert.Equal(0, Assert.Single(collector.Events).SurgedWaveCount);
    }

    [Fact]
    public void SingleMassiveNonLethalHitAdvancesMultipleDescendingPhasesWithoutLethalTrigger()
    {
        List<BossPhaseDefinition> phases =
        [
            Phase("Mid", 0.65, MovementArchetype.Vanguard, TargetingPriority.LowestHp, new(true, false, BossSquadOrder.None)),
            Phase("Critical", 0.30, MovementArchetype.Vanguard, TargetingPriority.CommanderHunter, new(true, false, BossSquadOrder.None))
        ];
        EnemySpawnSpec[] spawns = [BossSpawn(5, 2), new(Wave2Id, 4, 1, StartingTier: PromotionTiers.Base, SpawnPulse: 2), new(Wave3Id, 4, 3, StartingTier: PromotionTiers.Base, SpawnPulse: 3)];
        BattleAggregate battle = BuildBattle(phases, spawns, out SynchronousDomainEventBus bus);
        Unit boss = FindBoss(battle);

        var collector = new PhaseShiftCollector();
        bus.RegisterListener(collector);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 75, DamageType.True, DamageOrigin.Ability);
        bus.Flush();

        Assert.Equal([2, 3], collector.Events.Select(e => e.PhaseNumber));
        Assert.Equal(2, boss.ActivePhaseIndex);
        Assert.Empty(battle.PendingWaveSpawns);

        BattleAggregate lethalBattle = BuildBattle(phases, [BossSpawn(5, 2)], out SynchronousDomainEventBus lethalBus);
        Unit lethalBoss = FindBoss(lethalBattle);
        var lethalCollector = new PhaseShiftCollector();
        lethalBus.RegisterListener(lethalCollector);
        lethalBattle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        lethalBattle.DealDamage(lethalBattle.PlayerCommanderId, lethalBoss.Id, 150, DamageType.True, DamageOrigin.Ability);
        lethalBus.Flush();
        Assert.Empty(lethalCollector.Events);
    }

    [Fact]
    public void ClearThreatWipesOnlyBossThreatAfterResolvingFocusAggressorAndSeedsAllAllies()
    {
        List<BossPhaseDefinition> phases =
        [
            Phase("Retaliate", 0.60, MovementArchetype.Vanguard, TargetingPriority.Nearest, new(true, true, BossSquadOrder.FocusAggressor))
        ];
        BattleAggregate battle = BuildBattle(phases, [BossSpawn(5, 2), new(EscortId, 5, 3, StartingTier: PromotionTiers.Base, SpawnPulse: 1), new(Wave2Id, 4, 1, StartingTier: PromotionTiers.Base, SpawnPulse: 2)], out _);
        Unit boss = FindBoss(battle);
        Unit escort = battle.GetAliveUnits(Faction.Enemy).First(u => u.Definition.Id == EscortId);
        Unit dps = DeployAlly(battle, AllyAId, new HexCoord(1, 2));
        Unit tank = DeployAlly(battle, AllyBId, new HexCoord(3, 2));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(tank.Id, boss.Id, 20, DamageType.True, DamageOrigin.Ability);
        battle.DealDamage(tank.Id, escort.Id, 25, DamageType.True, DamageOrigin.Ability);
        double escortTankThreatBefore = battle.Threat.ThreatOf(escort.Id, tank.Id);

        battle.DealDamage(dps.Id, boss.Id, 30, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(0.0, battle.Threat.ThreatOf(boss.Id, tank.Id));
        Assert.Equal(ThreatTuning.BossOrderSeedThreat, battle.Threat.ThreatOf(boss.Id, dps.Id), 5);
        Assert.Equal(ThreatTuning.BossOrderSeedThreat, battle.Threat.ThreatOf(escort.Id, dps.Id), 5);
        Assert.Equal(escortTankThreatBefore, battle.Threat.ThreatOf(escort.Id, tank.Id), 5);

        Unit arrivedWave = battle.GetAliveUnits(Faction.Enemy).First(u => u.Definition.Id == Wave2Id);
        Assert.Equal(ThreatTuning.BossOrderSeedThreat, battle.Threat.ThreatOf(arrivedWave.Id, dps.Id), 5);
    }

    [Theory]
    [InlineData(BossSquadOrder.FocusWeakest, 0)]
    [InlineData(BossSquadOrder.FocusCaster, 1)]
    public void FocusOrdersPickCorrectTargetAndPropagateToScheduledLaterWaves(BossSquadOrder order, int expectedPick)
    {
        List<BossPhaseDefinition> phases = [Phase("Order", 0.60, MovementArchetype.Vanguard, TargetingPriority.Nearest, new(false, false, order))];
        BattleAggregate battle = BuildBattle(phases, [BossSpawn(5, 2), new(Wave2Id, 4, 1, StartingTier: PromotionTiers.Base, SpawnPulse: 2)], out SynchronousDomainEventBus bus);
        Unit boss = FindBoss(battle);
        Unit wounded = DeployAlly(battle, AllyAId, new HexCoord(2, 2));
        Unit caster = DeployAlly(battle, AllyBId, new HexCoord(1, 2), mana: 90);
        battle.DealDamage(boss.Id, wounded.Id, 50, DamageType.True, DamageOrigin.Ability);

        var collector = new PhaseShiftCollector();
        bus.RegisterListener(collector);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 45, DamageType.True, DamageOrigin.Ability);
        bus.Flush();

        UnitId expected = expectedPick == 0 ? wounded.Id : caster.Id;
        Assert.Equal(expected, Assert.Single(collector.Events).OrderedTargetId);
        Assert.Equal(ThreatTuning.BossOrderSeedThreat, battle.Threat.ThreatOf(boss.Id, expected), 5);

        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Unit arrived = battle.GetAliveUnits(Faction.Enemy).First(u => u.Definition.Id == Wave2Id);
        Assert.Equal(ThreatTuning.BossOrderSeedThreat, battle.Threat.ThreatOf(arrived.Id, expected), 5);
    }

    [Fact]
    public void BulwarkTauntStillOverridesSeededBossSquadOrderWhileActivePhaseAffectsStateHash()
    {
        List<BossPhaseDefinition> phases =
        [
            Phase("Hunt Weak", 0.60, MovementArchetype.Vanguard, TargetingPriority.LowestHp, new(false, false, BossSquadOrder.FocusWeakest))
        ];
        BattleAggregate battle = BuildBattle(phases, [BossSpawn(4, 2)], out _);
        Unit boss = FindBoss(battle);
        Unit bulwark = DeployAlly(battle, AllyBId, HexCoord.FromOffset(3, 2));
        Unit carry = DeployAlly(battle, AllyAId, HexCoord.FromOffset(0, 1));
        battle.DealDamage(boss.Id, carry.Id, 60, DamageType.True, DamageOrigin.Ability);

        ulong hashBefore = StateHasher.ComputeHash(battle);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(carry.Id, boss.Id, 45, DamageType.True, DamageOrigin.Ability);
        ulong hashAfter = StateHasher.ComputeHash(battle);

        Assert.NotEqual(hashBefore, hashAfter);
        var resolver = new TargetingPolicyResolver();
        List<PositionedUnit> foes = battle.GetAliveUnits(Faction.Player)
            .Select(u => new PositionedUnit(u, battle.Grid.GetUnitPosition(u.Id)!.Value))
            .ToList();
        TargetSelection? selection = resolver.SelectTarget(
            new TargetingContext(new PositionedUnit(boss, battle.Grid.GetUnitPosition(boss.Id)!.Value), foes, [], battle.Threat));

        Assert.Equal(TargetReason.Taunted, selection?.Reason);
        Assert.Equal(bulwark.Id, selection?.Target.Unit.Id);
    }

    [Fact]
    public void TransitionEffectsGrantShieldOnPhaseShift()
    {
        EffectStep shieldSelf = new TargetedStep(
            new SelfSelector(),
            [new GrantShieldAction(new FluxScaledAmount(25, 0.0))],
            []);
        List<BossPhaseDefinition> phases = [Phase("Shielded", 0.60, MovementArchetype.Vanguard, TargetingPriority.Nearest, effects: [shieldSelf])];
        BattleAggregate battle = BuildBattle(phases, [BossSpawn(5, 2)], out _);
        Unit boss = FindBoss(battle);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 45, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(25, boss.Shield);
    }

    private sealed class PhaseShiftCollector : IDomainEventListener
    {
        public TriggerPriority Priority => TriggerPriority.Global;
        public bool IsActive => true;
        public List<BossPhaseShiftedEvent> Events { get; } = [];

        public void OnEvent(IDomainEvent domainEvent)
        {
            if (domainEvent is BossPhaseShiftedEvent shifted)
            {
                Events.Add(shifted);
            }
        }
    }

    private static Unit FindBoss(BattleAggregate battle) => battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);

    private static EnemySpawnSpec BossSpawn(int col = 5, int row = 2) => new(BossId, col, row, StartingTier: PromotionTiers.Base, SpawnPulse: 1);

    private static Unit DeployAlly(BattleAggregate battle, UnitDefId defId, HexCoord hex, double mana = 0)
    {
        Unit unit = battle.TryDeployUnitFromCard(defId, Faction.Player, hex, new CardInstanceId(hex.Q + 100), DeployedCardLoadouts.Plain)!;
        if (mana > 0)
        {
            battle.GrantMana(unit.Id, unit.Id, mana);
        }

        return unit;
    }

    private static BossPhaseDefinition Phase(
        string name,
        double threshold,
        MovementArchetype archetype,
        TargetingPriority priority,
        BossPhaseTransition? transition = null,
        IReadOnlyList<EffectStep>? effects = null) =>
        new(name, threshold, archetype, priority, transition ?? new BossPhaseTransition(false, false, BossSquadOrder.None), effects ?? [], PhaseAbility: null);

    private static BattleAggregate BuildBattle(
        IReadOnlyList<BossPhaseDefinition> phases,
        IReadOnlyList<EnemySpawnSpec> waveSpawns,
        out SynchronousDomainEventBus bus)
    {
        var rng = new DeterministicRng(11UL);
        bus = new SynchronousDomainEventBus();
        var units = new Dictionary<UnitDefId, UnitDefinition>
        {
            [CmdId] = MakeUnit(CmdId, UnitClass.Commander, MovementArchetype.Vanguard, TargetingPriority.Nearest, 100, 0),
            [BossId] = MakeUnit(BossId, UnitClass.Boss, MovementArchetype.Bulwark, TargetingPriority.Nearest, 100, 100, phases),
            [AllyAId] = MakeUnit(AllyAId, UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest, 100, 0),
            [AllyBId] = MakeUnit(AllyBId, UnitClass.Champion, MovementArchetype.Bulwark, TargetingPriority.Nearest, 120, 100),
            [EscortId] = MakeUnit(EscortId, UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest, 90, 0),
            [Wave2Id] = MakeUnit(Wave2Id, UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest, 80, 0),
            [Wave3Id] = MakeUnit(Wave3Id, UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest, 80, 0)
        };
        var encounter = new EncounterDefinition(new EncounterDefId("enc_boss_test"), "Boss Test", waveSpawns, BattlefieldLayout.Standard7x6, EncounterTier.Boss);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), bus, rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(units[CmdId], 100, null, []),
                Relics: [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    private static UnitDefinition MakeUnit(
        UnitDefId id,
        UnitClass unitClass,
        MovementArchetype archetype,
        TargetingPriority priority,
        int hp,
        int maxMana,
        IReadOnlyList<BossPhaseDefinition>? phases = null) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, archetype, priority, [], Footprint: UnitFootprint.Single),
            new UnitStats(hp, new UnitOffense(10, 10, 1.0, 0.0, 1.5), 0, new UnitMana(maxMana, 0.0), 0.0, 1, 5),
            Reforming: false,
            new UnitKit([], BossPhases: phases));
}
