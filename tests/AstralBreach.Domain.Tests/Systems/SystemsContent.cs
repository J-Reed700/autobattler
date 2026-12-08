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
            Offense: new UnitOffense(Attack: 10, Flux: 0, Haste: 1.0, CritChance: 0.0, CritMultiplier: 1.5),
            Armor: 0,
            Mana: new UnitMana(Max: 100, Regen: 0.0),
            Leech: 0.0,
            Range: 1,
            MoveTicks: 0);

    /// <summary>A unit that neither moves, attacks, regenerates nor casts.</summary>
    public static readonly UnitStats InertStats =
        DefaultStats with { Offense = DefaultStats.Offense with { Attack = 0, Haste = 0.0 }, Mana = DefaultStats.Mana with { Max = 0 }, Range = 0, MoveTicks = 0 };

    public static UnitDefinition UnitDef(
        UnitDefId id,
        UnitClass unitClass = UnitClass.Champion,
        UnitStats? stats = null,
        IReadOnlyList<UnitTrait>? traits = null,
        int commandPhaseEnergyBonus = 0,
        bool reforming = false,
        Faction? swarmSummonFor = null) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, MovementArchetype.Anchor, TargetingPriority.Nearest, Traits: [.. traits ?? []], SwarmSummonFor: swarmSummonFor, Footprint: UnitFootprint.Single),
            stats ?? DefaultStats,
            Reforming: reforming,
            Kit: new UnitKit(InnateTriggers: [], CommandPhaseEnergyBonus: commandPhaseEnergyBonus));

    public static Dictionary<UnitDefId, UnitDefinition> BaseUnitCatalog() => new()
    {
        [CommanderUnitId] = UnitDef(
            CommanderUnitId,
            UnitClass.Commander,
            traits: [UnitTrait.Aegis, UnitTrait.Flux]),
        [AegisBulwarkId] = UnitDef(
            AegisBulwarkId,
            UnitClass.Champion,
            DefaultStats with { MaxHp = 110, Armor = 5, Mana = DefaultStats.Mana with { Max = 80 } },
            traits: [UnitTrait.Aegis]),
        [AetherExtractorId] = UnitDef(
            AetherExtractorId,
            UnitClass.Banner,
            InertStats with { MaxHp = 80, Offense = InertStats.Offense with { Flux = 12 }, Armor = 3 },
            traits: [UnitTrait.Flux, UnitTrait.Aegis],
            commandPhaseEnergyBonus: 1),
        [BoneDroneId] = UnitDef(
            BoneDroneId,
            UnitClass.Swarm,
            DefaultStats with { MaxHp = 30, Offense = DefaultStats.Offense with { Attack = 8 }, Mana = DefaultStats.Mana with { Max = 0 } },
            traits: [UnitTrait.Swarm],
            reforming: true,
            swarmSummonFor: Faction.Player),
        [EnemyDummyId] = UnitDef(EnemyDummyId, UnitClass.Champion, InertStats),
        [EnemyBossId] = UnitDef(EnemyBossId, UnitClass.Boss, InertStats)
    };

    /// <summary>A one-Energy Unit card that deploys <paramref name="deploys"/>.</summary>
    public static CardDefinition DeployCard(string id, UnitDefId deploys) =>
        new(
            new CardDefId(id),
            id,
            "Desc",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: deploys));

    public static EncounterDefinition EnemiesAt(string id, params (int Col, int Row)[] hexes) =>
        new(
            new EncounterDefId(id),
            id,
            hexes.Select(hex => new EnemySpawnSpec(EnemyDummyId, hex.Col, hex.Row, StartingTier: PromotionTiers.Base)).ToList(),
            BattlefieldLayout.Standard7x6);
}
