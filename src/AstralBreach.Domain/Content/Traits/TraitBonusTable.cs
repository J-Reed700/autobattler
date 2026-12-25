using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// Every trait synergy bonus one side earns at each tier, stated once: the side's trait synergies read
/// its rules from these values, and the text that describes the bonuses is written from them. Each side has its own
/// table, and a unit only ever reads its own side's.
/// </summary>
public sealed class TraitBonusTable
{
    internal TraitBonusTable(
        BastionTraitBonuses bastion,
        ArcaneTraitBonuses arcane,
        PredatorTraitBonuses predator)
    {
        ArgumentNullException.ThrowIfNull(bastion);
        ArgumentNullException.ThrowIfNull(arcane);
        ArgumentNullException.ThrowIfNull(predator);
        Aegis = bastion.Aegis ?? throw new ArgumentNullException(nameof(bastion), "Aegis bonuses are required.");
        Forge = bastion.Forge ?? throw new ArgumentNullException(nameof(bastion), "Forge bonuses are required.");
        Kinetic = bastion.Kinetic ?? throw new ArgumentNullException(nameof(bastion), "Kinetic bonuses are required.");
        Flux = arcane.Flux ?? throw new ArgumentNullException(nameof(arcane), "Flux bonuses are required.");
        Chrono = arcane.Chrono ?? throw new ArgumentNullException(nameof(arcane), "Chrono bonuses are required.");
        Eclipse = arcane.Eclipse ?? throw new ArgumentNullException(nameof(arcane), "Eclipse bonuses are required.");
        Swarm = predator.Swarm ?? throw new ArgumentNullException(nameof(predator), "Swarm bonuses are required.");
        Blight = predator.Blight ?? throw new ArgumentNullException(nameof(predator), "Blight bonuses are required.");
        Reaper = predator.Reaper ?? throw new ArgumentNullException(nameof(predator), "Reaper bonuses are required.");
    }

    public AegisBonuses Aegis { get; }

    public FluxBonuses Flux { get; }

    public SwarmBonuses Swarm { get; }

    public BlightBonuses Blight { get; }

    public ChronoBonuses Chrono { get; }

    public ReaperBonuses Reaper { get; }

    public ForgeBonuses Forge { get; }

    public EclipseBonuses Eclipse { get; }

    public KineticBonuses Kinetic { get; }

    /// <summary>The table of <paramref name="side"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="side"/> is neither the player nor the enemy.</exception>
    public static TraitBonusTable For(Faction side) => side switch
    {
        Faction.Player => PlayerTraitBonuses.Table,
        Faction.Enemy => EnemyTraitBonuses.Table,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A unit fights for the player or the enemy."),
    };

    internal sealed record BastionTraitBonuses(AegisBonuses Aegis, ForgeBonuses Forge, KineticBonuses Kinetic);

    internal sealed record ArcaneTraitBonuses(FluxBonuses Flux, ChronoBonuses Chrono, EclipseBonuses Eclipse);

    internal sealed record PredatorTraitBonuses(SwarmBonuses Swarm, BlightBonuses Blight, ReaperBonuses Reaper);
}
