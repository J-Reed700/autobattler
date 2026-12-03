using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A map node's sector modifier with the figures of its rule, the multipliers applied to the HP and damage of enemies fought there (1.0 means
/// unscaled), and how many waves the battle there brings at the run's breach depth.
/// </summary>
/// <param name="Sector">What the sector's modifier does.</param>
/// <param name="EnemyHpMultiplier">What the enemies' HP is multiplied by.</param>
/// <param name="EnemyDamageMultiplier">What the enemies' damage is multiplied by.</param>
/// <param name="TotalWaves">The pulse of the battle's last wave, counted as the battle counts it; 0 for a room with no battle.</param>
public sealed record SectorThreatSnapshot(SectorModifierRule Sector, double EnemyHpMultiplier, double EnemyDamageMultiplier, int TotalWaves)
{
    /// <summary>The sector's modifier.</summary>
    public SectorModifier Modifier => Sector.Modifier;
}
