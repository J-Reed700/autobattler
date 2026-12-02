using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Systems;

/// <summary>
/// The units, stats and cards the Systems tests build their battles from. A test names only what it changes:
/// <c>DefaultStats with { MaxHp = 110 }</c>.
/// </summary>
internal static class SystemsContent
{
    public static readonly UnitDefId CommanderUnitId = new("commander_vaelis");
    public static readonly UnitDefId AegisBulwarkId = new("aegis_bulwark");
    public static readonly UnitDefId AetherExtractorId = new("aether_extractor");
    public static readonly UnitDefId BoneDroneId = new("bone_drone");
    public static readonly UnitDefId EnemyDummyId = new("enemy_dummy");
    public static readonly UnitDefId EnemyBossId = new("enemy_boss");

    public static readonly UnitStats DefaultStats =
        new(
            MaxHp: 100,
            Attack: 10,
            Flux: 0,
            Haste: 1.0,
            Armor: 0,
            MaxMana: 100,
            ManaRegen: 0.0,
            CritChance: 0.0,
            CritMultiplier: 1.5,
            Leech: 0.0,
            Range: 1,
            MoveTicks: 0);

    /// <summary>A unit that neither moves, attacks, regenerates nor casts.</summary>
    public static readonly UnitStats InertStats =
        DefaultStats with { Attack = 0, Haste = 0.0, MaxMana = 0, Range = 0, MoveTicks = 0 };

    public static UnitDefinition UnitDef(
        UnitDefId id,
        UnitClass unitClass = UnitClass.Champion,
        UnitStats? stats = null,
        IReadOnlyList<UnitTrait>? traits = null,
        int commandPhaseEnergyBonus = 0,
        bool reforming = false) =>
        new(
            id,
            id.Value,
            unitClass,
            MovementArchetype.Anchor,
            TargetingPriority.Nearest,
            stats ?? DefaultStats,
            Reforming: reforming,
            Traits: traits,
            CommandPhaseEnergyBonus: commandPhaseEnergyBonus, InnateTriggers: []);

    public static Dictionary<UnitDefId, UnitDefinition> BaseUnitCatalog() => new()
    {
        [CommanderUnitId] = UnitDef(
            CommanderUnitId,
            UnitClass.Commander,
            traits: [UnitTrait.Aegis, UnitTrait.Flux]),
        [AegisBulwarkId] = UnitDef(
            AegisBulwarkId,
            UnitClass.Champion,
            DefaultStats with { MaxHp = 110, Armor = 5, MaxMana = 80 },
            traits: [UnitTrait.Aegis]),
        [AetherExtractorId] = UnitDef(
            AetherExtractorId,
            UnitClass.Banner,
            InertStats with { MaxHp = 80, Flux = 12, Armor = 3 },
            traits: [UnitTrait.Flux, UnitTrait.Aegis],
            commandPhaseEnergyBonus: 1),
        [BoneDroneId] = UnitDef(
            BoneDroneId,
            UnitClass.Swarm,
            DefaultStats with { MaxHp = 30, Attack = 8, MaxMana = 0 },
            traits: [UnitTrait.Swarm],
            reforming: true),
        [EnemyDummyId] = UnitDef(EnemyDummyId, UnitClass.Champion, InertStats),
        [EnemyBossId] = UnitDef(EnemyBossId, UnitClass.Boss, InertStats)
    };

    /// <summary>A one-Energy Unit card that deploys <paramref name="deploys"/>.</summary>
    public static CardDefinition DeployCard(string id, UnitDefId deploys) =>
        new(
            new CardDefId(id),
            id,
            "Desc",
            CardType.Unit,
            1,
            CardTargetRule.DeployOrPromoteHex,
            DeployUnitDefId: deploys, FactionTag: FactionTags.Neutral);

    public static EncounterDefinition EnemiesAt(string id, params (int Col, int Row)[] hexes) =>
        new(
            new EncounterDefId(id),
            id,
            IsBossEncounter: false,
            hexes.Select(hex => new EnemySpawnSpec(EnemyDummyId, hex.Col, hex.Row)).ToList());
}
