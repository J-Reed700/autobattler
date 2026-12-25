using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A map node's sector modifier with the figures of its rule, the bonus percentages applied to the HP and damage of
/// enemies fought there, how many waves the battle brings at the run's breach depth, and the enemy its encounter features.
/// </summary>
/// <param name="Sector">What the sector's modifier does.</param>
/// <param name="EnemyScaling">The bonus percentages applied to the enemies' HP and damage.</param>
/// <param name="TotalWaves">The pulse of the battle's last wave, counted as the battle counts it; 0 for a room with no battle.</param>
/// <param name="Featured">The enemy the node's encounter features, with the stage its art shows; null when it features none.</param>
public sealed record SectorThreatSnapshot(
    SectorModifierRule Sector,
    EnemyScalingSnapshot EnemyScaling,
    int TotalWaves,
    FeaturedEnemy? Featured)
{
    /// <summary>The sector's modifier.</summary>
    public SectorModifier Modifier => Sector.Modifier;
}
