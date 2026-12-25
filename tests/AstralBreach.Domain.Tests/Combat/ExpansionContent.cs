using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>The units, stats and augments the expansion-mechanics tests build their battles from.</summary>
internal static class ExpansionContent
{
    public static readonly UnitDefId CommanderDefId = new("unit_test_commander");
    public static readonly UnitDefId ForgeColossusDefId = new("forge_colossus_construct");
    public static readonly UnitDefId AllyBulwarkDefId = new("unit_ally_bulwark");
    public static readonly UnitDefId AllyKineticADefId = new("unit_kinetic_a");
    public static readonly UnitDefId AllyKineticBDefId = new("unit_kinetic_b");
    public static readonly UnitDefId EnemyDummyDefId = new("unit_enemy_dummy");
    public static readonly AugmentDefId Tier2BulwarkId = new("tier2_bulwark_bastion");
    public static readonly AugmentDefId Tier3ApexSurgeId = new("tier3_apex_surge");
    public static readonly AugmentDefId ArmamentGildedPlateId = new("aug_arm_test_plate");

    public static readonly UnitStats DefaultStats = new(
        MaxHp: 100,
        Offense: new UnitOffense(Attack: 15, Flux: 10, Haste: 1.0, CritChance: 0.0, CritMultiplier: 1.5),
        Armor: 0,
        Mana: new UnitMana(Max: 100, Regen: 5.0),
        Leech: 0.0,
        Range: 1,
        MoveTicks: 10);

    public static Dictionary<UnitDefId, UnitDefinition> CreateUnitCatalog() => new()
    {
        [CommanderDefId] = Champion(
            CommanderDefId,
            "Test Commander",
            MovementArchetype.Skirmisher,
            DefaultStats with { Offense = DefaultStats.Offense with { Attack = 12, Flux = 16 }, Range = 3 },
            UnitClass.Commander),
        [ForgeColossusDefId] = Champion(
            ForgeColossusDefId,
            "Forge Colossus",
            MovementArchetype.Bulwark,
            DefaultStats with { MaxHp = 140, Offense = DefaultStats.Offense with { Attack = 14 }, Armor = 4 },
            traits: [UnitTrait.Forge]),
        [AllyBulwarkDefId] = Champion(
            AllyBulwarkDefId,
            "Ally Bulwark",
            MovementArchetype.Bulwark,
            DefaultStats with { MaxHp = 120, Offense = DefaultStats.Offense with { Attack = 12 }, Armor = 2 }),
        [AllyKineticADefId] = Champion(
            AllyKineticADefId,
            "Kinetic Rammer",
            MovementArchetype.Vanguard,
            DefaultStats with { MaxHp = 110, Offense = DefaultStats.Offense with { Attack = 14, Flux = 8 } },
            traits: [UnitTrait.Kinetic]),
        [AllyKineticBDefId] = Champion(
            AllyKineticBDefId,
            "Kinetic Lancer",
            MovementArchetype.Skirmisher,
            DefaultStats with { MaxHp = 90, Offense = DefaultStats.Offense with { Attack = 12, Flux = 8 }, Range = 3 },
            traits: [UnitTrait.Kinetic]),
        [EnemyDummyDefId] = Champion(
            EnemyDummyDefId,
            "Enemy Dummy",
            MovementArchetype.Vanguard,
            DefaultStats with { MaxHp = 200, Offense = DefaultStats.Offense with { Attack = 10, Flux = 0 } })
    };

    public static Dictionary<AugmentDefId, TriggerDefinition> CreateAugmentCatalog() => new()
    {
        [Tier2BulwarkId] = new TriggerDefinition(
            Tier2BulwarkId,
            "Veteran Bastion",
            "On PulseStarted, grant 15 Shield to self.",
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Any,
                Effects: [TestSteps.ShieldSelf(15)],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment(Unlock: new ArchetypeUnlock(MovementArchetype.Bulwark))),
        [Tier3ApexSurgeId] = new TriggerDefinition(
            Tier3ApexSurgeId,
            "Apex Surge",
            "On PulseStarted, grant 25 Mana to self.",
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(),
                TriggerPriority.Innate,
                TriggerScope.Any,
                Effects: [TestSteps.ShieldSelf(10)],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment(Unlock: new ApexUnlock())),
        [ArmamentGildedPlateId] = new TriggerDefinition(
            ArmamentGildedPlateId,
            "Gilded Plate",
            "Heavy forged armor plate.",
            null,
            new TriggerAttachment(
                Slot: ArmamentSlot.Plating,
                StatBonuses: new StatModifier { MaxHp = 35, Attack = 6, Armor = 4 },
                Thorns: 5,
                Shield: 20))
    };

    /// <summary>A unit of the given movement archetype, for the Veteran bonus each archetype earns.</summary>
    public static UnitDefinition ArchetypeDef(MovementArchetype archetype, UnitStats? stats = null) =>
        Champion(new UnitDefId($"unit_arch_{archetype}"), archetype.ToString(), archetype, stats ?? DefaultStats);

    private static UnitDefinition Champion(
        UnitDefId id,
        string name,
        MovementArchetype archetype,
        UnitStats stats,
        UnitClass unitClass = UnitClass.Champion,
        IReadOnlyList<UnitTrait>? traits = null) =>
        new(
            id,
            name,
            new UnitProfile(unitClass, archetype, TargetingPriority.Nearest, Traits: [.. traits ?? []], Footprint: UnitFootprint.Single),
            stats,
            Reforming: false,
            new UnitKit(InnateTriggers: []));
}
