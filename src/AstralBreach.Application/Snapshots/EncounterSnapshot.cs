using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The encounter being fought: its name, its tier and whether it is a boss encounter, plus the sector
/// modifier and how much that sector scales enemies.
/// </summary>
public sealed record EncounterSnapshot(
    string Name,
    EncounterTier Tier,
    bool IsBossEncounter,
    SectorModifier SectorModifier,
    int EnemyHpBonusPercent,
    int EnemyDamageBonusPercent);
