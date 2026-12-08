using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>The units and augments the enchantment and Ossuary tests build their battles from.</summary>
internal static class EnchantmentContent
{
    public static readonly UnitDefId CommanderDefId = new("unit_commander");
    public static readonly UnitDefId TrooperDefId = new("unit_trooper");
    public static readonly UnitDefId SwarmDefId = new("unit_bone_thrall");
    public static readonly UnitDefId EnemyGruntDefId = new("unit_enemy_grunt");
    public static readonly UnitDefId EnemyTankDefId = new("unit_enemy_tank");
    public static readonly AugmentDefId VolatileReactorId = new("aug_volatile_reactor");
    public static readonly AugmentDefId PulseBarrierId = new("aug_pulse_barrier");

    public static UnitStats BaseStats(int maxHp = 100, int attack = 20, int flux = 20, int armor = 0, double haste = 1.0, double leech = 0.0) =>
        new(maxHp, new UnitOffense(attack, flux, haste, CritChance: 0.0, CritMultiplier: 1.5), armor, new UnitMana(Max: 100, Regen: 5.0), leech, Range: 1, MoveTicks: 10);

    public static Dictionary<UnitDefId, UnitDefinition> CreateUnitCatalog() => new()
    {
        [CommanderDefId] = CreateUnitDef(CommanderDefId, UnitClass.Commander, BaseStats(120, 15, 15)),
        [TrooperDefId] = CreateUnitDef(TrooperDefId, UnitClass.Champion, BaseStats(100, 20, 20)),
        [SwarmDefId] = CreateUnitDef(SwarmDefId, UnitClass.Swarm, BaseStats(40, 10, 0), reforming: true),
        [EnemyGruntDefId] = CreateUnitDef(EnemyGruntDefId, UnitClass.Champion, BaseStats(80, 10, 0)),
        [EnemyTankDefId] = CreateUnitDef(EnemyTankDefId, UnitClass.Champion, BaseStats(160, 10, 0))
    };

    public static Dictionary<AugmentDefId, TriggerDefinition> CreateAugmentCatalog() => new()
    {
        [VolatileReactorId] = new TriggerDefinition(
            VolatileReactorId,
            "Volatile Reactor",
            "On death, deal 20 Flux damage to adjacent enemies.",
            new TriggerReaction(
                DomainEventKinds.For<UnitDiedEvent>(),
                TriggerPriority.Augment,
                TriggerScope.Owner,
                Effects: [TestSteps.DamageEnemiesAroundSource(20, radius: 1)],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment()),
        [PulseBarrierId] = new TriggerDefinition(
            PulseBarrierId,
            "Pulse Barrier",
            "On PulseStarted, grant 12 shield to self.",
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(),
                TriggerPriority.Augment,
                TriggerScope.Any,
                Effects: [TestSteps.ShieldSelf(12)],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment())
    };

    private static UnitDefinition CreateUnitDef(UnitDefId id, UnitClass unitClass, UnitStats stats, bool reforming = false) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: [], Footprint: UnitFootprint.Single),
            stats,
            reforming,
            new UnitKit(InnateTriggers: []));
}
