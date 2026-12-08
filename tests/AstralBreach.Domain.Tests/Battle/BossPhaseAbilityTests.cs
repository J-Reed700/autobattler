using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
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
/// Verifies entering a boss phase: a <see cref="BossPhaseDefinition.PhaseAbility"/> swaps the boss's cast ability live,
/// and transition effects that follow a relocation come from the hex the boss moved to.
/// </summary>
public sealed class BossPhaseAbilityTests
{
    private static readonly UnitDefId CmdId = new("cmd_phase_ability_test");
    private static readonly UnitDefId BossId = new("boss_phase_ability_test");
    private static readonly AbilityDefId BaseAbilityId = new("ab_boss_base_test");
    private static readonly AbilityDefId EscalatedAbilityId = new("ab_boss_phase2_test");
    private static readonly UnitDefId TrooperId = new("trooper_phase_ability_test");

    [Fact]
    public void EnteringPhaseWithPhaseAbilityReplacesActiveAbilityAndExecutesItAtFullMana()
    {
        AbilityDefinition baseAbility = MakeSelfShieldAbility(BaseAbilityId, 10);
        AbilityDefinition phaseAbility = MakeSelfShieldAbility(EscalatedAbilityId, 35);
        BossPhaseDefinition phase2 = new(
            "Escalation",
            0.70,
            MovementArchetype.Anchor,
            TargetingPriority.Nearest,
            new BossPhaseTransition(false, false, BossSquadOrder.None),
            [],
            PhaseAbility: phaseAbility);

        BattleAggregate battle = BuildBattle(Arena.Standard, baseAbility, [phase2], out SynchronousDomainEventBus bus);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);
        var casts = new CastCollector();
        bus.RegisterListener(casts);

        Assert.Equal(BaseAbilityId, boss.ActiveAbility?.Id);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 40, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(1, boss.ActivePhaseIndex);
        Assert.Equal(EscalatedAbilityId, boss.ActiveAbility?.Id);

