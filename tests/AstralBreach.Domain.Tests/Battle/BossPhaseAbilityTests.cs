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

/// <summary>Verifies that a boss phase declaring a <see cref="BossPhaseDefinition.PhaseAbility"/> swaps the boss's cast ability live.</summary>
public sealed class BossPhaseAbilityTests
{
    private static readonly UnitDefId CmdId = new("cmd_phase_ability_test");
    private static readonly UnitDefId BossId = new("boss_phase_ability_test");
    private static readonly AbilityDefId BaseAbilityId = new("ab_boss_base_test");
    private static readonly AbilityDefId EscalatedAbilityId = new("ab_boss_phase2_test");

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

        BattleAggregate battle = BuildBattle(baseAbility, [phase2], out SynchronousDomainEventBus bus);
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
            []);

        BattleAggregate battle = BuildBattle(baseAbility, [phase2], out _);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.DealDamage(battle.PlayerCommanderId, boss.Id, 40, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(BaseAbilityId, boss.ActiveAbility?.Id);
    }

    private static AbilityDefinition MakeSelfShieldAbility(AbilityDefId id, int shield) => new(
        id,
        id.Value,
        $"Grants {shield} Shield.",
        [new TargetedStep(new SelfSelector(), [new GrantShieldAction(new FlatAmount(shield))], [])]);

    private static BattleAggregate BuildBattle(
        AbilityDefinition baseAbility,
        IReadOnlyList<BossPhaseDefinition> phases,
        out SynchronousDomainEventBus bus)
    {
        var rng = new DeterministicRng(29UL);
        bus = new SynchronousDomainEventBus();
        var units = new Dictionary<UnitDefId, UnitDefinition>
        {
            [CmdId] = new(
                CmdId,
                "Commander",
                new UnitProfile(UnitClass.Commander, MovementArchetype.Anchor, TargetingPriority.Nearest, [], Footprint: UnitFootprint.Single),
                new UnitStats(100, new UnitOffense(10, 10, 1.0, 0.0, 1.5), 0, new UnitMana(0, 0.0), 0.0, 1, 0),
                Reforming: false,
                new UnitKit([])),
            [BossId] = new(
                BossId,
                "Escalating Boss",
                new UnitProfile(UnitClass.Boss, MovementArchetype.Anchor, TargetingPriority.Nearest, [], Footprint: UnitFootprint.Single),
                new UnitStats(100, new UnitOffense(10, 10, 1.0, 0.0, 1.5), 0, new UnitMana(100, 0.0), 0.0, 4, 0),
                Reforming: false,
                new UnitKit([], ActiveAbility: baseAbility, BossPhases: phases))
        };
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_boss_phase_ability_test"),
            "Boss Phase Ability Test",
            [new EnemySpawnSpec(BossId, 5, 2, SpawnPulse: 1)],
            EncounterTier.Boss);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(), new DeckAggregate([], rng), bus, rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(units[CmdId], 100, null, []),
                Relics: [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));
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
