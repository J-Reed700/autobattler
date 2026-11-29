using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Snapshots;

public sealed record TraitSynergySnapshot(
    UnitTrait Trait,
    int UniqueUnitCount,
    int ActiveTier,
    int NextThreshold,
    string ActiveBonusSummary);

public sealed record UnitSnapshot(
    UnitId Id,
    UnitDefId DefId,
    string Name,
    Faction Faction,
    UnitClass UnitClass,
    MovementArchetype MovementArchetype,
    TargetingPriority TargetingPriority,
    HexCoord Position,
    int Tier,
    int CurrentHp,
    int MaxHp,
    int Shield,
    double Mana,
    int MaxMana,
    bool IsFrozen,
    IReadOnlyDictionary<StatusType, int> Statuses,
    IReadOnlyList<AugmentDefId> AttachedAugments,
    bool IsLegendaryHero = false,
    IReadOnlyList<UnitTrait>? Traits = null,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null,
    int ThornsDamage = 0,
    bool CanReposition = false,
    string? UnlockedTierSummary = null,
    int Attack = 0,
    int Flux = 0,
    int Armor = 0);

public sealed record CardSnapshot(
    CardInstanceId InstanceId,
    CardDefId DefId,
    string Name,
    string Description,
    CardType CardType,
    int EffectiveCost,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId,
    bool IsFractured,
    int UpgradeLevel = 0,
    EnchantmentDefId? EnchantmentId = null,
    string? EnchantmentName = null,
    bool IsXCost = false,
    CardRarity Rarity = CardRarity.Common,
    bool IsLegendaryHero = false,
    bool IsReforming = false,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null,
    int StarCost = 0,
    int StarsGranted = 0,
    string? AugmentSlotCategory = null);

public sealed record PendingBreachSnapshot(
    UnitDefId UnitDefId,
    HexCoord Position,
    int SpawnPulse);

public sealed record EnemyIntentSnapshot(
    UnitId EnemyUnitId,
    HexCoord EnemyPosition,
    UnitId? TargetUnitId,
    HexCoord? TargetPosition,
    int PredictedDamage,
    bool WillCastAbilitySoon);

public sealed record BattleSnapshot(
    BattleModeKind Mode,
    BattlePhase Phase,
    BattleOutcome Outcome,
    int CurrentTick,
    int PulseNumber,
    int PulseTicksRemaining,
    double Energy,
    int MaxEnergy,
    bool CommanderStepAvailable,
    int CommanderHp,
    int CommanderMaxHp,
    int DrawPileCount,
    int DiscardPileCount,
    int DeployedPileCount,
    int FracturedPileCount,
    int ExhaustedPileCount,
    IReadOnlyList<CardSnapshot> Hand,
    IReadOnlyList<UnitSnapshot> Units,
    IReadOnlyList<PendingBreachSnapshot> UpcomingBreaches,
    IReadOnlyList<EnemyIntentSnapshot>? EnemyIntents = null,
    int BankedEnergy = 0,
    bool PreserveUnspentEnergy = false,
    int TotalWaves = 1,
    int CurrentWave = 1,
    int? NextWavePulse = null,
    int NextWaveCount = 0,
    IReadOnlyList<TraitSynergySnapshot>? ActiveTraits = null,
    SectorModifier SectorModifier = SectorModifier.None,
    int EnemyHpBonusPercent = 0,
    int EnemyDamageBonusPercent = 0,
    int Stars = 0,
    BattlePolarity Polarity = BattlePolarity.Solar,
    int Conduit = 0);
