using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Every trait synergy bonus one side earns at each tier, stated once: the side's <see cref="TraitSynergies"/> read
/// its rules from these values, and its bonus text is built from them. Each side has its own table, and a unit only
/// ever reads its own side's.
/// </summary>
internal sealed class TraitBonusTable
{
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

    /// <exception cref="ArgumentOutOfRangeException"><paramref name="trait"/> is not a <see cref="UnitTrait"/> member.</exception>
    public TieredBonus<string> TextOf(UnitTrait trait) => trait switch
    {
        UnitTrait.Aegis => Aegis.Text,
        UnitTrait.Flux => Flux.Text,
        UnitTrait.Swarm => Swarm.Text,
        UnitTrait.Blight => Blight.Text,
        UnitTrait.Chrono => Chrono.Text,
        UnitTrait.Reaper => Reaper.Text,
        UnitTrait.Forge => Forge.Text,
        UnitTrait.Eclipse => Eclipse.Text,
        UnitTrait.Kinetic => Kinetic.Text,
        _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, $"{trait} is not a unit trait."),
    };
}
