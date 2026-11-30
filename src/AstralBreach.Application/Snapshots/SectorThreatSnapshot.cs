using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A map node's sector modifier, and the multipliers applied to the HP and damage of enemies fought there
/// (1.0 means unscaled).
/// </summary>
public sealed record SectorThreatSnapshot(SectorModifier Modifier, double EnemyHpMultiplier, double EnemyDamageMultiplier);
