using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// Every trait synergy bonus one side earns at each tier, stated once: the side's trait synergies read
/// its rules from these values, and the text that describes the bonuses is written from them. Each side has its own
/// table, and a unit only ever reads its own side's.
/// </summary>
public sealed class TraitBonusTable
{
    /// <summary>The side the table's bonuses are earned by.</summary>
    public required Faction Side { get; init; }

    public required AegisBonuses Aegis { get; init; }

    public required FluxBonuses Flux { get; init; }

    public required SwarmBonuses Swarm { get; init; }

    public required BlightBonuses Blight { get; init; }

    public required ChronoBonuses Chrono { get; init; }

    public required ReaperBonuses Reaper { get; init; }

    public required ForgeBonuses Forge { get; init; }

    public required EclipseBonuses Eclipse { get; init; }

    public required KineticBonuses Kinetic { get; init; }

    /// <summary>The table of <paramref name="side"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="side"/> is neither the player nor the enemy.</exception>
    public static TraitBonusTable For(Faction side) => side switch
    {
        Faction.Player => PlayerTraitBonuses.Table,
        Faction.Enemy => EnemyTraitBonuses.Table,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A unit fights for the player or the enemy."),
    };
}
