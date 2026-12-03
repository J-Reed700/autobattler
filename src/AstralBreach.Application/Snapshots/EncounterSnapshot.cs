using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The encounter being fought: its name, its tier and whether it is a boss encounter, the sector's modifier and its rule, and how
/// much that sector scales enemies, and the doctrine its squad fights by, null when it has none.
/// </summary>
public sealed record EncounterSnapshot(
    string Name,
    EncounterTier Tier,
    bool IsBossEncounter,
    SectorModifierRule Sector,
    int EnemyHpBonusPercent,
    int EnemyDamageBonusPercent,
    DoctrineSnapshot? Doctrine);
