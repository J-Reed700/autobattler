namespace AstralBreach.Application.Snapshots;

/// <summary>How much a sector scales the enemies fought there, in percent over unscaled.</summary>
/// <param name="HpBonusPercent">The percent the enemies' HP is raised by.</param>
/// <param name="DamageBonusPercent">The percent the enemies' damage is raised by.</param>
public sealed record EnemyScalingSnapshot(int HpBonusPercent, int DamageBonusPercent);
