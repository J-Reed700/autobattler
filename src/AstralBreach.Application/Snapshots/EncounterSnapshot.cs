using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The encounter being fought: its name, its tier, the boss fight it is, if any, the sector's modifier and its rule, and how
/// much that sector scales enemies, the doctrine its squad fights by, and the enemy it features.
/// </summary>
/// <param name="Name">The encounter's name.</param>
/// <param name="Tier">The encounter's tier.</param>
/// <param name="BossFight">The boss fight it is; null when it is no boss fight.</param>
/// <param name="Sector">What the sector's modifier does.</param>
/// <param name="EnemyScaling">How much the sector scales the enemies.</param>
/// <param name="Doctrine">The doctrine the squad fights by; null when it has none.</param>
/// <param name="Featured">The enemy the encounter features, with the stage its art shows; null when it features none.</param>
public sealed record EncounterSnapshot(
    string Name,
    EncounterTier Tier,
    BossFightSnapshot? BossFight,
    SectorModifierRule Sector,
    EnemyScalingSnapshot EnemyScaling,
    DoctrineSnapshot? Doctrine,
    FeaturedEnemy? Featured);