        battle.GrantMana(boss.Id, boss.Id, boss.Stats.Mana.Max);
        var tick = new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());
        tick.StepTick(battle);
        bus.Flush();

        AbilityCastEvent cast = Assert.Single(casts.Events);
        Assert.Equal(EscalatedAbilityId, cast.AbilityId);
        Assert.Equal(35, boss.Shield);
    }

    [Fact]
    public void EnteringPhaseWithoutPhaseAbilityRetainsBaseActiveAbility()
    {
        AbilityDefinition baseAbility = MakeSelfShieldAbility(BaseAbilityId, 10);
        BossPhaseDefinition phase2 = new(
            "Stance Only",
            0.70,
            MovementArchetype.Anchor,
            TargetingPriority.Nearest,
            new BossPhaseTransition(false, false, BossSquadOrder.None),
            [],
            PhaseAbility: null);

        BattleAggregate battle = BuildBattle(Arena.Standard, baseAbility, [phase2], out _);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 40, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(BaseAbilityId, boss.ActiveAbility?.Id);
    }

    [Fact]
    public void PhaseTransitionSourceHexTracksBossAnchorAfterRelocateAction()
    {
        BattleAggregate battle = BuildBattle(Arena.Colossal, MakeSelfShieldAbility(BaseAbilityId, 10), [RelocatePhase()], out SynchronousDomainEventBus bus);
        Unit nearNew = battle.TrySummonUnitNear(TrooperId, Faction.Player, HexCoord.FromOffset(4, 1))!;
        battle.TrySummonUnitNear(TrooperId, Faction.Player, HexCoord.FromOffset(3, 1));
        Unit nearOld = battle.TrySummonUnitNear(TrooperId, Faction.Player, HexCoord.FromOffset(4, 6))!;

        Unit boss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);
        HexCoord preRelocate = battle.Grid.GetUnitPosition(boss.Id)!.Value;

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, boss.CurrentHp - (boss.Stats.MaxHp / 2), DamageType.True, DamageOrigin.Ability);
        bus.Flush();

        Assert.Equal(1, boss.ActivePhaseIndex);
        HexCoord postRelocate = battle.Grid.GetUnitPosition(boss.Id)!.Value;
        Assert.NotEqual(preRelocate, postRelocate);
        Assert.Equal(1, nearNew.Statuses.GetStacks(StatusType.RiftBleed));
        Assert.Equal(0, nearOld.Statuses.GetStacks(StatusType.RiftBleed));
    }

    private static BossPhaseDefinition RelocatePhase() => new(
        "Submerge",
        0.70,
        MovementArchetype.Anchor,
        TargetingPriority.Nearest,
        new BossPhaseTransition(false, false, BossSquadOrder.None),
        [
            new TargetedStep(new SelfSelector(), [new RelocateAction(RelocateStrategy.DensestEnemyRow)], []),
            new TargetedStep(
                new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.SourceHex], null), 2),
                [new ApplyStatusAction(StatusType.RiftBleed, 1)],
                [])
        ],
        PhaseAbility: null);

    private static AbilityDefinition MakeSelfShieldAbility(AbilityDefId id, int shield) => new(
        id,
        id.Value,
        $"Grants {shield} Shield.",
        [new TargetedStep(new SelfSelector(), [new GrantShieldAction(new FlatAmount(shield))], [])]);

    private static BattleAggregate BuildBattle(
        Arena arena,
        AbilityDefinition baseAbility,
        IReadOnlyList<BossPhaseDefinition> phases,
        out SynchronousDomainEventBus bus)
    {
        var rng = new DeterministicRng(29UL);
        bus = new SynchronousDomainEventBus();
        var units = new Dictionary<UnitDefId, UnitDefinition>
        {
            [CmdId] = KitlessUnit(CmdId, "Commander", UnitClass.Commander),
            [TrooperId] = KitlessUnit(TrooperId, "Trooper", UnitClass.Champion),
            [BossId] = new(
                BossId,
                "Escalating Boss",
                new UnitProfile(UnitClass.Boss, MovementArchetype.Anchor, TargetingPriority.Nearest, [], Footprint: arena.BossFootprint),
                new UnitStats(100, new UnitOffense(10, 10, 1.0, 0.0, 1.5), 0, new UnitMana(100, 0.0), 0.0, 4, 0),
                Reforming: false,
                new UnitKit([], ActiveAbility: baseAbility, BossPhases: phases))
        };
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_boss_phase_ability_test"),
            "Boss Phase Ability Test",
            [new EnemySpawnSpec(BossId, arena.BossCol, arena.BossRow, SpawnPulse: 1, StartingTier: PromotionTiers.Base)],
            arena.Layout,
            EncounterTier.Boss);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(arena.Layout), new DeckAggregate([], rng), bus, rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(units[CmdId], 100, null, []),
                Relics: [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    /// <summary>A single-hex unit with no abilities, to stand on the board beside the boss.</summary>
    private static UnitDefinition KitlessUnit(UnitDefId id, string name, UnitClass unitClass) => new(
        id,
        name,
        new UnitProfile(unitClass, MovementArchetype.Anchor, TargetingPriority.Nearest, [], Footprint: UnitFootprint.Single),
        new UnitStats(100, new UnitOffense(10, 10, 1.0, 0.0, 1.5), 0, new UnitMana(0, 0.0), 0.0, 1, 0),
        Reforming: false,
        new UnitKit([]));

    /// <summary>The board a test's battle is fought on, and the boss's footprint and spawn hex on it.</summary>
    private sealed record Arena(BattlefieldLayout Layout, UnitFootprint BossFootprint, int BossCol, int BossRow)
    {
        public static Arena Standard { get; } = new(BattlefieldLayout.Standard7x6, UnitFootprint.Single, 5, 2);

        public static Arena Colossal { get; } = new(BattlefieldLayout.Colossal9x7, UnitFootprint.ColossalDiamond, 6, 6);
    }

    private sealed class CastCollector : IDomainEventListener
    {
        public TriggerPriority Priority => TriggerPriority.Global;
        public bool IsActive => true;
        public List<AbilityCastEvent> Events { get; } = [];

        public void OnEvent(IDomainEvent domainEvent)
        {
            if (domainEvent is AbilityCastEvent cast)
            {
                Events.Add(cast);
            }
        }
    }
}
