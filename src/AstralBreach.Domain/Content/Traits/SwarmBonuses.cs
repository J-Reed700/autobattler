namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// Swarm: Swarm units hit harder, and each fallen ally leaves the side's death summon in its place, up to a cap each
/// pulse. The summon's own fall leaves none. Which unit the summon is comes from the content: the one unit stated to be
/// the side's swarm summon.
/// </summary>
public sealed class SwarmBonuses(TieredBonus<int> attack, TieredBonus<int> deathSummonsPerPulse)
{
    public TieredBonus<int> Attack { get; } = attack;

    public TieredBonus<int> DeathSummonsPerPulse { get; } = deathSummonsPerPulse;
}
