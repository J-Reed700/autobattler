using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Which run a run is: its ID and seed, the commander leading it, its battle mode and its breach depth.</summary>
/// <param name="RunId">The ID the run is known by; see <see cref="RunIds"/>.</param>
/// <param name="Seed">The seed every random step of the run draws from.</param>
/// <param name="CommanderId">The commander leading the run.</param>
/// <param name="Mode">The battle mode the run is played in.</param>
/// <param name="BreachDepth">The breach depth the run is played at.</param>
public sealed record RunIdentity(string RunId, ulong Seed, CommanderDefId CommanderId, BattleModeKind Mode, int BreachDepth)
{
    /// <summary>Whether the run's ID is exactly the ID of a run of its seed and commander, as every run this build starts is.</summary>
    public bool IsNamedForSeedAndCommander => RunIds.Names(RunId, Seed, CommanderId);
}
